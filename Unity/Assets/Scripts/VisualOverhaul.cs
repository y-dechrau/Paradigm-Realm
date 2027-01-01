using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
 public partial class RealmGame {
  readonly Dictionary<string,Texture2D> visualArt=new Dictionary<string,Texture2D>();
  readonly List<Texture2D> themeTextures=new List<Texture2D>();
  GUISkin visualSkin; bool artGallery; int galleryIndex,loadedGallery=-1; string[] galleryNames; Texture2D galleryImage;
  // Dark navy and gold theme (owner's mockup, 30 Oct 2026): deep navy panels framed in gold, cream text, teal for progress
  // and the active button.
  static readonly Color UiBackground=new Color(.04f,.065f,.11f),UiPanel=new Color(.065f,.1f,.165f,.95f),UiPanelEdge=new Color(.72f,.58f,.32f),
   UiButton=new Color(.11f,.165f,.25f),UiButtonHover=new Color(.16f,.24f,.35f),UiButtonActive=new Color(.1f,.4f,.46f),UiAccent=new Color(.27f,.78f,.82f),
   UiText=new Color(.94f,.9f,.8f),UiLabelBack=new Color(.065f,.1f,.165f,.93f),UiDim=new Color(0,0,0,.55f),UiTrough=new Color(.03f,.05f,.09f),
   UiGold=new Color(.86f,.7f,.39f),UiMuted=new Color(.66f,.68f,.7f);
  // Processed copies of the supplied unit pictures (the files themselves are untouched); null falls back to the original.
  Texture2D[] unitSprites;
  // Leader portraits (Resources/Leaders, scaled copies of the owner's leader art). An age-specific picture
  // "leader-NN-eE" (E = 0 Dawn ... 5 Dimensional), dressed for that age, is used when it exists; otherwise "leader-NN".
  readonly Dictionary<int,Texture2D> portraits=new Dictionary<int,Texture2D>();
  Texture2D Portrait(int i,int era=-1){
   if(i<0||i>=CivilisationCatalog.PortraitCount)return null;Texture2D t;
   // An age without its own picture borrows the nearest earlier one in its group (owner request, 31 Oct): Dawn and
   // Classical share the ancient look (e0), Industrial onwards the modern look (e3); the Medieval Age uses the base portrait.
   // A First People has a picture of its own for every age (30 Dec 2026); one that is missing borrows the age before it.
   if(era>0&&FirstPeoples.Is(i)){for(int e=Mathf.Min(era,5);e>0;e--){int key=1000+i*10+e;if(!portraits.TryGetValue(key,out t)){t=Crisp(LooseLook("leader-"+i+"-e"+e)??Resources.Load<Texture2D>("Look/leader-"+i+"-e"+e));portraits[key]=t;}if(t!=null)return t;}}
   else if(era>=0&&!FirstPeoples.Is(i)){for(int e=era;e>=(era>=3?3:era==2?2:0);e--){int key=1000+i*10+e;if(!portraits.TryGetValue(key,out t)){t=Crisp(Resources.Load<Texture2D>("Leaders/leader-"+i.ToString("00")+"-e"+e));portraits[key]=t;}if(t!=null)return t;}}
   if(!portraits.TryGetValue(i,out t)){t=Crisp(Resources.Load<Texture2D>("Leaders/leader-"+i.ToString("00")));
    // Real civilisations (portraits 17-28) use a generated placeholder until their painted portrait is supplied.
    if(t==null&&FirstPeoples.Is(i)){t=Crisp(LooseLook("leader-"+i)??Resources.Load<Texture2D>("Look/leader-"+i));portraits[i]=t;return t;}/* loose files; without its picture a First People is not offered */if(t==null&&i>=SealedPeoples.First&&i<FantasyKingdoms.First)t=Crisp(PixelTexture(PixelArt.PeoplePortrait(SealedPeoples.Of(i))));
    else if(t==null&&i>=CivilisationCatalog.FirstNative)t=Crisp(PixelTexture(PixelArt.NativePortrait(i-CivilisationCatalog.FirstNative)));
    else if(t==null&&i>=17)t=Crisp(PixelTexture(PixelArt.LeaderPlaceholder(i-17)));portraits[i]=t;}return t;
  }
  // Pixel-art portraits stay sharp when enlarged (owner request): each is doubled pixel for pixel (point sampling) into a
  // 600 x 800 copy with mipmaps, which is then drawn with smooth filtering. Edges stay crisp at any size on screen and
  // small cards shrink it cleanly. The loaded picture itself is left as it is.
  Texture2D Crisp(Texture2D src){
   if(src==null)return null;int w=src.width*2,h=src.height*2;var was=src.filterMode;src.filterMode=FilterMode.Point;
   var rt=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);var previous=RenderTexture.active;Graphics.Blit(src,rt);RenderTexture.active=rt;
   var big=new Texture2D(w,h,TextureFormat.RGBA32,true);big.ReadPixels(new Rect(0,0,w,h),0,0);big.Apply(true);RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);src.filterMode=was;
   big.filterMode=FilterMode.Trilinear;big.wrapMode=TextureWrapMode.Clamp;return big;
  }
  // The portraits are 3:4 pictures, but Unity imports them padded to power-of-two sizes (300 x 400 arrives as 256 x 512), so
  // their texture size cannot be trusted for shape. Every portrait is drawn at 3:4: crop fills the box keeping the top (the
  // face), otherwise the whole picture is fitted inside the box.
  const float PortraitAspect=300f/400f;
  void DrawPortrait(Rect r,Texture2D tex,bool crop=true){
   if(tex==null)return;float ra=r.width/r.height;
   if(!crop){var fit=ra>PortraitAspect?new Rect(r.center.x-r.height*PortraitAspect/2,r.y,r.height*PortraitAspect,r.height):new Rect(r.x,r.center.y-r.width/PortraitAspect/2,r.width,r.width/PortraitAspect);GUI.DrawTexture(fit,tex,ScaleMode.StretchToFill,true);return;}
   if(ra>PortraitAspect){float vh=PortraitAspect/ra;GUI.DrawTextureWithTexCoords(r,tex,new Rect(0,1-vh,1,vh));}
   else{float uw=ra/PortraitAspect;GUI.DrawTextureWithTexCoords(r,tex,new Rect((1-uw)/2,0,uw,1));}
  }
  // Civilisations waiting for portrait art join the game as soon as their picture is in Resources/Leaders.
  void EnableCivilisationsWithArt(){for(int i=0;i<CivilisationCatalog.Count;i++)if(CivilisationCatalog.AwaitingArt[i]&&Portrait(CivilisationCatalog.Portraits[i])!=null){CivilisationCatalog.Enabled[i]=true;CivilisationCatalog.AwaitingArt[i]=false;}}
  Texture2D Art(string name){Texture2D t;if(!visualArt.TryGetValue(name,out t)){string fresh;t=NewStills.TryGetValue(name,out fresh)?NewUnitPicture(fresh):name==DawnWorker?NewUnitPicture(name):null;/* NewUnits.cs */if(t==null)t=Resources.Load<Texture2D>("Visuals/"+name);if(t==null&&name.StartsWith("unit-")&&name.Length==7)t=LooseUnit(name);if(t==null&&name=="title-earth")t=LooseLook(name);/* the opening picture of 22 Dec 2026, loose beside the Look pictures until an editor build */visualArt[name]=t;}return t;}
  // Pictures added while the editor could not build (21 Dec 2026) are read from ParadigmRealm_Data\Units beside the game.
  static Texture2D LooseUnit(string name){try{string file=System.IO.Path.Combine(Application.dataPath,"Units",name+".png");if(!System.IO.File.Exists(file))return null;var t=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!t.LoadImage(System.IO.File.ReadAllBytes(file),false)){UnityEngine.Object.Destroy(t);return null;}t.name=name;return t;}catch(Exception){return null;}}
  void LoadVisualArt(){
   unitSprites=new Texture2D[people.Length];
   for(int i=0;i<people.Length;i++){var t=Art("unit-"+i.ToString("00"));if(t!=null){Destroy(people[i]);people[i]=t;}
    // Supplied art keeps its full 128 x 128 detail now, rather than being halved.
    try{unitSprites[i]=SoftTexture(PixelArt.UnitSprite(ReadArtPixels(people[i]),people[i].width,people[i].height,people[i].width>=96?128:64));}catch(Exception){unitSprites[i]=null;}}
   // Vessels are drawn by the pixel-art generator (no supplied art); the same picture serves the build list.
   for(int i=World.BoatUnit;i<=World.WarGalleyUnit&&i<people.Length;i++){if(Art("unit-"+i.ToString("00"))!=null)continue;unitSprites[i]=SoftTexture(PixelArt.Scale2x(PixelArt.ShipSprite(i-World.BoatUnit)));people[i]=unitSprites[i];}
   foreach(int ship in new[]{World.IroncladUnit,World.BattleshipUnit})if(ship<people.Length&&Art("unit-"+ship)==null){unitSprites[ship]=SoftTexture(PixelArt.Scale2x(PixelArt.ShipSprite(2)));people[ship]=unitSprites[ship];}
   if(World.FrigateUnit<people.Length&&Art("unit-23")==null){unitSprites[World.FrigateUnit]=SoftTexture(PixelArt.Scale2x(PixelArt.ShipSprite(2)));people[World.FrigateUnit]=unitSprites[World.FrigateUnit];}
   LoadGuardSprites();
   if(World.PriestUnit<people.Length&&Art("unit-15")==null){unitSprites[World.PriestUnit]=SoftTexture(PixelArt.Scale2x(PixelArt.PriestSprite()));people[World.PriestUnit]=unitSprites[World.PriestUnit];}
   EnableCivilisationsWithArt();
   var city=Art("city-0-0");if(city!=null){Destroy(cityTexture);cityTexture=city;}
   var names=Resources.Load<TextAsset>("Visuals/gallery-names");galleryNames=names==null?new string[0]:names.text.Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries);
  }
  // Copies a texture's pixels through the GPU, so the supplied art needs no Read/Write import setting and stays unchanged.
  // Returns top-down 0xAARRGGBB, the layout PixelArt uses.
  uint[] ReadArtPixels(Texture2D src){
   var rt=RenderTexture.GetTemporary(src.width,src.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
   var previous=RenderTexture.active;Graphics.Blit(src,rt);RenderTexture.active=rt;
   var copy=new Texture2D(src.width,src.height,TextureFormat.RGBA32,false);copy.ReadPixels(new Rect(0,0,src.width,src.height),0,0);copy.Apply();
   RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);
   var px=copy.GetPixels32();Destroy(copy);var result=new uint[src.width*src.height];
   for(int y=0;y<src.height;y++)for(int x=0;x<src.width;x++){var c=px[(src.height-1-y)*src.width+x];result[y*src.width+x]=((uint)c.a<<24)|((uint)c.r<<16)|((uint)c.g<<8)|c.b;}
   return result;
  }
  // 16 x 16 nine-slice panel: slightly rounded corners, a 1 px gold edge with a dark line just inside it (the framed look of
  // the mockup) and, for buttons, a gentle top-to-bottom sheen.
  Texture2D PanelTexture(Color centre,Color edge,bool shine=false){
   var t=new Texture2D(16,16,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
   for(int y=0;y<16;y++)for(int x=0;x<16;x++){
    float cx=x<3?2.5f-x:x>12?x-12.5f:0,cy=y<3?2.5f-y:y>12?y-12.5f:0,d=Mathf.Sqrt(cx*cx+cy*cy);
    Color c;if(d>2.9f)c=Color.clear;else if(d>1.9f||(cx==0&&(y==0||y==15))||(cy==0&&(x==0||x==15)))c=edge;
    else if(d>.9f||(cx==0&&(y==1||y==14))||(cy==0&&(x==1||x==14)))c=new Color(centre.r*.45f,centre.g*.45f,centre.b*.45f,1);
    else{c=centre;if(shine)c=Color.Lerp(centre*.85f,Color.Lerp(centre,Color.white,.12f),y/15f);c.a=centre.a;}
    t.SetPixel(x,y,c);}
   t.Apply();themeTextures.Add(t);return t;
  }
  void ApplyVisualSkin(){
   if(visualSkin==null){
    visualSkin=Instantiate(GUI.skin);
    var panel=PanelTexture(UiPanel,UiPanelEdge);
    var normal=PanelTexture(UiButton,UiPanelEdge,true);
    var hover=PanelTexture(UiButtonHover,UiGold,true);
    var active=PanelTexture(UiButtonActive,UiAccent,true);
    visualSkin.box.normal.background=panel;visualSkin.box.border=new RectOffset(5,5,5,5);visualSkin.box.normal.textColor=UiText;
    // Painted gold-cornered frame (Resources/UI/panel, owner request 8 Nov 2026) for every panel when present.
    {var framed=UiTex("panel");if(framed!=null){framed.wrapMode=TextureWrapMode.Clamp;visualSkin.box.normal.background=framed;visualSkin.box.border=new RectOffset(12,12,12,12);}}
    // From 4 Dec 2026 the game's one border, cut from Military > Forces (frame-panel, RealmFrame.cs), replaces it.
    {var framed=UiTex("frame-panel");if(framed!=null){framed.wrapMode=TextureWrapMode.Clamp;framed.filterMode=FilterMode.Bilinear;visualSkin.box.normal.background=framed;visualSkin.box.border=new RectOffset(RealmFrameBorder,RealmFrameBorder,RealmFrameBorder,RealmFrameBorder);}}
    foreach(var s in new[]{visualSkin.button,visualSkin.textField,visualSkin.textArea}){
     s.normal.background=normal;s.hover.background=hover;s.active.background=active;s.focused.background=hover;
     s.onNormal.background=active;s.onHover.background=hover;s.onActive.background=active;
     s.border=new RectOffset(5,5,5,5);s.fontSize=14;
     foreach(var state in new[]{s.normal,s.hover,s.active,s.focused,s.onNormal,s.onHover,s.onActive})state.textColor=UiText;
    }
    foreach(var s in new[]{visualSkin.label,visualSkin.toggle})foreach(var state in new[]{s.normal,s.hover,s.active,s.onNormal,s.onHover,s.onActive})state.textColor=UiText;
    // Scrollbars and sliders: pale troughs with rounded blue-grey thumbs instead of Unity's default dark ones.
    var trough=PanelTexture(UiTrough,UiTrough);var thumb=PanelTexture(new Color(.2f,.27f,.38f),new Color(.45f,.37f,.22f));var thumbHover=PanelTexture(new Color(.26f,.35f,.48f),UiGold);
    foreach(var s in new[]{visualSkin.verticalScrollbar,visualSkin.horizontalScrollbar,visualSkin.horizontalSlider,visualSkin.verticalSlider}){s.normal.background=trough;s.border=new RectOffset(5,5,5,5);}
    foreach(var s in new[]{visualSkin.verticalScrollbarThumb,visualSkin.horizontalScrollbarThumb,visualSkin.horizontalSliderThumb,visualSkin.verticalSliderThumb}){s.normal.background=thumb;s.hover.background=thumbHover;s.active.background=thumbHover;s.border=new RectOffset(5,5,5,5);}
   }
   GUI.skin=visualSkin;
  }
  void DrawArt(string name,Rect r){var t=Art(name);if(t!=null)GUI.DrawTexture(r,t,ScaleMode.ScaleToFit,true);}
  int CityVisualEra(int owner){return world.HasTech(owner,"feudalism")?3:world.HasTech(owner,"iron")?2:world.HasTech(owner,"bronze")?1:0;}
  Texture2D CityArt(City c){return Art("city-"+CityVisualEra(c.owner)+"-"+((c.owner*2+c.id)%5))??cityTexture;}
  // Cities grow on the map (owner request): the settlement is built from its age, size and buildings (PixelArt.Settlement).
  // The supplied city pictures (CityArt) stay in the project but are no longer drawn on the map.
  readonly Dictionary<long,Texture2D> settlementTextures=new Dictionary<long,Texture2D>();
  int SettlementFlags(City c){
   int f=0;if(c.walls)f|=PixelArt.FlagWalls;
   bool capital=c.owner>=0&&c.owner<world.nations.Length&&world.nations[c.owner].capital==c.id;
   if(capital&&c.pop>=4||c.walls&&c.pop>=8)f|=PixelArt.FlagCastle;
   if(world.HasBuilding(c,36))f|=PixelArt.FlagTemple;if(world.HasBuilding(c,31))f|=PixelArt.FlagMarket;
   if(c.granary)f|=PixelArt.FlagGranary;if(c.library)f|=PixelArt.FlagLibrary;return f;
  }
  Texture2D SettlementTexture(int style,int pop,int flags,int variant){
   long key=((long)style<<24)|((long)Math.Min(16,pop)<<16)|((long)flags<<4)|(long)(variant&7);Texture2D tex;
   if(!settlementTextures.TryGetValue(key,out tex)){
    // Supplied art first: city-<age>-<size band>[-walled], size bands 0 (1-3), 1 (4-7), 2 (8-11), 3 (12 and over).
    int band=pop<=3?0:pop<=7?1:pop<=11?2:3;string name="city-"+style+"-"+band;bool walled=(flags&PixelArt.FlagWalls)!=0;
    tex=(walled?SpriteSlot(name+"-walled"):null)??SpriteSlot(name);
    if(tex==null)tex=SoftTexture(PixelArt.Scale2x(PixelArt.Settlement(style,pop,flags,variant)));settlementTextures[key]=tex;}
   return tex;
  }
  // Art slots: pictures in Assets/Resources/Sprites (for example from SpriteCook) replace the drawn ones by name. Missing
  // names fall back to the procedural art, so slots can be filled one at a time. Naming: Design/ART-SLOTS.md.
  readonly Dictionary<string,Texture2D> spriteSlots=new Dictionary<string,Texture2D>();
  // Scenery and settlements lose their painted ground diamond (owner request, 8 Nov 2026: no square base, seamless map);
  // see SceneryArt. The processed copy is cached in place of the loaded picture, which stays unchanged on disk.
  Texture2D SpriteSlot(string name){Texture2D t;if(!spriteSlots.TryGetValue(name,out t)){t=Resources.Load<Texture2D>("Sprites/"+name);if(t==null&&(name.StartsWith("animal-")||name=="res-128"))t=LooseUnit(name);/* a creature painted while the editor could not import: a loose file in the Units folder */if(t!=null)t.filterMode=FilterMode.Bilinear;
   if(t!=null&&SceneryArt.IsScenery(name)){try{var cv=new PixelCanvas(t.width,t.height);Array.Copy(SceneryArt.Prepare(name,ReadArtPixels(t),t.width,t.height),cv.p,cv.p.Length);t=SoftTexture(cv);}catch(Exception){}}
   spriteSlots[name]=t;}return t;}
  void DrawCityArt(City c,Rect r){if(DrawLookTown(c,r))return;/* the new look's sample (LookSample.cs) */GUI.DrawTexture(r,SettlementTexture(CityVisualEra(c.owner),c.pop,SettlementFlags(c),c.id),ScaleMode.ScaleToFit,true);}
  // Outlying farmsteads: from size 5, one neighbouring farm of the city's own territory per two citizens (up to 8); only real farms
  // get one (owner report, 18 Nov 2026: houses on plain savanna looked like farms but did nothing),
  // and those get a few houses, chosen in a fixed order per city so they do not jump about.
  readonly Dictionary<int,City> suburbCells=new Dictionary<int,City>();
  static readonly int[] SuburbDx={-1,0,1,1,1,0,-1,-1},SuburbDy={-1,-1,-1,0,1,1,1,0};
  readonly Dictionary<int,City> portCells=new Dictionary<int,City>();
  void BuildSuburbs(){
   suburbCells.Clear();portCells.Clear();
   foreach(var c in world.cities){var p=world.PortTile(c);if(p!=null&&!(p.x==c.x&&p.y==c.y))portCells[p.y*world.Width+p.x]=c;}
   foreach(var c in world.cities){
    int want=Math.Min(8,Math.Max(0,(c.pop-3)/2));if(want==0)continue;
    var order=Enumerable.Range(0,8).OrderBy(k=>(k*7+c.id*3)%8).ToList();
    foreach(int k in order){if(want==0)break;var t=world.Step(c.x,c.y,SuburbDx[k],SuburbDy[k]);if(t==null)continue;int cell=t.y*world.Width+t.x;
     if(!t.farm||t.owner!=c.owner||suburbCells.ContainsKey(cell)||portCells.ContainsKey(cell)||World.Barren(t.terrain)||t.terrain==1||t.terrain==11||t.terrain==13||t.terrain==17||t.terrain==19||world.cities.Any(o=>o.x==t.x&&o.y==t.y))continue;
     suburbCells[cell]=c;want--;}
   }
  }
  // City name plates under each settlement: a light rounded plate with a strip in the owner's colour (owner request).
  readonly List<string> isoCityNames=new List<string>();readonly List<Vector2> isoCityPos=new List<Vector2>();readonly List<Color> isoCityInk=new List<Color>();readonly List<City> isoCityRefs=new List<City>();

  Texture2D HamletTexture(City c,int x,int y){return IsoPicture(6,CityVisualEra(c.owner),(x*5+y*3)&7);}
  void DrawTerritory(Tile t,Rect r){
   if(t.owner<0)return;Color ink=nations[t.owner];ink.a=.7f;float w=Mathf.Max(1,r.width/40);
   int[] dx={-1,1,0,0},dy={0,0,-1,1};
   for(int i=0;i<4;i++){var adjacent=world.Step(t.x,t.y,dx[i],dy[i]);if(adjacent!=null&&adjacent.seen&&world.KnownOwner(adjacent)==t.owner)continue;
    var edge=i==0?new Rect(r.x,r.y,w,r.height):i==1?new Rect(r.xMax-w,r.y,w,r.height):i==2?new Rect(r.x,r.y,r.width,w):new Rect(r.x,r.yMax-w,r.width,w);Fill(edge,ink);
   }
  }
  void DrawLandscape(Tile t,Rect r){
   string item=t.terrain==1?"trees":t.terrain==13?"pines":t.terrain==5?"mountain":t.terrain==11||t.terrain==19?"palms":null;
   if(item!=null)DrawArt(item,new Rect(r.x,r.y-r.height*.22f,r.width,r.height*1.22f));
   if(t.farm)DrawArt("farm",r);if(t.road)DrawRoad(t,r);
   if(t.mine)DrawArt("mine",r);if(t.fort)DrawArt("fort",r);
   if(t.village&&world.Visible(t.x,t.y))DrawArt("village",r);
  }
  // The unit's picture; a combat unit that is fortified or healing stands guard behind its shield (owner request, 6 Nov 2026).
  // Art supplied as Visuals/unit-NN-guard replaces the generated guard picture.
  Texture2D[] guardSprites;
  // Units of a people with the owner's own artwork wear it (SpeciesPeoples.ArtOf): four pictures for elves, dwarves, minotaurs,
  // orcs and tree people (warrior, settler, worker, scout), one for each kind of insect and demon. Ships keep theirs.
  readonly Dictionary<string,Texture2D> speciesSprites=new Dictionary<string,Texture2D>();
  Texture2D SpeciesSprite(Unit u){
   if(u==null||world==null||u.owner<0||u.owner>=world.nations.Length||World.IsNaval(u.type))return null;string file=SpeciesPeoples.ArtFile(SpeciesPeoples.ArtOf(world.nations[u.owner].civ),u.type);if(file==null)return null;
   Texture2D made;if(speciesSprites.TryGetValue(file,out made))return made;var art=Resources.Load<Texture2D>("Visuals/Species/"+file);
   if(art!=null){try{made=SoftTexture(PixelArt.UnitSprite(ReadArtPixels(art),art.width,art.height,128));themeTextures.Add(made);}catch(Exception){made=art;}}
   speciesSprites[file]=made;return made;
  }
  Texture2D UnitStanding(Unit u){var own=SpeciesSprite(u);if(own!=null)return own;if(DawnWorks(u))return DawnWorkerStill();return unitSprites!=null&&unitSprites[u.type]!=null?unitSprites[u.type]:people[u.type];}
  Texture2D UnitPicture(Unit u){
   {var own=SpeciesSprite(u);if(own!=null)return own;}if(DawnWorks(u))return DawnWorkerStill();
   var plain=unitSprites!=null&&unitSprites[u.type]!=null?unitSprites[u.type]:people[u.type];
   if(!u.fortified||u.hasOrder||u.job>0||World.Power[u.type]<=0||World.IsNaval(u.type))return plain;
   return guardSprites!=null&&guardSprites[u.type]!=null?guardSprites[u.type]:plain;
  }
  void LoadGuardSprites(){
   guardSprites=new Texture2D[people.Length];
   for(int i=0;i<people.Length;i++){if(World.Power[i]<=0||World.IsNaval(i)||unitSprites[i]==null)continue;var made=Art("unit-"+i.ToString("00")+"-guard");if(made==null){try{var from=ReadArtPixels(unitSprites[i]);int size=unitSprites[i].width;made=SoftTexture(size>=128?PixelArt.GuardSpriteHD(from,size,unitSprites[i].height,i):PixelArt.GuardSprite(from,size,unitSprites[i].height,i));themeTextures.Add(made);}catch(Exception){made=null;}}guardSprites[i]=made;}
  }
  // A worker at work plays its tool's loop (owner request, 14 Nov 2026; frames made in SpriteCook from the worker's picture):
  // the axe while clearing forest, the pickaxe while digging a mine, the shovel for farms, roads and forts. Peoples with their
  // own worker art keep it still.
  readonly Dictionary<string,Texture2D[]> workFrames=new Dictionary<string,Texture2D[]>();
  Texture2D WorkPose(Unit u){
   if(u==null||u.type!=1||u.job<=0||u.hasOrder)return null;
   if(SpeciesSprite(u)!=null){var own=SpeciesClip(u,"work");return own==null||own.Length==0?null:own[((int)(Time.realtimeSinceStartup*8)+u.id*3)%own.Length];}// one loop, whatever the job
   string tool=u.job==5?"chop":u.job==3?"mine":u.job==World.CampJob?(world.CampKind(u.owner,world.At(u.x,u.y))==1?"mine":"chop"):"dig";Texture2D[] frames;
   if(DawnWorks(u)){var own=NewClip(DawnWorker,tool);return own==null||own.Length==0?null:own[((int)(Time.realtimeSinceStartup*8)+u.id*3)%own.Length];}
   if(!workFrames.TryGetValue(tool,out frames)){var list=new List<Texture2D>();for(int k=0;k<16;k++){var f=Resources.Load<Texture2D>("Visuals/Work/worker-"+tool+"-"+k.ToString("00"));if(f==null)break;list.Add(f);}frames=MatchStanding(1,list);workFrames[tool]=frames;}
   if(frames.Length==0)return null;
   // Each worker keeps its own beat, so a team does not swing in step.
   return frames[((int)(Time.realtimeSinceStartup*8)+u.id*3)%frames.Length];
  }
  // r is the unit's box on the tile. The figure is drawn 1.6 times its width (64 px at the default zoom, so pixels stay
  // whole), standing on a soft ground shadow inside a ring in its owner's colour.
  List<Vector4> unitDrawLog;/* development runs only: frame, unit and place of every figure drawn (HarbourShot.cs) */ void DrawUnitArt(Unit u,Rect r,int count,Texture2D pose=null){
   // A unit striking plays its attack clip, lunging toward what it struck and facing it (CombatMotion.cs).
   // Units face the way they last walked (owner request, 16 Nov 2026; MotionUI keeps unitFacingLeft); the pictures face right.
   Strike strike=null;Texture2D strikeArt=pose==null?StrikePose(u,out strike):null;bool flip=unitFacingLeft.Contains(u.id);
   if(strikeArt!=null){Vector2 dir;float len;if(StrikeVector(strike,out dir,out len)){float lunge=Mathf.Sin(Mathf.Clamp01(strike.t)*Mathf.PI)*r.width*(World.IsRanged(u.type)?.06f:.38f);r=new Rect(r.x+dir.x*lunge,r.y+dir.y*lunge,r.width,r.height);flip=dir.x<-.05f;}}
   // Types with no painted walk or blow are moved by the code (UnitMotion.cs).
   Strike plain=pose==null&&strikeArt==null?PlainStrike(u):null;var move=pose==null&&strikeArt==null?PlainPose(u,plain):new UnitMotion.Pose();if(plain!=null){Vector2 pd;float pl;if(StrikeVector(plain,out pd,out pl)){r=new Rect(r.x+pd.x*move.along*r.width*1.3f,r.y+pd.y*move.along*r.width*1.3f,r.width,r.height);flip=pd.x<-.05f||flip&&pd.x<=.05f;}}
   float size=r.width*1.6f*FigureSize.At(FigureSize.Of(u.type),r.width*1.6f);/* r is five eighths of a tile wide */var feet=new Vector2(r.center.x,r.yMax)+FlinchOf(u,r.width);if(unitDrawLog!=null&&Event.current.type==EventType.Repaint)unitDrawLog.Add(new Vector4(Time.frameCount,u.id,feet.x,feet.y));
   var baseRect=new Rect(feet.x-size*.3f,feet.y-size*.09f,size*.6f,size*.225f);
   if(ShipLooksLeft(u.type))flip=!flip;bool afloat=ShipOnWater(u);if(!afloat){GUI.DrawTexture(baseRect,IsoPicture(4,8,0));var old=GUI.color;GUI.color=nations[u.owner];GUI.DrawTexture(baseRect,IsoPicture(4,7,0));GUI.color=old;}
   var art=pose!=null?pose:strikeArt??GuardPose(u)??WorkPose(u)??UnitPicture(u);// pose: a walking frame while the unit glides (MotionUI)
   // Armies carry a banner in their owner's colour behind them, as in the owner's mockup.
   if(World.Power[u.type]>0&&!World.IsNaval(u.type))DrawUnitFlag(u,feet,size,flip);/* cloth on a pole (UnitFlag.cs; owner, 23 Dec 2026) */
   if(!afloat||!DrawShip(u,art,feet,size,flip)){float whole=size*FigureGrows(art);var figure=new Rect(feet.x-whole/2,feet.y-whole*62f/64f-move.up*size,whole,whole);DrawFigure(figure,art,flip,feet,move.turn);}
   if(plain!=null){if(UnitMotion.Bow(u.type))DrawArrowFlight(plain,feet,size);else DrawShot(u,plain,art,new Rect(feet.x-size/2,feet.y-size*62f/64f+(afloat?size*ShipDepth(u.type)/128f:0),size,size),flip,size,feet,afloat?0:move.turn);}
   if(strikeArt!=null&&World.IsRanged(u.type)&&u.type==4)DrawArrowFlight(strike,feet,size);
   // A unit without food shows it: a small red mark at its feet.
   if(u.unfed&&u.owner==0){var mark=new Rect(feet.x-size*.33f,feet.y-size*.32f,size*.16f,size*.16f);Fill(mark,new Color(.75f,.14f,.1f,.95f));GUI.DrawTexture(mark,Icon(PixelArt.IconFood),ScaleMode.ScaleToFit,true);}
   // Health shows above the head, and only when the unit is hurt, so the map stays clean.
   if(u.hp<10){float h=Mathf.Max(3,size*.044f),bar=size*.5f,by=feet.y-size*60f/64f-h;
    Fill(new Rect(feet.x-bar/2-1,by-1,bar+2,h+2),new Color(.08f,.1f,.12f,.85f));
    Fill(new Rect(feet.x-bar/2,by,bar*u.hp/10f,h),u.hp>5?new Color(.37f,.8f,.47f):new Color(.95f,.47f,.28f));}
   if(count>1){var badge=new Rect(feet.x+size*.22f,feet.y-size*.92f,18,18);Fill(badge,UiLabelBack);GUI.Label(new Rect(badge.x+3,badge.y,22,18),count.ToString(),small);}
  }
  // While dragging a unit to a destination: a dotted gold line from the unit to the pointer, with a ring at the end.
  void DrawOrderLine(Vector2 from,Vector2 to){
   float length=(to-from).magnitude;if(length<4)return;var dir=(to-from)/length;
   for(float d=6;d<length-6;d+=9){var p=from+dir*d;Fill(new Rect(p.x-2.5f,p.y-2.5f,5,5),new Color(.1f,.08f,.04f,.75f));Fill(new Rect(p.x-1.5f,p.y-1.5f,3,3),new Color(1f,.84f,.3f));}
   Fill(new Rect(to.x-7,to.y-7,14,2),new Color(1f,.84f,.3f));Fill(new Rect(to.x-7,to.y+5,14,2),new Color(1f,.84f,.3f));Fill(new Rect(to.x-7,to.y-7,2,14),new Color(1f,.84f,.3f));Fill(new Rect(to.x+5,to.y-7,2,14),new Color(1f,.84f,.3f));
  }
  void DrawSelection(Rect r){
   Color c=new Color(1,.87f,.48f);float l=r.width*.25f;
   foreach(float x in new[]{r.x,r.xMax-l})foreach(float y in new[]{r.y,r.yMax-2})Fill(new Rect(x,y,l,2),c);
   foreach(float x in new[]{r.x,r.xMax-2})foreach(float y in new[]{r.y,r.yMax-l})Fill(new Rect(x,y,2,l),c);
  }
  void DrawGallery(){
   Fill(FullCanvas,UiBackground);GUI.Label(new Rect(35,20,900,35),"THE ART OF PARADIGM REALM",title);
   if(galleryNames.Length==0){artGallery=false;return;}
   galleryIndex=(galleryIndex+galleryNames.Length)%galleryNames.Length;
   if(loadedGallery!=galleryIndex){if(galleryImage!=null)Resources.UnloadAsset(galleryImage);galleryImage=Resources.Load<Texture2D>("Visuals/Gallery/"+galleryIndex.ToString("000"));loadedGallery=galleryIndex;}
   if(galleryImage!=null)GUI.DrawTexture(new Rect(30,70,1220,625),galleryImage,ScaleMode.ScaleToFit,true);
   GUI.Label(new Rect(250,705,780,30),(galleryIndex+1)+" / "+galleryNames.Length+"   "+galleryNames[galleryIndex],heading);
   if(GUI.Button(new Rect(35,740,180,38),"Previous",button))galleryIndex--;
   if(GUI.Button(new Rect(230,740,180,38),"Next",button))galleryIndex++;
   if(GUI.Button(new Rect(1045,740,200,38),"Back to menu",button)){artGallery=false;if(galleryImage!=null)Resources.UnloadAsset(galleryImage);galleryImage=null;loadedGallery=-1;}
  }
  void ReleaseVisuals(){if(dawnWorker!=null)Destroy(dawnWorker);if(unitSprites!=null)foreach(var t in unitSprites)if(t!=null)Destroy(t);foreach(var t in themeTextures)Destroy(t);if(cityShade!=null)Destroy(cityShade);if(visualSkin!=null)Destroy(visualSkin);if(galleryImage!=null)Resources.UnloadAsset(galleryImage);}
 }
}
