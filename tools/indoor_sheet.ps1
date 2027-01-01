# Joins up to four pictures to one sheet of 1536 x 864. Job file, one per line: output|picture|label|picture|label ... Used by indoor_tour.py.
param([string]$Job)
Add-Type -AssemblyName System.Drawing
foreach ($line in Get-Content -LiteralPath $Job -Encoding UTF8) {
  $f = $line -split '\|'; $b = New-Object System.Drawing.Bitmap 1536, 864; $g = [System.Drawing.Graphics]::FromImage($b); $g.InterpolationMode = 'HighQualityBicubic'; $font = New-Object System.Drawing.Font 'Consolas', 11
  for ($k = 0; $k * 2 + 2 -lt $f.Count; $k++) {
    $x = ($k % 2) * 768; $y = [int][Math]::Floor($k / 2) * 432; $im = [System.Drawing.Image]::FromFile($f[$k * 2 + 1]); $g.DrawImage($im, $x, $y, 766, 430); $im.Dispose()
    $t = $f[$k * 2 + 2]; $m = $g.MeasureString($t, $font); $g.FillRectangle([System.Drawing.Brushes]::Black, $x, $y, $m.Width, $m.Height); $g.DrawString($t, $font, [System.Drawing.Brushes]::Yellow, $x, $y)
  }
  $b.Save($f[0], [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()
}
