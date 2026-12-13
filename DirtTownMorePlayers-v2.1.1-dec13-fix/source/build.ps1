# Builds dist\DirtTownMorePlayers.exe (x64, .NET Framework 4.x, which is already part of Windows 10/11).
#
# Needs: the .NET SDK (any recent version, for its C# compiler) and the .NET Framework 4.7.2
# reference assemblies (installed with Visual Studio, or the "Developer Pack" from Microsoft).
# The build is deterministic: the same source gives the same exe, so anyone can compare
# their own build with the one on the Releases page.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

$sdk = (& dotnet --list-sdks | Select-Object -Last 1) -replace '^(\S+) \[(.+)\]$', '$2\$1'
$csc = Join-Path $sdk 'Roslyn\bincore\csc.dll'
if (-not (Test-Path $csc)) { throw "C# compiler not found at $csc (is the .NET SDK installed?)" }

$ref = "${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.7.2"
if (-not (Test-Path "$ref\mscorlib.dll")) { throw ".NET Framework 4.7.2 reference assemblies not found at $ref" }
$refs = 'mscorlib', 'System', 'System.Core', 'System.Drawing', 'System.Windows.Forms' |
    ForEach-Object { "-r:$ref\$_.dll" }

New-Item -ItemType Directory -Force "$root\dist" | Out-Null
& dotnet $csc -nologo -noconfig -nostdlib -target:winexe -platform:x64 -optimize+ -langversion:7.3 `
    -deterministic+ "-pathmap:$root=." -win32manifest:"$root\src\app.manifest" `
    $refs -out:"$root\dist\DirtTownMorePlayers.exe" (Get-ChildItem "$root\src\*.cs" | Sort-Object Name | ForEach-Object FullName)
if ($LASTEXITCODE -ne 0) { throw "build failed" }

Copy-Item "$root\README.txt" "$root\dist\README.txt"
Copy-Item "$root\LICENSE" "$root\dist\LICENSE.txt"
$exe = Get-Item "$root\dist\DirtTownMorePlayers.exe"
"{0}  {1} bytes  SHA256 {2}" -f $exe.Name, $exe.Length, (Get-FileHash $exe.FullName).Hash
