param($dir)
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Drawing;using System.Drawing.Imaging;using System.Drawing.Drawing2D;
public static class Split{
 static Color[,] Load(string f,double scale){var b=new Bitmap(f);if(scale!=1){var c=new Bitmap((int)Math.Round(b.Width*scale),(int)Math.Round(b.Height*scale),PixelFormat.Format32bppPArgb);using(var g=Graphics.FromImage(c)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.DrawImage(b,0,0,c.Width,c.Height);}b=c;}
  var a=new Color[b.Width,b.Height];for(int y=0;y<b.Height;y++)for(int x=0;x<b.Width;x++){var p=b.GetPixel(x,y);a[x,y]=p.A>110?Color.FromArgb(255,p.R,p.G,p.B):Color.Transparent;}return a;}
 // The generator left a fine checker in flat colour: each pixel is averaged with the neighbours of nearly its own colour.
 static Color[,] Calm(Color[,] a){int w=a.GetLength(0),h=a.GetLength(1);var o=new Color[w,h];for(int y=0;y<h;y++)for(int x=0;x<w;x++){var c=a[x,y];o[x,y]=c;if(c.A==0)continue;double r=0,g=0,b=0,n=0;for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){int u=x+i,v=y+j;if(u<0||v<0||u>=w||v>=h)continue;var d=a[u,v];if(d.A==0||Math.Abs(d.R-c.R)+Math.Abs(d.G-c.G)+Math.Abs(d.B-c.B)>95)continue;double k=(i==0?2:1)*(j==0?2:1);r+=d.R*k;g+=d.G*k;b+=d.B*k;n+=k;}o[x,y]=Color.FromArgb(255,(int)(r/n),(int)(g/n),(int)(b/n));}return o;}
 static bool In(float[] p,double x,double y){bool c=false;int n=p.Length/2;for(int i=0,j=n-1;i<n;j=i++)if((p[i*2+1]>y)!=(p[j*2+1]>y)&&x<(p[j*2]-p[i*2])*(y-p[i*2+1])/(p[j*2+1]-p[i*2+1])+p[i*2])c=!c;return c;}
 static void Largest(Color[,] a){int w=a.GetLength(0),h=a.GetLength(1);var id=new int[w,h];int n=0,best=0,most=0;for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(a[x,y].A>0&&id[x,y]==0){n++;int c=0;var st=new System.Collections.Generic.Stack<int>();st.Push(y*w+x);id[x,y]=n;while(st.Count>0){int p=st.Pop(),u=p%w,v=p/w;c++;for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){int s=u+i,t=v+j;if(s<0||t<0||s>=w||t>=h||a[s,t].A==0||id[s,t]!=0)continue;id[s,t]=n;st.Push(t*w+s);}}if(c>most){most=c;best=n;}}for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(id[x,y]!=best)a[x,y]=Color.Transparent;}
 static void Save(Color[,] a,string f){int w=a.GetLength(0),h=a.GetLength(1),l=w,r=-1,t=h,m=-1;for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(a[x,y].A>0){l=Math.Min(l,x);r=Math.Max(r,x);t=Math.Min(t,y);m=Math.Max(m,y);}var b=new Bitmap(r-l+1,m-t+1,PixelFormat.Format32bppArgb);for(int y=t;y<=m;y++)for(int x=l;x<=r;x++)b.SetPixel(x-l,y-t,a[x,y]);b.Save(f);Console.WriteLine(System.IO.Path.GetFileName(f)+" "+b.Width+"x"+b.Height+" from "+l+","+t);}
 public static void Do(string dir,string age,double scale,float[] poly){var a=Calm(Load(dir+"\\cut-"+age+".png",scale));int w=a.GetLength(0),h=a.GetLength(1);var pier=new Color[w,h];var boat=new Color[w,h];var mask=new bool[w,h];
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){bool b=In(poly,(x+.5)/scale,(y+.5)/scale);mask[x,y]=b;if(b)boat[x,y]=a[x,y];else pier[x,y]=a[x,y];}
  // Where the boat hid the jetty's edge, the jetty runs on a few pixels behind it, so no gap opens as the boat rides up and down.
  if(age=="classic")for(int x=43;x<60;x++)for(int y=0;y<h;y++)if(mask[x,y]&&pier[x,y].A==0&&y<51-.45*(x-22)&&x-18>=0&&y+8<h)pier[x,y]=a[x-18,y+8];
  Largest(pier);
  // The feet of the posts darken and fade into the water over their last pixels.
  for(int x=0;x<w;x++)for(int y=h-1;y>=0;y--)if(pier[x,y].A>0){for(int k=0;k<4&&y-k>=0;k++){var c=pier[x,y-k];if(c.A==0)break;double d=k==0?.45:k==1?.62:k==2?.78:.9;pier[x,y-k]=Color.FromArgb(k==0?120:k==1?190:255,(int)(c.R*d),(int)(c.G*d+18*(1-d)),(int)(c.B*d+30*(1-d)));}break;}
  Save(pier,dir+"\\out\\pier-"+age+".png");Save(boat,dir+"\\out\\pierboat-"+age+".png");}
}
'@
[Split]::Do($dir,'dawn',.578,[single[]](66,122,66,110,84,100,105,86,124,75,135,75,135,122))
[Split]::Do($dir,'classic',1,[single[]](34,71,34,64,45,57,49,51,44,44,45.5,31,45.5,25,48,25.5,52.5,29,52.5,24.5,55,24.5,55,30,67,34,67,38,63,44,69,43,71,38,75,38,75,71))
[Split]::Do($dir,'medieval',1,[single[]](40.6,67,40.6,56,44,50,50,48.5,57,43,67,45,67,67))
[Split]::Do($dir,'industrial',1,[single[]](41.5,72,41.5,61,45,55,51,52,51,47,60,46,60,38,62,33,68,30,75,31,75,34,66,38,65,44,72,41,80,43,80,50,60,72))
[Split]::Do($dir,'modern',1,[single[]](33,81,33,72,36,67,42,62,44,56.5,50,54.5,58,53,66,54,71,59,71,66,50,81))
$o=New-Object Drawing.Bitmap 1500,900;$g=[Drawing.Graphics]::FromImage($o);$g.Clear([Drawing.Color]::FromArgb(60,140,165));$g.InterpolationMode='NearestNeighbor';$g.PixelOffsetMode='Half'
$x=5;foreach($a in 'dawn','classic','medieval','industrial','modern'){$y=5;foreach($n in 'pier','pierboat'){$i=[Drawing.Image]::FromFile("$dir\out\$n-$a.png");$g.DrawImage($i,$x,$y,$i.Width*3.6,$i.Height*3.6);$y+=330;$i.Dispose()};$x+=298}
$o.Save("$dir\split.png")
