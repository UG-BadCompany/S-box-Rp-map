# Contact sheet of renders in docs/shots: inspect_sheet.ps1 -Out insp_sheet1 -Cols 3 -Names a,b,c   (each picture labelled with its name)
param( [string]$Out, [string[]]$Names, [int]$Cols = 3, [int]$W = 640 )
Add-Type -AssemblyName System.Drawing
$dir = Join-Path (Split-Path $PSScriptRoot) "docs\shots"; $Names = @( $Names | ForEach-Object { $_ -split "," } | Where-Object { Test-Path (Join-Path $dir "$_.png") } )
$H = [int]($W * 9 / 16); $rows = [math]::Ceiling( $Names.Count / $Cols ); $bmp = New-Object System.Drawing.Bitmap ($W * $Cols), ($H * $rows); $g = [System.Drawing.Graphics]::FromImage( $bmp ); $g.InterpolationMode = "HighQualityBicubic"
$font = New-Object System.Drawing.Font "Consolas", 13, ([System.Drawing.FontStyle]::Bold); $i = 0
foreach ( $n in $Names ) { $im = [System.Drawing.Image]::FromFile( (Join-Path $dir "$n.png") ); $x = ($i % $Cols) * $W; $y = [math]::Floor( $i / $Cols ) * $H; $g.DrawImage( $im, $x, $y, $W, $H ); $im.Dispose(); $g.FillRectangle( [System.Drawing.Brushes]::Black, $x, $y, 11 * $n.Length, 20 ); $g.DrawString( $n, $font, [System.Drawing.Brushes]::Yellow, $x, $y ); $i++ }
$g.Dispose(); $p = Join-Path $dir "$Out.jpg"; $bmp.Save( $p, [System.Drawing.Imaging.ImageFormat]::Jpeg ); $bmp.Dispose(); $p
