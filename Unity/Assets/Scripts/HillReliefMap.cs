using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // The map's side of the hills (HillRelief.cs works out and paints the land; owner, 17 Dec 2026). One entry for every hill tile that
 // has been drawn: its picture, the height of its ground, and places for buildings and trees on it. What stands on a hill stands
 // on that ground, so founding, growing or losing a town never changes the hill itself.
 // Pictures are painted on worker threads (about 6 ms each), so moving the map never waits for them; until a new one is ready the
 // one before it stays. Nothing here reads land the player has not seen.
 sealed class ReliefShown{public float due,used;public long sig,land;public Texture2D tex;public int px,py;public double scale,want;/* the picture is made for the zoom it is seen at, pixel for pixel; px, py: its corner from the corner of the tile's own ground picture (SandGroundMap.cs), screen pixels */public HillRelief.Ground ground;public float stand;public List<Vector3> town=new List<Vector3>(),trees=new List<Vector3>();public Task<uint[]> job;public long jobSig;public double jobScale;}
 readonly Dictionary<int,ReliefShown> reliefs=new Dictionary<int,ReliefShown>();World reliefWorld;int[] reliefJobs=new int[1];/* paintings under way; each worker counts itself out, so a tile that scrolls off the screen never holds a place. A new array when the pictures are thrown away */float reliefSwept;
 internal int reliefPainted;
 bool ReliefOn{get{return LookOnMap&&LookArt("build-medieval-0")!=null;}}
 void ClearReliefs(){foreach(var e in reliefs.Values)if(e.tex!=null)Destroy(e.tex);reliefs.Clear();roadPixels.Clear();reliefJobs=new int[1];}
 static int ReliefKindOf(string kind){return kind=="hillsnow-"?HillRelief.Snow:kind=="hilldry-"?HillRelief.Dry:kind=="down-"?HillRelief.Downs:HillRelief.Rock;}
 // The country round a dry hill, which gives its ground: 0 sand, 1 savanna, 2 dry steppe, 3 wasteland (PixelArt.DryCover).
 int ReliefDryLand(Tile t)
 {
  int sand=0,sav=0,steppe=0,waste=0;for(int k=0;k<6;k++){int n=IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]));if(n==3)sand++;else if(n==16)sav++;else if(n==20)steppe++;else if(n==10)waste++;}
  int most=Mathf.Max(Mathf.Max(sand,sav),Mathf.Max(steppe,waste));return most==0||most==sand?0:most==sav?1:most==steppe?2:3;
 }
 uint ReliefCover(Tile t,int kind)
 {
  int g=GroundKindOf(t);return g<=0?SandGround.Mean:LandGround.Mean(g);/* only tells one hill's land from another's: the painter takes the ground itself (Site.ground) */
 }
 // The age whose buildings a people's towns have.
 string ReliefAge(int owner){string n=TownFormAge(owner,LookAgeName(owner));return n==""?"medieval":n.Substring(0,n.Length-1);}
 static uint ReliefStreet(string age){return age=="dawn"?0xff94764cu:age=="classic"?0xffbaa074u:age=="medieval"?0xff9a8a6eu:age=="industrial"?0xff7c7268u:0xff74787cu;}
 static int ReliefTownSize(City c){return c.pop<=3?3+c.pop:Mathf.Min(24,4+Mathf.RoundToInt(c.pop*1.6f));}
 static float ReliefWallAt(City c){return c.pop<=3?16:c.pop<=7?21:26;}
 ReliefShown ReliefOf(Tile source,Tile t)
 {
  if(reliefWorld!=world){ClearReliefs();reliefWorld=world;}
  int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;ReliefShown e;if(!reliefs.TryGetValue(cell,out e)){e=new ReliefShown();reliefs[cell]=e;}e.used=now;
  if(e.job!=null&&e.job.IsCompleted&&PaceRoom()){PaceIn(11);if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{ReliefTake(e,e.job.Result,e.jobScale);e.sig=e.jobSig;}e.job=null;PaceOut();}
  if(e.job!=null||!LookDue(cell,e.due))return e;
  if(e.ground!=null&&!PaintersFree()){e.due=0;return e;}/* nobody could paint it now: looked at again when there is */
  PaceIn(12);try{return ReliefLook(source,t,e,cell,now);}finally{PaceOut();}
 }
 ReliefShown ReliefLook(Tile source,Tile t,ReliefShown e,int cell,float now)
 {
  var s=new HillRelief.Site{width=world.Sphere?world.Width:0};long sig=17;
  for(int k=0;k<7;k++)
  {
   var n=k==6?source:world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);int nt=k==6?2:IsoKnownTerrain(n);
   if(nt>=0&&PixelArt.IsWater(nt))s.wet|=1<<k;if(k<6&&(nt==5||nt==17&&PixelArt.VolcanoPainted))s.peak|=1<<k;s.what[k]=nt==2?HillRelief.Hill:nt==17&&!PixelArt.VolcanoPainted?HillRelief.Mountain:HillRelief.None;/* no painted mountain is high ground to a hill (a lone one since 23 Dec 2026, a range since 26 Dec): hills that climbed towards it were drawn over its foot and cut its trees in half *//* a painted volcano stands on level ground: hills slope down to it and do not end in a cut face at its tile (22 Dec 2026; the Depths' magma fields too since 29 Dec) */
   if(s.what[k]!=HillRelief.None){s.col[k]=n.x;s.row[k]=n.y;if(nt==2){s.kind[k]=ReliefKindOf(LookHillKind(n));s.cover[k]=ReliefCover(n,s.kind[k]);}}
   unchecked{sig=sig*31+s.what[k]*8+s.kind[k];sig=sig*1000003+s.cover[k];}
  }
  unchecked{sig=(sig*67+s.wet)*67+s.peak;}
  if(sig!=e.land||e.ground==null){e.land=sig;e.ground=HillRelief.Survey(s);e.stand=e.ground.At(0,7);ReliefPlaces(source,e);}
  bool visible=world.Visible(source.x,source.y);City c;if(viewCities.TryGetValue(cell,out c)&&(c.owner==0||visible)){string age=ReliefAge(c.owner);s.street=ReliefStreet(age);s.townAt=5.2f*Mathf.Sqrt(ReliefTownSize(c))+3;if(c.walls){s.wall=age=="dawn"?1:2;s.wallAt=ReliefWallAt(c);s.townAt=Math.Max(s.townAt,s.wallAt);}}
  else s.farm=t.farm;
  if(s.farm)
  {
   // The very fields the level tiles draw (FieldsOf), laid over the hill by the painter.
   var fe=FieldsOf(source);
   if(fe.site!=null&&fe.site.farm[6])
   {
    // Its own picture of them, and past its edge the picture of the tile the place lies in: a hill leans out over its neighbours.
    var parts=new Lazy<uint[]>[7];int fw=0,fh=0;double fk=FarmFields.OnHills;unchecked{sig=sig*31+fe.shape;}
    for(int k=0;k<7;k++)
    {
     var n=k==6?source:world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);var fn=k==6?fe:n==null?null:FieldsOf(n);if(fn==null||fn.site==null)continue;unchecked{sig=sig*31+fn.shape+k;}
     var fs=new FarmFields.Site{col=fn.site.col,row=fn.site.row,width=fn.site.width,farm=fn.site.farm,road=fn.site.road,room=fn.site.room,bank=fn.site.bank,keep=fn.site.keep,side=fn.site.side,scale=fk};fw=FarmFields.Wide(fs);fh=FarmFields.Tallness(fs);parts[k]=new Lazy<uint[]>(()=>FarmFields.Paint(fs),true);
    }
    s.field=(x,y)=>
    {
     int at=6;double best=HillRelief.Beyond(x,y);if(best>1)for(int k=0;k<6;k++){double d=HillRelief.Beyond(x-SandGround.NearX[k],y-SandGround.NearY[k]);if(d<best){best=d;at=k;}}
     if(parts[at]==null)return 0;if(at<6){x-=SandGround.NearX[at];y-=SandGround.NearY[at];}int ix=(int)Math.Floor((x+FarmFields.Side)*fk),iy=(int)Math.Floor((y+FarmFields.High)*fk);return ix<0||iy<0||ix>=fw||iy>=fh?0u:parts[at].Value[iy*fw+ix];
    };
   }
  }
  int mineSpot=1+LookHash(t.x,t.y,53)%3;/* the place HillSpot stands the mine at */if(t.mine&&e.town.Count>=4){s.mine=true;s.mineX=e.town[mineSpot].x;s.mineY=e.town[mineSpot].y;}
  // The ground it stands on, exactly as DrawSand paints it.
  double scale=e.want>0?e.want:2;int[] lands;GroundLook(source,GroundKindOf(source),out lands);var gs=new SandGround.Site{skin=PixelArt.Skin,kind=Math.Max(0,GroundKindOf(source)),col=source.x,row=source.y,width=world.Sphere?world.Width:0,scale=scale,lands=lands};s.ground=(x,y,tx,ty)=>SandGround.At(gs,x,y,tx,ty);
  if(e.tex==null&&!PaintersFree())return e;
  // Its own road, and those of the tiles round it: a hill leans out over its neighbours, and had painted their roads out there (29 Dec 2026).
  bool road=false;var ways=new Texture2D[7];for(int k=0;k<7;k++){var n=k==6?source:world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(n==null||!n.seen)continue;ways[k]=TileRoad(n,k==6?t:world.KnownTile(n));if(ways[k]!=null)road=true;}
  unchecked{sig=sig*31+s.street;sig=sig*31+(long)(s.townAt*10);sig=sig*31+s.wall;sig=sig*31+(long)s.wallAt;sig=sig*31+(s.farm?1:0);sig=sig*31+(s.mine?1:0);sig=sig*31+gs.skin;sig=sig*31+gs.kind;sig=sig*31+(long)(scale*1000);if(lands!=null)foreach(int k in lands)sig=sig*31+k;foreach(var way in ways)sig=sig*31+(way==null?0:way.GetInstanceID());}
  if(sig==e.sig&&e.tex!=null){e.due=now;return e;}
  if(!PaintersFree()){e.due=0;return e;}
  if(road)
  {
   var px=new uint[7][];var rw=new int[7];var rh=new int[7];for(int k=0;k<7;k++)if(ways[k]!=null){px[k]=RoadPixels(ways[k]);rw[k]=ways[k].width;rh[k]=ways[k].height;}
   Func<int,double,double,uint> on=(k,x,y)=>{if(px[k]==null)return 0;int ix=(int)Math.Floor((x+32)/64*rw[k]),iy=(int)Math.Floor((y+20)/40*rh[k]);return ix<0||iy<0||ix>=rw[k]||iy>=rh[k]?0u:px[k][iy*rw[k]+ix];};
   s.road=(x,y)=>{if(HillRelief.Beyond(x,y)<.97)return on(6,x,y);uint q=on(6,x,y);for(int k=0;k<6&&(q>>24)==0;k++)q=on(k,x-SandGround.NearX[k],y-SandGround.NearY[k]);return q;};
  }
  var count=reliefJobs;System.Threading.Interlocked.Increment(ref count[0]);e.jobSig=sig;e.jobScale=scale;e.job=PaintAside(()=>{try{return ReliefFit(HillRelief.Paint(s),scale);}finally{System.Threading.Interlocked.Decrement(ref count[0]);}});
  if(now-reliefSwept>5&&reliefs.Count>900){reliefSwept=now;var old=new List<int>();foreach(var p in reliefs)if(now-p.Value.used>8&&p.Value.job==null)old.Add(p.Key);foreach(int k in old){if(reliefs[k].tex!=null)Destroy(reliefs[k].tex);reliefs.Remove(k);}}
  return e;
 }
 // A road picture's pixels, read back once: hills side by side share the same few.
 readonly Dictionary<Texture2D,uint[]> roadPixels=new Dictionary<Texture2D,uint[]>();
 uint[] RoadPixels(Texture2D road){uint[] px;if(roadPixels.TryGetValue(road,out px))return px;if(roadPixels.Count>=256)roadPixels.Clear();return roadPixels[road]=ReadArtPixels(road);}
 // The painter's picture at the screen's own pixels: each takes the painted point it lies on, as the level ground does (SandGround.Snap), never a
 // mean of several, so the two are equally sharp and run on into each other. Its corner lies a whole number of pixels from the ground picture's.
 static int ReliefX0(double scale){return (int)Math.Floor((FarmFields.Side-HillRelief.Left)*scale);}
 static int ReliefY0(double scale){return (int)Math.Floor((FarmFields.High-HillRelief.Top)*scale);}
 static int ReliefWide(double scale){return (int)Math.Ceiling(HillRelief.W/(double)HillRelief.Fine*scale)+2;}
 static uint[] ReliefFit(uint[] px,double scale)
 {
  int w=ReliefWide(scale),h=(int)Math.Ceiling(HillRelief.H/(double)HillRelief.Fine*scale)+2,x0=ReliefX0(scale),y0=ReliefY0(scale);var o=new uint[w*h];
  for(int j=0;j<h;j++){int r=(int)Math.Floor(((y0+j+.5)/scale-FarmFields.High+HillRelief.Top)*HillRelief.Fine);if(r<0||r>=HillRelief.H)continue;
   for(int i=0;i<w;i++){int c=(int)Math.Floor(((x0+i+.5)/scale-FarmFields.Side+HillRelief.Left)*HillRelief.Fine);if(c>=0&&c<HillRelief.W)o[j*w+i]=px[r*HillRelief.W+c];}}
  return o;
 }
 // A finished picture, trimmed to what is painted.
 void ReliefTake(ReliefShown e,uint[] px,double scale)
 {
  int W=ReliefWide(scale),H=px.Length/W,x0=W,y0=H,x1=-1,y1=-1;for(int y=0;y<H;y++)for(int x=0;x<W;x++)if((px[y*W+x]>>24)!=0){if(x<x0)x0=x;if(x>x1)x1=x;if(y<y0)y0=y;if(y>y1)y1=y;}
  if(e.tex!=null){Destroy(e.tex);e.tex=null;}if(x1<0)return;
  var cv=new PixelCanvas(x1-x0+1,y1-y0+1);for(int y=0;y<cv.h;y++)Array.Copy(px,(y0+y)*W+x0,cv.p,y*cv.w,cv.w);e.tex=PixelTexture(cv);e.scale=scale;e.px=ReliefX0(scale)+x0;e.py=ReliefY0(scale)+y0;reliefPainted++;
 }
 // Places for buildings, the summit first and then outwards round it, and for trees, spread over the whole hill; none on a crag.
 // Each is x, y from the tile's middle and the height of the ground there, in design pixels.
 void ReliefPlaces(Tile source,ReliefShown e)
 {
  e.town.Clear();e.trees.Clear();var g=e.ground;int h=LookHash(source.x,source.y,211);float turn=(h%628)/100f,cx=g.SummitX*.5f,cy=g.SummitY*.5f;
  e.town.Add(new Vector3(g.SummitX,g.SummitY+1,g.At(g.SummitX,g.SummitY+2)));
  for(int pass=0;pass<2;pass++)for(int i=1;i<46;i++)
  {
   float r=5.3f*Mathf.Sqrt(i),a=turn+i*2.39996f,x=cx+r*Mathf.Cos(a),y=cy+r*Mathf.Sin(a)/1.6f;if(!ReliefInside(x,y,26))continue;float sx=x-g.SummitX,sy=(y-g.SummitY)*1.6f;if(sx*sx+sy*sy<72)continue;
   bool steep=ReliefSteep(g,x,y)>.95f;if(steep!=(pass==1))continue;e.town.Add(new Vector3(x,y,g.At(x,y+1.2f)));
  }
  for(int i=0;i<15;i++){float r=7.6f*Mathf.Sqrt(i+.6f),a=turn+1+i*2.39996f,x=r*Mathf.Cos(a),y=r*Mathf.Sin(a)/1.6f;if(ReliefInside(x,y,30)&&ReliefSteep(g,x,y)<1.05f)e.trees.Add(new Vector3(x,y,g.At(x,y)));}
 }
 static bool ReliefInside(float x,float y,float reach){y*=1.6f;return Mathf.Abs(x)<=reach&&Mathf.Abs(x*.5f+y*.866f)<=reach&&Mathf.Abs(x*.5f-y*.866f)<=reach;}
 static float ReliefSteep(HillRelief.Ground g,float x,float y){float dx=(g.At(x+1.5f,y)-g.At(x-1.5f,y))/3,dy=(g.At(x,y+1)-g.At(x,y-1))/3.2f;return Mathf.Sqrt(dx*dx+dy*dy);}
 // How high things stand that are put in the middle of a hill tile (a mine, a resource's marker, a colony), in design pixels.
 float ReliefStand(Tile source,Tile t){return ReliefOf(source,t).stand;}
 // While a row's scenery is gathered: the hill tile's own share of the land, behind everything else of its row.
 void ReliefPiece(Tile source,Tile t,float sx,float gy,float s)
 {
  var ground=TileRect(sx,gy,s);Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max),mid=(a+b)/2;double scale=Math.Round((b.x-a.x)/64.0*1000)/1000;/* as DrawSand has them */
  int cell=source.y*world.Width+source.x;ReliefShown was;if(reliefs.TryGetValue(cell,out was)&&reliefWorld==world&&Math.Abs(was.want-scale)>.0005){was.want=scale;was.due=0;}
  var e=ReliefOf(source,t);if(e.want<=0)e.want=scale;if(e.tex==null)return;
  float k=(float)(scale/e.scale),x=Mathf.Round(mid.x-(float)(FarmFields.Side*scale))+e.px*k,y=Mathf.Round(mid.y-(float)(FarmFields.High*scale))+e.py*k;Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+e.tex.width*k,y+e.tex.height*k));
  lookPieces.Add(new LookPiece{r=Rect.MinMaxRect(p.x,p.y,q.x,q.y),tex=e.tex,feet=gy-90*s,ink=GUI.color});
 }
 // What grows or is farmed on a hill, standing on its ground: the woods' own trees, or a farmhouse above its terraces.
 void LookHill(Tile source,Tile t,float sx,float gy,float s)
 {
  string kind=LookHillKind(t);LookStyle(kind);var e=ReliefOf(source,t);if(e.tex==null)return;
  if(t.farm){if(e.town.Count>3){string age=BuildHead(t.owner>=0?t.owner:0);var at=e.town[1+LookHash(t.x,t.y,37)%3];var art=Dressed(age+LookHash(t.x,t.y,38)%4,t.owner);if(art!=null)LookPut(art,sx+at.x*s,gy+at.y*s,13*s,.02f,at.z*s);}return;}
  int woods=KnownHillWoods(source);if(woods==0)return;
  bool jungle=woods==2,snow=kind=="hillsnow-";LookStyle(snow?"hillsnowwood-":jungle?"hilljungle-":kind=="down-"?"downwood-":kind=="hilldry-"?"hilldrywood-":"hillwood-");
  string[] set=snow?LookSnowy:jungle?LookJungle:LookWoodSet(1,t.x,t.y);int most=s>=1?11:s>=.75f?8:6;
  for(int i=0;i<e.trees.Count&&i<most;i++)
  {
   int h=LookHash(t.x*16+i,t.y,39);if(t.road&&h%3==0)continue;var at=e.trees[i];string name=set[(h>>4)%set.Length];float w=(LookSmallClump(name)?15f:21f)*(.85f+((h>>12)%30)/100f)*(most==11?1f:most==8?1.12f:1.25f);
   LookPut(LookArt(name),sx+at.x*s,gy+at.y*s,w*s,.05f,at.z*s);
  }
 }
 // A town on a hill: separate buildings, each standing on the ground where it is, the great one on the summit and more down the
 // slopes as the town grows, the steep faces left bare. A wall is painted with the land, round as much of the town as it holds.
 internal int reliefTownDrawn;readonly List<LookPiece> reliefHouses=new List<LookPiece>();
 void DrawHillTown(City c,Tile source,Tile t,float sx,float gy,float s)
 {
  var e=ReliefOf(source,t);if(e.ground==null)return;string age=BuildHead(c.owner);var first=LookArt(age+"0");if(first==null||LookArt(age+"1")==null||LookArt(age+"2")==null||LookArt(age+"3")==null)return;
  // Zoomed out, fewer and larger houses over the same ground: at their true number each was a smudge some fifteen pixels wide.
  bool few=s<1.4f;float unit=(s<=.5f?18f:s<=.75f?17f:s<1.4f?15.6f:12.8f)/Mathf.Max(1,(first.width+LookArt(age+"1").width+LookArt(age+"2").width+LookArt(age+"3").width)/4f);
  int size=ReliefTownSize(c),put=0;float cx=e.ground.SummitX*.5f,cy=e.ground.SummitY*.5f,wall=c.walls?ReliefWallAt(c):0;reliefHouses.Clear();
  for(int i=0;i<e.town.Count&&put<size;i++)
  {
   var at=e.town[i];float dx=at.x-cx,dy=(at.y-cy)*1.6f,d=Mathf.Sqrt(dx*dx+dy*dy);if(i>0&&wall>0&&d>wall-5&&(dy>-4||d<wall+6))continue;// clear of the wall, and none before its front to hide it
   int h=LookHash(source.x*32+i,source.y,57),kind=i==0?(c.pop<=3?5:c.pop<=7?6:7):c.pop>7&&put==3?6:c.pop>7&&put==7||c.pop>3&&put==4?5:put%5==2&&c.pop>3?4:h%4;
   var art=Dressed(age+HouseKind(c.owner,kind,c.pop),c.owner);if(art==null)continue;put++;if(few&&put>4&&put%4==2)continue;float w=art.width*unit*(kind==7?1.08f:kind>=5?.92f:.94f+(h>>6)%3*.05f),high=w*art.height/art.width,fx=sx+at.x*s,fy=gy+(at.y-at.z)*s;
   reliefHouses.Add(new LookPiece{r=new Rect(fx-w*s/2,fy-high*s+w*s*.16f,w*s,high*s),tex=art,feet=at.y});
  }
  reliefHouses.Sort(LookByFeet);var keep=GUI.color;
  foreach(var p in reliefHouses){GUI.color=new Color(0,0,0,.42f*keep.a);GUI.DrawTexture(new Rect(p.r.x+p.r.width*.06f,p.r.yMax-p.r.width*.44f,p.r.width*1.12f,p.r.width*.5f),IsoPicture(4,8,0));GUI.color=keep;DrawSharp(p.r,p.tex);}
  lookSprites+=reliefHouses.Count;reliefTownDrawn+=reliefHouses.Count;
 }
}}
