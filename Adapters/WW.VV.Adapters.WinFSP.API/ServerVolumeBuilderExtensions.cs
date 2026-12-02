using Microsoft.Win32;

using WW.VV.Adapters.Common;
using WW.VV.Adapters.WinFSP.Common;
using WW.VV.Api;

namespace WW.VV.Adapters.WinFSP.API;

public static class ServerVolumeBuilderExtensions
{
    public static WW.VV.Api.IVolumeBuilder UseWinFSPAdapter(this WW.VV.Api.IVolumeBuilder builder)
    {
        WithWinFSPAdapterSupport(builder);

        if (builder.AdapterConfiguration != null)
        {
            if (builder.AdapterConfiguration is not WinFSPAdapterConfiguration configuration)
            {
                throw new NotSupportedException($"Changing adapter type is not supported, {nameof(AdapterConfiguration)} defined already ({builder.AdapterConfiguration.GetType().FullName})");
            }
        }
        else
        {
            builder.AdapterConfiguration = new WinFSPAdapterConfiguration();
        }

        return builder;
    }
    
    private static IVolumeBuilder WithWinFSPAdapterSupport(this IVolumeBuilder builder)
    {
        LocalRegistrar.RegisterTypes(builder.TypeRegistry);

        return builder;
    }
}