param($dir)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class Cut{
 public static uint[] Read(Bitmap b){var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var q=new int[b.Width*b.Height];Marshal.Copy(d.Scan0,q,0,q.Length);b.UnlockBits(d);return (uint[])(object)q;}
 public static void Save(uint[] p,int w,int h,string f){var b=new Bitmap(w,h,PixelFormat.Format32bppArgb);var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy((int[])(object)p,0,d.Scan0,p.Length);b.UnlockBits(d);b.Save(f,ImageFormat.Png);b.Dispose();}
 static void Flint(uint[] p,int N){int X0=270,Y0=752,X1=452,Y1=912;const int B=8;var r=new Random(5);int n=17;var px=new double[n];var py=new double[n];var tone=new double[n];for(int i=0;i<n;i++){px[i]=X0+r.NextDouble()*(X1-X0);py[i]=Y0+r.NextDouble()*(Y1-Y0);tone[i]=.62+r.NextDouble()*.5;}
  for(int y=Y0;y<Y1;y++)for(int x=X0;x<X1;x++){int k=y*N+x;uint c=p[k];if(c==0)continue;int R=(int)(c>>16&255),G=(int)(c>>8&255),L=(int)(c&255),hi=Math.Max(R,Math.Max(G,L)),lo=Math.Min(R,Math.Min(G,L));if(hi<62||hi-lo>34)continue;double bx=(x/B)*B+4,by=(y/B)*B+4,d1=1e9,d2=1e9;int a=0;for(int i=0;i<n;i++){double d=Math.Sqrt((px[i]-bx)*(px[i]-bx)+(py[i]-by)*(py[i]-by));if(d<d1){d2=d1;d1=d;a=i;}else if(d<d2)d2=d;}double t=tone[a]*(1+((px[a]-bx)+(py[a]-by))*.006);if(d2-d1<7)t=(a%2==0)?1.38:.5;t*=.95+((x/B*7+y/B*13)%5)*.025;p[k]=0xff000000|(uint)C(112*t)<<16|(uint)C(107*t)<<8|(uint)C(98*t);}}
 static int C(double v){return v<0?0:v>225?225:(int)v;}
 static bool W(uint c){int r=(int)(c>>16&255),g=(int)(c>>8&255),b=(int)(c&255);return Math.Min(r,Math.Min(g,b))>=238;}
 public static string Cell(uint[] s,int SW,int cx,int cy,int N,string f){
  var p=new uint[N*N];for(int y=0;y<N;y++)for(int x=0;x<N;x++)p[y*N+x]=s[(cy+y)*SW+cx+x]|0xff000000;
  var seen=new int[N*N];int id=0;string info="";var q=new Stack<int>();
  for(int i=0;i<p.Length;i++){if(seen[i]!=0||!W(p[i]))continue;id++;int n=0;bool edge=false;var all=new List<int>();q.Push(i);seen[i]=id;while(q.Count>0){int k=q.Pop();all.Add(k);n++;int x=k%N,y=k/N;if(x==0||y==0||x==N-1||y==N-1)edge=true;if(x>0&&seen[k-1]==0&&W(p[k-1])){seen[k-1]=id;q.Push(k-1);}if(x<N-1&&seen[k+1]==0&&W(p[k+1])){seen[k+1]=id;q.Push(k+1);}if(y>0&&seen[k-N]==0&&W(p[k-N])){seen[k-N]=id;q.Push(k-N);}if(y<N-1&&seen[k+N]==0&&W(p[k+N])){seen[k+N]=id;q.Push(k+N);}}
   if(edge||n>40){foreach(int k in all)p[k]=0;if(!edge)info+=" hole "+n+"@"+(all[0]%N)+","+(all[0]/N);}}
  // the pale rim left by smoothing against white
  for(int pass=0;pass<2;pass++){var o=(uint[])p.Clone();for(int y=1;y<N-1;y++)for(int x=1;x<N-1;x++){int k=y*N+x;if(o[k]==0)continue;if(o[k-1]!=0&&o[k+1]!=0&&o[k-N]!=0&&o[k+N]!=0)continue;int l=(int)((o[k]>>16&255)+(o[k]>>8&255)+(o[k]&255));if(l>420)p[k]=0;}}
  if(f.EndsWith("warrior.png"))Flint(p,N);
  int x0=N,y0=N,x1=0,y1=0;for(int y=0;y<N;y++)for(int x=0;x<N;x++)if(p[y*N+x]!=0){int c=0;for(int a=-3;a<=3;a++)for(int b=-3;b<=3;b++){int u=x+a,v=y+b;if(u>=0&&v>=0&&u<N&&v<N&&p[v*N+u]!=0)c++;}if(c<12){p[y*N+x]=0;continue;}x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);}
  Save(p,N,N,f);return f+" box "+x0+","+y0+" - "+x1+","+y1+info;}
}
'@
$b=[Drawing.Bitmap]::FromFile("$dir\four-units-sheet.png");$p=[Cut]::Read($b);$i=0
foreach($n in 'priest','medic','warrior','worker'){[Cut]::Cell($p,2048,($i%2)*1024,[math]::Floor($i/2)*1024,1024,"$dir\$n.png");$i++}
# contact sheet on green plus the axe close up
$o=New-Object Drawing.Bitmap 1600,1000;$g=[Drawing.Graphics]::FromImage($o);$g.Clear([Drawing.Color]::FromArgb(118,140,92));$g.InterpolationMode='HighQualityBicubic';$i=0
foreach($n in 'priest','medic','warrior','worker'){$c=[Drawing.Bitmap]::FromFile("$dir\$n.png");$g.DrawImage($c,($i%2)*500,[int]([math]::Floor($i/2)*500),500,500);if($n -eq 'warrior'){$g.InterpolationMode='NearestNeighbor';$g.DrawImage($c,(New-Object Drawing.Rectangle 1010,0,580,580),(New-Object Drawing.Rectangle 130,560,420,420),'Pixel');$g.InterpolationMode='HighQualityBicubic'};$i++}
$o.Save("$dir\cells.png")
