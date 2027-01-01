using System;

namespace ParadigmRealm
{
// A kingdom's border as one soft line (owner, 23 Dec 2026: "i do not want to see the faint outlines of the hex grids"). The border
// was a line just inside each frontier side of each tile, and a wash of the owner's colour over each owned tile, so the grid showed
// wherever a kingdom ended. Here the kingdom is a smooth field (each tile's centre pulls the ground round it, the owner's share of
// the pull is the field) and the border is where that share is a little over a half: it cuts the grid's corners and runs as a
// gentle curve, wandering slightly by the place in the world. Painted at the screen's own pixels as the sea is (SeaGround.cs); a
// tile paints the stretch of its kingdom's border nearest to it, so the joins between pictures cross the line and never run along
// it. No wash over the land: a faint glow inside the line. Drawing only. No Unity types. Lengths are design pixels (a tile is 64 x 40).
public static class BorderGround
{
 public const double Side=46,High=30;// half the picture: the line may lie a little outside its tile
 public sealed class Site
 {
  public int col,row,width;  // the tile, and the world's width in tiles if it goes round
  public int[] owner;        // SeaGround.Count owners as the player knows them, -1 none or unknown; [SeaGround.Centre] is the tile's
  public double scale;       // screen pixels to a design pixel
  public int r,g,b;          // the owner's colour
 }
 const double YS=64*0.8660254/30,Pull=26,Level=.54;
 static readonly double[] CX=new double[SeaGround.Count],CY=new double[SeaGround.Count];
 static BorderGround(){for(int k=0;k<SeaGround.Count;k++){int di=k%SeaGround.Cols-3,dj=k/SeaGround.Cols-2;CX[k]=(di+dj*.5)*64;CY[k]=dj*30*YS;}}
 public static int Wide(Site s){return Math.Max(1,(int)Math.Ceiling(2*Side*s.scale));}
 public static int Tallness(Site s){return Math.Max(1,(int)Math.Ceiling(2*High*s.scale));}
 // How far inside the kingdom a place lies, as a share of the ground: nothing on its border, less than nothing outside (x across, y up the
 // screen, from the tile's middle). Toward land nobody holds the border is where all the kingdoms' share together is Level; where two
 // kingdoms meet it is where their shares are equal, so both draw the very same line and nothing is left between them (owner, 1 Jan 2027:
 // "rework where borders of two or more civs meet. there shouldnt be a gap"). seam: it is such a meeting that lies nearest.
 // who: each tile's owner as a small number, 0 none, 1 this kingdom; pull: room for their sums.
 static double Inside(int[] who,double[] pull,double x,double y,out bool seam)
 {
  double Y=y*YS,all=0;for(int a=0;a<pull.Length;a++)pull[a]=0;
  for(int k=0;k<SeaGround.Count;k++){double ex=x-CX[k],ey=Y-CY[k],q=(ex*ex+ey*ey)/(2*Pull*Pull);if(q>12)continue;double w=Math.Exp(-q);all+=w;pull[who[k]]+=w;}
  return Within(pull,all,out seam);
 }
 static double Within(double[] pull,double all,out bool seam)
 {
  seam=false;if(all<=0)return -Level;double other=0;for(int a=2;a<pull.Length;a++)if(pull[a]>other)other=pull[a];double wild=1-pull[0]/all-Level,met=(pull[1]-other)/all*.5;if(other<=0||wild<met)return wild;seam=true;return met;
 }
 public static uint[] Paint(Site s)
 {
  int w=Wide(s),h=Tallness(s),me=s.owner[SeaGround.Centre];var o=new uint[w*h];if(me<0)return o;
  double step=1/s.scale,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64;
  // The share on a grid one wider than the picture, so that its slope is known at every pixel.
  int fw=w+2,fh=h+2;var f=new float[fw*fh];var met=new bool[fw*fh];
  var who=new int[SeaGround.Count];int kinds=2;for(int k=0;k<who.Length;k++){if(s.owner[k]<0)continue;if(s.owner[k]==me){who[k]=1;continue;}for(int j=0;j<k;j++)if(s.owner[j]==s.owner[k]){who[k]=who[j];break;}if(who[k]==0)who[k]=kinds++;}var pull=new double[kinds];
  for(int py=0;py<fh;py++)for(int px=0;px<fw;px++)
  {
   double x=(px-.5)*step-Side,y=(py-.5)*step-High,gx=ox+x,gy=oy+y;
   double wx=(SandGround.Noise(gx,gy,64,44,2301,round)-.5)*9+(SandGround.Noise(gx,gy,64/3.0,15,2302,round)-.5)*3,wy=(SandGround.Noise(gx,gy,64,44,2303,round)-.5)*5+(SandGround.Noise(gx,gy,64/3.0,15,2304,round)-.5)*1.6;
   f[py*fw+px]=(float)Inside(who,pull,x+wx,y+wy,out met[py*fw+px]);
  }
  double halfOut=Math.Max(.6,.8/s.scale);// the line: at least a pixel and a half of the screen, lying just inside the kingdom
  int lr=s.r+(255-s.r)*3/10,lg=s.g+(255-s.g)*3/10,lb=s.b+(255-s.b)*3/10;
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   int p=(py+1)*fw+px+1;double v=f[p];if(v<-.42||v>.43)continue;
   double x=(px+.5)*step-Side,y=(py+.5)*step-High,Y=y*YS,own=x*x+Y*Y;bool nearer=false;
   // This stretch belongs to the nearest tile of the kingdom.
   for(int k=0;k<SeaGround.Count&&!nearer;k++){if(k==SeaGround.Centre||s.owner[k]!=me)continue;double ex=x-CX[k],ey=Y-CY[k],d2=ex*ex+ey*ey;if(d2<own||d2==own&&k<SeaGround.Centre)nearer=true;}
   if(nearer)continue;
   double dx=(f[p+1]-f[p-1])*.5*s.scale,dy=(f[p+fw]-f[p-fw])*.5*s.scale,slope=Math.Sqrt(dx*dx+dy*dy);if(slope<1e-4)continue;
   double d=v/slope;// design pixels inside the border (less than none: outside it)
   double a=0,cr=0,cg=0,cb=0;bool seam=met[p];double half=seam?halfOut*.8:halfOut,mid=seam?half-.3/s.scale:halfOut+.5;// where kingdoms meet each draws its half of the line, right up to the other's, and no dark rim falls on the neighbour
   // A soft dark rim outside, the bright line, a glow that dies away inside.
   if(!seam&&d<mid-half&&d>mid-half-1.6){a=.34*(1-(mid-half-d)/1.6);}
   if(d>mid+half&&d<mid+half+13){double q=(d-mid-half)/13;a=.24*(1-q)*(1-q);cr=s.r;cg=s.g;cb=s.b;}
   double line=(half-Math.Abs(d-mid))*s.scale+.5;if(line>0){if(line>1)line=1;line*=.95;double keep=a*(1-line),sum=keep+line;cr=(cr*keep+lr*line)/sum;cg=(cg*keep+lg*line)/sum;cb=(cb*keep+lb*line)/sum;a=sum;}
   if(a<=.01)continue;o[py*w+px]=((uint)(a*255)<<24)|((uint)cr<<16)|((uint)cg<<8)|(uint)cb;
  }
  return o;
 }
 // Where the city screen darkens the land outside a city's own (owner, 29 Dec 2026: "Smooth it"): the same curve as the border, so where the
 // bright land is the kingdom the shade begins on the border's own line. One picture for the whole view: how dark each pixel is, 0 to 255.
 public sealed class Area
 {
  public int col,row,width;      // the city's tile, and the world's width in tiles if it goes round
  public int di,dj,cols,rows;    // the first tile of the list, counted from the city's in the grid's own steps, and its size
  public bool[] bright;          // rows of cols
  public int[] other;            // the same list: another kingdom's number, 2 and up, or 0; null if there is none. The shade begins on the line the two share
  public double scale;           // screen pixels to a design pixel
  public int left,top,wide,high; // the picture, in screen pixels from the middle of the city's tile
 }
 public static byte[] Shade(Area s)
 {
  const int Mesh=3;int w=s.wide,h=s.high,fw=w/Mesh+2,fh=h/Mesh+2;var f=new float[fw*fh];var o=new byte[w*h];double ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64;
  // The field changes slowly, so it is asked at every third pixel and drawn straight between.
  int kinds=2;if(s.other!=null)foreach(int k in s.other)if(k>=kinds)kinds=k+1;
  System.Threading.Tasks.Parallel.For(0,fh,py=>
  {
   var pull=new double[kinds];double y=(s.top+py*Mesh+.5)/s.scale,gy=oy+y;
   for(int px=0;px<fw;px++)
   {
    double x=(s.left+px*Mesh+.5)/s.scale,gx=ox+x;
    double X=x+(SandGround.Noise(gx,gy,64,44,2301,round)-.5)*9+(SandGround.Noise(gx,gy,64/3.0,15,2302,round)-.5)*3,Y=(y+(SandGround.Noise(gx,gy,64,44,2303,round)-.5)*5+(SandGround.Noise(gx,gy,64/3.0,15,2304,round)-.5)*1.6)*YS;
    double all=0;for(int a=0;a<kinds;a++)pull[a]=0;int j0=(int)Math.Round(Y/(30*YS));
    for(int j=j0-2;j<=j0+2;j++){int i0=(int)Math.Round(X/64-j*.5);for(int i=i0-2;i<=i0+2;i++){double ex=X-(i+j*.5)*64,ey=Y-j*30*YS,q=(ex*ex+ey*ey)/(2*Pull*Pull);if(q>12)continue;double v=Math.Exp(-q);all+=v;int a=i-s.di,b=j-s.dj,at=a>=0&&b>=0&&a<s.cols&&b<s.rows?b*s.cols+a:-1;pull[at<0?0:s.bright[at]?1:s.other!=null?s.other[at]:0]+=v;}}
    bool seam;f[py*fw+px]=(float)(Level+Within(pull,all,out seam));
   }
  });
  System.Threading.Tasks.Parallel.For(0,h,py=>
  {
   int fy=py/Mesh;double v=(py-fy*Mesh)/(double)Mesh;
   for(int px=0;px<w;px++)
   {
    int fx=px/Mesh,p=fy*fw+fx;double u=(px-fx*Mesh)/(double)Mesh,a=f[p],b=f[p+1],c=f[p+fw],d=f[p+fw+1];
    if(a<.3&&b<.3&&c<.3&&d<.3){o[py*w+px]=255;continue;}if(a>.8&&b>.8&&c>.8&&d>.8)continue;
    double at=(a*(1-u)+b*u)*(1-v)+(c*(1-u)+d*u)*v,dx=((b-a)*(1-v)+(d-c)*v)/Mesh,dy=((c-a)*(1-u)+(d-b)*u)/Mesh,slope=Math.Sqrt(dx*dx+dy*dy);
    double dark=slope<1e-6?(at<Level?1:0):(Level-at)/slope+.5;o[py*w+px]=(byte)(dark<=0?0:dark>=1?255:dark*255);
   }
  });
  return o;
 }
}
}
