$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Run-Dotnet { & dotnet @args; if ($LASTEXITCODE -ne 0) { throw "dotnet falhou: $LASTEXITCODE" } }
Run-Dotnet --info
Run-Dotnet workload install android
Run-Dotnet run --project Tests/Tests.csproj
Run-Dotnet build Android/Android.csproj -c Debug -p:AndroidPackageFormats=apk
Get-ChildItem Android/bin/Debug -Recurse -Filter *.apk
