msbuild WW.VV.Adapters.WinFSP.API.csproj

rem Publish the package
msbuild Package/Package.proj /t:PublishPackage
msbuild Package/Package.proj /t:UploadSymbols
