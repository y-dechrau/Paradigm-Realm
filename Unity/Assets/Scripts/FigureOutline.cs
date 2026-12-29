using System;
namespace ParadigmRealm {
// Thin outlines (owner, 29 Dec 2026: "change every character so that theres not as thick of a black outline to them"). Every
// figure (people, soldiers, riders, engines, raiders, animals and each frame of their walks and blows) passes through
// PixelArt.UnitSprite, which used to draw a near-black line round it, although the painted picture already has one of its own.
// Now no line is added, and the painted one is dealt with here:
//  - where it is more than one pixel thick it is worn down from outside to one;
//  - what is left takes a deep shade of the colour it borders (brown round leather, green round a cloak), lighter on the side
//    the light comes from, so a figure still stands clear of the ground but is no longer ringed in black.
// Only a line is touched: dark hair, a black coat or a hoof, with no lighter colour within a line's breadth, stays as painted.
// No Unity types, so the checks can read it.
public static class FigureOutline {
 const double LineWide=3.7;// a painted line is at most this wide, in pixels of a 128-pixel figure
 static int Lum(uint c){return (int)((c>>16&255)*30+(c>>8&255)*59+(c&255)*11)/100;}
 public static bool Dark(uint c){return (c>>24)!=0&&Lum(c)<62&&Math.Max(Math.Max(c>>16&255,c>>8&255),c&255)<92;}
 // Share of the edge that is near-black, in percent (for the checks and for looking at a picture).
 public static int BlackEdge(uint[] p,int w,int h){
  int edge=0,black=0;for(int y=0;y<h;y++)for(int x=0;x<w;x++){uint c=p[y*w+x];if((c>>24)==0||!Edge(p,w,h,x,y))continue;edge++;if(Lum(c)<34)black++;}return edge==0?0:black*100/edge;}
 static bool Open(uint[] p,int w,int h,int x,int y){return x<0||y<0||x>=w||y>=h||(p[y*w+x]>>24)==0;}
 static bool Edge(uint[] p,int w,int h,int x,int y){return Open(p,w,h,x-1,y)||Open(p,w,h,x+1,y)||Open(p,w,h,x,y-1)||Open(p,w,h,x,y+1);}
 // Distance to the nearest lighter pixel of the figure, or 99.
 static double Light(uint[] p,int w,int h,int x,int y,int far){
  double best=99;for(int dy=-far;dy<=far;dy++)for(int dx=-far;dx<=far;dx++){int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;uint c=p[ny*w+nx];if((c>>24)==0||Dark(c))continue;double d=Math.Sqrt(dx*dx+dy*dy);if(d<best)best=d;}return best;}
 public static void Thin(uint[] p,int w,int h){
  double k=Math.Max(w,h)/128.0,wide=Math.Max(1.5,LineWide*k);int far=(int)wide;
  // Wear the line down from outside, a layer at a time, while a darker layer still lies behind.
  for(int pass=0;pass<Math.Max(1,(int)Math.Round(2*k));pass++){
   var was=(uint[])p.Clone();for(int y=0;y<h;y++)for(int x=0;x<w;x++){uint c=was[y*w+x];if(!Dark(c)||!Edge(was,w,h,x,y))continue;double d=Light(was,w,h,x,y,far);if(d>1.5&&d<=wide*1.42)p[y*w+x]=0;}}/* 1.42: the corner of a line lies farther from the colour than its side */
  // Colour what is left.
  var from=(uint[])p.Clone();
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   uint c=from[y*w+x];if(!Dark(c)||!Edge(from,w,h,x,y))continue;double r=0,g=0,b=0,n=0;
   for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;uint q=from[ny*w+nx];if((q>>24)==0||Dark(q))continue;double s=1.0/(dx*dx+dy*dy);r+=(q>>16&255)*s;g+=(q>>8&255)*s;b+=(q&255)*s;n+=s;}
   if(n<=0)continue;bool lit=Open(from,w,h,x-1,y)||Open(from,w,h,x,y-1);bool shade=Open(from,w,h,x+1,y)||Open(from,w,h,x,y+1);
   double deep=lit&&!shade?.66:shade&&!lit?.46:.56;
   p[y*w+x]=0xFF000000u|Part(r/n*deep,c>>16&255)<<16|Part(g/n*deep,c>>8&255)<<8|Part(b/n*deep,c&255);}
 }
 static uint Part(double want,uint was){return (uint)Math.Max(0,Math.Min(255,want*.85+was*.15));}
}
}
