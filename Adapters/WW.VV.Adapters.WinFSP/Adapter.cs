using Fsp;

using Microsoft.Extensions.Logging;

using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

using WW.VV.Adapters.Common;
using WW.VV.Common;
using WW.VV.Common.Paths;
using WW.VV.Core;

namespace WW.VV.Adapters.WinFSP
{
    [SupportedOSPlatform("windows")]
    public class Adapter : AdapterBase, IDisposable
    {
#warning TODO: The wrapper should own the adapter, not the volume itself.
        private IAdapterVolume? m_Volume;
        private readonly IObjectNameProvider m_ObjectNameProvider;

        public ILogger Logger { get; init; }

        // TODO: Type

        public IVolume Volume => m_Volume as IVolume;

        public bool WaitForInit()
        {
            while (true)
            {
                int res = DbgTmpGetVolumeInformation(out string _);

                if (res == 0)
                {
                    return true;
                }

                if (res == 995)
                {
                    Thread.Yield();
                }
                else
                {
                    throw new InvalidOperationException();

#warning TODO: Yield false instead?
                }
            }
        }

        protected int DbgTmpGetVolumeInformation(out string name)
        {
            System.Text.StringBuilder nameBuf = new(256), fsNameBuf = new(256);
            string rootName = m_ContentRoot + "\\";

            if (NativeMethods.GetVolumeInformation(rootName, nameBuf, nameBuf.Capacity, out uint _, out _, out _, fsNameBuf, fsNameBuf.Capacity))
            {
                name = nameBuf.ToString();

                return 0;
            }

            name = "?";

            return Marshal.GetLastWin32Error();
        }

        private readonly string m_ContentRoot;

        public string MountPath => m_ContentRoot;

        public Adapter(string contentRoot, IAdapterVolume volume, IObjectNameProvider objectNameProvider, ILoggerFactory loggerFactory)
        {
            if (string.IsNullOrWhiteSpace(contentRoot))
            {
                throw new ArgumentNullException(nameof(contentRoot));
            }

            try
            {
                Logger = loggerFactory.CreateLogger<Adapter>();

                m_Volume = volume;
                
                Volume.VolumeFailure += OnVolumeFailure;

                m_ContentRoot = SanitizeMountPath(contentRoot);

                m_ObjectNameProvider = objectNameProvider;

                // TODO: Need this done cleanly - the check applies to mounting as a drive
                if (Path.GetDirectoryName(contentRoot) != null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(contentRoot));
                }

                m_FsWrapper = new FileSystem(this, m_Volume, m_ObjectNameProvider);
                m_Host = new FileSystemHost(m_FsWrapper);
                m_FsWrapper.FileSystemFailure += OnFsFailure;

                int mountResult = m_Host.Mount(m_ContentRoot);

                if (mountResult != 0)
                {
                    throw new InvalidOperationException($"Mount failure: {mountResult}");
                }
            }
            catch (Exception exception)
            {
                Volume?.Dispose();

                m_Volume = null;

                Logger?.LogError("Failed to mount volume: {Exception}", exception);

                throw;
            }
        }

        private static string SanitizeMountPath(string contentRoot)
        {
            if (string.IsNullOrWhiteSpace(contentRoot))
            {
                // TODO: Better exception type
                throw new InvalidOperationException("Mount path is not valid");
            }

            if (contentRoot.StartsWith(@"\\.\"))
            {
                return contentRoot;
            }

            if (contentRoot.Trim('\\').Length < 3)
            {
                // Should be just a drive letter
                return @"\\.\" + contentRoot.Trim('\\');
            }

            return contentRoot.TrimEnd('\\');
        }

        private readonly FileSystem m_FsWrapper;
        private Fsp.FileSystemHost? m_Host;

        #warning TODO: This needs to be wrapper/adapter-based, not volume-based
        //public bool VV_UseCache => m_Volume.UseCache;
        //public uint VV_MaximumCacheSize => m_Volume.MaximumCacheSize;
        //public string VV_StorePath => m_Volume.StorePath;
        public bool VV_UseCache => true;
        public uint VV_MaximumCacheSize => 1024 * 128;
        public string VV_StorePath => "HACK, re-implement me properly";

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected void Dispose(bool disposing)
        {
            if (disposing)
            {
                m_Host?.Dispose();
                m_Host = null;

                m_FsWrapper.FileSystemFailure -= OnFsFailure;
                Volume.VolumeFailure -= OnVolumeFailure;

                Volume.BeforeUnmount();

                Volume?.Dispose();
                m_Volume = null;
            }

            //base.Dispose(disposing);
        }

        public VV.Common.Configuration.Volume GetVolumeConfiguration()
        {
            return m_Volume.GetVolumeConfiguration();
        }

        public delegate void AdapterFailureDelegate(string message);
        public event AdapterFailureDelegate? AdapterFailure;

        private void OnVolumeFailure(string message)
        {
            AdapterFailure?.Invoke($"Inner volume failed: '{message}'");
        }

        private void OnFsFailure(string message)
        {
            AdapterFailure?.Invoke($"Inner file system failed: '{message}'");
        }
    }
}