using System;
namespace ParadigmRealm {
// The open Broken Ring keeps its liquid inside the half-circle of its arch (owner, 27 Dec 2026, with a line drawn from the arch's foot
// to its broken tip: "the portal animation is too big ... the mark up shows how much should be shown"). The owner's painting of the open
// gateway spills far past the arch, so beyond that line the sealed gateway's own picture is put back: its fallen stones, and bare
// ground where the map's land shows through. The two heaps of stones that reach over the line stand in front of the liquid.
// Knows no Unity types. Pictures are 0xAARRGGBB, top row first; ox, oy: where the cut lies in the picture (0, 0 in the cut itself).
public static class GateTrim {
 public static bool Trims(int design){return design==4;}
 // The owner's line, in the pixels of the cut: from the arch's foot to its tip.
 const float Ax=61,Ay=153,Bx=142,By=78;
 // The heaps of stones before the opening, the third at the arch's foot; the second holds the broken end that hangs from the arch's tip.
 static readonly int[][] Heaps={new[]{72,132,78,116,92,112,110,118,112,134,104,152,78,152},new[]{106,92,122,84,130,86,131,79,144,74,150,84,170,72,172,86,158,88,160,108,106,109},new[]{40,152,52,142,62,144,76,148,80,168,40,168}};
 static bool Inside(int[] p,float x,float y){bool odd=false;for(int k=0,n=p.Length/2,j=n-1;k<n;j=k++){float ax=p[k*2],ay=p[k*2+1],bx=p[j*2],by=p[j*2+1];if(ay>y!=by>y&&x<(bx-ax)*(y-ay)/(by-ay)+ax)odd=!odd;}return odd;}
 // How far a place is given back to the sealed picture: 1 beyond the line and at the arch's foot, 0 on the arch and in the opening.
 public static float Back(float x,float y)
 {
  float beyond=((Bx-Ax)*(y-Ay)-(By-Ay)*(x-Ax))/(float)Math.Sqrt((Bx-Ax)*(Bx-Ax)+(By-Ay)*(By-Ay));/* pixels past the line, to the lower right */
  float foot=(y-136)/10,a=beyond+.5f,tip=y>44&&y<84?x-141:0/* crystals outside the tip */,b=Math.Max(Math.Max(a,tip),foot);return b<0?0:b>1?1:b;
 }
 static uint Mix(uint a,uint b,float t)
 {
  float aa=(a>>24)*(1-t),ba=(b>>24)*t,all=aa+ba;if(all<.5f)return 0;uint o=(uint)(all+.5f)<<24;for(int s=0;s<24;s+=8)o|=(uint)(((a>>s&255)*aa+(b>>s&255)*ba)/all+.5f)<<s;return o;
 }
 // The open picture, with the sealed one put back beyond the line.
 public static void Open(uint[] open,uint[] shut,int w,int h,int ox,int oy)
 {
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){float cx=x-ox+.5f,cy=y-oy+.5f;float t=cx<30||cx>=214||cy<0||cy>=190?1:Back(cx,cy);if(t>0)open[y*w+x]=Mix(open[y*w+x],shut[y*w+x],t);}
 }
 // The light that breathes on the arch, gone beyond the line.
 public static void Glow(uint[] glow,int w,int h){for(int y=0;y<h;y++)for(int x=0;x<w;x++)glow[y*w+x]=Mix(glow[y*w+x],0,Back(x+.5f,y+.5f));}
 // What stands before the liquid.
 public static uint[] Front(uint[] shut,int w,int h){var f=new uint[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)foreach(var p in Heaps)if(Inside(p,x+.5f,y+.5f)){f[y*w+x]=shut[y*w+x];break;}return f;}
}
}
