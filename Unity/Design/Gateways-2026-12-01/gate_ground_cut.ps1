# Owner report, 2 Dec 2026: "gates must blend into the map, not be at odds with the environment". Each gateway sprite was cut
# from its painting with the painted ground round it (a rounded patch of lawn, sand or gravel), which sat over the tile's own
# land and trees. This recuts the same boxes as gate_cut.py, then removes the painted ground: colours sampled near the patch's
# edge are taken as ground, and ground reached from the edge through ground-like pixels is made clear, fading over a few pixels
# beside the stonework so the structure keeps a soft foot. One mask serves the dormant, active and glow pictures, so the box,
# its ground point and its size are unchanged.
# usage: gate_ground_cut.ps1 <Gateways folder> <out folder> [design numbers...]
param([string]$src,[string]$out,[int[]]$only)
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;
public static class GateGround{
 static int[] Read(Bitmap b,int x0,int y0,int w,int h){var r=new int[w*h];var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var row=new int[b.Width];
  for(int y=0;y<h;y++){System.Runtime.InteropServices.Marshal.Copy(d.Scan0+(y0+y)*d.Stride,row,0,b.Width);Array.Copy(row,x0,r,y*w,w);}b.UnlockBits(d);return r;}
 static void Save(int[] p,int w,int h,string path){var b=new Bitmap(w,h,PixelFormat.Format32bppArgb);var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
  for(int y=0;y<h;y++)System.Runtime.InteropServices.Marshal.Copy(p,y*w,d.Scan0+y*d.Stride,w);b.UnlockBits(d);b.Save(path,ImageFormat.Png);b.Dispose();}
 static double Feather(int x,int y,int w,int h){double nx=(x+.5)/w*2-1,ny=(y+.5)/h*2-1,r=Math.Pow(Math.Pow(Math.Abs(nx),3)+Math.Pow(Math.Abs(ny),3),1/3.0),t=Math.Max(0,Math.Min(1,(r-.72)/.28));return 1-t*t*(3-2*t);}
 // Brightness counts less than colour, so grey stone in shadow is not taken for dark grass.
 static double[] Ycc(int c){double r=(c>>16)&255,g=(c>>8)&255,b=c&255,y=.299*r+.587*g+.114*b;return new[]{y,(b-y)*.564,(r-y)*.713};}
 static double Dist(int c,double[] m){var p=Ycc(c);double dy=(p[0]-m[0])*.5,db=(p[1]-m[1])*2,dr=(p[2]-m[2])*2;return Math.Sqrt(dy*dy+db*db+dr*dr);}
 // returns the number of pixels kept as structure
 public static int Cut(string dormant,string active,string outDir,int k,int x0,int y0,int x1,int y1,double tol,int fade,int[] erase){
  var bd=new Bitmap(dormant);var ba=new Bitmap(active);int w=x1-x0,h=y1-y0;var dm=Read(bd,x0,y0,w,h);var ac=Read(ba,x0,y0,w,h);bd.Dispose();ba.Dispose();
  var fe=new double[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)fe[y*w+x]=Feather(x,y,w,h);
  for(int e=0;e+3<erase.Length;e+=4)for(int y=Math.Max(0,erase[e+1]-y0);y<Math.Min(h,erase[e+3]-y0);y++)for(int x=Math.Max(0,erase[e]-x0);x<Math.Min(w,erase[e+2]-x0);x++)fe[y*w+x]=0;
  // Ground colours: k-means (6) over the ring near the patch's edge.
  var samples=new List<int>();for(int i=0;i<w*h;i++)if(fe[i]>.05&&fe[i]<.9)samples.Add(dm[i]);
  var rnd=new Random(k);int K=6;var cen=new double[K][];for(int c=0;c<K;c++){int s=samples[rnd.Next(samples.Count)];cen[c]=Ycc(s);}
  for(int it=0;it<12;it++){var sum=new double[K,3];var n=new int[K];foreach(int s in samples){int best=0;double bd2=1e9;for(int c=0;c<K;c++){double d=Dist(s,cen[c]);if(d<bd2){bd2=d;best=c;}}var p=Ycc(s);sum[best,0]+=p[0];sum[best,1]+=p[1];sum[best,2]+=p[2];n[best]++;}
   for(int c=0;c<K;c++)if(n[c]>0)cen[c]=new double[]{sum[c,0]/n[c],sum[c,1]/n[c],sum[c,2]/n[c]};}
  // Only the colours that make up a good share of the edge are ground (a stone that crosses the edge is not).
  var share=new int[K];foreach(int s in samples){int best=0;double bd2=1e9;for(int c=0;c<K;c++){double d=Dist(s,cen[c]);if(d<bd2){bd2=d;best=c;}}share[best]++;}
  var like=new bool[w*h];for(int i=0;i<w*h;i++){int c0=dm[i];double r=(c0>>16)&255,g=(c0>>8)&255,b=c0&255,lum=.299*r+.587*g+.114*b;
   if(tol<0){like[i]=g-Math.Max(r,b)>=-tol;continue;}
   if(tol>=1000){like[i]=r>=g&&g>=b-4&&r-b>30&&lum>110&&r-g<45;continue;}
   double best=1e9;for(int c=0;c<K;c++)if(share[c]>=samples.Count*.12)best=Math.Min(best,Dist(c0,cen[c]));like[i]=best<tol;}
  // Flood from the edge through ground-like pixels.
  var ground=new bool[w*h];var q=new Queue<int>();for(int i=0;i<w*h;i++)if(fe[i]<.98&&(like[i]||fe[i]<.02)){ground[i]=true;q.Enqueue(i);}
  while(q.Count>0){int i=q.Dequeue(),x=i%w,y=i/w;foreach(int j in new[]{x>0?i-1:-1,x<w-1?i+1:-1,y>0?i-w:-1,y<h-1?i+w:-1})if(j>=0&&!ground[j]&&like[j]){ground[j]=true;q.Enqueue(j);}}
  // Small islands left in the ground (tufts, pebbles) go with it.
  var seen=new bool[w*h];for(int i=0;i<w*h;i++){if(ground[i]||seen[i])continue;var part=new List<int>();var qq=new Queue<int>();qq.Enqueue(i);seen[i]=true;
   while(qq.Count>0){int a=qq.Dequeue(),x=a%w,y=a/w;part.Add(a);foreach(int j in new[]{x>0?a-1:-1,x<w-1?a+1:-1,y>0?a-w:-1,y<h-1?a+w:-1})if(j>=0&&!ground[j]&&!seen[j]){seen[j]=true;qq.Enqueue(j);}}
   if(part.Count<w*h/160+12)foreach(int a in part)ground[a]=true;}
  // Distance from the stonework through the ground, for a soft foot.
  var dist=new int[w*h];for(int i=0;i<w*h;i++)dist[i]=ground[i]?int.MaxValue:0;var dq=new Queue<int>();for(int i=0;i<w*h;i++)if(!ground[i])dq.Enqueue(i);
  while(dq.Count>0){int i=dq.Dequeue(),x=i%w,y=i/w;foreach(int j in new[]{x>0?i-1:-1,x<w-1?i+1:-1,y>0?i-w:-1,y<h-1?i+w:-1})if(j>=0&&dist[j]>dist[i]+1){dist[j]=dist[i]+1;dq.Enqueue(j);}}
  var alpha=new double[w*h];int kept=0;for(int i=0;i<w*h;i++){double a=ground[i]?Math.Max(0,1-dist[i]/(double)(fade+1))*.85:1;alpha[i]=a*fe[i];if(!ground[i]&&fe[i]>.5)kept++;}
  // Glow: the active picture only where it differs from the dormant one, grown a pixel and softened (as gate_cut.py).
  var gl=new double[w*h];for(int i=0;i<w*h;i++){int a=dm[i],b=ac[i];double d=Math.Max(Math.Abs(((a>>16)&255)-((b>>16)&255)),Math.Max(Math.Abs(((a>>8)&255)-((b>>8)&255)),Math.Abs((a&255)-(b&255))));gl[i]=Math.Max(0,Math.Min(1,(d-28)/50));}
  var g2=(double[])gl.Clone();for(int y=0;y<h;y++)for(int x=0;x<w;x++){int i=y*w+x;double m=g2[i];if(y>0)m=Math.Max(m,gl[i-w]*.7);if(y<h-1)m=Math.Max(m,gl[i+w]*.7);if(x>0)m=Math.Max(m,gl[i-1]*.7);if(x<w-1)m=Math.Max(m,gl[i+1]*.7);g2[i]=m;}
  // Where the aperture's light lies, it is never ground (the opening of the arch glows).
  var od=new int[w*h];var oa=new int[w*h];var og=new int[w*h];
  for(int i=0;i<w*h;i++){double a=alpha[i];double ag=Math.Max(a,fe[i]*g2[i]);int A=(int)Math.Round(a*255),AG=(int)Math.Round(fe[i]*g2[i]*255);
   od[i]=(A<<24)|(dm[i]&0xFFFFFF);oa[i]=((int)Math.Round(ag*255)<<24)|(ac[i]&0xFFFFFF);og[i]=(AG<<24)|(ac[i]&0xFFFFFF);}
  string nm=outDir+"/gate-"+k.ToString("00")+"-";Save(od,w,h,nm+"dormant.png");Save(oa,w,h,nm+"active.png");Save(og,w,h,nm+"glow.png");return kept;}
}
"@
$D=[ordered]@{
 1=@("01-Broken-Arch",160,165,355,325,-4,3,@());
 2=@("02-Sunken-Steps",100,150,360,440,-4,3,@());
 3=@("03-Mountain-Shutter",150,120,340,390,30,3,@());
 4=@("04-Broken-Ring",170,115,385,305,8,3,@());
 5=@("05-Jungle-Blades",160,120,335,290,-4,3,@());
 6=@("06-Shoreline-Iris",105,185,315,320,40,3,@());
 7=@("07-Old-Shaft",120,135,385,355,-4,3,@());
 8=@("08-Buried-Frames",60,90,450,350,1000,3,@());
 9=@("09-Unsealed-Barrow",110,165,445,355,-4,3,@());
 10=@("10-Drowned-Passage",70,120,400,380,30,3,@());
 11=@("11-Deep-Lift",90,135,440,330,14,3,@(90,135,140,174));
 12=@("12-Weightless-Seal",130,80,410,330,30,3,@())}
New-Item -ItemType Directory -Force $out | Out-Null
foreach($e in $D.GetEnumerator()){$k=[int]$e.Key;if($only -and $only -notcontains $k){continue};$v=$e.Value;$n=$v[0]
 $kept=[GateGround]::Cut("$src\$n\Dormant.png","$src\$n\Active.png",$out,$k,$v[1],$v[2],$v[3],$v[4],$v[5],$v[6],[int[]]$v[7]); "$k $n kept $kept"}
