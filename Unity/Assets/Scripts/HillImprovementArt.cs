using System;
namespace ParadigmRealm {
// Improvements keep the hill (owner order, 20 Dec 2026: "mines and any other tile improvement need to work with the existing
// landscape. improvements cannot change the topography of the tile. if its a hill it remains a hill"). The mine, fort and camp
// pictures each stand on their own flat hexagon of painted ground, drawn most of a tile wide: on a hill that plate covered the
// slope and the tile read as level ground. On a hill tile the picture now loses that plate (here), is drawn much smaller, and
// stands on a place of the hill's own ground at that place's height (ImprovementArt.cs), so the hill's shape, rock and light
// show all round it. The hill's height is never read from an improvement (HillRelief.cs). No Unity types: pixels are ARGB,
// rows from the top.
public static class HillImprovementArt {
 // How much of the tile's width each picture takes on a hill: mine, fort, camp.
 public const float MineFit=.47f,FortFit=.56f,CampFit=.5f;
 static float Smooth(float a,float b,float v){float t=(v-a)/(b-a);t=t<0?0:t>1?1:t;return t*t*(3-2*t);}
 static float Hash(int x,int y){unchecked{uint h=(uint)x*374761393u+(uint)y*668265263u;h=(h^(h>>13))*1274126177u;return ((h^(h>>16))&0xffff)/65535f;}}
 static float Noise(float x,float y){int xi=(int)Math.Floor(x),yi=(int)Math.Floor(y);float fx=x-xi,fy=y-yi;fx=fx*fx*(3-2*fx);fy=fy*fy*(3-2*fy);
  float a=Hash(xi,yi),b=Hash(xi+1,yi),c=Hash(xi,yi+1),d=Hash(xi+1,yi+1);return a+(b-a)*fx+(c-a)*fy+(a-b-c+d)*fx*fy;}
 // kind: 0 mine, 1 fort, 2 camp. The picture's painted ground fades out from its rim inwards, unevenly; grass and bare earth of
 // the plate go first, the works themselves (timber, rock face, palisade, tents) stay whole.
 public static uint[] Cut(uint[] src,int w,int h,int kind)
 {
  var px=(uint[])src.Clone();int minX=w,maxX=-1,minY=h,maxY=-1;
  for(int y=0;y<h;y++)for(int x=0;x<w;x++)if((px[y*w+x]>>24)>=40){if(x<minX)minX=x;if(x>maxX)maxX=x;if(y<minY)minY=y;if(y>maxY)maxY=y;}
  if(maxX<minX)return px;float cx=(minX+maxX)/2f,cy=(minY+maxY)/2f,hw=Math.Max(2,(maxX-minX)/2f),hh=Math.Max(2,(maxY-minY)/2f),grain=Math.Max(3f,w/14f);
  float from=kind==1?.95f:.7f,to=kind==1?1.12f:.95f,groundFrom=kind==1?.9f:.42f,groundTo=kind==1?1.05f:.7f;
  for(int y=0;y<h;y++)for(int x=0;x<w;x++)
  {
   uint p=px[y*w+x];int a=(int)(p>>24);if(a==0)continue;int r=(int)(p>>16&255),g=(int)(p>>8&255),b=(int)(p&255);
   float nx=(x-cx)/hw,ny=(y-cy)/hh,d=(float)Math.Sqrt(nx*nx+ny*ny)+(Noise(x/grain,y/grain)-.5f)*.16f;
   float keep=1-Smooth(from,to,d);
   // The plate's own colours: grass, and the pale trodden earth round the works. Only below the works' middle, where the plate shows.
   bool grass=g>r+6&&g>b+22,earth=r>g&&g>b+12&&r+g+b>330&&r-b<110;
   if((grass||earth)&&ny>-.15f)keep*=1-Smooth(groundFrom,groundTo,d);
   int na=(int)(a*keep+.5f);if(na<20)na=0;px[y*w+x]=((uint)na<<24)|(p&0xFFFFFFu);
  }
  return px;
 }
}
}
