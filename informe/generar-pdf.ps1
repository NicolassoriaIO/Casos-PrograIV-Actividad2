$ErrorActionPreference = 'Stop'
# Generador local sin dependencias. Mantiene un borrador editable en Markdown.
$encoding = [System.Text.Encoding]::GetEncoding(1252)
$source = Get-Content (Join-Path $PSScriptRoot 'informe-borrador.md') -Raw -Encoding UTF8
$pages = $source -split '<!-- pagina -->'
$objects = [System.Collections.Generic.List[string]]::new()
$objects.Add('<< /Type /Catalog /Pages 2 0 R >>')
$objects.Add('')
$objects.Add('<< /Type /Font /Subtype /Type1 /BaseFont /Times-Roman /Encoding /WinAnsiEncoding >>')
$objects.Add('<< /Type /Font /Subtype /Type1 /BaseFont /Times-Bold /Encoding /WinAnsiEncoding >>')
$objects.Add('<< /Type /Font /Subtype /Type1 /BaseFont /Courier /Encoding /WinAnsiEncoding >>')
$pageIds = [System.Collections.Generic.List[int]]::new()
function Escape-Pdf([string]$text) {
    return $text.Replace('\', '\\').Replace('(', '\(').Replace(')', '\)')
}
foreach ($page in $pages) {
    $pageId = $objects.Count + 1
    $streamId = $pageId + 1
    $pageIds.Add($pageId)
    $objects.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 3 0 R /F2 4 0 R /F3 5 0 R >> >> /Contents $streamId 0 R >>")
    $commands = [System.Collections.Generic.List[string]]::new()
    $commands.Add("BT /F1 12 Tf 1 0 0 1 534 756 Tm ($($pageIds.Count)) Tj ET")
    $y = 720
    $code = $false
    foreach ($rawLine in ($page.Trim() -split '\r?\n')) {
        if ($rawLine.StartsWith('```')) { $code = -not $code; continue }
        $font = 'F1'; $size = 12; $leading = 24
        $text = $rawLine
        if ($code) { $font = 'F3'; $size = 9; $leading = 13 }
        elseif ($text.StartsWith('#')) { $font = 'F2'; $text = $text -replace '^#+\s*', '' }
        if ([string]::IsNullOrWhiteSpace($text)) { $y -= 12; continue }
        $max = 85
        if (-not $code) { $max = 78 }
        $lines = [System.Collections.Generic.List[string]]::new()
        if ($code) { $lines.Add($text) }
        else {
            while ($text.Length -gt $max) {
                $cut = $text.LastIndexOf(' ', $max)
                if ($cut -lt 1) { $cut = $max }
                $lines.Add($text.Substring(0, $cut))
                $text = $text.Substring($cut).TrimStart()
            }
            $lines.Add($text)
        }
        foreach ($line in $lines) {
            if ($y -lt 72) { throw 'Contenido fuera del margen inferior. Divida la página en el Markdown.' }
            $escaped = Escape-Pdf $line
            $commands.Add("BT /$font $size Tf 1 0 0 1 72 $y Tm ($escaped) Tj ET")
            $y -= $leading
        }
    }
    $stream = ($commands -join "`n") + "`n"
    $objects.Add("<< /Length $($encoding.GetByteCount($stream)) >>`nstream`n${stream}endstream")
}
$kids = ($pageIds | ForEach-Object { "$_ 0 R" }) -join ' '
$objects[1] = "<< /Type /Pages /Kids [$kids] /Count $($pageIds.Count) >>"
$pdf = [System.Text.StringBuilder]::new()
[void]$pdf.Append("%PDF-1.4`n")
$offsets = [System.Collections.Generic.List[int]]::new()
for ($i = 0; $i -lt $objects.Count; $i++) {
    $offsets.Add($encoding.GetByteCount($pdf.ToString()))
    [void]$pdf.Append("$($i + 1) 0 obj`n$($objects[$i])`nendobj`n")
}
$xref = $encoding.GetByteCount($pdf.ToString())
[void]$pdf.Append("xref`n0 $($objects.Count + 1)`n0000000000 65535 f `n")
foreach ($offset in $offsets) { [void]$pdf.Append(("{0:0000000000} 00000 n `n" -f $offset)) }
[void]$pdf.Append("trailer`n<< /Size $($objects.Count + 1) /Root 1 0 R >>`nstartxref`n$xref`n%%EOF`n")
$destination = Join-Path $PSScriptRoot 'actividad-02-borrador.pdf'
[System.IO.File]::WriteAllBytes($destination, $encoding.GetBytes($pdf.ToString()))
Write-Output "PDF creado: $destination"
