using Microsoft.Extensions.Logging;

using System.Diagnostics;

using WW.VV.Core;
using WW.VV.Core.APIs;

namespace WW.VV.Adapters.WinFSP
{
    // Note: This is Windows-only, obviously!
    // TODO: Add some sort of "this really is for Windows, this file is Windows-only etc."

    /// <summary>
    /// Implements WinFSP .NET interface through VV volume.
    /// </summary>
    partial class FileSystem
    {
        [LoggerMessage(Level = LogLevel.Trace, Message = "WinFSP file system: read complete, {Target}: {Offset}+{Length}: {Result}")]
        private static partial void LogReadComplete(ILogger logger, string target, ulong offset, ulong length, SystemErrorCode result);

        private int Read_Impl(IIoRequestContext ioRequestContext, IVolumeObjectAccessor accessor, object fileDesc, IntPtr Buffer, ulong Offset, uint Length, out uint BytesTransferred)
        {
            BufferAdapter buffer = new(Buffer, Length);
            SystemErrorCode result = accessor.Read(Offset, ref buffer, Length, out BytesTransferred, context: ioRequestContext);

            if (Logger.IsEnabled(LogLevel.Trace))
            {
                LogReadComplete(Logger, accessor.Path.ToPureString(), Offset, Length, result);
            }

            return SystemErrorCodeToNTStatus(result);
        }

        [LoggerMessage(Level = LogLevel.Trace, Message = "WinFSP file system: write request: {Target}: {Offset}+{Length} (end of file: {WriteToEnd}, constrained: {Constrained})")]
        private static partial void LogWriteRequested(ILogger logger, string target, ulong offset, ulong length, bool writeToEnd, bool constrained);

        private int Write_Impl(IIoRequestContext ioRequestContext, IVolumeObjectAccessor accessor, object FileDesc, IntPtr Buffer, ulong Offset, uint Length, bool WriteToEndOfFile, bool ConstrainedIo, out uint BytesTransferred, out Fsp.Interop.FileInfo FileInfo)
        {
            if (Logger.IsEnabled(LogLevel.Trace))
            {
                LogWriteRequested(Logger, accessor.Path.ToPureString(), Offset, Length, WriteToEndOfFile, ConstrainedIo);
            }

            BytesTransferred = 0;
            FileInfo = new();

            // TODO: Why?
            ioRequestContext.OverrideWriteAccessCheck = true;

            BufferAdapter buffer = new(Buffer, Length);
            SystemErrorCode result = accessor.Write(WriteToEndOfFile, ConstrainedIo, Offset, ref buffer, Length, out BytesTransferred, context: ioRequestContext);

            var infoResult = GetPostOpFileInfo(ioRequestContext, ref FileInfo, accessor);

            System.Diagnostics.Debug.Assert(infoResult == SystemErrorCode.Success);

            return SystemErrorCodeToNTStatus(result);
        }
    }
}