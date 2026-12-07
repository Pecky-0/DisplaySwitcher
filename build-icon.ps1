param()
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$assets=Join-Path $PSScriptRoot 'assets'
$images=@()
foreach($size in @(16,24,32,48,64,128,256)){
 $bmp=New-Object Drawing.Bitmap($size,$size)
 $g=[Drawing.Graphics]::FromImage($bmp)
 $g.SmoothingMode='AntiAlias'
 $g.ScaleTransform(($size/256.0),($size/256.0))
 $bg=New-Object Drawing.SolidBrush([Drawing.ColorTranslator]::FromHtml('#101d35'))
 $screen=New-Object Drawing.SolidBrush([Drawing.ColorTranslator]::FromHtml('#162e4d'))
 $pen=New-Object Drawing.Pen([Drawing.ColorTranslator]::FromHtml('#65e0f5'),12)
 $pen.StartCap='Round';$pen.EndCap='Round';$pen.LineJoin='Round'
 $white=New-Object Drawing.Pen([Drawing.Color]::White,13)
 $white.StartCap='Round';$white.EndCap='Round';$white.LineJoin='Round'
 $path=New-Object Drawing.Drawing2D.GraphicsPath
 $path.AddArc(8,8,104,104,180,90);$path.AddArc(144,8,104,104,270,90);$path.AddArc(144,144,104,104,0,90);$path.AddArc(8,144,104,104,90,90);$path.CloseFigure()
 $g.FillPath($bg,$path);$path.Dispose()
 $path=New-Object Drawing.Drawing2D.GraphicsPath
 $path.AddArc(40,49,32,32,180,90);$path.AddArc(184,49,32,32,270,90);$path.AddArc(184,143,32,32,0,90);$path.AddArc(40,143,32,32,90,90);$path.CloseFigure()
 $g.FillPath($screen,$path);$g.DrawPath($pen,$path)
 $g.DrawLine($pen,128,179,128,205);$g.DrawLine($pen,90,211,166,211)
 $g.DrawLine($white,87,133,155,85)
 $g.DrawLines($white,[Drawing.Point[]]@([Drawing.Point]::new(128,85),[Drawing.Point]::new(155,85),[Drawing.Point]::new(155,112)))
 $g.DrawLines($white,[Drawing.Point[]]@([Drawing.Point]::new(110,142),[Drawing.Point]::new(83,142),[Drawing.Point]::new(83,115)))
 $ms=New-Object IO.MemoryStream;$bmp.Save($ms,[Drawing.Imaging.ImageFormat]::Png)
 $images+=,@{Size=$size;Data=$ms.ToArray()}
 if($size -eq 256){$bmp.Save((Join-Path $assets 'DisplaySwitcher.png'),[Drawing.Imaging.ImageFormat]::Png)}
 $ms.Dispose();$path.Dispose();$bg.Dispose();$screen.Dispose();$pen.Dispose();$white.Dispose();$g.Dispose();$bmp.Dispose()
}
$stream=[IO.File]::Create((Join-Path $assets 'DisplaySwitcher.ico'));$writer=New-Object IO.BinaryWriter($stream)
try{
 $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$images.Count)
 $offset=6+16*$images.Count
 foreach($item in $images){$dim=if($item.Size -eq 256){0}else{$item.Size};$writer.Write([byte]$dim);$writer.Write([byte]$dim);$writer.Write([byte]0);$writer.Write([byte]0);$writer.Write([uint16]1);$writer.Write([uint16]32);$writer.Write([uint32]$item.Data.Length);$writer.Write([uint32]$offset);$offset+=$item.Data.Length}
 foreach($item in $images){$writer.Write([byte[]]$item.Data)}
}finally{$writer.Dispose();$stream.Dispose()}
