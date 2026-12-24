# PowerShell 7.2+. Compare the Release build to the recorded 1.0.6 binary.
param(
    [string]$BuiltDll = (Join-Path $PSScriptRoot 'bin/Release/netstandard2.1/FlyingWhale.BeamAC.dll'),
    [string]$WorkshopDll
)
$ErrorActionPreference = 'Stop'
$expected = '32226ba2e6d94f52fcb2603f835447af48d4bfda01a20424d728e4575b3e61bd'
$actual = (Get-FileHash -LiteralPath $BuiltDll -Algorithm SHA256).Hash
"Release SHA-256: $actual"
if ($actual -ne $expected) { throw 'Build mismatch. Use SDK 9.0.318, Anchor Chain 1.3.2 and the game references documented in README.md.' }
'Exact match with the recorded 1.0.6 release build.'
if ($WorkshopDll) {
    $workshop = (Get-FileHash -LiteralPath $WorkshopDll -Algorithm SHA256).Hash
    "Workshop SHA-256: $workshop"
    if ($workshop -ne $actual) { throw 'The Workshop file differs. Check its version before comparing.' }
    'Exact match with the supplied Workshop DLL.'
}
