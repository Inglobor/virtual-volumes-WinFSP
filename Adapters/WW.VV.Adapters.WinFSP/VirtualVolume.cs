using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

using WW.VV.Common;
using WW.VV.Core;

namespace WW.VV.Adapters.WinFSP
{
    [SupportedOSPlatform("windows")]
    public class VirtualVolume : WW.VV.Adapters.Common.IVirtualVolume
    {
        public string MountPath => Adapter!.MountPath;

        public Adapter? Adapter { get; set; }

        public IVolume Volume => Adapter.Volume;

        private readonly List<IDisposable> m_Disposables = new();
        public event WW.VV.Adapters.Common.IVirtualVolume.VolumeFailureDelegate Failure;

        private void OnAdapterFailure(string message)
        {
            Failure?.Invoke($"Inner volume failed: '{message}'");
        }

        public VirtualVolume(Adapter? adapter, List<IDisposable>? disposables = null)
        {
            Adapter = adapter;
            Adapter.AdapterFailure += OnAdapterFailure;

            if (disposables != null)
            {
                m_Disposables.AddRange(disposables);
            }
        }

        private bool disposedValue;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                    Adapter.AdapterFailure -= OnAdapterFailure;
                    Adapter?.Dispose();

                    foreach (var disposable in m_Disposables)
                    {
                        disposable.Dispose();
                    }
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~VirtualVolume()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
