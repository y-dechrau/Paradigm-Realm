using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ParadigmRealm
{
    // Horizontal three-quarter map view (the file keeps its old name so Unity references stay intact). Tile (x,y) is drawn
    // as a 64 x 48 rectangle in level rows; on a sphere x wraps, so the world scrolls east and west without an edge. Rows are
    // drawn from the back (north) to the front so raised scenery overlaps the row behind it. Land stands PixelArt.Elev pixels
    // above water and shows a bank face where water lies in front of it.
    public partial class RealmGame
    {
        // Hex games always use the pixel-art view; the classic view only draws square tiles.
        bool classicView;
        bool diamondView{get{return world==null||world.Hex||!classicView;}set{classicView=!value;}}
        float camI=20,camJ=15;
        int isoWidth=64;
        static readonly int[] IsoWidths={32,48,64,96,128};
        static float IsoCentreX{get{return MapW/2;}}static float IsoCentreY{get{return MapH/2;}}
        readonly Dictionary<long,Texture2D> isoTiles=new Dictionary<long,Texture2D>();
        readonly Queue<long> isoTileOrder=new Queue<long>();
        readonly Dictionary<long,Texture2D> isoPictures=new Dictionary<long,Texture2D>();
        readonly Dictionary<int,Texture2D> isoShown=new Dictionary<int,Texture2D>();
        readonly int[] isoNb=new int[4];
        readonly List<Tile> isoResTiles=new List<Tile>();
        readonly List<Vector2> isoResPos=new List<Vector2>();

        Color32[] pixelBuffer=new Color32[0];
        void FillTexture(Texture2D tex,PixelCanvas cv,bool mips,bool release)
        {
            if(pixelBuffer.Length!=cv.w*cv.h)pixelBuffer=new Color32[cv.w*cv.h];var pixels=pixelBuffer;var p=cv.p;int w=cv.w,h=cv.h;
            for(int y=0;y<h;y++){int to=(h-1-y)*w,from=y*w;for(int x=0;x<w;x++){uint c=p[from+x];pixels[to+x]=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)(c>>24));}}
            tex.SetPixels32(pixels);tex.Apply(mips,release);
        }
        Texture2D PixelTexture(PixelCanvas cv)
        {
            var tex=new Texture2D(cv.w,cv.h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            FillTexture(tex,cv,false,false);return tex;
        }
        // Art that may be drawn at any size: smooth scaling, with smaller copies for when the map is zoomed out.
        Texture2D SoftTexture(PixelCanvas cv)
        {
            var tex=new Texture2D(cv.w,cv.h,TextureFormat.RGBA32,true){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            FillTexture(tex,PixelArt.Bleed(cv),true,false);return tex;
        }
        // A tile's border: smooth at any size like SoftTexture, and with up to 63 of them per zoom the memory copy is dropped.
        Texture2D BorderTexture(PixelCanvas cv)
        {
            var tex=new Texture2D(cv.w,cv.h,TextureFormat.RGBA32,true){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            FillTexture(tex,PixelArt.Bleed(cv),true,true);return tex;
        }
        // Zoomed far out the fine line would be thinner than a screen pixel, so a bolder picture is used (PixelArt.HexBorder).
        Texture2D BorderPicture(int edges,Rect ground){return IsoPicture(15,edges,ground.width<56?2:0);}
        // Ground and tile shapes keep their crisp edges so neighbouring tiles meet exactly; the memory copy is dropped once uploaded.
        Texture2D TileTexture(PixelCanvas cv)
        {
            var tex=new Texture2D(cv.w,cv.h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            FillTexture(tex,cv,false,true);return tex;
        }
        // kind: 1 sprite, 2 farm, 3 road, 4 misc, 5 sea resource icon. Small shared pictures, never evicted.
        Texture2D IsoPicture(int kind,int a,int b)
        {
            bool hexShape=world!=null&&world.Hex;long key=((long)(kind+(hexShape?64:0))<<40)|((long)a<<8)|(long)b;Texture2D tex;
            if(isoPictures.TryGetValue(key,out tex))return tex;PixelCanvas laid=null;if(kind==11&&!HexRoadAside(a,b,out laid))return null;
            // Supplied art (Resources/Sprites, e.g. from SpriteCook) replaces the drawn pictures; see Design/ART-SLOTS.md.
            // Cloud puffs carry their variant in a (cloud-V); the other slots in b.
            // Hills use the drawn mounds rather than the supplied boulder picture (owner request); the file is kept.
            // Hills use the painted rounded hills (owner request, 8 Nov 2026: "hills-V"); the old boulder file stays unused.
            string slot=kind==1&&a==2?"hills":kind==1?"terrain-"+a.ToString("00"):kind==6?"hamlet-"+a:kind==7?"port":kind==9?"cloud":null;
            // The third hill picture ("hills-2") stands on a steeper base with a grey rim that cannot be rounded off cleanly, so hills use the
            // other two (owner report, 10 Nov 2026: square bases); the file is kept.
            if(slot!=null){var supplied=SpriteSlot(slot+"-"+(kind==9?a:slot=="hills"?b%2:b))??SpriteSlot(slot);if(supplied!=null){isoPictures[key]=supplied;return supplied;}}
            // Painted wild animals (SpriteCook, 8 Nov 2026: Sprites/animal-0..6 in AnimalCatalog order); the drawn ones remain the fallback.
            if(kind==12){var beastArt=SpriteSlot("animal-"+a);if(beastArt!=null){isoPictures[key]=beastArt;return beastArt;}}
            PixelCanvas cv=null;
            if(kind==1)cv=PixelArt.Sprite(a,b);else if(kind==6)cv=PixelArt.Hamlet(a,b);else if(kind==7)cv=PixelArt.PortSprite();else if(kind==8)cv=PixelArt.HudIcon(a);else if(kind==9)cv=PixelArt.CloudPuff(a);else if(kind==2)cv=PixelArt.Farm(a);else if(kind==3)cv=PixelArt.Road(a,b&7,b>>3);else if(kind==5)cv=PixelArt.ResourceIcon(a);else if(kind==15)cv=PixelArt.HexBorder(a,b==1,b==2);else cv=PixelArt.Misc(a);
            // Tile-shaped overlays (farms, roads, borders, selection, unexplored) are drawn as diamonds in the diagonal view.
            if(kind==10)cv=PixelArt.HexEdge(a);else if(kind==11)cv=laid;else if(kind==12)cv=PixelArt.AnimalSprite(a);else if(kind==13)cv=PixelArt.GateClearing(a);else if(kind==14)cv=PixelArt.GateOvergrowth(a);
            else if(kind==15){}// a tile's whole border, smooth (PixelArt.HexBorder): a is the mask of frontier edges, b 1 the selection outline
            else if(cv!=null&&(kind==2||kind==3||kind==4&&(a<=6||a==9)))cv=hexShape?PixelArt.ToHex(cv):PixelArt.ToDiamond(cv);
            // Icons are drawn at four times their design size and sprites at twice, so they stay sharp on large screens.
            tex=cv==null?null:kind==8?SoftTexture(PixelArt.Scale2x(PixelArt.Scale2x(cv))):kind==1||kind==6||kind==7||kind==9||kind==12||kind==13||kind==14||kind==5?SoftTexture(PixelArt.Scale2x(cv)):kind==15?BorderTexture(cv):kind==11?PixelTexture(cv):kind==4&&(a==7||a==8)?SoftTexture(cv):kind==2||kind==3||kind==4||kind==10?TileTexture(PixelArt.Scale2x(cv)):PixelTexture(cv);isoPictures[key]=tex;return tex;
        }
        bool AnimalNearPlayer(Animal a){foreach(var u in world.units)if(u.owner==0&&world.Distance(u.x,u.y,a.x,a.y)<=2)return true;return false;}
        void ClearIso()
        {LookRangesForget();ClearReliefs();groundTones.Clear();
            // Supplied art (spriteSlots) is a loaded asset shared by the cache, so only the drawn pictures are destroyed.
            foreach(var t in isoTiles.Values)Destroy(t);foreach(var t in isoPictures.Values)if(t!=null&&!spriteSlots.ContainsValue(t))Destroy(t);
            isoTiles.Clear();isoTileOrder.Clear();isoPictures.Clear();isoShown.Clear();ForgetGround();
        }
        // The ground rectangle of a tile centred at (sx,sy), the selection outline, and the road picture for a tile.
        Rect TileRect(float sx,float sy,float s){if(!world.Hex)return new Rect(sx-32*s,sy-PixelArt.DH/2*s,64*s,PixelArt.DH*s);float h=PixelArt.HH*s;return new Rect(sx-32*s-.5f,sy-h/2-.5f,64*s+1,h+1);}// a pixel of overlap, so rounding leaves no dark seam between hexes
        Texture2D SelectionPicture(){return world.Hex?IsoPicture(15,63,1):IsoPicture(4,4,0);}
        Texture2D RoadPicture(Tile t)
        {
            int mask=0;
            if(world.Hex){for(int k=0;k<6;k++)if(world.RoadConnects(t,World.HexDi[k],World.HexDj[k]))mask|=1<<k;int high=HighArms(t,mask);if(t.terrain==7&&RoadLook(t)!=PixelArt.RoadStub){var bank=RiverRoadPicture(t,mask,high);if(bank!=null)return bank;}if(t.farm&&!(t.terrain==2&&ReliefOn)&&RoadLook(t)!=PixelArt.RoadStub){var lane=FarmRoadPicture(t,mask,high);if(lane!=null)return lane;}return IsoPicture(11,mask|high<<6,RoadEra(t)|RoadLook(t)<<3);}
            for(int k=0;k<8;k++)if(world.RoadConnects(t,RoadDx[k],RoadDy[k]))mask|=1<<k;
            if(t.terrain==7&&RoadLook(t)!=PixelArt.RoadStub){var bank=RiverRoadPicture(t,mask);if(bank!=null)return bank;}
            return IsoPicture(3,mask,RoadEra(t)|RoadLook(t)<<3);
        }
        // Roads follow the age of whoever owns the land they cross, and your own age on unclaimed land (owner request, 11 Nov 2026;
        // PixelArt.PaintRoad). The ages are worked out once a turn.
        // A road on a river tile keeps to the bank and bridges the river square on (PixelArt.RiverRoad). Null when the tile's river
        // has no arms the player knows, and the plain bridge picture is used.
        readonly Dictionary<string,Texture2D> riverRoadPictures=new Dictionary<string,Texture2D>();
        // Which of a known tile's roads are highway: those that lead on to a highway of today or of the old world, or into a town. 64 where
        // none does: the middle of the tile is highway and its sides are road, so that they meet the plain road of the next tile.
        int HighArms(Tile t,int mask)
        {
            bool town=TownOnRoad(t);if(!t.road||!town&&t.highway==0)return 0;int high=0;
            for(int k=0;k<6;k++){if((mask>>k&1)==0)continue;var n=world.KnownTile(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]));if(n!=null&&(world.HighwayHere(n)||!town&&(world.OldRoadHere(n)||TownOnRoad(n))))high|=1<<k;}
            return high!=0||town?high:64;
        }
        Texture2D RiverRoadPicture(Tile t,int roadMask,int high=0)
        {
            int riverMask=RiverMaskOf(t),dirs=world.Hex?6:4;if((riverMask&((1<<dirs)-1))==0)return null;
            int[] offI=world.Hex?World.HexDi:new[]{0,1,0,-1},offJ=world.Hex?World.HexDj:new[]{-1,0,1,0};int shifted=0;
            // Where river and road leave by the same side into another river tile, the road steps aside along that edge.
            for(int r=0;r<dirs;r++){int k=world.Hex?r:r*2+1;if((roadMask&(1<<k))==0||(riverMask&(1<<r))==0)continue;if(IsoKnownTerrain(world.Step(t.x,t.y,offI[r],offJ[r]))==7){shifted|=1<<k;if(((riverMask>>PixelArt.RiverDownShift)&7)-1==r)shifted|=256<<k;}}
            int era=RoadEra(t),variant=(t.x*7+t.y*3)%3;bool ford=!world.Bridged(t);string key=(world.Hex?"h":"s")+(high>0?"H"+high+".":"")+roadMask+"."+era+"."+riverMask+"."+variant+"."+shifted+(ford?"f":"");Texture2D tex;
            if(!riverRoadPictures.TryGetValue(key,out tex)){bool hex=world.Hex;PixelCanvas cv;if(!Aside("river/"+key,()=>PixelArt.RiverRoad(hex,roadMask,era,riverMask,variant,shifted,ford,hex?PixelArt.RoadFine:1,high),out cv))return null;tex=world.Hex?PixelTexture(cv):TileTexture(PixelArt.Scale2x(PixelArt.ToDiamond(cv)));riverRoadPictures[key]=tex;}
            return tex;
        }
        // How the road lies on this tile: one of four wanderings by place, or a straight bridge on a river tile once the land's owner
        // has Bridge Building.
        // A town the player does not know of leaves no trace in the roads of land out of sight.
        bool TownOnRoad(Tile t){City c;bool sees=world.Visible(t.x,t.y);if(viewCities!=null&&viewCities.TryGetValue(t.y*world.Width+t.x,out c)&&(c.owner==0||sees))return true;if(sees)return false;var n=world.At(t.x,t.y);return n!=null&&n.seen&&!string.IsNullOrEmpty(n.rememberedCity);}
        int RoadLook(Tile t){if(TownOnRoad(t))return PixelArt.RoadStub;return t.terrain==7&&world.Bridged(t)?PixelArt.RoadBridge:((t.x*73856093^t.y*19349663)&0x7fffffff)%4;}
        int[] roadEras;int roadErasTurn=-1,roadEraProbe=-1;World roadErasWorld;
        int RoadEra(Tile t)
        {
            if(roadEras==null||roadErasTurn!=world.turn||roadErasWorld!=world||roadEras.Length!=world.nations.Length){roadEras=new int[world.nations.Length];for(int o=0;o<roadEras.Length;o++)roadEras[o]=o<world.civCount?Mathf.Clamp(world.Era(o),0,5):0;roadErasTurn=world.turn;roadErasWorld=world;}
            if(roadEraProbe>=0)return roadEraProbe;int owner=t.owner>=0&&t.owner<roadEras.Length?t.owner:0;return roadEras[owner];
        }
        // Screen pixels from one row of tiles to the next at width tw.
        float RowPixels(float tw){return world.Hex?tw*PixelArt.HR/PixelArt.HW:tw*PixelArt.DH/PixelArt.DW/2;}
        static int IsoVariant(int x,int y){unchecked{int h=x*73856093^y*19349663;return (h&0x7fffffff)%3;}}
        static int GroveVariant(int x,int y){unchecked{int h=x*83492791^y*1640531527;return (h&0x7fffffff)%8;}}

        // ---------- camera ----------
        void ToggleView(){if(world!=null&&world.Hex){status="The classic view draws square tiles, so it is not available on a hex map.";return;}diamondView=!diamondView;var u=Selected();if(u!=null)FocusTile(u.x,u.y);ResetMapGesture();}
        void ClampCamera()
        {
            if(world.Sphere){float w=world.Width;camI%=w;if(camI<0)camI+=w;}
            else camI=Mathf.Clamp(camI,0,world.Width-1);
            camJ=Mathf.Clamp(camJ,world.RealmTop(viewRealm),world.RealmBottom(viewRealm)-1);
        }
        void FocusTile(int x,int y)
        {
            // The map shows one world at a time; looking at a tile shows the world it belongs to.
            {var ft=world.At(x,y);if(ft!=null&&ft.realm>=0&&ft.realm!=viewRealm){viewRealm=ft.realm;atlasTexture=null;if(viewRealm!=0)globeZoom=false;}}
            if(!diamondView){if(world.Staggered){mapScroll=new Vector2((x+(y&1)*.5f)*tilePixels-MapW/2,y*tilePixels/2f-MapH/2);ClampMapScroll();return;}mapScroll=new Vector2(x*tilePixels-MapW/2,y*tilePixels-MapH/2);ClampMapScroll();return;}
            // Staggered rows: the camera is in columns (with the odd-row half step) and rows.
            float i=x+(world.Rows?(y&1)*.5f:0);if(world.Sphere){float w=world.Width;i=i+w*(float)Math.Round((camI-i)/w);}
            camI=i;camJ=y;ClampCamera();
        }
        void IsoPan(float dx,float dy)
        {
            float tw=isoWidth,th=tw*PixelArt.DH/PixelArt.DW;
            // Staggered rows pan straight: right is east, down is south.
            if(world.Rows){camI+=dx/tw;camJ+=dy/RowPixels(tw);ClampCamera();return;}
            // Screen movement of (dx,dy) pixels moves the camera by whole and part tiles, through the diagonal projection.
            float a=dx/(tw/2),b=dy/(th/2);
            camI+=(a+b)/2;camJ+=(b-a)/2;ClampCamera();
        }
        void IsoZoom(int direction)
        {
            if(globeZoom){if(direction>0)globeZoom=false;return;}
            if(direction<0&&isoWidth==IsoWidths[0]&&GlobeZoomAllowed()){EnterGlobeZoom(WrapColumn((int)Math.Round(camI)),(int)camJ);return;}
            int index=Array.IndexOf(IsoWidths,isoWidth);if(index<0)index=2;
            isoWidth=IsoWidths[Math.Max(0,Math.Min(IsoWidths.Length-1,index+direction))];
        }
        void IsoScreen(int x,int y,out float sx,out float sy)
        {
            float i=x;
            if(world.Sphere){float w=world.Width;i=x+w*(float)Math.Round((camI-x)/w);}
            double dx,dy;
            if(world.Hex)PixelArt.HexScreenOf(i,y,camI,camJ,isoWidth,out dx,out dy);else if(world.Staggered)PixelArt.StaggerScreenOf(i,y,camI,camJ,isoWidth,out dx,out dy);else PixelArt.ScreenOf(i,y,camI,camJ,isoWidth,out dx,out dy);
            sx=IsoCentreX+(float)dx;sy=IsoCentreY+(float)dy;
        }
        // Which map tile is under a point given in map-view coordinates (0,0 = top left of the view).
        bool IsoPick(Vector2 local,out int x,out int y)
        {
            // Land and water are level, so the tile under the pointer is simply the diamond it falls in.
            int i,j;
            if(world.Hex)PixelArt.HexPickOf(local.x-IsoCentreX,local.y-IsoCentreY,camI,camJ,isoWidth,out i,out j);else if(world.Staggered)PixelArt.StaggerPickOf(local.x-IsoCentreX,local.y-IsoCentreY,camI,camJ,isoWidth,out i,out j);
            else PixelArt.PickOf(local.x-IsoCentreX,local.y-IsoCentreY,camI,camJ,isoWidth,out i,out j);
            var t=world.At(i,j);if(t==null){x=-1;y=-1;return false;}
            x=t.x;y=t.y;return true;
        }
        // Tile under the mouse in either view. Mouse position is in screen space.
        bool MapTileAt(Vector2 mouse,out int x,out int y)
        {
            if(diamondView)return IsoPick(mouse-new Vector2(MapX,MapY),out x,out y);
            return ClassicPick(mouse.x-MapX+mapScroll.x,mouse.y-MapY+mapScroll.y,out x,out y);
            var t=world.At(x,y);if(t==null)return false;x=t.x;y=t.y;return true;
        }

        // ---------- terrain pictures ----------
        int IsoKnownTerrain(Tile n){return n==null||!n.seen?-1:world.ShownTerrain(n,world.KnownTerrain(n));}/* a sea gateway's made ground shows as its water (GateSites.cs) */
        readonly int[] isoN9=new int[9];
        // Each tile's picture depends on its own position (world-space noise) and on the 3 x 3 block of terrain the player
        // knows, so the cache key is the tile plus a hash of that block, its river mask and the water animation frame.
        // The climate of a hill's or mountain's ground (bits 0-1: 1 dry, 2 cold; bits 2-3 the dry country's kind), looked up again
        // only every second or so: each tile asks for its neighbours' as well as its own.
        readonly int[] isoTones=new int[9];readonly Dictionary<int,Vector2> groundTones=new Dictionary<int,Vector2>();World groundToneWorld;
        int GroundTone(Tile t){if(groundToneWorld!=world){groundTones.Clear();groundToneWorld=world;}int cell=t.y*world.Width+t.x;Vector2 was;float now=Time.realtimeSinceStartup;if(groundTones.TryGetValue(cell,out was)&&now<was.y)return (int)was.x;int tone=LookClimate(t);if(tone==1)tone|=ReliefDryLand(t)<<2;groundTones[cell]=new Vector2(tone,now+.8f+(cell%11)*.05f);return tone;}
        Texture2D IsoGround(Tile t,int i,int j,int frame)
        {
            int mask=0;bool anyWater=false;
            // Neighbours by grid step from the tile itself, so the same picture serves diagonal and staggered maps.
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int n=IsoKnownTerrain(world.Step(t.x,t.y,dx,dy));if(dx==0&&dy==0)n=world.ShownTerrain(world.At(t.x,t.y),t.terrain);isoN9[(dy+1)*3+dx+1]=n;if(n>=0&&PixelArt.IsWater(n))anyWater=true;}
            mask=RiverMaskOf(t);
            // Fields are not part of this picture: they are painted over it at the screen's own pixels (FarmFields.cs).
            long tone=0;
            // Hills and mountains stand on ground of their climate (sand under sandstone hills, snow under snowy ones): LookClimate.
            if(world.Hex&&NewLook.On)for(int k=0;k<9;k++){isoTones[k]=-1;if(isoN9[k]!=2&&isoN9[k]!=5)continue;var high=world.Step(t.x,t.y,k%3-1,k/3-1);if(high==null)continue;isoTones[k]=GroundTone(high);tone=tone*37+(isoTones[k]+2)*(k+1);}
            int fr=anyWater||t.terrain==7&&((mask>>PixelArt.RiverDownShift)&7)!=0?frame:0;/* a river with a known outflow runs (PixelArt.FlowTint) */int sig=world.Hex?19:17;unchecked{foreach(int n in isoN9)sig=sig*31+n+1;sig=sig*31+mask;sig=sig*31+(int)(tone^(tone>>32));}
            // Zoomed in, the ground is drawn at twice the detail; zoomed out the plain picture looks better and costs less.
            bool sharp=cityScreen||isoWidth>=64;int index=t.y*world.Width+t.x;long key=((long)(uint)sig<<32)|(uint)(index*8+fr+(sharp?4:0));
            Texture2D tex;
            if(compositeBudgetOn&&world.Hex)return OldGround(t,index,sig,fr,mask,anyWater||fr!=0||t.terrain==7&&((mask>>PixelArt.RiverDownShift)&7)!=0,sharp);
            if(isoTiles.TryGetValue(key,out tex)){Texture2D cur;if(!isoShown.TryGetValue(index,out cur)||cur!=tex)isoShown[index]=tex;return tex;}
            if(compositeBudgetOn&&compositeClock.ElapsedMilliseconds>=CompositeBudgetMs)
            {
                Texture2D previous;
                if(isoShown.TryGetValue(index,out previous)&&previous!=null)return previous;
            }
            {LookVolcanoReady();var composed=world.Hex?PixelArt.ComposeHex(isoN9,t.x,t.y,fr,mask,isoTones):PixelArt.ToDiamond(PixelArt.Compose(isoN9,t.x,t.y,fr,mask));tex=TileTexture(sharp?PixelArt.Scale2x(composed):composed);}
            KeepGround(key,tex);isoShown[index]=tex;return tex;
        }
        // On a river tile: the sides its water runs to (another river tile, the sea or a lake), as the player knows them. On a sea or
        // lake tile: the sides a river flows in from, so the mouth is drawn on both tiles (PixelArt.RiverMouth).
        int RiverMaskOf(Tile t)
        {
            int mask=0;int[] offI=world.Hex?World.HexDi:new[]{0,1,0,-1},offJ=world.Hex?World.HexDj:new[]{-1,0,1,0};int dirs=offI.Length;
            if(t.terrain==7){int flow=world.RiverLinks(world.At(t.x,t.y));for(int k=0;k<dirs;k++){int n=IsoKnownTerrain(world.Step(t.x,t.y,offI[k],offJ[k]));if(n>=0&&(n==7||PixelArt.IsWater(n))&&(flow<0||(flow&(1<<k))!=0))mask|=1<<k;}
                // Which side the water leaves by and how wide each arm is, so channels join like a real river (PixelArt.RiverChannel).
                var here=world.At(t.x,t.y);int down=flow<0?-1:world.RiverDown(here);
                if(down>=0&&(mask&(1<<down))!=0){mask|=(down+1)<<PixelArt.RiverDownShift;for(int k=0;k<dirs;k++){if((mask&(1<<k))==0)continue;var from=k==down?here:world.Step(t.x,t.y,offI[k],offJ[k]);if(from==null||from.terrain!=7)from=here;mask|=PixelArt.RiverWidthClass(world.RiverFlow(from))<<(PixelArt.RiverWidthShift+2*k);}}}
            else if(PixelArt.IsWater(t.terrain))for(int k=0;k<dirs;k++){var n=world.Step(t.x,t.y,offI[k],offJ[k]);if(IsoKnownTerrain(n)!=7)continue;int flow=world.RiverLinks(world.At(n.x,n.y));if(flow<0||(flow&(1<<((k+dirs/2)%dirs)))!=0)mask|=1<<k;}
            return mask;
        }
        // A farm on a river tile lies on both banks and leaves the river and its banks clear (owner request, 10 Nov 2026). It is the same
        // painted field as on any other tile, cut back from the water (owner report, 24 Nov 2026: the drawn patchwork looked like another
        // art style; PixelArt.RiverField). The patchwork (FarmQuilt) is kept for when no field picture is supplied. One picture is kept
        // for each river shape, layout and field.
        readonly Dictionary<long,Texture2D> riverFields=new Dictionary<long,Texture2D>();
        Texture2D RiverQuilt(Tile t)
        {
            int mask=RiverMaskOf(t),variant=(t.x*7+t.y*3)%3,seed=IsoVariant(t.x,t.y)%3;long key=seed|((long)variant<<2)|(world.Hex?1L<<4:0)|((long)mask<<5);
            Texture2D made;if(riverFields.TryGetValue(key,out made)&&made!=null)return made;
            var field=SpriteSlot("field-"+seed);made=field!=null?SoftTexture(PixelArt.RiverField(world.Hex,mask,variant,ReadArtPixels(field),field.width,field.height)):TileTexture(PixelArt.Scale2x(PixelArt.FarmQuilt(world.Hex,mask,variant,seed)));riverFields[key]=made;return made;
        }
        // ---------- drawing ----------
        void DrawIsoMap()
        {
            if(terrainWorld!=world){ClearTerrainComposites();terrainWorld=world;}
            bool repaint=Event.current.type==EventType.Repaint;
            if(repaint)world.BeginVisibilityCache();

            GUI.BeginGroup(MapView);pixelOrigin=MapView.position;
            if(repaint){long mapT0=System.Diagnostics.Stopwatch.GetTimestamp();DrawIsoContents();mapDrawMs+=(System.Diagnostics.Stopwatch.GetTimestamp()-mapT0)*1000.0/System.Diagnostics.Stopwatch.Frequency;mapDrawCount++;}pixelOrigin=Vector2.zero;
            GUI.EndGroup();
            world.EndVisibilityCache();
            HandleMapInput();
            if(dragging){var m=Event.current.mousePosition;var u=world.units.Find(a=>a.id==dragUnit);if(u!=null){float sx,sy;IsoScreen(u.x,u.y,out sx,out sy);DrawOrderLine(new Vector2(MapX+sx,MapY+sy-6*isoWidth/64f),m);}if(roadMode||!RoutePreviewOn(u))GUI.Label(new Rect(m.x+15,m.y+12,220,30),roadMode?"Release to build a road there":"Release to send the unit here",body);}
        }
        readonly Dictionary<int,Colony> viewColonies=new Dictionary<int,Colony>();
        readonly Dictionary<int,Animal> viewAnimals=new Dictionary<int,Animal>();readonly List<Vector2> isoGates=new List<Vector2>();readonly List<int> isoGateStyles=new List<int>(),isoGateLand=new List<int>();readonly List<float> isoGateFit=new List<float>();
        // Painted gateways (owner pictures, 8 Nov 2026): Sprites/gate-open-N or gate-sealed-N by the gateway's design, standing on the
        // tile with their ground patch on the tile's lower tip. False when the art is missing, so the drawn gateway is used instead.
        // Gateways are drawn tile-sized, their ground patch ending at the tile's lower tip (owner request, 9 Nov 2026).
        bool DrawGateArt(int style,bool open,float sx,float gy,float s,int land=0,float fit=1){bool clearing=fit>=1;var art=SpriteSlot((open?"gate-open-":"gate-sealed-")+style);if(art==null)return false;
            // Map-aligned gate pictures (owner's pack, 10 Nov 2026): 256 x 256 with the ground line 16 pixels above the bottom edge and the
            // platform about 87% of the width. Drawn one tile wide, so the platform fits inside the tile, its front corner just above
            // the tile's lower tip; open and sealed pictures of a gate share this placement.
            // 30% smaller than a full tile (owner request, 10 Nov 2026: "they must blend more into the landscape"), standing in the
            // middle of its tile on a soft patch of shade so it sits in the ground, not on top of it.
            float w=64*s*GateScale*fit,h=w*art.height/Mathf.Max(1,art.width),foot=clearing?gy+TileHalf()*s*.5f:gy+w*.16f;
            // Set into the land (owner report, 11 Nov 2026: "crudely placed on a jungle tile"): the tile's own trees are left out so the
            // gateway stands in a clearing, a patch of trodden ground in the land's own colours lies under it, and the land's own growth
            // (ferns and bushes, drifts of sand or snow, loose rock) laps over the foot of its platform, so no hard edge meets the ground.
            if(land<0||land>20||PixelArt.IsWater(land))land=0;
            // On a river tile the gateway is built on the bank, smaller, and no clearing is laid over the water (owner request, 11 Nov 2026).
            if(clearing)GUI.DrawTexture(new Rect(sx-w*.78f,foot-w*.5f,w*1.56f,w*.78f),IsoPicture(13,land,0));
            var keep=GUI.color;GUI.color=new Color(keep.r,keep.g,keep.b,keep.a*.5f);GUI.DrawTexture(new Rect(sx-w*.46f,foot-w*.2f,w*.92f,w*.3f),IsoPicture(4,8,0));GUI.color=keep;
            GUI.DrawTexture(new Rect(sx-w/2,foot+h*GateBaseline-h,w,h),art,ScaleMode.ScaleToFit,true);
            GUI.DrawTexture(new Rect(sx-w*.62f,foot-w*.4f,w*1.24f,w*.62f),IsoPicture(14,land,0));return true;}
        const float GateScale=.7f;
        const float GateBaseline=16f/256f;
        float TileHalf(){return (world.Hex?PixelArt.HH:PixelArt.DH)/2f;}
        // Ruins in five architectural styles (owner request, 9 Nov 2026), suited to the land: sandstone in desert and steppe, a stepped
        // pyramid in jungle and mangrove, otherwise classical columns or a stone circle chosen by place.
        static int RuinStyle(Tile t){if(t.terrain==3||t.terrain==10||t.terrain==20)return 1;if(t.terrain==11||t.terrain==19)return 2;int[] rest={0,3};return rest[((t.x*37+t.y*11)&0x7fffffff)%2];}// the eastern temple (ruin-4) was removed at the owner's request, 10 Nov 2026; the file is kept
        // A settlement fits inside its own tile (owner request, 9 Nov 2026: no overlap onto the next tile): 54 pixels, its lower tip on the tile's.
        Rect SettlementRect(float sx,float gy,float s){float size=54*s;return new Rect(sx-size/2,gy+TileHalf()*s-size,size,size);}
        // A town set into its land (owner request, 4 Dec 2026), as gateways and camps are: under it a soft clearing of trodden ground
        // in the land's own colours. The base of the town's picture is the lower part of its square; the clearing is centred there.
        // The gateways' growth over the foot is NOT drawn: its clumps follow a platform's two front edges, and round a town they
        // made a V-shaped hedge, a straight line again. Not under fog (it would light it), not on a river tile (the town stands on
        // the bank there), and not with "-oldCityLand".
        void DrawTownGround(int land,Rect town,bool visible,bool over){
            if(over||!visible||land==7||SceneryArt.OldCityFoot)return;if(land<0||land>20||PixelArt.IsWater(land))land=0;
            float w=town.width,cx=town.center.x,cy=town.y+town.height*.74f;
            GUI.DrawTexture(new Rect(cx-w*.68f,cy-w*.3f,w*1.36f,w*.66f),IsoPicture(13,land,0));}
        // Ruins are 40% smaller than they were (owner request, 11 Nov 2026: too large for their tile): 29 pixels, not 48.
        const float RuinSize=48*.6f;
        Texture2D ruinTexture;
        readonly Dictionary<int,Texture2D> gateTextures=new Dictionary<int,Texture2D>();
        readonly List<KeyValuePair<Unit,Rect>> isoUnitDraws=new List<KeyValuePair<Unit,Rect>>();readonly List<int> isoUnitCounts=new List<int>();
        readonly List<Vector3> isoFog=new List<Vector3>(),isoMist=new List<Vector3>();readonly List<Vector4> isoCells=new List<Vector4>();
        // Dark mist colours: the void and unexplored ground, the cloud banks over it, the veil over remembered land and its tint.
        // Unexplored land is black mist (owner request, 6 Nov 2026): soft black banks with faint grey wisps moving through them.
        static readonly Color ResourceRemembered=new Color(.36f,.39f,.47f,.72f);readonly List<bool> isoResSeen=new List<bool>();
        // Land you remember but do not watch (owner report, 4 Dec 2026: "i dont want to see distinct lines between tiles"): each such
        // tile used to be darkened whole (.58), so where it met land in view the hexagon's edges showed as a stepped line. The tile
        // is now only lightly dimmed and the soft mist drawn over it, which spills over its edges, does most of the darkening.
        static readonly Color MistDeep=new Color(.006f,.006f,.01f),MistWisp=new Color(1,1,1,.8f),MistThin=new Color(.1f,.12f,.17f,.46f),Remembered=new Color(.82f,.84f,.9f,1);
        Texture2D mistBank,mistWisp;
        // Glass-smooth texture for mist: bilinear, unlike the crisp pixel art.
        Texture2D SoftPicture(PixelCanvas cv){var tex=PixelTexture(cv);tex.filterMode=FilterMode.Bilinear;themeTextures.Add(tex);return tex;}
        static readonly int[] RoadDx={-1,0,1,1,1,0,-1,-1},RoadDy={-1,-1,-1,0,1,1,1,0};
        void DrawIsoContents()
        {
            Lap.To(0);compositeBudgetOn=true;compositeClock.Reset();compositeClock.Start();
            ClampCamera();NoteMapMove();SweepGround();
            float tw=isoWidth,th=tw*PixelArt.DH/PixelArt.DW,s=tw/64f;int width=world.Width;
            int frame=(int)(Time.realtimeSinceStartup*2.5f)%3;
            Fill(new Rect(0,0,MapW,MapH),MistDeep);isoFog.Clear();isoMist.Clear();
            viewStacks.Clear();
            foreach(var unit in world.units){List<Unit> stackAt;int cell=unit.y*width+unit.x;if(!viewStacks.TryGetValue(cell,out stackAt)){stackAt=new List<Unit>(2);viewStacks[cell]=stackAt;}stackAt.Add(unit);}
            viewCities.Clear();foreach(var city in world.cities)viewCities[city.y*width+city.x]=city;
            viewColonies.Clear();if(world.colonies!=null)foreach(var colony in world.colonies)viewColonies[colony.y*width+colony.x]=colony;
            viewAnimals.Clear();barbarianBars.Clear();if(world.animals!=null)foreach(var a in world.animals)viewAnimals[a.y*width+a.x]=a;
            if(Event.current.type==EventType.Repaint)UpdateGlides();
            if(Event.current.type==EventType.Repaint)BuildSuburbs();
            BeginAmbient();int ambientRow=int.MinValue;
            // Diagonal view: tiles go back to front by diagonal (i + j), so raised scenery overlaps the tiles behind it.
            // R covers every tile whose diamond can touch the view, with a margin for tall scenery below the bottom edge.
            int R=(int)Math.Ceiling(MapW/tw+MapH/th)+3,ci=(int)Math.Round(camI),cj=(int)Math.Round(camJ);
            int pooled=0;lateGates.Clear();isoUnitDraws.Clear();isoUnitCounts.Clear();isoResTiles.Clear();isoResPos.Clear();isoResSeen.Clear();isoCityNames.Clear();isoCityPos.Clear();isoCityInk.Clear();isoCityRefs.Clear();
            // Staggered rows: draw row by row from the back (north); every tile of a row is level, so order within it is free.
            isoCells.Clear();
            if(world.Rows)
            {
                float rowH=RowPixels(tw);int top=(int)Math.Floor(camJ-MapH/2/rowH)-2,bottom=(int)Math.Ceiling(camJ+MapH/2/rowH+64*s/rowH)+1;int left=(int)Math.Floor(camI-MapW/2/tw)-2,right=(int)Math.Ceiling(camI+MapW/2/tw)+2;
                for(int j=Math.Max(world.RealmTop(viewRealm),top);j<=Math.Min(world.RealmBottom(viewRealm)-1,bottom);j++)for(int i=left;i<=right;i++)
                {float sx=IsoCentreX+(i+(j&1)*.5f-camI)*tw,sy=IsoCentreY+(j-camJ)*rowH;if(sx<-tw||sx>MapW+tw||sy<-th||sy>MapH+64*s)continue;isoCells.Add(new Vector4(i,j,sx,sy));}
            }
            else for(int sum=-2*R;sum<=2*R;sum++)for(int di=-R;di<=R;di++)
            {
                // Diagonal view: tiles go back to front by diagonal (i + j).
                int dj=sum-di;if(dj<-R||dj>R)continue;int i=ci+di,j=cj+dj;
                if(j<world.RealmTop(viewRealm)||j>=world.RealmBottom(viewRealm)||!world.Sphere&&(i<0||i>=width))continue;
                float sx=IsoCentreX+((i-camI)-(j-camJ))*tw/2,sy=IsoCentreY+((i-camI)+(j-camJ))*th/2;
                if(sx<-tw||sx>MapW+tw||sy<-th||sy>MapH+64*s)continue;isoCells.Add(new Vector4(i,j,sx,sy));
            }
            if(PixelArt.Skin==2&&world.Rows){HellSky(IsoCentreY+(world.RealmTop(viewRealm)-camJ)*RowPixels(tw)-th*.2f);}
            if(LookRows)DrawLookRows(s,frame,ref pooled);
            else foreach(var cellAt in isoCells)
            {
                int i=(int)cellAt.x,j=(int)cellAt.y;float sx=cellAt.z,sy=cellAt.w;
                if(j!=ambientRow){if(ambientRow!=int.MinValue)FlushAmbientRow(ambientRow);ambientRow=j;}
                var source=world.At(i,j);if(source==null||source.realm!=viewRealm)continue;
                bool visible=world.Visible(source.x,source.y);Tile t=source;
                if(source.seen&&!visible){if(pooled==knownPool.Count)knownPool.Add(new Tile());t=knownPool[pooled++];world.CopyKnown(source,t);}
                if(!source.seen){var keep=GUI.color;GUI.color=MistDeep;GUI.DrawTexture(TileRect(sx,sy,s),IsoPicture(4,5,0));GUI.color=keep;isoFog.Add(new Vector3(sx,sy,(i*7+j*13)&3));continue;}
                bool water=PixelArt.IsWater(t.terrain);float gy=sy;
                if(!visible)isoMist.Add(new Vector3(sx,sy,(i*5+j*11)&3));
                DrawTileScene(source,t,visible,i,j,sx,sy,s,frame);DrawTileFolk(source,t,visible,sx,sy,s);
            }
            if(!LookRows)FlushBorders();
            if(!LookRows&&ambientRow!=int.MinValue)FlushAmbientRow(ambientRow);
            // Fog of war as dark mist (owner request): a thin drifting veil over land seen before but not watched now, and
            // thick dark banks (the cloud puffs, darkened) over unexplored land, spilling a little over the known world's edge.
            Lap.To(1);DrawLateGates(s);lateGates.Clear();// before the mist, so unexplored land hides what stands on it
            DrawGlides(tw,s);DrawNewsPings(s);
            if(CloudsDrift)DrawCloudShadows(s);
            Lap.To(9);float clock=Time.realtimeSinceStartup;var before=GUI.color;
            if(mistBank==null){mistBank=SoftPicture(PixelArt.MistBank());mistWisp=SoftPicture(PixelArt.MistWisp());}
            foreach(var f in isoMist){float drift=Mathf.Sin(clock*.35f+f.z*1.7f+f.x*.013f)*5*s;GUI.color=MistThin;GUI.DrawTexture(new Rect(f.x-64*s+drift,f.y-44*s,128*s,88*s),mistBank);}
            // The black of unexplored land ends in a soft dark edge, not along the sides of its tiles (owner, 23 Dec 2026: no outlines of the grid).
            if(world.Hex){GUI.color=MistDeep;foreach(var f in isoFog)GUI.DrawTexture(new Rect(f.x-45*s,f.y-30*s,90*s,60*s),mistBank);}
            GUI.color=Color.white;foreach(var f in isoFog){float drift=Mathf.Sin(clock*.25f+f.z*2.1f+f.y*.011f)*5*s;GUI.DrawTexture(new Rect(f.x-64*s+drift,f.y-44*s,128*s,88*s),mistBank);}
            GUI.color=MistWisp;foreach(var f in isoFog){if(f.z!=0)continue;float drift=clock*2.2f%64f,sway=Mathf.Sin(clock*.2f+f.x*.02f)*6*s;GUI.DrawTexture(new Rect(f.x-64*s+drift*s-32*s,f.y-30*s+sway,128*s,60*s),mistWisp);}
            GUI.color=before;
            // A found gateway stands clear of the mist, so it stays on the map however far the fog closes in.
            // Gateways that lean onto a neighbour (mountain face, shore, river; GateArt.cs) are drawn here, after that neighbour and its mist.
            // Cleared every pass (owner report, 2 Dec 2026): the list was only cleared by the city screen, so on the map it grew with
            // every GUI event and a shore or river gateway left a trail of copies wherever the view had been.
            // Owner report, 7 Dec 2026: a found gateway is no longer drawn again over the mist, so the part of it that stands on
            // undiscovered land stays hidden until that land is explored. Its name plate stays.
            isoGates.Clear();isoGateStyles.Clear();isoGateLand.Clear();isoGateFit.Clear();
            DrawAmbientGates(s);
            // Units stand in front of the cloud banks of unexplored land next to them (owner request): drawn again over the mist.
            DrawTileYields(s);
            DrawBarbarianBars();for(int n=0;n<isoUnitDraws.Count;n++)DrawUnitArt(isoUnitDraws[n].Key,isoUnitDraws[n].Value,isoUnitCounts[n]);
            // Resource badges go on after every tile so the tiles in front can never cover them.
            // A resource on land that is remembered but not watched now is shadowed like the land under it (owner request, 10 Nov 2026).
            // (Resources are drawn with their tiles now, so trees in front cover them and animals stand before them.)
            // City plates go on after the tiles (so no ground covers them), then any unit standing over a plate is drawn again on
            // top, so plates never hide units (owner request).
            var plates=new List<Rect>();
            for(int n=0;n<isoCityNames.Count;n++){var at=new Vector2(isoCityPos[n].x,isoCityPos[n].y+24*s);DrawCityPlate(isoCityRefs[n],isoCityNames[n],at,isoCityInk[n]);plates.Add(new Rect(at.x-120,at.y,240,36));}
            for(int n=0;n<isoUnitDraws.Count;n++){var ur=isoUnitDraws[n].Value;if(plates.Any(p=>p.x<ur.x+ur.width&&ur.x<p.x+p.width&&p.y<ur.y+ur.height&&ur.y<p.y+p.height))DrawUnitArt(isoUnitDraws[n].Key,ur,isoUnitCounts[n]);}
            DrawIsoOverlay(s);ambientPass=false;
            compositeBudgetOn=false;Lap.To(10);
        }
        // What stands on a tile after its scene: a wild animal, a den, a camp and the unit on show. Cut out of the row loop unchanged
        // (13 Dec 2026) so the new look's row-by-row drawing can call it too.
        void DrawTileFolk(Tile source,Tile t,bool visible,float sx,float sy,float s)
        {
                int width=world.Width;bool water=PixelArt.IsWater(t.terrain);float gy=sy;int cell=t.y*width+t.x;
                // The place a note was about, ringed for two seconds after the note is selected (HudTheme.OpenNote, 20 Dec 2026).
                if(cell==noteFlashCell){float since=Time.realtimeSinceStartup-noteFlashAt;if(since>2f)noteFlashCell=-1;else{float k=1.25f+.25f*Mathf.Sin(since*9f);var old=GUI.color;GUI.color=new Color(1f,.86f,.35f,Mathf.Clamp01(2f-since));GUI.DrawTexture(new Rect(sx-20*s*k,gy-8*s*k+2*s,40*s*k,15*s*k),IsoPicture(4,8,0));GUI.color=old;}}
                Unit first=null,picked=null;int count=0;List<Unit> stackAt;
                if(viewStacks.TryGetValue(cell,out stackAt))foreach(var a in stackAt){if(!(a.owner==0||visible)||Gliding(a.id))continue;count++;if(first==null)first=a;if(a.id==selected)picked=a;}
                // At sea the ship is drawn, not the units it carries. One still sailing to this tile is drawn on her way and nowhere else
                // (DrawGlides), and so are the people aboard her: a second boat used to wait for her at the end of every voyage (owner, 29 Dec 2026).
                if(water&&stackAt!=null){Unit ship=null;bool coming=false;foreach(var a in stackAt)if(World.IsNaval(a.type)&&(a.owner==0||visible)){if(Gliding(a.id))coming=true;else if(ship==null)ship=a;}
                    if(picked==null&&ship!=null)first=ship;else if(coming&&ship==null){first=null;if(picked!=null&&!World.IsNaval(picked.type))picked=null;}}
                var shown=picked??first;
                if(visible&&world.wildlife){Animal beast;viewAnimals.TryGetValue(cell,out beast);if(beast!=null&&!AnimalGliding(beast.id)){float body=AnimalSize(beast.kind,s)/64f;var feet=new Rect(sx-20*body,gy+4*s-12*body,40*body,15*body);GUI.DrawTexture(feet,IsoPicture(4,8,0));
                    // Painted animals stand and strike as units do (AnimalMotion.cs); without a picture, the generated one.
                    float beastTop;if(!DrawAnimalStanding(beast,sx,gy,s,out beastTop)){GUI.DrawTexture(new Rect(sx-32*body,gy+4*s-46*body,64*body,64*body),IsoPicture(12,beast.kind,0),ScaleMode.ScaleToFit,true);beastTop=gy+4*s-(AnimalCatalog.Carnivore[beast.kind]?36:46)*body;}
                    // An animal's health shows during a fight (owner request, 8 Nov 2026): whenever it is hurt or one of your
                    // units stands within two tiles, a bar over its back, red-edged for a hunter.
                    if(beast.hp<10||AnimalNearPlayer(beast)){float bh=Mathf.Max(3,2.8f*body),bw=34*body,by=beastTop-bh-2*s;bool hunter=AnimalCatalog.Carnivore[beast.kind];
                        Fill(new Rect(sx-bw/2-1,by-1,bw+2,bh+2),hunter?new Color(.45f,.08f,.06f,.9f):new Color(.08f,.1f,.12f,.85f));
                        Fill(new Rect(sx-bw/2,by,bw*Mathf.Clamp01(beast.hp/10f),bh),beast.hp>5?new Color(.37f,.8f,.47f):beast.hp>2?new Color(.95f,.75f,.3f):new Color(.9f,.3f,.25f));}}}
                if(world.wildlife)DrawDenArt(source.x,source.y,sx,gy,s,visible);
                if(world.barbarians)DrawBarbarianArt(source.x,source.y,sx,gy,s,visible);
                if(shown!=null){var unitRect=new Rect(sx-20*s,gy-36*s,40*s,40*s);DrawUnitArt(shown,unitRect,count);isoUnitDraws.Add(new KeyValuePair<Unit,Rect>(shown,unitRect));isoUnitCounts.Add(count);}
        }
        // One tile as the main map paints it: ground, farm, road, territory, trees or farmstead, improvements, resource, city and colony.
        // The city screen uses it too, so the land round a city looks the same there as on the map (owner report, 14 Nov 2026).
        void DrawTileScene(Tile source,Tile t,bool visible,int i,int j,float sx,float sy,float s,int frame){DrawTileGround(source,t,visible,i,j,sx,sy,s,frame,true);DrawTileUpper(source,t,visible,i,j,sx,sy,s);}
        // The tile's ground, field, road and border. life: the moving marks on the ground are drawn with it. That is always so except in the
        // new look's row-by-row drawing, which adds them with DrawTileLife when the tile's upper part is drawn (13 Dec 2026).
        void DrawTileGround(Tile source,Tile t,bool visible,int i,int j,float sx,float sy,float s,int frame,bool life,bool roads=true)
        {
                int width=world.Width;bool water=PixelArt.IsWater(world.ShownTerrain(source,t.terrain));
                var old=GUI.color;if(!visible)GUI.color=Remembered;
                var ground=TileRect(sx,sy,s);
                bool riverHere=world.Hex&&!water&&IsoKnownTerrain(source)==7;/* a river tile: its mouth is the sea's, laid over the river's end */
                if(!world.Hex||!compositeBudgetOn)GUI.DrawTexture(ground,IsoGround(t,i,j,frame));else if(water||riverHere||!GroundWhole(source))DrawOldGround(source,t,i,j,frame,ground,water||riverHere);if(world.Hex&&water)DrawSand(source,ground);/* the land that wanders into the water's own tile */if(world.Hex&&!riverHere)DrawSea(source,ground,visible);/* the painted sea and its surf (SeaGround.cs) */
                if(world.Hex&&!water)DrawSand(source,ground);/* desert (SandGround.cs) */if(world.Hex&&!water)DrawRiver(source,ground,visible);/* the painted river (RiverGround.cs) */if(riverHere)DrawSea(source,ground,visible);if(world.Hex&&!water)DrawOldRoad(source,t,ground);/* a highway of the old world (OldRoads.cs) */if(world.Hex&&!water&&source.gateLink==0)DrawFields(source,ground);/* the fields are the farm (FarmFields.cs) */
                if(!water&&t.farm&&world.Hex){if(visible&&life)DrawWheat(t,i,j,ground,s);}
                else if(!water&&t.farm){var field=SpriteSlot("field-"+(IsoVariant(t.x,t.y)%3));if(t.terrain==7)GUI.DrawTexture(ground,RiverQuilt(t));else if(t.terrain==2&&ReliefOn){/* terraces on the slopes (HillRelief) */}else if(DrawFarmPicture(t,FarmRect(t,ground,s))){}else if(field!=null){float fw=ground.width*.86f,fh=fw*field.height/Mathf.Max(1,field.width);GUI.DrawTexture(new Rect(ground.center.x-fw/2,ground.center.y-fh/2,fw,fh),field,ScaleMode.StretchToFill,true);}else{var farm=IsoPicture(2,IsoVariant(t.x,t.y),0);if(farm!=null)GUI.DrawTexture(ground,farm);}if(visible&&life)DrawWheat(t,i,j,ground,s);}
                if(roads)DrawTileRoad(source,t,visible,ground);
                // The living countryside (AmbientLife.cs): marks on the current, and the demonstration valley's mill.
                if(life&&t.terrain==7){if(visible)DrawCurrent(t,ground,s);}
                // Grass, sand, snow and water move on every kind of tile (AmbientTerrain.cs).
                if(life&&visible&&t.seen&&world.SeaOf(source)==0&&!viewCities.ContainsKey(t.y*width+t.x))DrawGroundLife(t,i,j,ground,sx,sy,s,t.farm||t.road);
                // Territory outline along edges that touch another owner or unknown ground.
                // On a hexagon map the border is one soft line that does not follow the grid (BorderGround.cs; owner, 23 Dec 2026), drawn once the ground round it is down.
                if(t.owner>=0&&world.Hex)bordersDue.Add(new BorderDue{source=source,t=t,visible=visible,ground=ground});
                else if(t.owner>=0)
                {
                    // A faint wash of the owner's colour over every owned tile makes the whole territory readable, not just its edge.
                    int frontier=0;Color ink=nations[t.owner];ink.a=1f;GUI.color=new Color(ink.r,ink.g,ink.b,.13f);GUI.DrawTexture(ground,IsoPicture(4,9,0));int[] offI=world.Hex?World.HexDi:new[]{0,1,0,-1},offJ=world.Hex?World.HexDj:new[]{-1,0,1,0};
                    for(int k=0;k<offI.Length;k++)
                    {
                        var n=world.Step(source.x,source.y,offI[k],offJ[k]);
                        if(n!=null&&n.seen&&world.KnownOwner(n)==t.owner)continue;
                        if(world.Hex)frontier|=1<<k;else{GUI.color=ink;GUI.DrawTexture(ground,IsoPicture(4,k,0));}
                    }
                    // On a hexagon map the tile's whole border is one smooth picture (owner report, 18 Dec 2026).
                    if(frontier!=0){GUI.color=ink;GUI.DrawTexture(ground,BorderPicture(frontier,ground));}
                    GUI.color=visible?old:Remembered;
                }
                // The valley's mill stands on its ground and its border, as the houses do.
                if(life&&world.valleyMill==source.y*width+source.x&&t.seen&&t.terrain==7){if(visible)ambientMill=ground;DrawMill(t,ground,s);}
                GUI.color=old;
        }
        // The moving marks of the ground part, for the new look's row-by-row drawing: the same calls in the same order.
        void DrawTileLife(Tile source,Tile t,bool visible,int i,int j,float sx,float sy,float s)
        {
                int width=world.Width;bool water=PixelArt.IsWater(world.ShownTerrain(source,t.terrain));var old=GUI.color;if(!visible)GUI.color=Remembered;var ground=TileRect(sx,sy,s);
                if(!water&&t.farm&&visible)DrawWheat(t,i,j,ground,s);
                if(t.terrain==7){if(visible)DrawCurrent(t,ground,s);}
                if(visible&&t.seen&&world.SeaOf(source)==0&&!viewCities.ContainsKey(t.y*width+t.x))DrawGroundLife(t,i,j,ground,sx,sy,s,t.farm||t.road);
                if(world.valleyMill==source.y*width+source.x&&t.seen&&t.terrain==7){if(visible)ambientMill=ground;DrawMill(t,ground,s);}
                GUI.color=old;
        }
        // The tile's road. The new look lays it once the ground of the row below is down too: that covered the ends of the roads, and left a gap
        // at every tile's edge (29 Dec 2026).
        void DrawTileRoad(Tile source,Tile t,bool visible,Rect ground)
        {
            var road=TileRoadNow(source,t);if(road==null)return;var old=GUI.color;if(!visible)GUI.color=Remembered;GUI.DrawTexture(ground,road);GUI.color=old;
        }
        int HighJoins(Tile t,int join){int high=0;for(int k=0;k<6;k++)if((join>>k&1)!=0&&world.HighwayHere(world.KnownTile(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]))))high|=1<<k;return high;}
        Texture2D TileRoad(Tile source,Tile t)
        {
            if(t.road)return RoadPicture(t);
            if(world.Hex&&!PixelArt.IsWater(world.ShownTerrain(source,t.terrain))&&world.OldRoadShown(source,t)){int join=OldRoadJoins(source);if(join!=0)return IsoPicture(11,join|HighJoins(source,join)<<6,RoadEra(t)|RoadLook(t)<<3);}/* a road that merges onto an ancient highway */
            return null;
        }
        // Everything that stands on the tile: trees or farmstead, improvements, resource, city and colony.
        void DrawTileUpper(Tile source,Tile t,bool visible,int i,int j,float sx,float sy,float s)
        {
                int width=world.Width;bool water=PixelArt.IsWater(world.ShownTerrain(source,t.terrain));float gy=sy;
                var old=GUI.color;if(!visible)GUI.color=Remembered;
                var ground=TileRect(sx,sy,s);
                // On a river tile nothing is built on the water (owner request, 10 Nov 2026): farmsteads, mines, forts, villages, ruins
                // and resource markers stand on the driest part of the tile, smaller where the room is tight.
                Vector2 dry=Vector2.zero;float dryScale=1;
                if(t.terrain==7){double dfx,dfy,room;PixelArt.DrySpot(world.Hex,RiverMaskOf(t),(t.x*7+t.y*3)%3,out dfx,out dfy,out room);dry=new Vector2((float)(dfx-.5)*ground.width,(float)(dfy-.5)*ground.height);dryScale=Mathf.Clamp((float)room/15f,.42f,1f);}
                // Grassland groves use eight variants so lone trees do not repeat in a pattern; none on farms, roads or cities.
                // A farm replaces whatever stood on the tile (owner request), and cleared savanna or grassland has no trees left.
                bool meadow=t.terrain==0;bool townHere=LookTownKnown(source,visible);bool built=t.farm||t.road||(LookOnMap?townHere:viewCities.ContainsKey(t.y*width+t.x));bool hillFarm=t.farm&&t.terrain==2;bool bare=t.farm&&!hillFarm||t.cleared&&(meadow||t.terrain==16);
                // Dry steppe shows its own ground and no picture (its supplied picture left straight lines; owner request, 9 Nov 2026).
                // With the new look it has scenery of its own (LookSteppe); the savanna picture only stands in so the tile is not skipped.
                bool lookSteppe=(t.terrain==20||t.terrain==3)&&LookOnMap&&LookArt("steppe-0")!=null||LookVolcanoHere(source,t)||LookGlacierHere(t);/* desert too: it has no picture of its own */
                var sprite=water||bare||meadow&&built||t.terrain==20&&!lookSteppe||source.oldSite>0||source.gateLink>0&&!GateWoodland(t.terrain)||CampShown(source,visible)||DenShown(source,visible)?null:IsoPicture(1,lookSteppe?16:t.terrain,meadow?GroveVariant(t.x,t.y):IsoVariant(t.x,t.y));
                // A gateway in woodland keeps the tile's trees round a small clearing (GateArt.cs, GateWoods).
                if(sprite!=null&&source.gateLink>0&&!LookOnMap)sprite=GateWoods(sprite);
                // A town in woodland keeps the trees round it, in a clearing for its houses (GateArt.cs, TownWoods).
                // With the new look nothing grows on a town's tile at all (owner, 13 Dec 2026, night).
                if(townHere&&LookOnMap)sprite=null;
                if(sprite!=null&&source.gateLink==0&&t.terrain!=7&&GateWoodland(t.terrain)&&!SceneryArt.OldCityFoot&&viewCities.ContainsKey(t.y*width+t.x))sprite=TownWoods(sprite);
                City suburbOf;bool hamlet=false;if(!water&&!(t.farm&&(world.Hex||t.terrain!=7&&FarmPicture(t)!=null))&&suburbCells.TryGetValue(t.y*width+t.x,out suburbOf)&&(visible||suburbOf.owner==0)){sprite=HamletTexture(suburbOf,t.x,t.y);hamlet=true;}
                City portOf=null;if(!water&&portCells.TryGetValue(t.y*width+t.x,out portOf)&&(visible||portOf.owner==0))sprite=IsoPicture(7,0,0);else portOf=null;
                // Savanna acacias are drawn at 60% so they read as scattered trees on grassland, not woodland (owner request).
                // Grassland grove pictures hold two or three large trees; at 55% they match the trees in the forest pictures
                // (owner request, 8 Nov 2026). Only the supplied variants 0-3; meadows (4-7) are drawn tufts.
                float treeScale=t.terrain==16&&!hamlet&&portOf==null?.6f:meadow&&!hamlet&&portOf==null&&GroveVariant(t.x,t.y)<4?.55f:1f;
                // Groves are drawn as a small cluster of three (owner request, 9 Nov 2026: denser), the back two first; farmsteads and ports
                // are drawn a little smaller so they stay on their own tile.
                // The new look gathers a row's scenery first (LookSample.cs): nothing has been drawn for the tile yet, and nothing else is.
                // A hill is the land itself, under a town or a farm as much as in the wild; whatever else is on it stands at its height.
                bool raised=t.terrain==2&&ReliefOn;if(raised&&lookPhase==1)ReliefPiece(source,t,sx,gy,s);
                if(lookPhase==1){if(sprite!=null&&!hamlet&&portOf==null)LookScenery(source,t,i,j,sx,gy,s,visible);GUI.color=old;return;}
                if(raised)gy=sy-ReliefStand(source,t)*s;
                if(sprite!=null&&LookOnMap&&!hamlet&&portOf==null&&LookScenery(source,t,i,j,sx,gy,s,visible)){}
                else if(sprite!=null&&meadow&&!hamlet&&portOf==null&&GroveVariant(t.x,t.y)<4){int v=GroveVariant(t.x,t.y);var back1=IsoPicture(1,0,(v+1)&3);var back2=IsoPicture(1,0,(v+2)&3);float bs=.42f;
                    if(back1!=null)DrawGrove(new Rect(sx-13*s-PixelArt.AX*s*bs,gy-6*s-PixelArt.AY*s*bs,64*s*bs,64*s*bs),back1,(v+1)&3,i,j,s,sx,visible);if(back2!=null)DrawGrove(new Rect(sx+13*s-PixelArt.AX*s*bs,gy-5*s-PixelArt.AY*s*bs,64*s*bs,64*s*bs),back2,(v+2)&3,i,j,s,sx,visible);
                    DrawGrove(new Rect(sx-PixelArt.AX*s*treeScale,gy+4*s-PixelArt.AY*s*treeScale,64*s*treeScale,64*s*treeScale),sprite,v,i,j,s,sx,visible);}
                else if(sprite!=null){if(portOf!=null)treeScale=.82f;else if(hamlet)treeScale=.5f;/* farmsteads at half size: their houses match the city's buildings (owner request, 9 Nov 2026) */
                    // No two hills are the same size or sit in quite the same place on their tile, so a range does not line up in rows
                    // (owner report, 10 Nov 2026).
                    float hillX=dry.x,hillY=dry.y;if(t.terrain==7)treeScale*=Mathf.Max(.8f,dryScale);if(t.terrain==2&&!hamlet&&portOf==null){int hv=(t.x*92821+t.y*68917)&0x7fffffff;treeScale=.9f+(hv%19)/100f;hillX=((hv/19%9)-4)*.9f*s;hillY=((hv/171%7)-3)*.7f*s;if(hillFarm){treeScale*=.7f;hillX=hillX*.5f-5*s;hillY-=10*s;}}
                    DrawScenery(new Rect(sx-PixelArt.AX*s*treeScale+hillX,gy-PixelArt.AY*s*treeScale+hillY,64*s*treeScale,64*s*treeScale),sprite,t,i,j,s,visible&&t.seen,!hamlet&&portOf==null);
                    if(t.terrain==2&&!hamlet&&portOf==null&&t.seen&&!hillFarm)DrawHillWoods(source,sx+hillX,gy+hillY,s);}
                if(portOf!=null&&!portOf.portLinked&&portOf.owner==0){var warn=new Rect(sx+8*s,gy-22*s,9*s,9*s);Fill(warn,new Color(.85f,.2f,.15f,.92f));GUI.Label(warn,"!",small);}
                var improvement=new Rect(sx-18*s,gy-22*s,36*s,36*s);
                // Mines and forts are drawn at the map's angle and sized to their tile (owner request, 9 Nov 2026); the old upright pictures are the fallback.
                // On a river tile they are drawn smaller and to the drier side, so the river still runs past them (owner request, 10 Nov 2026).
                // On a river tile the picture's footing (about two thirds of the way down it) is set on the dry spot.
                bool riverTile=t.terrain==7;if(riverTile)improvement=new Rect(improvement.x+dry.x,improvement.y+dry.y+8*s,improvement.width,improvement.height);
                if(t.mine&&!DrawMine(source,t,sx,sy,gy,s,dry,dryScale,riverTile,raised)){var art=SpriteSlot("improve-mine");float hx,hf;if(art!=null&&raised&&HillSpot(source,t,sx,sy,s,out hx,out hf))DrawHillImprovement(art,0,hx,hf,s,HillImprovementArt.MineFit);else if(art!=null)DrawImprovementArt(art,sx,gy,s,dry,dryScale,riverTile,MineFit);else DrawArt("mine",improvement);}
                if(visible||t.seen){var camp=world.OutpostAt(t.x,t.y);float hx=sx,hf=0;bool onHill=camp!=null&&raised&&HillSpot(source,t,sx,sy,s,out hx,out hf);if(camp!=null)DrawOutpost(camp,hx,onHill?hf:gy+TileHalf()*s,s,onHill);}
                if(t.fort){var art=SpriteSlot("improve-fort");float hx,hf;if(art!=null&&raised&&HillSpot(source,t,sx,sy,s,out hx,out hf))DrawHillImprovement(art,1,hx,hf,s,HillImprovementArt.FortFit);else if(art!=null)DrawImprovementArt(art,sx,gy,s,dry,dryScale,riverTile,FortFit);else DrawArt("fort",improvement);}
                if(source.oldSite>0){if(!townHere)DrawOldSite(source,sx,gy,s,dry,dryScale,riverTile);}else if(source.ruin&&!(townHere&&LookOnMap)){var ruinArt=SpriteSlot("ruin-"+RuinStyle(t));float size=RuinSize*s*Mathf.Max(.7f,dryScale);if(ruinArt!=null)GUI.DrawTexture(riverTile?new Rect(sx+dry.x-size/2,gy+dry.y-size*.7f,size,size):new Rect(sx-size/2,gy+TileHalf()*s*.55f-size*.86f,size,size),ruinArt,ScaleMode.ScaleToFit,true);else{if(ruinTexture==null)ruinTexture=PixelTexture(PixelArt.Ruins());GUI.DrawTexture(new Rect(sx-PixelArt.AX*s,gy-PixelArt.AY*s,64*s,64*s),ruinTexture);}}
                // A sealed gateway the player has found keeps its name on the map (owner request).
                {var story=world.livingWorld?world.StoryAt(source.x,source.y):null;if(story!=null&&story.deaths>=LivingCatalog.GraveyardAt){isoCityNames.Add("Graveyard");isoCityPos.Add(new Vector2(sx,gy));isoCityInk.Add(new Color(.7f,.7f,.75f));isoCityRefs.Add(null);}}
                if(source.gateLink>0&&source.realm==0&&world.gatesLocked&&!world.GateOpen(source)&&world.gatesFound!=null&&world.gatesFound.Contains(source.y*width+source.x)){isoGates.Add(new Vector2(sx+dry.x,gy+dry.y));isoGateStyles.Add(source.y*width+source.x);/* the gate's cell: its design is drawn again over the mist */isoGateLand.Add(t.terrain);isoGateFit.Add(t.terrain==7?Mathf.Clamp(dryScale,.55f,.85f):1f);isoCityNames.Add(world.LandmarkTitle(0,source));/* over the water below a gateway the plate would hide its reflection, so it goes above the arch */isoCityPos.Add(new Vector2(sx,GateOverWater(source)?gy-76*s:gy));isoCityInk.Add(new Color(1f,.82f,.25f));isoCityRefs.Add(null);}
                if(source.gateLink>0&&GateDrawsLate(source)){lateGates.Add(new LateGate{tile=source,visible=visible,at=new Vector2(sx,gy),tint=GUI.color});}
                else if(source.gateLink>0&&DrawGateSite(source,world.GateOpen(source),visible,sx,gy,s)){}
                else if(source.gateLink>0){var twin=world.GateTwin(source);int kind=world.gatesLocked?PixelArt.SealedGate:source.realm>0?0:twin!=null&&world.RealmDiscovered(0,twin.realm)?twin.realm:0;Texture2D gateTex;if(!gateTextures.TryGetValue(kind,out gateTex)){gateTex=PixelTexture(PixelArt.GatewaySprite(kind));gateTextures[kind]=gateTex;}GUI.DrawTexture(new Rect(sx-PixelArt.AX*s,gy-PixelArt.AY*s,64*s,64*s),gateTex);}
                NoteAmbientGate(source,visible,sx+dry.x,gy+dry.y,t.terrain==7?Mathf.Clamp(dryScale,.55f,.85f):1f);
                if(t.village&&visible){{var camp=VillagePicture();if(camp!=null)DrawSharp(improvement,camp);}DrawCampSmoke(t,improvement,s);if(t.villageOwner>=0){var pole=new Rect(sx+10*s,gy-26*s,Mathf.Max(1,1.5f*s),12*s);Fill(pole,new Color(.3f,.22f,.14f));Fill(new Rect(pole.xMax,pole.y,7*s,5*s),nations[t.villageOwner]);}}
                if(!visible&&!string.IsNullOrEmpty(t.rememberedCity)){GUI.DrawTexture(SettlementRect(sx,gy,s),SettlementTexture(CityVisualEra(0),3,0,t.x+t.y),ScaleMode.ScaleToFit,true);isoCityNames.Add(t.rememberedCity);isoCityPos.Add(new Vector2(sx,gy));isoCityInk.Add(new Color(.6f,.62f,.66f));isoCityRefs.Add(null);}
                GUI.color=old;
                int cell=t.y*width+t.x;City c;viewCities.TryGetValue(cell,out c);if(c!=null&&!(c.owner==0||visible))c=null;
                // A resource is drawn with its own tile (owner report, 11 Nov 2026): the trees of the tiles in front of it cover it, and the
                // animals and units on its tile stand in front of it. It used to go on after every tile, over trees and animals alike.
                if(t.resource>0&&!(townHere&&LookOnMap)){/* no marker under a town: the resource is still there and still counts */var resInk=GUI.color;if(!visible)GUI.color=Remembered;float rx=sx+dry.x,ry=gy+dry.y-(t.terrain==7?10*s:0);if(raised&&OreInField(source)&&HillField(source))ry+=ReliefStand(source,t)*s;/* a hill's fields are laid out on the page (HillRelief), so their open patch is where it would be on level land */if(t.terrain!=7&&OreBesideMine(t,raised)){rx-=11*s;ry+=4*s;}DrawResource(t,new Rect(rx-36*s,ry+15*s-61*s,61*s,61*s));GUI.color=resInk;}
                // A city founded on a river tile is built round the river (owner request, 11 Nov 2026): the town on the drier bank, an
                // outlying quarter on the other where there is room, and the water left open between them.
                if(c!=null&&t.terrain==7&&DrawRiverTown(c,t,sx,gy,s,ground)){if(visible)DrawHearths(c,new Rect(sx-24*s,gy-26*s,48*s,44*s),s,i,j);isoCityNames.Add(c.name);isoCityPos.Add(new Vector2(sx,gy+8*s));isoCityInk.Add(nations[c.owner]);isoCityRefs.Add(c);}
                else if(c!=null&&t.terrain==7){float size=54*s*Mathf.Clamp(dryScale*1.05f,.5f,.74f);DrawCityArt(c,new Rect(sx+dry.x-size/2,gy+dry.y-size*.74f,size,size));if(visible)DrawHearths(c,new Rect(sx+dry.x-size/2,gy+dry.y-size*.74f,size,size),s,i,j);
                    double bfx,bfy,broom;PixelArt.FarBank(world.Hex,RiverMaskOf(t),(t.x*7+t.y*3)%3,out bfx,out bfy,out broom);
                    if(broom>=4){float q=64*s*Mathf.Clamp((float)broom/22f,.24f,.4f),qx=sx+(float)(bfx-.5)*ground.width,qy=gy+(float)(bfy-.5)*ground.height;GUI.DrawTexture(new Rect(qx-q/2,qy-q*.7f,q,q),HamletTexture(c,t.x,t.y),ScaleMode.ScaleToFit,true);}
                    isoCityNames.Add(c.name);isoCityPos.Add(new Vector2(sx,gy));isoCityInk.Add(nations[c.owner]);isoCityRefs.Add(c);}
                else if(c!=null&&LookHillTown(c)){DrawHillTown(c,source,t,sx,sy,s);isoCityNames.Add(c.name);isoCityPos.Add(new Vector2(sx,TownPlateY(c,sx,sy,s)));isoCityInk.Add(nations[c.owner]);isoCityRefs.Add(c);}
                else if(c!=null){var townAt=ShoreTownRect(c,source,TownRect(c,sx,gy,s),s);DrawTownGround(t.terrain,townAt,visible,false);DrawTownPier(c,source,sx,gy,s,true);DrawCityArt(c,townAt);DrawTownGround(t.terrain,townAt,visible,true);DrawTownPier(c,source,sx,gy,s,false);if(visible)DrawHearths(c,townAt,s,i,j);isoCityNames.Add(c.name);isoCityPos.Add(new Vector2(sx,TownPlateY(c,sx,gy,s)));isoCityInk.Add(nations[c.owner]);isoCityRefs.Add(c);}
                // A colony beyond a gateway: a few houses, larger as it grows, under its owner's flag (Colonies.cs).
                {Colony col;if(viewColonies.TryGetValue(cell,out col)&&(col.owner==0||visible)){float cs=64*s*(col.level<=0?.5f:col.level==1?.7f:.84f);/* larger since 1 Jan 2027: a settlement was lost among the trees */GUI.DrawTexture(new Rect(sx-cs/2,gy+TileHalf()*s*.5f-cs*.8f,cs,cs),IsoPicture(6,CityVisualEra(col.owner),col.id&7),ScaleMode.ScaleToFit,true);
                    var pole=new Rect(sx+cs*.3f,gy+TileHalf()*s*.5f-cs*.34f-15*s,Mathf.Max(1,1.5f*s),15*s);Fill(pole,new Color(.3f,.22f,.14f));Fill(new Rect(pole.xMax,pole.y,8*s,5*s),nations[col.owner]);isoCityNames.Add(col.name);isoCityPos.Add(new Vector2(sx,gy));isoCityInk.Add(nations[col.owner]);isoCityRefs.Add(null);}}
                GUI.color=old;
        }
        // Soft cloud shadows used to drift across the map. Off since 29 Dec 2026: over the crisp ground they were blurred smears (owner: "there are
        // areas of tiles that are blurry"), and the owner's rule is no weather, because a turn is many years.
        static readonly bool CloudsDrift=false;
        Texture2D cloudTexture;
        void DrawCloudShadows(float s)
        {
            // One smooth sheet scrolled across the view. It used to be hard-edged blocks in separate rectangles, and as they drifted
            // their rows of blocks and joins crossed the screen as flashing horizontal lines (owner report, 6 Nov 2026).
            if(cloudTexture==null){cloudTexture=PixelTexture(PixelArt.CloudShadows());cloudTexture.wrapMode=TextureWrapMode.Repeat;cloudTexture.filterMode=FilterMode.Bilinear;}
            float tile=128*3*s,t=Time.realtimeSinceStartup;
            float offX=(-(world.Rows?camI*2:camI-camJ)*isoWidth/2+t*9f)%tile,offY=(-(world.Rows?camJ:camI+camJ)*RowPixels(isoWidth)+t*4f)%tile;
            GUI.DrawTextureWithTexCoords(new Rect(0,0,MapW,MapH),cloudTexture,new Rect(-offX/tile,1-(MapH-offY)/tile,MapW/tile,MapH/tile));
        }
        // How far a tile's surface is raised on screen: land (as the player knows it) stands Elev pixels above water.
        float Lift(int x,int y,float s){return 0;}
        // ---------- plotting a road (owner request, 6 Nov 2026) ----------
        // Road mode shows the course from the worker to the pointer as it moves, with what it will cost. Click to build, Shift-click to
        // fix a bend and carry on from there, right-click to cancel.
        readonly List<Tile> roadBends=new List<Tile>();List<Tile> roadPlotted=new List<Tile>();long roadPlotKey=-1;
        List<Tile> RoadCourseTo(Unit u,int x,int y)
        {
            var course=new List<Tile>();int fx=u.x,fy=u.y;
            foreach(var bend in roadBends){course.AddRange(world.RoadCourse(u.owner,fx,fy,bend.x,bend.y));fx=bend.x;fy=bend.y;}
            if(!(x==fx&&y==fy))course.AddRange(world.RoadCourse(u.owner,fx,fy,x,y));return course;
        }
        bool PlotRoadInput(Event e,bool inside,int x,int y)
        {
            var u=Selected();if(u==null||u.type!=1){roadMode=false;roadBends.Clear();return false;}
            if(e.type==EventType.MouseDown&&e.button==1){roadMode=false;roadBends.Clear();status="Road plan cancelled.";e.Use();return true;}
            if(e.type==EventType.MouseDown&&e.button==0&&inside)
            {
                e.Use();var picked=world.At(x,y);if(picked==null)return true;
                if(e.shift){roadBends.Add(picked);roadPlotKey=-1;status="Bend added. Keep plotting.";return true;}
                var course=RoadCourseTo(u,x,y);roadMode=false;roadBends.Clear();
                if(roadHigh){status=PlaceHighway(u,x,y,course);return true;}
                if(course.Count==0&&u.x==x&&u.y==y){status=world.StartJob(u,1)?"Building a road here.":world.JobReason(u,1);return true;}
                status=world.PlanRoad(u,course);return true;
            }
            return false;
        }
        void DrawRoadPlot(Unit u,float s)
        {
            if(u.type!=1)return;var mouse=Event.current.mousePosition;int x,y;bool over=MapView.Contains(mouse)&&!OverHud(mouse)&&IsoPick(mouse,out x,out y);if(!over){x=u.x;y=u.y;}IsoPick(mouse,out x,out y);
            long key;unchecked{key=x*100000L+y;key=key*31+u.x;key=key*31+u.y;key=key*31+roadBends.Count;key=key*2+(roadHigh?1:0);}
            if(key!=roadPlotKey){roadPlotKey=key;roadPlotted=world.At(x,y)!=null?RoadCourseTo(u,x,y):new List<Tile>();ReckonHighway(u);}
            var gold=new Color(1f,.82f,.3f,.95f);float ax,ay;RouteAnchor(u.x,u.y,out ax,out ay);var at=new Vector2(ax,ay);
            foreach(var t in roadPlotted){RouteAnchor(t.x,t.y,out ax,out ay);var to=new Vector2(ax,ay);float length=(to-at).magnitude;if(length<=2*isoWidth&&length>0)for(float d=0;d<length;d+=3){var p=at+(to-at)*(d/length);Fill(new Rect(p.x-2.5f,p.y-2.5f,5,5),new Color(.1f,.07f,.02f,.7f));Fill(new Rect(p.x-1.5f,p.y-1.5f,3,3),gold);}at=to;
                if(roadHigh?world.NewHighwayTile(t):world.NewRoadTile(t)>0){var old=GUI.color;GUI.color=new Color(1f,.82f,.3f,.8f);GUI.DrawTexture(TileRect(ax,ay,s),SelectionPicture());GUI.color=old;}}
            foreach(var bend in roadBends){RouteAnchor(bend.x,bend.y,out ax,out ay);Fill(new Rect(ax-6,ay-6,12,12),new Color(.1f,.07f,.02f,.9f));Fill(new Rect(ax-4,ay-4,8,8),gold);}
            int fresh=roadHigh?world.NewHighwayTiles(highwayPlot):world.NewRoadTiles(roadPlotted),team=Math.Max(1,world.WorkerTeam(u).Count),work=roadHigh?world.NewHighwayWork(u,highwayPlot):fresh*3,turns=Math.Max(1,(work+team-1)/team+roadPlotted.Count/2),upkeep=roadHigh?world.NewHighwayGold(highwayPlot):0;
            bool canHigh=world.HighwayTechMissing(u.owner)=="";var lines=new List<string>{roadHigh?"Upkeep +"+upkeep+" gold a turn":"A road costs nothing to keep"};if(roadHigh&&roadGainLine!="")lines.Add(roadGainLine);if(canHigh)lines.Add(roadHigh?"H: a plain road instead":"H: make it a highway ("+world.NewHighwayGold(highwayPlot)+" gold a turn)");
            float tall=52+lines.Count*19;var panel=new Rect(mouse.x+18,mouse.y+14,300,tall);if(panel.xMax>MapW-4)panel.x=mouse.x-318;if(panel.yMax>MapH-4)panel.y=mouse.y-tall-14;DrawGuideFrame(panel);
            GUI.Label(new Rect(panel.x+8,panel.y+5,panel.width-16,20),roadPlotted.Count==0?"No way there":fresh+(roadHigh?" new highway tile":" new road tile")+(fresh==1?"":"s")+"  •  about "+turns+(turns==1?" turn":" turns"),hudLabel);
            var plotNote=new GUIStyle(hudSmall){wordWrap=false,clipping=TextClipping.Overflow};for(int i=0;i<lines.Count;i++)FitLabel(new Rect(panel.x+8,panel.y+26+i*19,panel.width-16,18),lines[i],plotNote);GUI.Label(new Rect(panel.x+8,panel.y+26+lines.Count*19,panel.width-16,18),"Click: build  •  Shift-click: bend  •  Right-click: cancel",new GUIStyle(plotNote){fontSize=11});
        }
        // A faint dotted line along the way a selected unit's order will go (owner request, 6 Nov 2026). The route is only worked
        // out again when something it depends on changes.
        List<Tile> routeTiles=new List<Tile>();long routeKey=-1;
        void DrawRouteLine(Unit u,float s)
        {
            if(!u.hasOrder&&!u.roadOrder)return;
            int dx=u.roadOrder?u.roadX:u.destinationX,dy=u.roadOrder?u.roadY:u.destinationY;
            unchecked{long key=world.turn;key=key*31+u.id;key=key*31+u.x;key=key*31+u.y;key=key*31+dx;key=key*31+dy;key=key*31+u.moves;key=key*31+world.units.Count;if(key!=routeKey){routeKey=key;routeTiles=world.PlannedRoute(u);}}
            float wide=(world.Hex?2:4)*(diamondView?isoWidth:tilePixels),step=Mathf.Max(3,4*s);
            // A soft dark edge first, then the pale line over it, so it stays readable over forest and snow alike.
            for(int pass=0;pass<2;pass++)
            {
                float half=pass==0?3:1.5f,ax,ay,gap=0;var ink=pass==0?new Color(.05f,.04f,.02f,.22f):new Color(1f,.94f,.72f,.5f);
                RouteAnchor(u.x,u.y,out ax,out ay);var at=new Vector2(ax,ay);
                foreach(var t in routeTiles)
                {
                    RouteAnchor(t.x,t.y,out ax,out ay);var to=new Vector2(ax,ay);float length=(to-at).magnitude;
                    // Each step is one tile; a longer jump is the seam of a round world, so the line picks up again on the far side.
                    if(length<=wide)for(float d=gap;d<length;d+=step){var p=at+(to-at)*(d/length);if(diamondView&&(p.x<-4||p.y<-4||p.x>MapW+4||p.y>MapH+4))continue;Fill(new Rect(p.x-half,p.y-half,half*2,half*2),ink);}
                    gap=length<=wide?Mathf.Repeat(gap-length,step):0;at=to;
                }
            }
        }
        void RouteAnchor(int x,int y,out float sx,out float sy)
        {
            if(diamondView){IsoScreen(x,y,out sx,out sy);return;}
            var r=ClassicRect(x,y);sx=r.center.x;sy=r.center.y;
        }
        // Selection outline, destination marker and stack labels go on top so scenery never hides them.
        void DrawIsoOverlay(float s)
        {
            int width=world.Width;float sx,sy;DrawValleyTiles(s);
            var chosen=Selected();
            if(chosen!=null)
            {
                IsoScreen(chosen.x,chosen.y,out sx,out sy);sy-=Lift(chosen.x,chosen.y,s);
                GUI.DrawTexture(TileRect(sx,sy,s),SelectionPicture());
                DrawSiteSuggestion(chosen,s);
                // The outline runs behind units (owner request, 14 Nov 2026): every unit that overlaps it, on its tile or a neighbour's,
                // is drawn again over it, back to front as before.
                {var ring=TileRect(sx,sy,s);for(int n=0;n<isoUnitDraws.Count;n++)if(isoUnitDraws[n].Value.Overlaps(ring))DrawUnitArt(isoUnitDraws[n].Key,isoUnitDraws[n].Value,isoUnitCounts[n]);}
                DrawRouteLine(chosen,s);if(roadMode)DrawRoadPlot(chosen,s);DrawRoutePreview(chosen,s);
                if(chosen.hasOrder)
                {
                    IsoScreen(chosen.destinationX,chosen.destinationY,out sx,out sy);
                    sy-=Lift(chosen.destinationX,chosen.destinationY,s);var marker=new Rect(sx-10,sy-10,20,20);Fill(marker,new Color(1,.8f,0,.55f));GUI.Label(marker,"X",small);
                }
            }
            else if(cityId>=0)
            {
                var city=world.cities.Find(a=>a.id==cityId);
                if(city!=null){IsoScreen(city.x,city.y,out sx,out sy);sy-=Lift(city.x,city.y,s);GUI.DrawTexture(TileRect(sx,sy,s),SelectionPicture());}
            }
        }
    }
}
