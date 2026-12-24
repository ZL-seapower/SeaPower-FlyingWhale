# PowerShell 7. Read-only comparison against the published 1.0.5 DLL.
param(
    [Parameter(Mandatory)][string]$WorkshopDll,
    [string]$BuiltDll = (Join-Path $PSScriptRoot 'bin/Release/netstandard2.1/FlyingWhale.BeamAC.dll')
)
$ErrorActionPreference = 'Stop'
$expected = '9c040b46d0cb79d52b38f6cf532f02ef6ff4c27490ae3bb733d084bff45cdef3'
function Read-PluginImage([string]$Path) {
    $bytes = [IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $Path).ProviderPath)
    $stream = [IO.MemoryStream]::new($bytes, $false)
    $pe = [System.Reflection.PortableExecutable.PEReader]::new($stream)
    try {
        $md = [System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
        $id = $md.GetGuid($md.GetModuleDefinition().Mvid)
        # This release has a single GUID in its metadata heap.
        $heap = [System.Reflection.Metadata.Ecma335.HeapIndex]::Guid
        $offset = $pe.PEHeaders.MetadataStartOffset + [System.Reflection.Metadata.Ecma335.MetadataReaderExtensions]::GetHeapMetadataOffset($md, $heap)
        if ([System.Reflection.Metadata.Ecma335.MetadataReaderExtensions]::GetHeapSize($md, $heap) -ne 16 -or
            [Guid]::new([byte[]]$bytes[$offset..($offset+15)]) -ne $id) { throw 'Unexpected GUID heap' }
        [pscustomobject]@{
            Bytes = $bytes
            Hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
            Timestamp = $pe.PEHeaders.CoffHeaderStartOffset + 4
            GuidOffset = $offset
            Mvid = $id
        }
    } finally { $pe.Dispose(); $stream.Dispose() }
}
$original = Read-PluginImage $WorkshopDll
if ($original.Hash -ne $expected) { throw 'Wrong reference DLL. Expected the Workshop 1.0.5 release.' }
$built = Read-PluginImage $BuiltDll
"Workshop SHA-256: $($original.Hash)"
"Rebuild  SHA-256: $($built.Hash)"
if ($built.Hash -eq $original.Hash) { 'Exact binary match.'; return }
if ($original.Bytes.Length -ne $built.Bytes.Length -or $original.Timestamp -ne $built.Timestamp -or
    $original.GuidOffset -ne $built.GuidOffset) { throw 'Different binary layout' }
$t = $original.Timestamp
$g = $original.GuidOffset
for ($i = 0; $i -lt $original.Bytes.Length; $i++) {
    if ($original.Bytes[$i] -eq $built.Bytes[$i]) { continue }
    if (($i -ge $t -and $i -lt $t+4) -or ($i -ge $g -and $i -lt $g+16)) { continue }
    throw "Unexpected difference at byte $i. Check the compiler and the reference assembly versions."
}
"Match outside the COFF timestamp and module ID (MVID). Workshop: $($original.Mvid), rebuild: $($built.Mvid)"

