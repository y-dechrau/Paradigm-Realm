param($raw,$out) Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Drawing;using System.Drawing.Imaging;using System.IO;public static class E{public static void Go(string r,string o){var b=File.ReadAllBytes(r);int[] c={0x7cb342,0x2e7d32,0x8d6e63,0xf0d58a,0x1e4e8c,0x5d4037,0x4fa3e0,0x4fa3e0,0xb0bec5,0x6b7a4b,0xa1887f,0x0b5d1e,0x26c6da,0x4a7c6f,0xe0f7fa,0xffffff,0xc0b84a,0xbf360c,0x777777,0x2e8b77,0xc8b560};var bm=new Bitmap(1440,720);for(int y=0;y<720;y++)for(int x=0;x<1440;x++){int v=b[(y/2)*720+x/2];int k=c[v%32];int rel=v/32;if(rel==1&&((x+y)%4==0))k=0x6d4c41;if(rel==2&&((x+y)%2==0))k=0x3e2723;bm.SetPixel(x,y,Color.FromArgb(255,k>>16&255,k>>8&255,k&255));}bm.Save(o,ImageFormat.Png);}}
'@
[E]::Go($raw,$out)
