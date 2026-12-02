pushd .
cd .\Adapters\WW.VV.Adapters.WinFSP\
msbuild Package\Package.proj /t:PublishPackage /p:BuildConfiguration=Release 
popd