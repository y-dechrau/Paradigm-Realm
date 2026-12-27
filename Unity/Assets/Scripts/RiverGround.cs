using System;
namespace ParadigmRealm {
// Rivers painted at the screen's own pixels (owner, 23 Dec 2026: rivers were the next thing after the sea; the look wanted is
// the painted coast picture's winding river with soft banks). The river was part of the tile's ground picture, 64 x 40 pixels
// enlarged, so on screen it was a chain of blue squares. Here the same channel (PixelArt.RiverShape: the rules' own river,
// its bends, joins and widths) is read as a smooth shape: how deep inside the water or how far outside it every place is,
// measured between the old pixels and bent a little by the world's own noise, so the banks curve. Inside: three whole tones
// of the sea's shallows, palest at the banks, meeting through a scatter of pixels; ripples that travel towards the outflow;
// along the edge a pale line of wet shingle and a darker bank. It moves as the sea does: three frames played round, and
// everything returns to its start after three. No Unity types; pixels are ARGB, rows from the top.
public static class RiverGround {
 public sealed class Site
 {
  public int col,row,width;      // width: tiles round the world, 0 if it does not wrap
  public bool[] water;           // W x H: the channel as the ground picture has it
  public double outX,outY;       // where the water leaves the tile, design pixels from its middle
  public bool flows;             // an outflow is known
  public double scale;public int phase;
  public int mask;               // the sides it runs to and how wide it is there, as PixelArt.RiverShape takes it
 }
 public const int W=64,H=40;
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static readonly uint[] Tone={C(120,206,198),C(66,176,190),C(42,140,172)};internal static readonly uint Shingle=C(206,214,170);internal static readonly uint Bank=C(58,92,50);static readonly uint Glint=C(176,228,222);
 // The river's tone a given way in from its bank, for the mouth the sea paints (SeaGround.MouthAt).
 internal static uint ToneAt(double deep){return Tone[deep<.9?0:deep<2.2?1:2];}
 // Inside the water: how far to the nearest land pixel; outside: minus how far to the nearest water. Half a pixel at the edge.
 static float[] Field(bool[] w)
 {
  var f=new float[W*H];for(int y=0;y<H;y++)for(int x=0;x<W;x++){bool me=w[y*W+x];double best=7;for(int dy=-6;dy<=6;dy++)for(int dx=-6;dx<=6;dx++){int qx=x+dx,qy=y+dy;bool other=qx<0||qy<0||qx>=W||qy>=H?me:w[qy*W+qx];if(other==me)continue;double q=Math.Sqrt(dx*dx+dy*dy*1.3);if(q<best)best=q;}f[y*W+x]=(float)(me?best-.5:.5-best);}
  return f;
 }
 static double At(float[] f,double x,double y){x-=.5;y-=.5;x=x<0?0:x>W-1?W-1:x;y=y<0?0:y>H-1?H-1:y;/* held at the edge (ChatGPT's review) */int ix=(int)Math.Floor(x),iy=(int)Math.Floor(y);ix=ix>W-2?W-2:ix;iy=iy>H-2?H-2:iy;double fx=x-ix,fy=y-iy;return (f[iy*W+ix]*(1-fx)+f[iy*W+ix+1]*fx)*(1-fy)+(f[(iy+1)*W+ix]*(1-fx)+f[(iy+1)*W+ix+1]*fx)*fy;}
 public static int Wide(Site s){return Math.Max(1,(int)Math.Ceiling(2*FarmFields.Side*s.scale));}
 public static int Tallness(Site s){return Math.Max(1,(int)Math.Ceiling(2*FarmFields.High*s.scale));}
 public static uint[] Paint(Site s){return Paint(s,Field(s.water));}
 public static float[] FieldOf(Site s){return Field(s.water);}
 // Where the river passes into the next tile both tiles paint the same short straight reach across the shared side, as wide as the river
 // is there, so that no bank of the one stands in the water of the other (27 Dec 2026).
 static double Joined(int mask,double x,double y)
 {
  double best=-99;for(int k=0;k<6;k++)
  {
   if((mask>>k&1)==0)continue;double ex=SeaGround.MouthX[k],ey=SeaGround.MouthY[k],qx=x-ex,qy=y-ey;if(qx*qx+qy*qy>144)continue;double len=Math.Sqrt(ex*ex+ey*ey),al=Math.Abs(qx*ex+qy*ey)/len,ac=Math.Abs(qy*ex-qx*ey)/len;
   double d=PixelArt.RiverRadius[mask>>(PixelArt.RiverWidthShift+2*k)&3]+.75-ac-Math.Max(0,al-3)*.8;if(d>best)best=d;
  }
  return best;
 }
 // f: the site's field, worked out once for all three frames.
 public static uint[] Paint(Site s,float[] f)
 {
  int w=Wide(s),h=Tallness(s);var o=new uint[w*h];double step=1/s.scale,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64,u=s.phase/3.0;
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-FarmFields.Side,y=(py+.5)*step-FarmFields.High;if(Math.Abs(y)+Math.Abs(x)*10/32>21||Math.Abs(x)>33)continue;
   double gx=SandGround.Snap(ox+x),gy=SandGround.Snap(oy+y),weave=SandGround.Weave(gx,gy);
   double d=At(f,x+32,y+20)+(SandGround.Noise(gx,gy,64/9.0,5,611,round)-.5)*.9+.15;d=Math.Max(d,Joined(s.mask,x,y));if(d<=-1.25)continue;
   uint c;
   if(d<=-.55)c=Bank;                                   // the bank's shadowed lip
   else if(d<=.05)c=d<-.3&&weave<.5?Bank:Shingle;       // wet shingle at the water's edge
   else
   {
    double depth=d+(weave-.5)*.5;c=Tone[depth<.75?0:depth<1.9?1:2];
    // Ripples: pale arcs across the stream that travel to the outflow, broken so they are dashes and not rings.
    if(d>1.05)/* mid-stream only, so a ripple is a short dash and not a bar from bank to bank */
    {
     double ex=x-s.outX,ey=(y-s.outY)*1.5,far=Math.Sqrt(ex*ex+ey*ey),run=s.flows?far/9.0+u:SandGround.Noise(gx,gy,64/12.0,4,613,round)*3+u,part=run-Math.Floor(run);
     double broken=SandGround.Noise(gx,gy,64/16.0,3,617,round);if(part<.1&&broken>.6)c=Glint;else if(part>.5&&part<.58&&broken<.28)c=Tone[2];
    }
   }
   o[py*w+px]=c;
  }
  return o;
 }
}
}
