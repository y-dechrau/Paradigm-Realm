# Cuts the painted towns (3 x 2) and houses (4 x 2) out of their sheets: whole connected shapes go to the cell that holds their
# middle; a shape lying over two cells is parted where it is thinnest. Scaled down with a box filter, colours weighted by cover,
# every pixel solid or clear as in the other town pictures. Houses keep the sizes they have to each other, within limits.
param([string]$in,[string]$out,[string]$family)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class TownCut{
 static byte[] Get(Bitmap b){var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var p=new byte[d.Stride*b.Height];Marshal.Copy(d.Scan0,p,0,p.Length);b.UnlockBits(d);return p;}
 static int W,H;static byte[] p;static int[] cell;
 static int Thin(int from,int to,int y0,int y1){int best=from,few=int.MaxValue;for(int x=from;x<=to;x++){int n=0;for(int y=y0;y<y1;y++)if(p[(y*W+x)*4+3]>=100)n++;if(n<few||n==few&&Math.Abs(x-(from+to)/2)<Math.Abs(best-(from+to)/2)){few=n;best=x;}}return best;}
 static string Shapes(int cols){string log="";var lab=new bool[W*H];cell=new int[W*H];for(int i=0;i<cell.Length;i++)cell[i]=-1;
  for(int i=0;i<W*H;i++){if(lab[i]||p[i*4+3]<100)continue;var q=new List<int>{i};lab[i]=true;int x0=W,x1=0,y0=H,y1=0;for(int k=0;k<q.Count;k++){int c=q[k],x=c%W,y=c/W;if(x<x0)x0=x;if(x>x1)x1=x;if(y<y0)y0=y;if(y>y1)y1=y;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int a=x+dx,o=y+dy;if(a<0||o<0||a>=W||o>=H)continue;int m=o*W+a;if(!lab[m]&&p[m*4+3]>=100){lab[m]=true;q.Add(m);}}}
   if(q.Count<300)continue;int row=(y0+y1)/2<H/2?0:1;
   if(x1-x0>W/cols*1.25){log+="parted a shape "+(x1-x0)+" wide; ";int a=(int)Math.Round(x0*cols/(double)W),b=(int)Math.Round(x1*cols/(double)W);var lines=new List<int>();for(int k=a+1;k<b;k++){int mid=k*W/cols;lines.Add(Thin(mid-W/cols/4,mid+W/cols/4,y0,y1+1));}foreach(int m in q){int x=m%W,k=a;foreach(int l in lines)if(x>=l)k++;cell[m]=row*cols+k;}}
   else{int k=Math.Min(cols-1,(x0+x1)/2*cols/W)+row*cols;foreach(int m in q)cell[m]=k;}}
  return log;}
 static int[] Box(int c){int x0=W,x1=-1,y0=H,y1=-1;for(int i=0;i<W*H;i++)if(cell[i]==c){int x=i%W,y=i/W;if(x<x0)x0=x;if(x>x1)x1=x;if(y<y0)y0=y;if(y>y1)y1=y;}return new[]{x0,y0,x1-x0+1,y1-y0+1};}
 static void Save(int c,int[] r,double k,string file){int nw=Math.Max(1,(int)Math.Round(r[2]*k)),nh=Math.Max(1,(int)Math.Round(r[3]*k));using(var o=new Bitmap(nw,nh,PixelFormat.Format32bppArgb)){for(int y=0;y<nh;y++)for(int x=0;x<nw;x++){double R=0,G=0,B=0,al=0,tot=0,sx0=r[0]+x*(double)r[2]/nw,sx1=r[0]+(x+1)*(double)r[2]/nw,sy0=r[1]+y*(double)r[3]/nh,sy1=r[1]+(y+1)*(double)r[3]/nh;
   for(int yy=(int)sy0;yy<sy1&&yy<H;yy++)for(int xx=(int)sx0;xx<sx1&&xx<W;xx++){double cov=(Math.Min(sx1,xx+1)-Math.Max(sx0,xx))*(Math.Min(sy1,yy+1)-Math.Max(sy0,yy));int i=yy*W+xx;tot+=cov;if(cell[i]!=c)continue;double a=p[i*4+3]/255.0*cov;al+=a;B+=p[i*4]*a;G+=p[i*4+1]*a;R+=p[i*4+2]*a;}
   if(al>=tot*.5)o.SetPixel(x,y,Color.FromArgb(255,(int)(R/al),(int)(G/al),(int)(B/al)));}o.Save(file,ImageFormat.Png);}}
 static void Load(string f){using(var b=new Bitmap(f)){W=b.Width;H=b.Height;p=Get(b);}}
 public static string Towns(string file,string head,string[] tails){Load(file);string log=Shapes(3);int[] wide={120,184,236,132,200,256};for(int c=0;c<6;c++){if(tails[c]=="")continue;var r=Box(c);if(r[2]<1){log+="EMPTY "+c;continue;}Save(c,r,wide[c]/(double)r[2],head+tails[c]+".png");log+=tails[c]+" "+wide[c]+"x"+(int)Math.Round(r[3]*wide[c]/(double)r[2])+"  ";}return log;}
 public static string Houses(string file,string head){Load(file);string log=Shapes(4);var box=new int[8][];double small=0;for(int c=0;c<8;c++){box[c]=Box(c);if(box[c][2]<1)return "EMPTY "+c;if(c<4)small+=box[c][2]/4.0;}
  for(int c=0;c<8;c++){double k=100/small,w=box[c][2]*k,h=box[c][3]*k,top=c<4?122:c==7?142:130,high=c<4?140:c==5?185:170;if(w>top)k*=top/w;if(box[c][3]*k>high)k*=high/(box[c][3]*k);if(c<4&&box[c][2]*k<78)k*=78/(box[c][2]*k);Save(c,box[c],k,head+c+".png");log+=c+":"+(int)(box[c][2]*k)+"x"+(int)(box[c][3]*k)+" ";}return log;}
}
'@
$early=@('open-0','open-1','','walled-0','walled-1','walled-2');$late=@('open-0','open-1','open-2','walled-0','walled-1','walled-2')
foreach($a in @(@('classical','classic-','classic'),@('medieval','','medieval'),@('industrial','industrial-','industrial'))){
 "$family $($a[0]): "+[TownCut]::Towns("$in\$family-$($a[0])-towns.png","$out\$family-$($a[1])",$late)
 "$family $($a[0]) houses: "+[TownCut]::Houses("$in\$family-$($a[0])-houses.png","$out\$family-build-$($a[2])-")}
