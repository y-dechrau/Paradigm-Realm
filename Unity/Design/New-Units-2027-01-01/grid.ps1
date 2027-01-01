param($dir)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class Gr{
 public static uint[] Read(Bitmap b){var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var q=new int[b.Width*b.Height];Marshal.Copy(d.Scan0,q,0,q.Length);b.UnlockBits(d);return (uint[])(object)q;}
 public static void Save(uint[] p,int w,int h,string f){var b=new Bitmap(w,h,PixelFormat.Format32bppArgb);var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy((int[])(object)p,0,d.Scan0,p.Length);b.UnlockBits(d);b.Save(f,ImageFormat.Png);b.Dispose();}
 static double L(uint c){return (c>>24)==0?255:.3*(c>>16&255)+.59*(c>>8&255)+.11*(c&255);}
 static double At(double[] g,double p,out double O){double best=-1,tot=0;O=0;foreach(var v in g)tot+=v;for(double o=0;o<p;o+=.5){double s=0;int n=0;for(double x=o;x<g.Length-1;x+=p){s+=g[(int)Math.Round(x)];n++;}s=s/n/(tot/g.Length);if(s>best){best=s;O=o;}}return best;}
 static void Find(double[] g,out double P,out double O){double best=-1;P=8;O=0;double tot=0;foreach(var v in g)tot+=v;for(double p=5;p<=12;p+=.02)for(double o=0;o<p;o+=.5){double s=0;int n=0;for(double x=o;x<g.Length-1;x+=p){int i=(int)Math.Round(x);if(i>=g.Length)break;s+=g[i];n++;}s=s/n/(tot/g.Length);s*=Math.Sqrt(n);if(s>best){best=s;P=p;O=o;}}}
 public static string Do(string dir,string name,int canvas,int dx){var b=new Bitmap(dir+"/"+name+".png");int N=b.Width,H=b.Height;var p=Read(b);b.Dispose();var gx=new double[N];var gy=new double[H];for(int y=1;y<H;y++)for(int x=1;x<N;x++){gx[x]+=Math.Abs(L(p[y*N+x])-L(p[y*N+x-1]));gy[y]+=Math.Abs(L(p[y*N+x])-L(p[(y-1)*N+x]));}
  double px=6,ox=0,py,oy=0;{double bs=-1;for(double q=5.4;q<=6.6;q+=.02){double a,c,sa=At(gx,q,out a),sc=At(gy,q,out c);if(sa+sc>bs){bs=sa+sc;px=q;ox=a;oy=c;}}py=px;}int w=(int)(N/px)+2,h=(int)(H/py)+2;var o=new uint[w*h];
  for(int j=0;j<h;j++)for(int i=0;i<w;i++){double x0=ox+(i-1)*px,y0=oy+(j-1)*py;var cs=new List<uint>();int clear=0;for(int y=(int)(y0+py*.25);y<y0+py*.75;y++)for(int x=(int)(x0+px*.25);x<x0+px*.75;x++){if(x<0||y<0||x>=N||y>=H){clear++;continue;}uint c=p[y*N+x];if(c>>24<128||name=="priest"&&(c&255)>225)clear++;else cs.Add(c);}if(cs.Count<=clear)continue;cs.Sort((a,c)=>L(a).CompareTo(L(c)));o[j*w+i]=cs[cs.Count/2]|0xff000000;}
  int X0=w,Y0=h,X1=0,Y1=0;for(int j=0;j<h;j++)for(int i=0;i<w;i++)if(o[j*w+i]!=0){X0=Math.Min(X0,i);X1=Math.Max(X1,i);Y0=Math.Min(Y0,j);Y1=Math.Max(Y1,j);}
  Put(o,w,X0,Y0,X1,Y1,0,0,dir+"/px-"+name+".png");Put(o,w,X0,Y0,X1,Y1,canvas,dx,dir+"/act-"+name+".png");return name+" pixel "+px.ToString("0.00")+"x"+py.ToString("0.00")+" figure "+(X1-X0+1)+"x"+(Y1-Y0+1);}
 static void Put(uint[] o,int w,int X0,int Y0,int X1,int Y1,int S,int dx,string f){int fw=X1-X0+1,fh=Y1-Y0+1;if(S==0)S=Math.Max(fw,fh)+10;var q=new uint[S*S];int ax=(S-fw)/2+dx,ay=S-fh-2;for(int j=0;j<fh;j++)for(int i=0;i<fw;i++){int u=ax+i,v=ay+j;if(u>=0&&v>=0&&u<S&&v<S)q[v*S+u]=o[(Y0+j)*w+X0+i];}Save(q,S,S,f);}
}
'@
foreach($n in $args){$a=$n.Split(':');[Gr]::Do($dir,$a[0],[int]$a[1],[int]$a[2])}
$all=$args|%{$_.Split(':')[0]};$o=New-Object Drawing.Bitmap (560*$all.Count),560;$g=[Drawing.Graphics]::FromImage($o);$g.Clear([Drawing.Color]::FromArgb(118,140,92));$g.InterpolationMode='NearestNeighbor';$g.PixelOffsetMode='Half';$i=0;foreach($n in $all){$c=[Drawing.Bitmap]::FromFile("$dir\px-$n.png");$g.DrawImage($c,$i*560,0,$c.Width*4,$c.Height*4);$c.Dispose();$i++};$o.Save("$dir\px.png")
