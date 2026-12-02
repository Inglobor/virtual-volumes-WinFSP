using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Win32;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

using WW.VV.Adapters.Common;
using WW.VV.Adapters.WinFSP.Common;
using WW.VV.Common.Configuration;
using WW.VV.Common.Paths;
using WW.VV.Core.APIs;

namespace WW.VV.Adapters.WinFSP.Loader
{
    [SupportedOSPlatform("windows")]
    public sealed class Resolver : AdapterResolverBase
    {
        public Resolver():
            this(NullLogger.Instance)
        {
        }

        public Resolver(ILogger logger)
        {
        }

        public override IVirtualVolume? TryCreateVolume(AdapterConfiguration configuration, IAdapterVolume innerVolume, string path, IObjectNameProvider? objectNameProvider, List<IDisposable> hackOwned, ILoggerFactory loggerFactory)
        {
            if (configuration != null && configuration is not WinFSPAdapterConfiguration)
            {
                return null;
            }

            if (Environment.OSVersion.Platform != PlatformID.Win32NT)
            {
                // This only works on Windows :shrug:
                return null;
            }

            if (objectNameProvider == null)
            {
                throw new InvalidOperationException($"ObjectNameProvider is not set.");
            }

            Adapter adapter = new(path, innerVolume, objectNameProvider, loggerFactory);

            adapter.WaitForInit();

            IVirtualVolume m_Volume = new VirtualVolume(adapter, hackOwned);

            return m_Volume;
        }

        public override void RegisterSerializationTypes(DynamicTypeRegistry context)
        {
            context.AddType(typeof(AdapterConfiguration), typeof(WinFSPAdapterConfiguration));
        }

        public override void BindLoadContext(AssemblyLoadContext loadContext)
        {
            loadContext.Resolving += AssemblyResolving;
        }

        private Assembly? AssemblyResolving(AssemblyLoadContext context, AssemblyName name)
        {
            if (name.Name?.Equals("winfsp-msil", StringComparison.OrdinalIgnoreCase) == true)
            {
                // Try to look the assembly up in configured path

                // Try to look the assembly up based on registry settings done by WinFSP
                string winFspInstallPathNode = "SOFTWARE\\WOW6432Node\\WinFsp";
                using RegistryKey? key = Registry.LocalMachine.OpenSubKey(winFspInstallPathNode);

                if (key?.GetValue("InstallDir") is string installDir)
                {
                    string fullPath = Path.Combine(installDir, "bin", "winfsp-msil.dll");

                    if (File.Exists(fullPath))
                    {
                        return context.LoadFromAssemblyPath(fullPath);
                    }
                }

                // Try to look the assembly up in expected WinFSP install folder

                // Try to look the assembly up in folders pointed to by $PATH$

                // :shrug: no luck
                return null;
            }

            return null;
        }
    }
}
