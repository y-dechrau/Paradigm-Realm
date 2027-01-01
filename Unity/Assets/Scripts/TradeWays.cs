using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The mini-map's trade routes as smooth lines (owner, 30 Dec 2026: "the trade routes be smoother lines not pixel like icons"). Before,
// every road and river tile was painted whole. World.FindTradeWays finds what to draw: from each town the shortest way to its capital
// over the network's own roads and rivers, routes that share a stretch being one line, and every other known road apart. RealmGame
// smooths those lines and paints them into the mini-map's picture with soft edges, as wide at any zoom of the mini-map.
// Only what the player knows: the roads and rivers are those of the known tiles handed in, and a rival's ways are worked out from
// them alone, never from its real network, which would tell of cuts and roads out of sight (ChatGPT's review).
public sealed class TradeWay {public bool joined;/* part of a way to a capital; otherwise another road */public List<int> cells=new List<int>();}
public partial class World {
 // known: a known tile's number -> its owner (-1: nobody) times two, plus one if it serves as a road (a river otherwise).
 // high: the known tiles that carry a highway; a town's way follows one, through the towns on it, rather than a plain road, for that is what its trade goes by.
 // Whose the player knows this town to be; -1 for one never seen. Out of sight, what was seen there last (ChatGPT's review).
 int TownKnownOf(City c){if(c.owner==0)return 0;var t=At(c.x,c.y);return !t.seen?-1:Visible(t.x,t.y)?c.owner:string.IsNullOrEmpty(t.rememberedCity)?-1:t.rememberedOwner;}
 public List<TradeWay> FindTradeWays(Dictionary<int,int> known,int realm,HashSet<int> high=null){
  var ways=new List<TradeWay>();var used=new HashSet<int>();
  // Whoever has a town here as well: its ways may run over nobody's land alone.
  foreach(int o in known.Values.Select(v=>v>>1).Concat(cities.Select(TownKnownOf)).Where(o=>o>=0&&o<civCount).Distinct().OrderBy(o=>o).ToList()){
   var net=o==0?Network(0):null;bool sails=HasTech(o,"sailing");var ground=new HashSet<int>(known.Where(k=>(TradeRules.RoadJoins(o,k.Value>>1)||net!=null&&tiles[k.Key].terrain==7)&&(net!=null?net.Contains(k.Key):(k.Value&1)!=0||sails)).Select(k=>k.Key));if(ground.Count==0)continue;
   var capital=CapitalCity(o);var towns=cities.Where(c=>{if(TownKnownOf(c)!=o)return false;return At(c.x,c.y).realm==realm&&(o!=0||net.Contains(c.y*Width+c.x));}).OrderBy(c=>c==capital?0:1).ThenBy(c=>c.id).Select(c=>c.y*Width+c.x).ToList();
   ground.UnionWith(towns);var left=new HashSet<int>(towns);
   foreach(int root in towns){if(!left.Contains(root))continue;
    // The shortest ways from here; a road before a river of the same length. Towns joined only by sea start a tree of their own.
    var from=new Dictionary<int,int>{{root,-1}};var cost=new Dictionary<int,int>{{root,0}};var next=new SortedSet<long>{root};
    while(next.Count>0){long top=next.Min;next.Remove(top);int at=(int)(top&0x7fffffff),c=(int)(top>>32);if(c>cost[at])continue;
     foreach(var n in Neighbours(tiles[at])){int to=n.y*Width+n.x,v;if(!ground.Contains(to))continue;int all=c+(high!=null&&(high.Contains(to)||high.Contains(at)&&towns.Contains(to))?2:known.TryGetValue(to,out v)&&(v&1)==0?11:10),had;if(cost.TryGetValue(to,out had)&&had<=all)continue;cost[to]=all;from[to]=at;next.Add(((long)all<<32)|(uint)to);}}
    // How many towns each tile carries, and what follows it.
    var carries=new Dictionary<int,int>();var after=new Dictionary<int,List<int>>();var reached=towns.Where(t=>t!=root&&from.ContainsKey(t)).ToList();
    foreach(int town in reached){left.Remove(town);for(int at=town;at>=0;at=from[at]){int had;carries.TryGetValue(at,out had);carries[at]=had+1;if(had==0&&from[at]>=0){List<int> l;if(!after.TryGetValue(from[at],out l))after[from[at]]=l=new List<int>();l.Add(at);}}}
    left.Remove(root);if(reached.Count==0)continue;
    // One line from the capital along the busiest way to its last town; each branch is a line of its own from where it leaves.
    var starts=new Stack<KeyValuePair<int,int>>();foreach(int first in after[root])starts.Push(new KeyValuePair<int,int>(root,first));used.Add(root);
    while(starts.Count>0){var s=starts.Pop();var way=new TradeWay{joined=true};way.cells.Add(s.Key);int at=s.Value;
     while(true){way.cells.Add(at);used.Add(at);List<int> l;if(!after.TryGetValue(at,out l))break;int main=l.OrderByDescending(x=>carries[x]).ThenBy(x=>x).First();foreach(int x in l)if(x!=main)starts.Push(new KeyValuePair<int,int>(at,x));at=main;}
     ways.Add(way);}
   }
  }
  Chains(new HashSet<int>(known.Where(k=>(k.Value&1)!=0&&!used.Contains(k.Key)).Select(k=>k.Key)),used,ways);
  return ways;}
 // The roads of set as lines from fork to fork, joined to the lines of made where they touch them.
 void Chains(HashSet<int> set,HashSet<int> made,List<TradeWay> ways){
  var beside=new Dictionary<int,List<int>>();Func<int,List<int>> of=c=>Neighbours(tiles[c]).Select(n=>n.y*Width+n.x).Where(n=>set.Contains(n)||made.Contains(n)).ToList();
  foreach(int c in set.OrderBy(c=>c)){var mine=of(c);bool end=mine.Count(set.Contains)<2;
   foreach(int n in mine){if(set.Contains(n)&&n<c)continue;
    // Three roads that all touch one another are two lines, not a triangle. Only the end of a road meets a finished line, or a road
    // running beside one would look like a comb; an end that touches two separate lines meets both.
    if(made.Contains(n)?!end||mine.Any(k=>made.Contains(k)&&k<n&&Touch(k,n)):mine.Any(k=>set.Contains(k)&&k<Math.Min(c,n)&&Touch(k,n)))continue;
    foreach(var e in new[]{new[]{c,n},new[]{n,c}}){List<int> l;if(!beside.TryGetValue(e[0],out l))beside[e[0]]=l=new List<int>();l.Add(e[1]);}}}
  var done=new HashSet<long>();Func<int,int,long> edge=(a,b)=>((long)Math.Min(a,b)<<32)|(uint)Math.Max(a,b);
  foreach(int start in set.Concat(beside.Keys).Distinct().OrderBy(c=>beside.ContainsKey(c)&&beside[c].Count==2&&!made.Contains(c)?1:0).ThenBy(c=>c).ToList()){
   if(!beside.ContainsKey(start)){ways.Add(new TradeWay{cells={start}});continue;}
   foreach(int first in beside[start]){if(!done.Add(edge(start,first)))continue;var way=new TradeWay{cells={start,first}};int was=start,at=first;
    while(at!=start&&!made.Contains(at)&&beside[at].Count==2){int to=beside[at][0]==was?beside[at][1]:beside[at][0];if(!done.Add(edge(at,to)))break;way.cells.Add(to);was=at;at=to;}
    ways.Add(way);}}}
 bool Touch(int a,int b){foreach(var n in Neighbours(tiles[a]))if(n.y*Width+n.x==b)return true;return false;}
}
public partial class RealmGame {
 static readonly Color InkTrade=new Color(1f,.82f,.3f),InkRoad=new Color(.75f,.62f,.42f),InkHighway=new Color(1f,.98f,.88f),InkPact=new Color(1f,.85f,.35f);
 readonly HashSet<int> tradeHigh=new HashSet<int>(),tradeLaid=new HashSet<int>();/* known tiles that carry a highway, an ancient one too; those a people built. An ancient highway that joins no town is only another road. */
 sealed class TradeLine {public bool joined,anyHigh;public bool[] high;/* for each point: the stretch up to it is highway */public Vector2[] points;/* columns and rows of the view, in tile widths */public float left,right,top,bottom;}
 readonly Dictionary<int,int> tradeKnown=new Dictionary<int,int>();List<TradeLine> tradeLines=new List<TradeLine>();
 List<TradeLine> TradeLinesNow(){
  var made=new List<TradeLine>();float share=MiniRowShare();int W=world.Width;var ways=world.FindTradeWays(tradeKnown,viewRealm,tradeHigh);
  var towns=new HashSet<int>(world.cities.Where(c=>c.owner==0||world.At(c.x,c.y).seen).Select(c=>c.y*W+c.x));var at=new Dictionary<int,Vector2>();
  Func<int,Vector2> middle=c=>{int y=c/W;return new Vector2(c%W+.5f+MiniShift(y),(y-ViewTop+.5f)*share);};
  // On a round world a line may pass the edge of the picture: near brings a place to the same side as another.
  Func<Vector2,Vector2,Vector2> near=(p,by)=>{if(world.Sphere){if(p.x-by.x>W/2f)p.x-=W;else if(by.x-p.x>W/2f)p.x+=W;}return p;};
  foreach(var w in ways)foreach(int c in w.cells)at[c]=middle(c);
  // The zigzag from row to row is eased out; towns, and the ends of a line where it has any, stay where they are.
  foreach(bool joined in new[]{true,false}){var part=ways.Where(w=>w.joined==joined).ToList();var free=new HashSet<int>(part.SelectMany(w=>w.cells.Skip(1).Take(Math.Max(0,w.cells.Count-2))));
   for(int round=0;round<4;round++){var moved=new Dictionary<int,Vector2>();foreach(var w in part)for(int i=1;i<w.cells.Count-1;i++){int c=w.cells[i];if(towns.Contains(c)||!free.Contains(c))continue;var p=at[c];moved[c]=(near(at[w.cells[i-1]],p)+p*2+near(at[w.cells[i+1]],p))/4;}
    foreach(var m in moved){var home=middle(m.Key);var p=near(m.Value,home)-home;at[m.Key]=home+Vector2.ClampMagnitude(p,.55f);}}}
  foreach(var w in ways){var p=new List<Vector2>();foreach(int c in w.cells)p.Add(p.Count==0?at[c]:near2(at[c],p[p.Count-1],W));
   var line=new List<Vector2>{p[0]};for(int i=0;i<p.Count-1;i++){Vector2 a=p[Math.Max(0,i-1)],b=p[i],c=p[i+1],d=p[Math.Min(p.Count-1,i+2)];for(int k=1;k<=5;k++){float t=k/5f,t2=t*t,t3=t2*t;line.Add(.5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t2+(3*b-a-3*c+d)*t3));}}
   var high=new bool[line.Count];bool any=false;for(int i=0;i<w.cells.Count-1;i++){int a=w.cells[i],b=w.cells[i+1];var laid=w.joined?tradeHigh:tradeLaid;bool at1=laid.Contains(a),at2=laid.Contains(b);if(at1&&(at2||towns.Contains(b))||at2&&towns.Contains(a)){any=true;for(int k=1;k<=5;k++)high[i*5+k]=true;}}
   made.Add(new TradeLine{joined=w.joined,high=high,anyHigh=any,points=line.ToArray(),left=line.Min(q=>q.x),right=line.Max(q=>q.x),top=line.Min(q=>q.y),bottom=line.Max(q=>q.y)});}
  return made;}
 // As near, for a place already carried past the edge once.
 Vector2 near2(Vector2 p,Vector2 by,int W){if(world.Sphere)p.x+=Mathf.Round((by.x-p.x)/W)*W;return p;}
 // Painted into a picture whose corner is at column x0, row y0; unit: its pixels to one unit of the screen.
 static void PaintTradeLines(MiniPainter.Ground g,List<TradeLine> lines,Color32[] pixels,int tw,int th,float scale,float rowPixels,float x0,float y0,float unit){
  float share=g.share,tile=scale/unit;var away=new float[tw*th];
  for(int pass=0;pass<3;pass++){bool joined=pass>0,high=pass==2;
   for(int i=0;i<away.Length;i++)away[i]=1e9f;bool any=false;float half=(high?Mathf.Clamp(tile*.3f,2.6f,4.4f):joined?Mathf.Clamp(tile*.24f,1.9f,3.4f):Mathf.Clamp(tile*.15f,1.1f,2.2f))*unit/2,rim=(joined?1f:.6f)*unit,reach=half+rim+1;
   foreach(var l in lines){if(high?!l.anyHigh:l.joined!=joined)continue;foreach(int k in g.wrap?new[]{-1,0,1}:new[]{0}){float side=k*g.W-x0;if((l.right+side)*scale<-reach||(l.left+side)*scale>tw+reach||(l.bottom/share-y0)*rowPixels<-reach||(l.top/share-y0)*rowPixels>th+reach)continue;/* out of this picture */
    for(int i=0;i<l.points.Length;i++){
     if(i==0&&l.points.Length>1||high&&!l.high[i])continue;Vector2 a=l.points[Math.Max(0,i-1)],b=l.points[i];float ax=(a.x+side)*scale,ay=(a.y/share-y0)*rowPixels,bx=(b.x+side)*scale,by=(b.y/share-y0)*rowPixels;
     int px0=Math.Max(0,Mathf.FloorToInt(Mathf.Min(ax,bx)-reach)),px1=Math.Min(tw-1,Mathf.CeilToInt(Mathf.Max(ax,bx)+reach)),py0=Math.Max(0,Mathf.FloorToInt(Mathf.Min(ay,by)-reach)),py1=Math.Min(th-1,Mathf.CeilToInt(Mathf.Max(ay,by)+reach));float dx=bx-ax,dy=by-ay,len=dx*dx+dy*dy;
     for(int py=py0;py<=py1;py++)for(int px=px0;px<=px1;px++){float qx=px+.5f-ax,qy=py+.5f-ay,t=len<=0?0:Mathf.Clamp01((qx*dx+qy*dy)/len),ex=qx-t*dx,ey=qy-t*dy,d=ex*ex+ey*ey;int at=(th-1-py)*tw+px;if(d<away[at]){away[at]=d;any=true;}}}}}
   if(!any)continue;var ink=high?InkHighway:joined?InkTrade:InkRoad;var dark=new Color(.03f,.03f,.05f);
   for(int i=0;i<away.Length;i++){if(away[i]>reach*reach)continue;float d=Mathf.Sqrt(away[i]),outer=Mathf.Clamp01(half+rim-d+.5f)*(joined?.8f:.55f),core=Mathf.Clamp01(half-d+.5f)*(joined?1f:.85f);if(outer<=0)continue;Color c=Color.Lerp(pixels[i],dark,outer);c=Color.Lerp(c,ink,core);c.a=1;pixels[i]=c;}
  }
 }
}
}
