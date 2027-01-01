# Snow and sea: the patch of ground breaks up into single pixels towards its rim, and the sea's teal is drawn to the map's own blue.
param([string]$dir)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Drawing;using System.Drawing.Imaging;
public static class Soft{public static string Do(string file,bool sea){Bitmap b;using(var t=new Bitmap(file))b=new Bitmap(t);int w=b.Width,h=b.Height,gone=0;double ph=Math.Min(h,w*.58),cy=h-ph/2,cx=w/2.0;
 int[,] bayer={{0,8,2,10},{12,4,14,6},{3,11,1,9},{15,7,13,5}};
 for(int y=0;y<h;y++)for(int x=0;x<w;x++){var c=b.GetPixel(x,y);if(c.A==0)continue;bool ground=sea?c.B>c.R+30&&c.G>c.R+25:c.R>150&&c.B>=c.R&&c.B>175;if(!ground)continue;
  if(sea)c=Color.FromArgb(255,(int)(c.R*.6+22*.4),(int)(c.G*.58+84*.42),(int)Math.Min(255,c.B*.58+182*.42));
  double r=Math.Sqrt(Math.Pow((x-cx)/(w/2.0),2)+Math.Pow((y-cy)/(ph/2),2));double from=sea?.68:.72,drop=(r-from)/(1.0-from);
  if(y>cy-ph*.5&&drop>0&&drop*drop*16>=bayer[(y/2)&3,(x/2)&3]+.5){b.SetPixel(x,y,Color.FromArgb(0,0,0,0));gone++;}else b.SetPixel(x,y,c);}
 b.Save(file+".tmp",ImageFormat.Png);b.Dispose();System.IO.File.Copy(file+".tmp",file,true);System.IO.File.Delete(file+".tmp");return System.IO.Path.GetFileName(file)+" "+gone;}}
'@
foreach($g in 'snow','sea'){1..3|%{[Soft]::Do("$dir\oldcity-$g-$_.png",($g -eq 'sea'))}}
