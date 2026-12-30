using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// Roads round a farm's fields (owner report, 13 Dec 2026: "Roads still run across a farm's own picture rather than round its
// fields"). A road used to follow one fixed curve through the middle of its tile, and on a farm tile that curve was painted over
// the farm picture's crops and buildings. On a farmed tile the road is now found, as it is on a river tile (PixelArt.RiverRoad):
// the cheapest way from edge to edge over ground where the picture's fields, fences, trees and buildings are very dear and the
// strip beside them dear, so it runs along the lanes between the fields and round the yard, and crosses a field only where the
// picture leaves no way round. It still enters and leaves by the middle of each side, so it meets the next tile's road. A road
// with one arm (a dead end) stops where it reaches the farm. Flour carts take the same line (AmbientLife.ArmOf).
// Drawing only: nothing in the rules reads it. River farms keep the river's own road; a town's tile keeps its stubs.
public static partial class PixelArt {
 static readonly System.Collections.Concurrent.ConcurrentDictionary<string,FarmWay> farmLanes=new System.Collections.Concurrent.ConcurrentDictionary<string,FarmWay>();/* roads are painted on worker threads (30 Dec 2026) */ sealed class FarmWay{public List<List<double[]>> lanes;public double x,y;}
 static readonly System.Collections.Concurrent.ConcurrentDictionary<string,PixelCanvas> farmRoads=new System.Collections.Concurrent.ConcurrentDictionary<string,PixelCanvas>();
 // How far each pixel of the tile picture (HW x HH) is from the farm picture's solid parts, in BankPath's measure: 0 on them.
 public static double[] FarmKeepOff(bool[] solid){var cv=new PixelCanvas(HW,HH);for(int y=0;y<HH;y++)for(int x=0;x<HW;x++)if(solid[y*HW+x])cv.Set(x,y,Rgb(0,0,0));var d=RiverDistance(cv);for(int i=0;i<d.Length;i++)d[i]*=1.5;return d;}
 // The road's centre lines on a farm tile, one for each of the six sides (empty where no road leaves), each from the middle of
 // its side to where the roads meet (hub). name: the farm picture and its placement, which the keep-off field belongs to.
 static List<List<double[]>> FarmLanes(string name,double[] keepOff,int mask,out double hx,out double hy)
 {
  string key=name+"."+mask;FarmWay had;List<List<double[]>> lanes;double cx=HW/2.0,cy=HH/2.0;
  if(farmLanes.TryGetValue(key,out had)){hx=had.x;hy=had.y;return had.lanes;}
  if(farmLanes.Count>3000)farmLanes.Clear();
  const double squash=1.25;var ex=new double[6];var ey=new double[6];for(int k=0;k<6;k++){ex[k]=cx+HexEdgeX[k];ey[k]=cy+HexEdgeY[k];}
  var arms=new List<int>();for(int k=0;k<6;k++)if((mask&(1<<k))!=0)arms.Add(k);lanes=new List<List<double[]>>();for(int k=0;k<6;k++)lanes.Add(new List<double[]>());
  Func<int,int,bool> on=(x,y)=>InHex(x+.5-HW/2.0,y+.5-HH/2.0,HW,-1.5);hx=cx;hy=cy;
  if(arms.Count==1)
  {
   // A dead end: toward the middle, stopping at the farm's own yard or field.
   int a=arms[0];var way=BankPath(keepOff,on,HW,HH,ex[a],ey[a],cx,cy,squash,FarmBlock,FarmOutside);int cut=way.Count;
   for(int i=5;i<way.Count;i++){int qx=Math.Max(0,Math.Min(HW-1,(int)Math.Floor(way[i][0]))),qy=Math.Max(0,Math.Min(HH-1,(int)Math.Floor(way[i][1])));if(keepOff[qy*HW+qx]<=0){cut=i;break;}}
   lanes[a]=way.GetRange(0,cut);hx=lanes[a][cut-1][0];hy=lanes[a][cut-1][1];
  }
  else if(arms.Count>1)
  {
   int a0,a1;ThroughPair(arms,ex,ey,cx,cy,out a0,out a1);var main=BankPath(keepOff,on,HW,HH,ex[a0],ey[a0],ex[a1],ey[a1],squash,FarmBlock,FarmOutside);int mid=main.Count/2;hx=main[mid][0];hy=main[mid][1];
   lanes[a0]=main.GetRange(0,mid+1);var back=main.GetRange(mid,main.Count-mid);back.Reverse();lanes[a1]=back;
   foreach(int k in arms)if(k!=a0&&k!=a1)lanes[k]=BankPath(keepOff,on,HW,HH,ex[k],ey[k],hx,hy,squash,FarmBlock,FarmOutside);
  }
  farmLanes[key]=new FarmWay{lanes=lanes,x=hx,y=hy};return lanes;
 }
 // What a step onto the farm's solid picture, and a step off the tile, cost the road (BankPath: 18 and 8 on a river tile). Dear
 // enough that a clear way round always wins, however long.
 const double FarmBlock=260,FarmOutside=90;
 // The road picture of a farm tile, HW x HH.
 public static PixelCanvas FarmRoad(string name,double[] keepOff,int mask,int era,int fine=1,int high=0)
 {
  string key=name+"."+mask+"."+era+"."+fine+"."+high;PixelCanvas cv;if(farmRoads.TryGetValue(key,out cv))return cv;if(farmRoads.Count>40)farmRoads.Clear();
  double hx,hy;var lanes=FarmLanes(name,keepOff,mask,out hx,out hy);var ex=new double[6];var ey=new double[6];for(int k=0;k<6;k++){ex[k]=HW/2.0+HexEdgeX[k];ey[k]=HH/2.0+HexEdgeY[k];}
  cv=PaintRoad(HW,HH,HW/2.0,HH/2.0,ex,ey,mask,era,1.25,0,null,null,null,0,0,false,lanes,hx,hy,fine,high);farmRoads[key]=cv;return cv;
 }
 // For things that travel the road: from the middle of side arm to where the tile's roads meet.
 public static List<double[]> FarmRoadArm(string name,double[] keepOff,int mask,int arm){double hx,hy;return FarmLanes(name,keepOff,mask,out hx,out hy)[arm];}
 // How many pixels of a road picture lie on the farm picture's solid parts (for the checks).
 public static int FarmRoadCrossing(PixelCanvas road,double[] keepOff){int n=0;for(int y=0;y<HH;y++)for(int x=0;x<HW;x++)if((road.Get(x,y)>>24)!=0&&keepOff[y*HW+x]<=0)n++;return n;}
}
public partial class RealmGame {
 readonly Dictionary<string,double[]> farmKeepOffs=new Dictionary<string,double[]>();readonly Dictionary<string,Texture2D> farmRoadPictures=new Dictionary<string,Texture2D>();int farmRoadFrame=-1;readonly System.Diagnostics.Stopwatch farmRoadClock=new System.Diagnostics.Stopwatch();
 FarmCut FarmCutOf(Texture2D plain){FarmCut cut;if(!farmCuts.TryGetValue(plain.name,out cut)){cut=new FarmCut{w=plain.width,h=plain.height};cut.px=FarmGround.Blend(ReadArtPixels(plain),cut.w,cut.h,out cut.lawn);farmCuts[plain.name]=cut;}return cut;}
 // Where the farm picture on this tile is solid (crops, fences, trees, buildings: everything but its lawn), laid on the tile
 // picture exactly as DrawTileGround placed it; since 17 Dec 2026, on level ground, where its plots are (FarmFields.Crops). Null
 // where the tile has no farm picture to go round. t is the tile as the player knows it.
 internal double[] FarmKeepOff(Tile t,out string name)
 {
  name=null;if(OldFarmLand||world==null||!world.Hex||t==null||!t.farm||t.terrain==7||PixelArt.IsWater(t.terrain))return null;
  // The fields are the farm (FarmFields.cs): a road keeps to the hedges between the plots. A terraced hill keeps the hill's own road.
  if(t.terrain==2&&ReliefOn)return null;
  if(t.terrain!=2){var at=FieldsOf(world.At(t.x,t.y));if(at.roomJob!=null)roadPut=roadLazy;/* its fields are still being laid out */if(at.site==null||!at.site.farm[6])return null;name="fields/"+(t.y*world.Width+t.x)+"/"+at.shape;double[] f;if(farmKeepOffs.TryGetValue(name,out f))return f;if(farmKeepOffs.Count>3000)farmKeepOffs.Clear();var site=at.site;if(!Aside(name,()=>PixelArt.FarmKeepOff(FarmFields.Crops(site)),out f))return null;farmKeepOffs[name]=f;return f;}
  var plain=FarmPicture(t);if(plain==null)return null;bool hill=t.terrain==2;name=plain.name+(hill?"/hill":"");double[] d;if(farmKeepOffs.TryGetValue(name,out d))return d;
  try
  {
   var cut=FarmCutOf(plain);int W=PixelArt.HW,H=PixelArt.HH;var solid=new bool[W*H];double wide=W*(hill?HillFarmScale:FarmScale),left=(W-wide)/2+(hill?HillFarmShift:0),k=cut.w/wide,foot=H-H*(hill?HillFarmLift:(1-FarmScale)*.5);
   for(int y=0;y<H;y++)for(int x=0;x<W;x++)
   {
    double x0=(x-left)*k,y1=cut.h-(foot-(y+1))*k,y0=y1-k;int hit=0,all=0;
    for(int py=(int)Math.Floor(y0);py<(int)Math.Ceiling(y1);py++)for(int px=(int)Math.Floor(x0);px<(int)Math.Ceiling(x0+k);px++){all++;if(px<0||py<0||px>=cut.w||py>=cut.h)continue;int i=py*cut.w+px;if((cut.px[i]>>24)>=128&&cut.lawn[i]<128)hit++;}
    solid[y*W+x]=all>0&&hit*5>=all*2;
   }
   d=PixelArt.FarmKeepOff(solid);
  }
  catch(Exception e){Debug.LogWarning("Farm picture "+name+" could not be read for its road: "+e.Message);d=null;}
  farmKeepOffs[name]=d;return d;
 }
 // A picture brought down to the fields' own pixels: each keeps the likeliest of the tones under it, and is there or is not (29 Dec 2026).
 internal static PixelCanvas FieldPixels(PixelCanvas from,int step)
 {
  var o=new PixelCanvas(from.w/step,from.h/step);
  for(int y=0;y<o.h;y++)for(int x=0;x<o.w;x++)
  {
   long a=0,r=0,g=0,b=0;for(int j=0;j<step;j++)for(int i=0;i<step;i++){uint c=from.p[(y*step+j)*from.w+x*step+i];long q=c>>24;a+=q;r+=(c>>16&255)*q;g+=(c>>8&255)*q;b+=(c&255)*q;}if(a*2<step*step*255L)continue;
   r/=a;g/=a;b/=a;uint best=0;long least=long.MaxValue;for(int j=0;j<step;j++)for(int i=0;i<step;i++){uint c=from.p[(y*step+j)*from.w+x*step+i];if((c>>24)<128)continue;long dr=(c>>16&255)-r,dg=(c>>8&255)-g,db=(c&255)-b,d=dr*dr+dg*dg+db*db;if(d<least){least=d;best=c;}}if(best!=0)o.p[y*o.w+x]=best|0xff000000u;
  }
  return o;
 }
 // The road picture for a farmed tile, or null where the ordinary road is right (no farm picture, no road leaving the tile).
 Texture2D FarmRoadPicture(Tile t,int mask,int high=0)
 {
  if(mask==0)return null;string named;var keepOff=FarmKeepOff(t,out named);if(keepOff==null)return null;string name=named;int era=RoadEra(t);string key=name+"."+mask+"."+era+"."+high;Texture2D tex;
  if(farmRoadPictures.TryGetValue(key,out tex))return tex;
  // Each farm's road is its own, so on the map they are painted on worker threads (OldGround.cs, Aside); elsewhere a few to a frame, and the ordinary road stands in until then.
  if(!roadLazy){if(Time.frameCount!=farmRoadFrame){farmRoadFrame=Time.frameCount;farmRoadClock.Restart();}else if(farmRoadClock.ElapsedMilliseconds>=8)return null;}PixelCanvas cv;if(!Aside("farm/"+key,()=>PixelArt.FarmRoad(name,keepOff,mask,era,PixelArt.RoadFine,high),out cv))return null;
  if(farmRoadPictures.Count>1000){foreach(var old in farmRoadPictures.Values)if(old!=null)Destroy(old);farmRoadPictures.Clear();roadNow.Clear();}
  tex=PixelTexture(cv);/* as crisp as the fields it runs between */farmRoadPictures[key]=tex;return tex;
 }
}
}
