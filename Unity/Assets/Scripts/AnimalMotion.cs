using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// Every blow a wild animal strikes, for the screen to animate (owner request, 2 Dec 2026): animal id and the tile it struck. Not saved.
public partial class World {
 [System.NonSerialized] public List<int[]> animalStrikeLog;
 void LogAnimalStrike(Animal a,int x,int y){if(a==null)return;if(animalStrikeLog==null)animalStrikeLog=new List<int[]>();if(animalStrikeLog.Count<400)animalStrikeLog.Add(new[]{a.id,x,y});}
}
// Wild animals drawn and animated as the civilisations' units are (owner request, 2 Dec 2026: "redraw and animate them in the same
// style as the civ units"). Each animal's picture (Sprites/animal-K, made in SpriteCook with the Warrior, the raider and the Horseman
// as the style) is finished at load exactly as a unit picture is (PixelArt.UnitSprite: contrast, rim light, outline; SoftTexture)
// and drawn in the unit's box, feet on its floor, a little larger for the big grazers (AnimalScale). Two clips, also SpriteCook,
// in Resources/Visuals/Animals: animal-K-walk-00..05, played while the animal glides from tile to tile, and animal-K-attack-00..07,
// played with a lunge toward the tile it struck (World.animalStrikeLog). Each clip is matched to the standing picture's size and
// footing as the units' clips are (MatchStill). Animals face the way they last walked or struck. Drawing only; the rules are
// unchanged. With the clips missing an animal slides its standing picture; with no picture it is drawn by the pixel-art generator.
public partial class RealmGame {
 public const int AnimalKinds=33,HomeAnimalKinds=13,AnimalAttackFrames=8;
 // Size against a unit's box: the hunters about a man's length, the mammoth and the rhinoceros clearly bigger.
 static readonly float[] AnimalScale={1.0f,1.0f,1.02f,.92f,1.02f,1.2f,1.08f,.9f,1.0f,1.0f,1.08f,1.1f,1.0f, .62f,.98f,.92f,.86f,1.0f,.95f,.96f, 1.0f,1.14f,.92f,1.06f,.94f,.9f,.7f,1.0f, 1.0f,1.02f,1.04f,.94f,1.24f};
 readonly Texture2D[] animalStills=new Texture2D[AnimalKinds];
 readonly bool[] animalStillTried=new bool[AnimalKinds],animalStillMade=new bool[AnimalKinds];
 readonly float[] animalTopRow=new float[AnimalKinds];
 readonly Texture2D[][] animalWalk=new Texture2D[AnimalKinds][],animalAttack=new Texture2D[AnimalKinds][];
 readonly bool[] animalWalkTried=new bool[AnimalKinds],animalAttackTried=new bool[AnimalKinds];
 readonly HashSet<int> animalFacingLeft=new HashSet<int>();
 readonly Dictionary<int,Strike> animalStrikes=new Dictionary<int,Strike>();
 World animalStrikeWorld;
 // The standing picture, finished like a unit's. Null when the animal has no painted picture.
 Texture2D AnimalStill(int kind){
  if(kind<0||kind>=AnimalKinds)return null;var t=animalStills[kind];if(t!=null)return t;
  if(animalStillTried[kind]&&!animalStillMade[kind])return null;// never had one; a made one that was released is made again
  animalStillTried[kind]=true;animalStillMade[kind]=false;var raw=SpriteSlot("animal-"+kind);if(raw==null)return null;
  try{var cv=PixelArt.UnitSprite(ReadArtPixels(raw),raw.width,raw.height,128);t=SoftTexture(cv);themeTextures.Add(t);
   int x0,y0,x1,y1;animalTopRow[kind]=Box(cv.p,128,128,out x0,out y0,out x1,out y1)?y0/128f:.4f;}
  catch(System.Exception){t=raw;animalTopRow[kind]=.4f;}
  animalStills[kind]=t;animalStillMade[kind]=true;return t;
 }
 Texture2D[] AnimalClip(int kind,bool attack){
  if(kind<0||kind>=AnimalKinds)return null;var store=attack?animalAttack:animalWalk;var tried=attack?animalAttackTried:animalWalkTried;
  var set=store[kind];if(set!=null){foreach(var f in set)if(f==null){set=null;store[kind]=null;tried[kind]=false;break;}if(set!=null)return set;}
  if(tried[kind])return null;tried[kind]=true;var still=SpriteSlot("animal-"+kind);if(still==null)return null;
  int count=attack?AnimalAttackFrames:WalkFrameCount;var raw=new List<Texture2D>();
  for(int f=0;f<count;f++){var t=Resources.Load<Texture2D>("Visuals/Animals/animal-"+kind+"-"+(attack?"attack":"walk")+"-"+f.ToString("00"));if(t==null)break;raw.Add(t);}
  if(raw.Count<count){foreach(var r in raw)Resources.UnloadAsset(r);return null;}
  set=MatchStill(still,raw);foreach(var t in set)if(t==null)return null;
  for(int f=0;f<raw.Count;f++)if(set[f]!=raw[f])Resources.UnloadAsset(raw[f]);
  store[kind]=set;return set;
 }
 Texture2D AnimalWalkFrame(int kind,float walk){var set=AnimalClip(kind,false);return set==null?AnimalStill(kind):set[(int)(walk*WalkFramesPerTile)%set.Length];}
 // Called once per repaint with the glides: new blows start clips. A blow waits for the animal's walk to it to finish.
 void UpdateAnimalStrikes(float dt){
  if(world==null)return;
  if(animalStrikeWorld!=world){animalStrikes.Clear();animalFacingLeft.Clear();animalStrikeWorld=world;if(world.animalStrikeLog!=null)world.animalStrikeLog.Clear();return;}
  if(world.animalStrikeLog!=null&&world.animalStrikeLog.Count>0){
   if(world.animals!=null)foreach(var s in world.animalStrikeLog){var a=world.animals.Find(b=>b.id==s[0]);if(a==null||a.hp<=0)continue;
    if(!(world.Visible(a.x,a.y)||world.Visible(s[1],s[2])))continue;
    animalStrikes[a.id]=new Strike{from=new Vector2Int(a.x,a.y),target=new Vector2Int(s[1],s[2])};}
   world.animalStrikeLog.Clear();}
  if(animalStrikes.Count==0)return;List<int> done=null;
  foreach(var kv in animalStrikes){if(AnimalGliding(kv.Key))continue;kv.Value.t+=dt/StrikeSeconds;if(kv.Value.t>=1)(done=done??new List<int>()).Add(kv.Key);}
  if(done!=null)foreach(int k in done)animalStrikes.Remove(k);
 }
 // Draws an animal standing (or striking) with its feet at the tile's ground point; false when it has no painted picture.
 // top is where its health bar goes.
 static float AnimalSize(int kind,float s){return 64*s*AnimalScale[kind]*FigureSize.At(FigureSize.Animal(AnimalScale[kind]),64*s);}
 bool DrawAnimalStanding(Animal a,float sx,float gy,float s,out float top){
  top=gy;var still=AnimalStill(a.kind);if(still==null)return false;var feet=new Vector2(sx,gy+4*s);var pose=still;Strike st;
  float size=AnimalSize(a.kind,s);
  if(animalStrikes.TryGetValue(a.id,out st)){var set=AnimalClip(a.kind,true);if(set!=null)pose=set[Mathf.Min(set.Length-1,(int)(st.t*set.Length))];
   Vector2 dir;float len;if(StrikeVector(st,out dir,out len)){if(dir.x<-.05f)animalFacingLeft.Add(a.id);else if(dir.x>.05f)animalFacingLeft.Remove(a.id);feet+=dir*Mathf.Sin(Mathf.Clamp01(st.t)*Mathf.PI)*Mathf.Min(len*.3f,size*.32f);}}
  top=DrawAnimalFigure(a,feet,size,pose);return true;
 }
 // While gliding: the walk, facing the way it goes.
 bool DrawAnimalWalking(Animal a,Glide g,Vector2 at,float tw,float s){
  if(AnimalStill(a.kind)==null)return false;
  if(g.path.Count>=2){float dx=TileScreen(g.path[1].x,g.path[1].y,tw).x-TileScreen(g.path[0].x,g.path[0].y,tw).x;if(dx<-1&&Mathf.Abs(dx)<tw*3)animalFacingLeft.Add(a.id);else if(dx>1&&Mathf.Abs(dx)<tw*3)animalFacingLeft.Remove(a.id);}
  DrawAnimalFigure(a,new Vector2(at.x,at.y+4*s),AnimalSize(a.kind,s),AnimalWalkFrame(a.kind,g.walk));return true;
 }
 // As a unit is drawn: the picture's box with its feet on the floor, mirrored when facing left. Returns the figure's top.
 float DrawAnimalFigure(Animal a,Vector2 feet,float size,Texture2D pic){
  var at=new Rect(feet.x-size/2,feet.y-size*62f/64f,size,size);
  if(pic!=null){if(animalFacingLeft.Contains(a.id))GUI.DrawTextureWithTexCoords(at,pic,new Rect(1,0,-1,1));else GUI.DrawTexture(at,pic,ScaleMode.StretchToFill,true);}
  return at.y+animalTopRow[a.kind]*size;
 }
 // For the checks: the clips and the standing picture of every kind load and are matched.
 public bool AnimalArtComplete(int kind,out string why){
  why="";if(AnimalStill(kind)==null){why="no standing picture";return false;}
  var w=AnimalClip(kind,false);if(w==null||w.Length!=WalkFrameCount){why="no walk";return false;}
  var k=AnimalClip(kind,true);if(k==null||k.Length!=AnimalAttackFrames){why="no attack";return false;}return true;
 }
}
}
