using System;
using System.Collections.Generic;
namespace ParadigmRealm {
// The black liquid that fills an open gateway (owner, 27 Dec 2026: "can you make it look like flowing black liquid"; the choice
// "Black Liquid" of Design/Veil-Doorway-2026-12-27/liquid.html). The surface is a height worked out from place and time; every pixel
// takes the tone of what its slope would mirror: a cold light, a dimmer one opposite, and black. Upright openings pour downwards,
// those lying in the ground turn over slowly like a pool. Seven whole tones, with a fine 4 x 4 pattern where two of them meet.
// Keep the swells rounded: long upright streaks alone look like satin curtains. Knows no Unity types, and everything it reads is
// its own or read-only, so it can paint on worker threads (BlackLiquidMap.cs draws it).
public static class BlackLiquid {
 // The opening of each design, in the pixels of its own cut (Resources/Gates/gate-NN-active), x and y in turn. Six is an oval.
 static readonly int[][] Holes={null,
  new[]{42,86,62,80,84,72,90,58,102,52,122,52,136,64,141,84,141,136,125,142,100,146,60,145,37,142,38,112},
  new[]{70,184,84,168,110,159,156,161,156,210,140,232,100,260,66,262,50,240,56,196},
  new[]{117,62,141,88,141,176,128,192,112,200,84,188,80,170,80,98},
  new[]{58,150,58,130,66,100,84,74,104,62,120,58,134,62,142,76,158,86,168,106,182,118,176,134,160,142,140,152,124,162,98,168,70,164},
  new[]{52,63,148,63,148,106,136,124,136,158,52,158},
  Oval(102,80,82,45),
  new[]{84,163,138,122,218,152,152,209},
  new[]{146,74,268,150,290,212,72,226,100,160},
  new[]{40,82,156,62,124,88,124,106,204,150,208,160,112,178,62,112},
  new[]{146,85,256,37,256,117,146,148},
  new[]{110,41,250,75,190,173,24,146},
  new[]{130,32,226,56,226,172,168,156,168,72,130,57}};
 static int[] Oval(int cx,int cy,int rx,int ry){var p=new int[80];for(int k=0;k<40;k++){double a=k*Math.PI/20;p[k*2]=(int)Math.Round(cx+rx*Math.Cos(a));p[k*2+1]=(int)Math.Round(cy+ry*Math.Sin(a));}return p;}
 public static bool Lies(int design){return design==6||design==7||design==9||design==11;}/* the opening lies in the ground */
 public const int Designs=12;
 // Black to the glint, as 0xRRGGBB.
 public static readonly uint[] Tones={0x020205,0x07080E,0x10131D,0x212736,0x465069,0x8D9AB6,0xE4ECF9};
 static readonly float[] Bayer={0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
 // Smooth noise over place and time; it repeats every 256, so times are taken round 256 and a game left on for days stays smooth.
 static readonly byte[] Order=MakeOrder();
 static byte[] MakeOrder(){var a=new byte[256];for(int i=0;i<256;i++)a[i]=(byte)i;long s=7;for(int i=255;i>0;i--){s=s*16807%2147483647;int j=(int)(s%(i+1));byte q=a[i];a[i]=a[j];a[j]=q;}var o=new byte[514];for(int i=0;i<o.Length;i++)o[i]=a[i&255];return o;}
 static float Slope(int h,float x,float y,float z){h&=15;float u=h<8?x:y,v=h<4?y:h==12||h==14?x:z;return((h&1)!=0?-u:u)+((h&2)!=0?-v:v);}
 static float Ease(float t){return t*t*t*(t*(t*6-15)+10);}
 static float Mix(float a,float b,float t){return a+(b-a)*t;}
 public static float Noise(float x,float y,float z)
 {
  int X=(int)Math.Floor(x),Y=(int)Math.Floor(y),Z=(int)Math.Floor(z);x-=X;y-=Y;z-=Z;float u=Ease(x),v=Ease(y),w=Ease(z);int i=X&255,j=Y&255,k=Z&255;var p=Order;
  int A=p[i]+j&255,B=p[i+1]+j&255,A2=p[i]+j+1&255,B2=p[i+1]+j+1&255,a=p[A]+k&255,b=p[A2]+k&255,c=p[B]+k&255,d=p[B2]+k&255;
  return Mix(Mix(Mix(Slope(p[a],x,y,z),Slope(p[c],x-1,y,z),u),Mix(Slope(p[b],x,y-1,z),Slope(p[d],x-1,y-1,z),u),v),
             Mix(Mix(Slope(p[a+1],x,y,z-1),Slope(p[c+1],x-1,y,z-1),u),Mix(Slope(p[b+1],x,y-1,z-1),Slope(p[d+1],x-1,y-1,z-1),u),v),w);
 }
 // One opening at one size: what never changes about it.
 public sealed class Shape {
  public int design,w,h,wide;            // picture size; row length of the height field, which has a border of one
  public double scale;                   // picture pixels to a pixel of the design's cut
  public float x0,y0,cw,ch;              // where the picture lies in the cut, in the cut's pixels
  public bool lies;public float grip;    // how steep a slope looks
  public int[] wet;public float[] wx,wy,climb;  // places whose height is asked, and how much the liquid climbs at the stone
  public int[] px,at;public byte[] cover;       // picture pixels that are painted, their place in the field, and how solid (edges only)
 }
 static bool Inside(int[] p,double x,double y){bool odd=false;for(int k=0,n=p.Length/2,j=n-1;k<n;j=k++){double ax=p[k*2],ay=p[k*2+1],bx=p[j*2],by=p[j*2+1];if(ay>y!=by>y&&x<(bx-ax)*(y-ay)/(by-ay)+ax)odd=!odd;}return odd;}
 static double Edge(int[] p,double x,double y){double best=1e9;for(int k=0,n=p.Length/2,j=n-1;k<n;j=k++){double ax=p[k*2],ay=p[k*2+1],dx=p[j*2]-ax,dy=p[j*2+1]-ay,t=Math.Max(0,Math.Min(1,((x-ax)*dx+(y-ay)*dy)/(dx*dx+dy*dy))),ex=x-ax-t*dx,ey=y-ay-t*dy;best=Math.Min(best,ex*ex+ey*ey);}return Math.Sqrt(best);}
 public static Shape Make(int design,double scale)
 {
  var p=Holes[design];int x0=int.MaxValue,y0=int.MaxValue,x1=0,y1=0;double area=0,mx=0,my=0;
  for(int k=0,n=p.Length/2;k<n;k++){int ax=p[k*2],ay=p[k*2+1],bx=p[(k+1)%n*2],by=p[(k+1)%n*2+1];double c=(double)ax*by-(double)bx*ay;area+=c;mx+=(ax+bx)*c;my+=(ay+by)*c;x0=Math.Min(x0,ax);x1=Math.Max(x1,ax);y0=Math.Min(y0,ay);y1=Math.Max(y1,ay);}
  area/=2;mx/=6*area;my/=6*area;double reach=Math.Sqrt(Math.Abs(area))*.72;
  x0--;y0--;x1++;y1++;var s=new Shape{design=design,scale=scale,lies=Lies(design),x0=x0,y0=y0,w=(int)Math.Ceiling((x1-x0)*scale),h=(int)Math.Ceiling((y1-y0)*scale)};s.wide=s.w+2;s.cw=(float)(s.w/scale);s.ch=(float)(s.h/scale);
  s.grip=(float)(reach*scale*(s.lies?.19:.20)/2);
  var need=new bool[s.wide*(s.h+2)];var px=new List<int>();var at=new List<int>();var cover=new List<byte>();
  for(int y=0;y<s.h;y++)for(int x=0;x<s.w;x++)
  {
   int hit=0;double ex=x0+x/scale,ey=y0+y/scale,one=1/scale;int corners=(Inside(p,ex,ey)?1:0)+(Inside(p,ex+one,ey)?1:0)+(Inside(p,ex,ey+one)?1:0)+(Inside(p,ex+one,ey+one)?1:0);
   if(corners==0||corners==4)hit=corners*4;else for(int k=0;k<16;k++)if(Inside(p,x0+(x+(k%4+.5)/4)/scale,y0+(y+(k/4+.5)/4)/scale))hit++;if(hit==0)continue;
   int i=(y+1)*s.wide+x+1;px.Add(y*s.w+x);at.Add(i);cover.Add((byte)(hit*255/16));need[i-1]=need[i+1]=need[i-s.wide]=need[i+s.wide]=true;
  }
  var wet=new List<int>();for(int i=0;i<need.Length;i++)if(need[i])wet.Add(i);int m=wet.Count;s.wet=wet.ToArray();s.wx=new float[m];s.wy=new float[m];s.climb=new float[m];s.px=px.ToArray();s.at=at.ToArray();s.cover=cover.ToArray();
  for(int k=0;k<m;k++)
  {
   double cx=x0+(wet[k]%s.wide-.5)/scale,cy=y0+(wet[k]/s.wide-.5)/scale;s.wx[k]=(float)((cx-mx)/reach);s.wy[k]=(float)((cy-my)/reach*(s.lies?1.55:1));
   double deep=Inside(p,cx,cy)?Math.Min(9,Edge(p,cx,cy)):0;s.climb[k]=(float)(.16*Math.Exp(-deep/2.2)*60/reach);
  }
  return s;
 }
 static float Round(double t){t%=256;return(float)(t<0?t+256:t);}
 static void Heights(Shape s,double t,float[] H)
 {
  float t08=Round(t*.08),t09=Round(t*.09),t14=Round(t*.14),t16=Round(t*.16);
  if(!s.lies)
  {
   float a=Round(t*.30),b=Round(t*.72),c=Round(t*1.05),e=Round(t*1.3),z1=Round(t*.10),z2=Round(t*.12),z3=Round(t*.13),z4=Round(t*.2);
   for(int k=0;k<s.wet.Length;k++)
   {
    float x=s.wx[k],y=s.wy[k],wx=x+.34f*Noise(x*1.3f,y*.9f-t16,t09),wy=y+.30f*Noise(x*1.5f+9,y*1.1f-t14,t08+4);
    H[s.wet[k]]=s.climb[k]+.62f*Noise(wx*2.3f,wy*.85f-a,z1)+.62f*Noise(wx*2.5f+11,wy*2f-b,z2+3)+.24f*Noise(wx*4.6f+3,wy*2.6f-c,z3+7)+.05f*Noise(wx*7f,wy*3.4f-e,z4);
   }
  }
  else
  {
   float swing=.35f*(float)Math.Sin(t*.13),a=Round(t*.10),b=Round(t*.13),z2=Round(t*.17),c=Round(t*.4),z3=Round(t*.25);
   for(int k=0;k<s.wet.Length;k++)
   {
    float x=s.wx[k],y=s.wy[k],wx=x+.34f*Noise(x*1.3f,y*.9f-t16,t09),wy=y+.30f*Noise(x*1.5f+9,y*1.1f-t14,t08+4);
    H[s.wet[k]]=s.climb[k]+Noise(wx*1.5f+swing+a,wy*2.1f-b,b)+.30f*Noise(wx*3f-t16,wy*4f+3+swing,z2+7)+.03f*Noise(wx*7f,wy*8f-c,z3);
   }
  }
 }
 // The tone (0 to 6) of every painted pixel at a moment. H: a field of wide * (h + 2); tones: one for each of px.
 public static void Paint(Shape s,double t,float[] H,byte[] tones)
 {
  Heights(s,t,H);int W=s.wide;bool up=!s.lies;float g=s.grip;
  for(int n=0;n<s.px.Length;n++)
  {
   int i=s.at[n];float gx=(H[i+1]-H[i-1])*g,gy=(H[i+W]-H[i-W])*g,z=2/(1+gx*gx+gy*gy),rx=-z*gx,ry=-z*gy;
   float a=rx+(up?.50f:.52f),c=up?(ry+.22f)*.75f:ry+.60f,e=rx-.62f,k=up?(ry-.05f)*.6f:ry-.42f,A=a*a+c*c,B=e*e+k*k;
   double l=.40*Math.Exp(-A/.012)+.34*Math.Exp(-A/.05)+(up?.20:.34)*Math.Exp(-A/.30)+.36*Math.Exp(-B/.05)+(up?.15:.24)*Math.Exp(-B/.3);
   int p=s.px[n],x=p%s.w,y=p/s.w;int tone=(int)Math.Floor(l*7+((Bayer[(y&3)*4+(x&3)]+.5)/16-.5)*.55);tones[n]=(byte)(tone<0?0:tone>6?6:tone);
  }
 }
}
}
