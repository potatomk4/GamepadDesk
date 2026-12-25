param([string]$Destination = (Join-Path $PSScriptRoot 'GamepadDesk.ico'))
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$images = New-Object 'System.Collections.Generic.List[byte[]]'
foreach ($size in @(16, 32, 48, 256)) {
    $bitmap = New-Object System.Drawing.Bitmap($size, $size)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.ScaleTransform(($size / 52.0), ($size / 52.0))
    $light = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(240,240,240))
    $dark = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(16,16,16))
    $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(16,16,16), 2.8)
    $graphics.FillEllipse($light,2,2,48,48)
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddBezier(12,30,13,18,17,17,23,20)
    $path.AddLine(23,20,29,20)
    $path.AddBezier(29,20,38,15,41,22,42,30)
    $path.AddBezier(42,30,43,36,37,35,33,29)
    $path.AddLine(33,29,21,29)
    $path.AddBezier(21,29,17,36,10,36,12,30)
    $graphics.DrawPath($pen,$path)
    $graphics.DrawLine($pen,17,23,17,29)
    $graphics.DrawLine($pen,14,26,20,26)
    $graphics.FillEllipse($dark,32,23,3,3)
    $graphics.FillEllipse($dark,36,26,3,3)
    $memory = New-Object System.IO.MemoryStream
    $bitmap.Save($memory,[System.Drawing.Imaging.ImageFormat]::Png)
    $images.Add($memory.ToArray())
    $memory.Dispose(); $path.Dispose(); $pen.Dispose(); $dark.Dispose(); $light.Dispose(); $graphics.Dispose(); $bitmap.Dispose()
}
$stream = [System.IO.File]::Create($Destination)
$writer = New-Object System.IO.BinaryWriter($stream)
try {
    $writer.Write([uint16]0); $writer.Write([uint16]1); $writer.Write([uint16]$images.Count)
    $offset = 6 + 16 * $images.Count
    $sizes = @(16,32,48,256)
    for ($index=0; $index -lt $images.Count; $index++) {
        $dimension = $sizes[$index] % 256
        $writer.Write([byte]$dimension); $writer.Write([byte]$dimension); $writer.Write([byte]0); $writer.Write([byte]0)
        $writer.Write([uint16]1); $writer.Write([uint16]32); $writer.Write([uint32]$images[$index].Length); $writer.Write([uint32]$offset)
        $offset += $images[$index].Length
    }
    foreach ($image in $images) { $writer.Write([byte[]]$image) }
} finally { $writer.Dispose(); $stream.Dispose() }
