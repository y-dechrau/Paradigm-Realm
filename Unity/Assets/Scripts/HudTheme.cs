using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ParadigmRealm
{
    // The in-game interface in the style of the owner's mockup (30 Oct 2026): the map fills the whole screen and framed navy
    // and gold widgets float over it. Top bar with resources, a navigation rail on the left, research and leaders along the
    // top, notifications on the right, minimap and End Turn bottom right, the unit or city card bottom left, the hovered
    // tile bottom centre. Titles use Cinzel (SIL Open Font Licence, Resources/Fonts); body text stays sans-serif.
    public partial class RealmGame
    {
        // ---------- layout ----------
        // The playing screen fills the whole display (owner request, 15 Nov 2026). The canvas is 800 units tall; on a display wider
        // than 16:10 it is wider than 1280 (MapW), the map fills it, and the HUD keeps to the edges: panels on the right move right
        // by RightShift, centred ones by MidShift. Full-page screens and prompts keep their 1280 design, centred (Centred()).
        public const float MapX=0,MapY=0;
        // Interface size (owner brief, 6 Dec 2026; UiScale.cs): on the playing screen the canvas may be taller than 800 units, which
        // makes everything on it smaller. Panels at the bottom move down by BottomShift; the centred 1280 x 800 frame of prompts
        // moves down by VShift so it stays in the middle. On every full-page screen MapH is 800 and both are nothing.
        public static float MapH=800;
        static float BottomShift{get{return MapH-800;}}
        static float VShift{get{return (MapH-800)/2;}}
        public static float MapW=1280;static bool centredNow;
        static float RightShift{get{return MapW-1280;}}
        static float MidShift{get{return (MapW-1280)/2;}}
        // The whole display, in whichever frame is current.
        static Rect FullCanvas{get{return centredNow?new Rect(-MidShift,-VShift,MapW,MapH):new Rect(0,0,MapW,MapH);}}
        static Rect MapView{get{return new Rect(MapX,MapY,MapW,MapH);}}
        static Rect TopBar{get{return new Rect(0,0,MapW,38);}}
        static readonly Rect ResearchCard=new Rect(174,46,300,52);static Rect UnitCard{get{return new Rect(8,592+BottomShift,410,200);}}static Rect MorePanel{get{return new Rect(8,246+BottomShift,410,340);}}
        static Rect TileCard{get{return new Rect(571+MidShift,740+BottomShift,336,52);}}
        static Rect MiniMap{get{return new Rect(934+RightShift,574+BottomShift,304,156);}}
        static Rect MiniButtons{get{return new Rect(1242+RightShift,574+BottomShift,32,156);}}
        static Rect EndTurnRect{get{return new Rect(1060+RightShift,738+BottomShift,214,54);}}
        static readonly string[] RailScreens={"Economy","Civics","Military","Research","Diplomacy","Religion","Cities","Atlas","Victory","Chronicle"};
        // Military sits below Civics and holds Forces and the old Units screen (owner request, 21 Nov 2026).
        static readonly string[] RailLabels={"Empire","Civics","Military","Research","Diplomacy","Religion","Cities","Realms","Victory","Chronicle"};
        static readonly int[] RailIcons={PixelArt.IconEmpire,PixelArt.IconCivics,PixelArt.IconMilitary,PixelArt.IconResearch,PixelArt.IconDiplomacy,PixelArt.IconFaith,PixelArt.IconCities,PixelArt.IconRealms,PixelArt.IconVictory,PixelArt.IconChronicle,PixelArt.IconIdentity};
        const float RailItem=44;
        static Rect RailRect{get{return new Rect(0,44,166,RailScreens.Length*RailItem+8);}}
        readonly List<Rect> hudRects=new List<Rect>();
        bool moreActions,moveMode,roadMode;
        // A label whose font shrinks (down to minimum) until the whole text fits the box (owner request: nothing cut off).
        // Whether text fits one line of the given width at the style's size or smaller, down to minimum.
        static bool FitsOneLine(string text,GUIStyle style,float width,int minimum){var s=new GUIStyle(style){wordWrap=false,fontSize=minimum};return s.CalcSize(new GUIContent(text)).x<=width;}
        // One line while it stays readable (minOne), otherwise wrapped inside the box and shrunk until it fits: never past the edge
        // (owner rule: no text cut or running off its panel; the Worker's "Auto-developing: on the way to ..." line did, 13 Dec 2026).
        void FitLines(Rect r,string text,GUIStyle style,int minOne=11,int minimum=8){var s=new GUIStyle(style){wordWrap=false,clipping=TextClipping.Overflow,alignment=TextAnchor.MiddleLeft};var g=new GUIContent(text);int top=s.fontSize;
            while(s.fontSize>minOne&&s.CalcSize(g).x>r.width)s.fontSize--;if(s.CalcSize(g).x<=r.width){GUI.Label(r,g,s);return;}
            s.wordWrap=true;s.fontSize=Mathf.Min(top,minOne+1);while(s.fontSize>minimum&&s.CalcHeight(g,r.width)>r.height)s.fontSize--;GUI.Label(r,g,s);}
        void FitLabel(Rect r,string text,GUIStyle style,int minimum=9){var s=new GUIStyle(style){wordWrap=false,clipping=TextClipping.Overflow};while(s.fontSize>minimum&&s.CalcSize(new GUIContent(text)).x>r.width)s.fontSize--;GUI.Label(r,text,s);}
        // Clicks and the mouse wheel reach the map only where no widget is drawn over it.
        bool OverHud(Vector2 p){if(EditorBlocks(p))return true;foreach(var r in hudRects)if(r.Contains(p))return true;return false;}
        bool hudCovered;
        bool UnderFrontPanel(Vector2 p){
            if(CardShown()){if(UnitCard.Contains(p)||moreActions&&MorePanel.Contains(p))return true;Rect site;if(SiteCard(Selected(),out site,out _,out _)&&site.Contains(p))return true;}
            if(NoticeShown()&&NoticeRect.Contains(p)||CallShown()&&CallRect.Contains(p)||AgeCardShown()&&AgeCardRect.Contains(p))return true;
            if(TutorialShown()){var t=TutorialRect();t.x+=MidShift;t.y+=VShift;if(t.Contains(p))return true;}
            if(materialsPanel&&world.buildingMaterials&&MaterialsPanelRect.Contains(p))return true;
            if(miniResOpen&&MiniLayer==ResourcesLayer&&MiniResLayout().Contains(p))return true;
            if(realmMenuOpen&&RealmMenuRect.Contains(p))return true;if(EndTurnListShown()&&EndTurnListRect.Contains(p))return true;
            return false;}
        bool InMap(Vector2 p){return MapView.Contains(p)&&!OverHud(p);}
        // The interface is laid out and drawn several times a frame; what it reads from the world is worked out at most once a frame,
        // and the costly totals a few times a second.
        List<int> metRivalsMemo;int metRivalsFrame=-1;
        List<int> MetRivals(){if(metRivalsMemo!=null&&metRivalsFrame==Time.frameCount)return metRivalsMemo;metRivalsFrame=Time.frameCount;metRivalsMemo=new List<int>(5);for(int o=1;o<world.civCount&&metRivalsMemo.Count<5;o++)if(world.met[o])metRivalsMemo.Add(o);return metRivalsMemo;}
        int hudTimber,hudStone,hudBudget,hudOwnCities,hudCalm,hudScience,hudFood,hudFaith,hudResearchTurns,hudEra,hudTurn=-1;float hudAt;World hudWorld;
        void RefreshHudNumbers(){
            // Between turns only what the player does changes them: they are worked out again a moment after a press or a key, and every few
            // seconds in any case, but not while the map is moving (30 Dec 2026: three times a second, they stopped a large realm's game for 25 ms).
            float since=Time.realtimeSinceStartup-hudAt;if(hudWorld==world&&hudTurn==world.turn&&(since<.3f||!hudAsked&&(since<3||MapMoving)))return;hudWorld=world;hudTurn=world.turn;hudAt=Time.realtimeSinceStartup;hudAsked=false;
            int lap=Lap.Now;Lap.To(14);world.Lend(true);try{WorkOutHudNumbers();}finally{world.Lend(false);Lap.To(lap);}
        }
        bool hudAsked;
        // A press, or a key other than those that move the map.
        void NoteHudAsk(Event e){if(e.type==EventType.MouseUp||e.type==EventType.KeyUp&&e.keyCode!=KeyCode.UpArrow&&e.keyCode!=KeyCode.DownArrow&&e.keyCode!=KeyCode.LeftArrow&&e.keyCode!=KeyCode.RightArrow)hudAsked=true;}
        void WorkOutHudNumbers(){
            hudBudget=world.Budget(0)[2];hudOwnCities=0;hudCalm=0;hudScience=0;foreach(var c in world.cities)if(c.owner==0){hudOwnCities++;if(!world.Disorder(c))hudCalm++;hudScience+=world.Yield(c)[2];}
            int need;hudFood=world.FoodBalance(0,out need);hudFaith=world.FaithPerTurn(0);if(world.buildingMaterials){var mat=world.MaterialIncome(0);hudTimber=mat[0];hudStone=mat[1];var net=world.MaterialNetNext(0);hudTimberNet=net[0];hudStoneNet=net[1];}hudResearchTurns=world.research>=0?world.ResearchTurns(world.research,0):-1;hudEra=world.Era(0);
        }
        Rect LeaderRect(int i){return new Rect(1274+RightShift-(i+1)*80,46,74,96);}
        // The current message (what just happened or why an order failed) leads, then the newest log entries of this turn and last.
        List<string> notesMemo;int notesTurn=-1,notesLog=-1;string notesStatus;World notesWorld;
        List<string> RecentNotes(){if(notesMemo!=null&&notesWorld==world&&notesTurn==world.turn&&notesLog==world.logEpoch&&notesStatus==status)return notesMemo;notesWorld=world;notesTurn=world.turn;notesLog=world.logEpoch;notesStatus=status;notesMemo=WorkOutNotes();return notesMemo;}
        // notesPlace runs beside the notes: the tile each one happened on, -1 for none, -2 for the message of the moment
        // (NoticePlaces.cs; owner order, 20 Dec 2026).
        List<int> notesPlace=new List<int>();
        List<string> WorkOutNotes(){string now="Turn "+world.turn+":",last="Turn "+(world.turn-1)+":";var notes=new List<string>();notesPlace=new List<int>();if(!string.IsNullOrEmpty(status)){notes.Add(status);notesPlace.Add(-2);}for(int k=0;k<world.log.Count;k++){string l=world.log[k];if(!l.StartsWith(now)&&!l.StartsWith(last))continue;if(notes.Count>=3)break;string text=l.Substring(l.IndexOf(':')+1).Trim();if(text!=status){notes.Add(text);notesPlace.Add(world.LogPlace(k));}else if(notesPlace.Count>0&&notesPlace[0]==-2&&world.LogPlace(k)>=0)notesPlace[0]=world.LogPlace(k);}return notes;}
        // Selecting a note takes you to what it is about: its place on the map; for the message of the moment, the unit or town
        // in hand. A note about nothing on the map opens the Chronicle, as every note did before.
        int noteFlashCell=-1;float noteFlashAt=-99;
        void OpenNote(int i){RecentNotes();int place=i<notesPlace.Count?notesPlace[i]:-1;if(place==-2){var u=Selected();var c=world.cities.Find(a=>a.owner==0&&a.id==cityId);place=u!=null?u.y*world.Width+u.x:c!=null?c.y*world.Width+c.x:-1;}
         if(place<0||place>=world.tiles.Length){OpenDetails("Chronicle");return;}var t=world.tiles[place];globeZoom=false;FocusTile(t.x,t.y);noteFlashCell=place;noteFlashAt=Time.realtimeSinceStartup;}
        // Each note is as tall as its text needs (owner report, 14 Nov 2026: long notes were cut off at a fixed 46 units).
        Rect NoteRect(int i){float y=MetRivals().Count>0?150:46;var notes=RecentNotes();for(int k=0;k<i&&k<notes.Count;k++)y+=NoteHeight(notes[k])+6;return new Rect(1040+RightShift,y,234,i<notes.Count?NoteHeight(notes[i]):46);}
        float NoteHeight(string text){if(hudSmall==null)return 46;return Mathf.Max(46,Mathf.Ceil(hudSmall.CalcHeight(new GUIContent(text),188))+12);}
        bool CardShown(){return Selected()!=null||world.cities.Any(a=>a.owner==0&&a.id==cityId);}
        void BuildHudRects()
        {
            hudRects.Clear();if(world==null)return;
            hudRects.Add(TopBar);hudRects.Add(RailRect);hudRects.Add(ResearchCard);AddGoalRect(hudRects);hudRects.Add(MiniMap);hudRects.Add(MiniButtons);hudRects.Add(MiniLayerTab);if(miniLayerOpen)hudRects.Add(MiniLayerList);if(MiniLayer==ResourcesLayer){hudRects.Add(MiniResBar);if(miniResOpen)hudRects.Add(MiniResLayout());}if(realmMenuOpen)hudRects.Add(RealmMenuRect);hudRects.Add(EndTurnRect);if(EndTurnListShown())hudRects.Add(EndTurnListRect);hudRects.Add(TileCard);
            if(materialsPanel&&world.buildingMaterials)hudRects.Add(MaterialsPanelRect);if(CardShown())hudRects.Add(UnitCard);if(moreActions&&CardShown())hudRects.Add(MorePanel);
            for(int i=0;i<MetRivals().Count;i++)hudRects.Add(LeaderRect(i));
            for(int i=0;i<RecentNotes().Count;i++)hudRects.Add(NoteRect(i));AddNewsRects(hudRects);
            {Rect site;if(CardShown()&&SiteCard(Selected(),out site,out _,out _))hudRects.Add(site);}
            // The tutorial panel takes its own clicks (its Next, Hide and End buttons), not the map underneath.
            // The tutorial panel is drawn in the centred frame, so its box is moved into the map's frame here.
            if(TutorialShown()){var tr=TutorialRect();tr.x+=MidShift;tr.y+=VShift;hudRects.Add(tr);}
            if(NoticeShown())hudRects.Add(NoticeRect);if(CallShown())hudRects.Add(CallRect);if(AgeCardShown())hudRects.Add(AgeCardRect);
            if(RealmBannerShown())hudRects.Add(RealmBannerRect);

        }

        // ---------- type and icons ----------
        Font displayFont;GUIStyle hudTitle,hudLabel,hudSmall,hudNumber,hudCentre,hudCaption,endTurnStyle,keyCapStyle;
        void HudStyles()
        {
            if(hudTitle!=null)return;
            displayFont=Resources.Load<Font>("Fonts/Cinzel");
            hudTitle=new GUIStyle(GUI.skin.label){fontSize=17,fontStyle=FontStyle.Bold,wordWrap=false,clipping=TextClipping.Clip};if(displayFont!=null)hudTitle.font=displayFont;hudTitle.normal.textColor=UiGold;
            hudLabel=new GUIStyle(GUI.skin.label){fontSize=14,wordWrap=false,clipping=TextClipping.Clip};hudLabel.normal.textColor=UiText;
            hudSmall=new GUIStyle(hudLabel){fontSize=12,wordWrap=true};hudSmall.normal.textColor=UiMuted;
            hudNumber=new GUIStyle(hudLabel){fontSize=14,alignment=TextAnchor.MiddleRight};
            hudCentre=new GUIStyle(hudLabel){fontSize=12,alignment=TextAnchor.MiddleCenter};
            hudCaption=new GUIStyle(hudTitle){fontSize=14};
            endTurnStyle=new GUIStyle(GUI.skin.button){fontSize=22,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,padding=new RectOffset(0,0,0,6)};if(displayFont!=null)endTurnStyle.font=displayFont;
            var goldFace=PanelTexture(new Color(.78f,.6f,.3f),new Color(.98f,.86f,.5f),true);var goldHover=PanelTexture(new Color(.88f,.7f,.36f),new Color(1f,.92f,.62f),true);
            foreach(var s in new[]{endTurnStyle.normal,endTurnStyle.focused})s.background=goldFace;endTurnStyle.hover.background=goldHover;endTurnStyle.active.background=goldHover;
            foreach(var s in new[]{endTurnStyle.normal,endTurnStyle.hover,endTurnStyle.active,endTurnStyle.focused})s.textColor=new Color(.16f,.1f,.04f);
            keyCapStyle=new GUIStyle(hudCentre){fontSize=10};keyCapStyle.normal.textColor=UiText;
            // Panel headings across the game use the same lettering.
            if(displayFont!=null){title.font=displayFont;heading.font=displayFont;}title.normal.textColor=UiGold;heading.normal.textColor=UiGold;
        }
        Texture2D Icon(int k){return UiIcon(k)??IsoPicture(8,k,0);}
        void DrawIcon(int k,Rect r){GUI.DrawTexture(r,Icon(k),ScaleMode.ScaleToFit,true);}
        void Bar(Rect r,float fraction,Color ink){Fill(r,UiTrough);Fill(new Rect(r.x,r.y,r.width*Mathf.Clamp01(fraction),r.height),ink);Fill(new Rect(r.x,r.y,r.width*Mathf.Clamp01(fraction),1),Color.Lerp(ink,Color.white,.4f));}
        // A framed button with an icon over a caption; "active" shows the teal pressed state of the mockup.
        bool HudButton(Rect r,int icon,string caption,bool active=false)
        {
            bool clicked=GUI.Button(r,"");
            if(active)Fill(new Rect(r.x+2,r.y+2,r.width-4,r.height-4),new Color(UiButtonActive.r,UiButtonActive.g,UiButtonActive.b,.9f));
            DrawIcon(icon,new Rect(r.center.x-11,r.y+3,22,22));FitLabel(new Rect(r.x+2,r.yMax-20,r.width-4,18),caption,hudCentre);
            return clicked;
        }
        int SciencePerTurn(){RefreshHudNumbers();return hudScience;}

        // ---------- the whole HUD ----------
        void DrawHud()
        {
            bool idle=!guide&&!confirmNew&&pendingUnit==-1&&!PromptOpen()&&!turnRunning;GUI.enabled=idle;
            // Panels drawn later lie in front, but a control drawn first takes a click first: where one of them covers the pointer,
            // the menu and cards behind neither light up nor take the press (owner report, 25 Nov 2026).
            hudCovered=UnderFrontPanel(Event.current.mousePosition);if(hudCovered&&Event.current.type==EventType.MouseDown)GUI.enabled=false;
            DrawRail();DrawResearchCard();DrawGoals();DrawLeaders();DrawNotices();DrawWorldNews();DrawMiniMap();
            hudCovered=false;GUI.enabled=idle;
            if(CardShown()){if(moreActions)DrawMoreActions();DrawUnitCard();DrawSiteCard(Selected());}else moreActions=false;
            DrawTileCard();DrawBuildNotice();DrawRivalCall();DrawAgeCard();

            GUI.enabled=idle&&world.result=="";

            if(turnRunning){GUI.enabled=true;GUI.Box(EndTurnRect,"");GUI.Label(new Rect(EndTurnRect.x,EndTurnRect.y+6,EndTurnRect.width,20),"The world moves...",hudCentre);EraBar(new Rect(EndTurnRect.x+12,EndTurnRect.y+32,EndTurnRect.width-24,10),Mathf.Min(turnStep,world.civCount)/(float)Math.Max(1,world.civCount));GUI.enabled=false;}
            else if(GameEnded())DrawGameEndButton();
            else{
            if(GUI.Button(EndTurnRect,"END TURN",endTurnStyle))RequestEndTurn();
            DrawEndTurnCount();}DrawEndTurnList();
            GUI.enabled=true;
            DrawTopBar();DrawMaterialsPanel();DrawLeaderTip();
            // Full tile details (movement, settlement advice, units present) while Alt is held.
            if(tooltips&&Event.current.alt&&idle)DrawTileTooltip();
        }
        void DrawTopBar()
        {
            HudStyles();RefreshHudNumbers();
            // In a centred screen (city, details) the bar still spans the whole display.
            var bar=TopBar;if(centredNow)bar.x-=MidShift;float shift=centredNow?MidShift:RightShift;
            Fill(bar,new Color(.035f,.055f,.095f,.96f));Fill(new Rect(bar.x,bar.yMax-2,bar.width,1),UiGold);Fill(new Rect(bar.x,bar.yMax-1,bar.width,1),new Color(0,0,0,.6f));
            // The compass-rose emblem and name on a gold-framed plate, as in the mockup.
            {var plate=new Rect(2,1,228,36);GUI.Box(plate,"");var logo=UiTex("logo");if(logo!=null)GUI.DrawTexture(new Rect(6,0,38,38),logo,ScaleMode.ScaleToFit,true);else DrawIcon(PixelArt.IconRealms,new Rect(12,7,24,24));FitLabel(new Rect(50,8,172,26),"PARADIGM  REALM",hudTitle,11);}
            int budget=hudBudget,ownCities=hudOwnCities,calm=hudCalm;
            // Resources as in the mockup: a large painted icon, the amount, and the change per turn in green (red when falling).
            // Hovering an item names it.
            var items=new[]{
                new KeyValuePair<int,string[]>(PixelArt.IconGold,new[]{world.gold.ToString(),(budget>=0?"+":"")+budget+(world.nations[0].arrears>0?"  IN DEBT":""),"Gold in the treasury and the change per turn"+GoldTooltipDetail()}),
                new KeyValuePair<int,string[]>(PixelArt.IconScience,new[]{"","+"+SciencePerTurn(),"Science per turn"}),
                new KeyValuePair<int,string[]>(PixelArt.IconFood,new[]{world.FoodStateName(0),(hudFood>=0?"+":"")+hudFood,"Food for the army: "+world.FoodStateName(0)}),
                new KeyValuePair<int,string[]>(PixelArt.IconFaith,new[]{world.FaithChoices(0)>=Teachings.Choices?"":world.nations[0].faith+"/"+world.FaithCost(0),"+"+hudFaith,world.FaithChoices(0)>=Teachings.Choices?"Faith per turn: all four choices are made, and it helps your faith spread":"Faith gathered for the next choice, and faith per turn"}),
                new KeyValuePair<int,string[]>(PixelArt.IconAge,new[]{TechnologyCatalog.EraNames[hudEra]+(world.AgeOf(0)!=World.AgeNormal?" · "+World.AgeNames[world.AgeOf(0)].Replace(" Age",""):""),"","Your age"}),
                new KeyValuePair<int,string[]>(PixelArt.IconOrder,new[]{ownCities==0?"—":(calm*100/ownCities)+"%","","Cities in order"})};
            float x=244;string hoverTip=null;var mouse=Event.current.mousePosition;
            var deltaUp=new GUIStyle(hudLabel){fontSize=12};deltaUp.normal.textColor=new Color(.45f,.85f,.4f);var deltaDown=new GUIStyle(deltaUp);deltaDown.normal.textColor=new Color(.95f,.4f,.3f);
            var amount=new GUIStyle(hudLabel){fontSize=15};if(displayFont!=null)amount.font=displayFont;
            foreach(var item in items)
            {
                float start=x;DrawIcon(item.Key,new Rect(x,4,30,30));x+=34;
                if(item.Value[0]!=""){float w=amount.CalcSize(new GUIContent(item.Value[0])).x;GUI.Label(new Rect(x,8,w+4,24),item.Value[0],amount);x+=w+6;}
                if(item.Value[1]!=""){var st=item.Value[1].StartsWith("-")?deltaDown:deltaUp;float w=st.CalcSize(new GUIContent(item.Value[1])).x;GUI.Label(new Rect(x,11,w+4,20),item.Value[1],st);x+=w+4;}
                if(new Rect(start,2,x-start,34).Contains(mouse))hoverTip=item.Value[2];
                x+=18;Fill(new Rect(x-10,9,1,20),new Color(UiGold.r,UiGold.g,UiGold.b,.45f));
            }
            // Timber and stone, the building materials (21 Nov 2026), with the resource pictures as icons.
            if(world.buildingMaterials)for(int mat=0;mat<2;mat++){float start=x;var tex=SpriteSlot(mat==0?"res-53":"res-69");if(tex!=null)GUI.DrawTexture(new Rect(x,4,30,30),tex,ScaleMode.ScaleToFit,true);x+=34;if(mat==0)materialsAnchor=x;int net=mat==0?hudTimberNet:hudStoneNet;string have=(mat==0?world.nations[0].timber:world.nations[0].stone).ToString(),inc=(net>=0?"+":"−")+Math.Abs(net);
                float w1=amount.CalcSize(new GUIContent(have)).x;GUI.Label(new Rect(x,8,w1+4,24),have,amount);x+=w1+6;var deltaStyle=net>=0?deltaUp:deltaDown;float w2=deltaStyle.CalcSize(new GUIContent(inc)).x;GUI.Label(new Rect(x,11,w2+4,20),inc,deltaStyle);x+=w2+4;
                {var hit=new Rect(start,2,x-start,34);if(hit.Contains(mouse)&&!materialsPanel)hoverTip=(mat==0?"Timber":"Stone")+": "+(mat==0?world.nations[0].timber:world.nations[0].stone)+" in store; next turn "+(mat==0?hudTimber:hudStone)+" produced, "+((mat==0?hudTimber:hudStone)-net)+" drawn by work under way, "+(net>=0?"+":"")+net+" added to storage. Click for where it comes from and goes.";
                 if(Event.current.type==EventType.MouseDown&&Event.current.button==0&&hit.Contains(Event.current.mousePosition)&&!cityScreen&&detailsScreen==""){materialsPanel=!materialsPanel;Event.current.Use();}}x+=18;Fill(new Rect(x-10,9,1,20),new Color(UiGold.r,UiGold.g,UiGold.b,.45f));}
            if(hoverTip!=null){var size=hudSmall.CalcSize(new GUIContent(hoverTip));var tr=new Rect(Mathf.Min(mouse.x,1270+shift-size.x-12),40,size.x+12,size.y+6);Fill(tr,new Color(.05f,.08f,.16f,.95f));Fill(new Rect(tr.x,tr.yMax-1,tr.width,1),UiGold);GUI.Label(new Rect(tr.x+6,tr.y+3,size.x+2,size.y),hoverTip,hudSmall);}
            {float tx=Math.Max(x,1036+shift);string turnText="Turn "+world.turn,year=world.Calendar(),one=turnText+"  •  "+year;float room=1192+shift-tx-26;
             // On a 16:10 screen the stores leave no room for the turn and the year on one line: they go on two small lines instead of being cut.
             if(hudLabel.CalcSize(new GUIContent(one)).x<=room){DrawIcon(PixelArt.IconTurn,new Rect(tx,8,22,22));GUI.Label(new Rect(tx+26,9,room,22),one,hudLabel);}
             else{var two=new GUIStyle(hudLabel){fontSize=11,wordWrap=false,clipping=TextClipping.Overflow,alignment=TextAnchor.MiddleLeft};float need=Mathf.Max(two.CalcSize(new GUIContent(turnText)).x,two.CalcSize(new GUIContent(year)).x);bool icon=room>=need;float lx=icon?tx+26:tx;if(icon)DrawIcon(PixelArt.IconTurn,new Rect(tx,8,22,22));GUI.Label(new Rect(lx,4,1192+shift-lx,15),turnText,two);GUI.Label(new Rect(lx,19,1192+shift-lx,15),year,two);}}
            bool enabled=GUI.enabled;GUI.enabled=!confirmNew&&pendingUnit==-1&&!turnRunning;
            if(GUI.Button(new Rect(1196+shift,5,34,28),""))guide=true;DrawIcon(PixelArt.IconHelp,new Rect(1201+shift,7,24,24));
            if(GUI.Button(new Rect(1236+shift,5,38,28),"")){pauseMenu=true;GUIUtility.ExitGUI();}DrawIcon(PixelArt.IconMenu,new Rect(1243+shift,7,24,24));
            GUI.enabled=enabled;
        }
        void DrawRail()
        {
            // The left menu after the mockup: a gold-framed column of gold-trimmed bars, each a painted icon and its name.
            var rail=RailRect;GUI.Box(rail,"");
            int offers=world.offers.Count(o=>o.to==0&&o.status==0&&o.expires>world.turn);
            var railLabel=new GUIStyle(hudLabel){fontSize=14,alignment=TextAnchor.MiddleLeft};if(displayFont!=null)railLabel.font=displayFont;
            for(int i=0;i<RailScreens.Length;i++)
            {
                var r=new Rect(rail.x+5,rail.y+5+i*RailItem,rail.width-10,RailItem-3);bool over=r.Contains(Event.current.mousePosition)&&GUI.enabled&&!hudCovered;
                DrawButtonFace(r,over);var art=RailScreens[i]=="Religion"?UiTex("icon-religion"):UiIcon(RailIcons[i]);
                var iconRect=new Rect(r.x+14,r.y+5,r.height-10,r.height-10);if(art!=null)GUI.DrawTexture(iconRect,art,ScaleMode.ScaleToFit,true);else DrawIcon(RailIcons[i],iconRect);
                railLabel.normal.textColor=over?new Color(1f,.9f,.6f):UiText;FitLabel(new Rect(iconRect.xMax+6,r.y,r.xMax-iconRect.xMax-30,r.height),RailLabels[i],railLabel,10);
                if(RailScreens[i]=="Atlas")RealmMenuInput(r);// right-click: the worlds you know (RealmMenu.cs)
                if(GUI.Button(r,"",GUIStyle.none)){realmMenuOpen=false;OpenRailScreen(RailScreens[i]);}
                if(RailScreens[i]=="Diplomacy"&&offers>0){var b=new Rect(r.xMax-24,r.y+4,16,16);Fill(b,new Color(.75f,.18f,.14f));GUI.Label(b,offers.ToString(),hudCentre);}
            }
        }
        void DrawResearchCard()
        {
            var r=ResearchCard;bool clicked=GUI.Button(r,"");if(world.research>=0)GlowBorder(r,GlowSilver);
            var well=new Rect(r.x+6,r.y+6,40,40);Fill(well,UiTrough);DrawIcon(PixelArt.IconResearch,new Rect(well.x+8,well.y+8,24,24));
            if(world.research<0){GUI.Label(new Rect(r.x+56,r.y+15,230,22),"Choose research",hudCaption);}
            else
            {
                int cost=world.ResearchCost(world.research,0),done=world.science;RefreshHudNumbers();int turns=hudResearchTurns;
                // Science and turns together, always (owner brief, 6 Dec 2026): "12 / 60  ·  5 turns".
                string figures=done+" / "+cost+"  ·  "+(turns<0?"no science":turns+(turns==1?" turn":" turns"));float fw=Mathf.Min(r.width-56-70,hudNumber.CalcSize(new GUIContent(figures)).x+4);
                FitLabel(new Rect(r.x+56,r.y+6,r.width-56-fw-16,22),World.TechNames[world.research],hudCaption);FitLabel(new Rect(r.xMax-10-fw,r.y+7,fw,20),figures,hudNumber);
                EraBar(new Rect(r.x+56,r.y+32,r.width-68,8),done/(float)Math.Max(1,cost));
            }
            if(clicked){researchScreen=true;detailsScreen="";ResetMapGesture();GUI.FocusControl(null);GUIUtility.ExitGUI();}
        }
        // Leaders you have met, with how they feel about you; click to open Diplomacy with them.
        string leaderTip;
        // The portrait's reasons, drawn last so nothing covers it: a wrapped box left of the portraits.
        void DrawLeaderTip(){if(string.IsNullOrEmpty(leaderTip))return;var st=new GUIStyle(hudSmall){wordWrap=true};float w=360,h=st.CalcHeight(new GUIContent(leaderTip),w-12)+8;var m=Event.current.mousePosition;var tr=new Rect(Mathf.Clamp(m.x-w-12,8,MapW-w-8),Mathf.Clamp(m.y+12,40,780-h),w,h);Fill(tr,new Color(.05f,.08f,.16f,.96f));Fill(new Rect(tr.x,tr.y,tr.width,1),UiGold);Fill(new Rect(tr.x,tr.yMax-1,tr.width,1),UiGold);GUI.Label(new Rect(tr.x+6,tr.y+4,w-12,h-8),leaderTip,st);leaderTip=null;}
        void DrawLeaders()
        {
            var met=MetRivals();
            for(int i=0;i<met.Count;i++)
            {
                int o=met[i];var r=LeaderRect(i);bool clicked=GUI.Button(r,"");var n=world.nations[o];
                var face=new Rect(r.x+4,r.y+4,r.width-8,r.height-40);var art=Portrait(n.portrait,world.Era(o));
                if(art!=null)DrawPortrait(face,art);else{Fill(face,nations[o%nations.Length]*.6f);GUI.Label(face,world.NationName(o).Substring(0,1),hudTitle);}
                if(world.AtWar(0,o)){Fill(new Rect(r.x,r.y,r.width,2),new Color(.85f,.2f,.15f));Fill(new Rect(r.x,r.yMax-2,r.width,2),new Color(.85f,.2f,.15f));}
                // The attitude in a word and what is on their mind (owner brief, 27 Nov 2026: two masks alike at +33 and +80 said nothing);
                // the reasons, trust history and interest on hover.
                int opinion=world.Opinion(o,0);Color mood=opinion>10?new Color(.35f,.8f,.4f):opinion<-10?new Color(.9f,.3f,.25f):new Color(.95f,.78f,.3f);
                DrawIcon(opinion>10?PixelArt.IconMoodGood:opinion<-10?PixelArt.IconMoodBad:PixelArt.IconMoodNeutral,new Rect(r.x+4,r.yMax-35,16,16));var score=new GUIStyle(hudLabel){fontSize=11};score.normal.textColor=mood;FitLabel(new Rect(r.x+22,r.yMax-36,r.width-24,18),Attitudes.Names[world.Attitude(o,0)],score,8);
                {string issue=world.ActiveIssue(o,0);if(issue!=""){var ist=new GUIStyle(hudLabel){fontSize=10,alignment=TextAnchor.MiddleCenter};ist.normal.textColor=new Color(.95f,.78f,.4f);FitLabel(new Rect(r.x+2,r.yMax-18,r.width-4,16),issue,ist,7);}}
                if(r.Contains(Event.current.mousePosition)&&!hudCovered)leaderTip=world.LeaderSummary(o);
                if(clicked){diplomacyPartner=o;diplomacyDirect=true;OpenDetails("Diplomacy");}
            }
        }
        void DrawNotices()
        {
            var notes=RecentNotes();
            for(int i=0;i<notes.Count;i++)
            {
                var r=NoteRect(i);if(GUI.Button(r,"")){OpenNote(i);GUIUtility.ExitGUI();}
                DrawIcon(i==0&&notes[i]==status?PixelArt.IconHelp:PixelArt.IconChronicle,new Rect(r.x+8,r.y+11,24,24));string text=notes[i];
                GUI.Label(new Rect(r.x+40,r.y+5,r.width-46,r.height-8),text,hudSmall);
            }
        }
        // The known world in miniature with the visible area outlined; click or drag to move the view.
        void DrawMiniMap()
        {
            GUI.Box(MiniMap,"");var inner=MiniInner;
            Fill(inner,MiniUnknown);MiniRepaintStep();
            float vx,vy,vw,vh;
            if(diamondView&&world.Rows){float tw=isoWidth,rowH=RowPixels(tw);vx=camI-MapW/2/tw;vw=MapW/tw;vy=camJ-MapH/2/rowH;vh=MapH/rowH;}
            else if(diamondView){// The diagonal view covers a turned square of the grid; outline the grid rectangle around it.
                float lo=float.MaxValue,hi=float.MinValue,top=float.MaxValue,bottom=float.MinValue;foreach(var p in new[]{new Vector2(0,0),new Vector2(MapW,0),new Vector2(0,MapH),new Vector2(MapW,MapH)}){float tw=isoWidth,th=tw*PixelArt.DH/PixelArt.DW,a=(p.x-IsoCentreX)/(tw/2),b=(p.y-IsoCentreY)/(th/2),gi=camI+(a+b)/2,gj=camJ+(b-a)/2;lo=Mathf.Min(lo,gi);hi=Mathf.Max(hi,gi);top=Mathf.Min(top,gj);bottom=Mathf.Max(bottom,gj);}
                vx=lo;vy=top;vw=hi-lo;vh=bottom-top;}
            else{vx=mapScroll.x/tilePixels;vy=mapScroll.y/ClassicRowHeight();vw=MapW/tilePixels;vh=MapH/ClassicRowHeight();}
            vy-=ViewTop;if(Event.current.type==EventType.Repaint)MiniFollow(new Rect(vx/world.Width,vy/ViewRows,vw/world.Width,vh/ViewRows));
            var drawn=MiniDrawn();float sx=drawn.width/world.Width,sy=drawn.height/ViewRows;MiniDetailStep(drawn);
            // Everything on the mini-map is clipped to its frame, whatever its own zoom (MiniMapZoom.cs).
            // A round world wraps east-west (owner request, 4 Dec 2026: "you should just be able to keep panning and it'll take you back
            // to the start"): the world is drawn again beside itself, so the window and the view frame carry on past either edge.
            bool wrap=world.Sphere;int[] copies=wrap?new[]{-1,0,1}:new[]{0};
            GUI.BeginGroup(inner);
            // The whole picture on every copy first, then the close-up, which may lie across the place where the world meets itself.
            foreach(int k in copies){var flat=new Rect(drawn.x-inner.x+k*drawn.width,drawn.y-inner.y,drawn.width,drawn.height);if(flat.xMax<0||flat.x>inner.width)continue;
                // The copies overlap by a pixel, so no hairline shows where the world meets itself.
                GUI.DrawTexture(wrap?new Rect(flat.x-.5f,flat.y,flat.width+1,flat.height):flat,miniTexture,ScaleMode.StretchToFill);}
            foreach(int k in copies)DrawMiniDetail(new Rect(drawn.x-inner.x+k*drawn.width,drawn.y-inner.y,drawn.width,drawn.height),inner.width);
            foreach(int k in copies){var flat=new Rect(drawn.x-inner.x+k*drawn.width,drawn.y-inner.y,drawn.width,drawn.height);if(flat.xMax<0||flat.x>inner.width)continue;DrawMiniTrade(flat);
                var seen=Rect.MinMaxRect(Mathf.Max(0,flat.x),Mathf.Max(0,flat.y),Mathf.Min(inner.width,flat.xMax),Mathf.Min(inner.height,flat.yMax));DrawMiniMarks(flat,seen);}
            GUI.EndGroup();DrawMiniLayerControls();
            // Zoomed in on a round world the copies fill the panel from side to side.
            bool fills=wrap&&drawn.width>inner.width;
            var part=Rect.MinMaxRect(fills?inner.x:Mathf.Max(inner.x,drawn.x),Mathf.Max(inner.y,drawn.y),fills?inner.xMax:Mathf.Min(inner.xMax,drawn.xMax),Mathf.Min(inner.yMax,drawn.yMax));
            GUI.BeginGroup(part);var edge=new Color(1,1,1,.95f);
            foreach(int k in copies){var local=new Rect(drawn.x+(vx+k*world.Width)*sx-part.x,drawn.y+vy*sy-part.y,vw*sx,vh*sy);if(local.xMax<0||local.x>part.width)continue;
            // What the map shows: a faint pane with bright corners, so the land inside it can still be read.
            Fill(local,new Color(1,1,1,.07f));var faint=new Color(1,1,1,.45f);Fill(new Rect(local.x,local.y,local.width,1),faint);Fill(new Rect(local.x,local.yMax-1,local.width,1),faint);Fill(new Rect(local.x,local.y,1,local.height),faint);Fill(new Rect(local.xMax-1,local.y,1,local.height),faint);
            {float cl=Mathf.Min(8,Mathf.Min(local.width,local.height)/3);foreach(int q in new[]{0,1,2,3}){float cx=(q&1)==0?local.x:local.xMax-cl,cy=q<2?local.y:local.yMax-2;Fill(new Rect(cx,cy,cl,2),edge);Fill(new Rect((q&1)==0?local.x:local.xMax-2,q<2?local.y:local.yMax-cl,2,cl),edge);}}}
            GUI.EndGroup();
            var e=Event.current;
            // On a round world the copy under the pointer answers for it.
            var under=drawn;if(wrap){float shift=Mathf.Floor((e.mousePosition.x-drawn.x)/drawn.width);under.x+=shift*drawn.width;}
            DrawMiniTip(under);
            if((e.type==EventType.MouseDown||e.type==EventType.MouseDrag)&&e.button==0&&part.Contains(e.mousePosition)&&GUI.enabled)
            {int tx=Mathf.Clamp((int)((e.mousePosition.x-under.x)/sx),0,world.Width-1),ty=ViewTop+Mathf.Clamp((int)((e.mousePosition.y-drawn.y)/sy),0,ViewRows-1);globeZoom=false;FocusTile(tx,ty);e.Use();}
            // Three buttons: the classic view and its button are gone (owner, 21 Dec 2026).
            float bh=(MiniButtons.height-8)/3;
            if(GUI.Button(new Rect(MiniButtons.x,MiniButtons.y,MiniButtons.width,bh),"")){if(diamondView)IsoZoom(1);else ClassicZoom(8);}DrawIcon(PixelArt.IconZoomIn,new Rect(MiniButtons.x+4,MiniButtons.y+bh/2-12,24,24));
            if(GUI.Button(new Rect(MiniButtons.x,MiniButtons.y+bh+4,MiniButtons.width,bh),"")){if(diamondView)IsoZoom(-1);else ClassicZoom(-8);}DrawIcon(PixelArt.IconZoomOut,new Rect(MiniButtons.x+4,MiniButtons.y+bh*1.5f+4-12,24,24));
            // Tile yields on the map, on and off (owner request, 13 Dec 2026; TileYields.cs).
            {var yieldButton=new Rect(MiniButtons.x,MiniButtons.y+bh*2+8,MiniButtons.width,bh);if(GUI.Button(yieldButton,""))ToggleTileYields();DrawIcon(PixelArt.IconFood,new Rect(MiniButtons.x+4,MiniButtons.y+bh*2.5f+8-12,24,24));
             if(TileYieldsOn){var lit=GUI.color;GUI.color=UiGold;GUI.DrawTexture(new Rect(yieldButton.x+1,yieldButton.yMax-4,yieldButton.width-2,3),Texture2D.whiteTexture);GUI.color=lit;}
             if(yieldButton.Contains(e.mousePosition)){string tip=TileYieldsOn?"Hide tile yields (Y)":"Show what every tile yields (Y)";var size=small.CalcSize(new GUIContent(tip));var tipRect=new Rect(e.mousePosition.x-size.x-26,e.mousePosition.y-size.y-10,size.x+12,size.y+6);Fill(tipRect,new Color(.05f,.08f,.16f,.95f));Fill(new Rect(tipRect.x,tipRect.yMax-1,tipRect.width,1),new Color(.85f,.68f,.3f));GUI.Label(new Rect(tipRect.x+6,tipRect.y+3,size.x,size.y),tip,small);}}
        }
        // The selected unit or city: picture, name, health or growth, key figures and the main actions. "More" opens every
        // other action in a panel above the card.
        void DrawUnitCard()
        {
            var r=UnitCard;GUI.Box(r,"");var u=Selected();var c=u==null?world.cities.Find(a=>a.owner==0&&a.id==cityId):null;
            var picture=new Rect(r.x+10,r.y+10,128,118);Fill(new Rect(picture.x,picture.y,picture.width,picture.height*.55f),new Color(.42f,.6f,.78f));Fill(new Rect(picture.x,picture.y+picture.height*.55f,picture.width,picture.height*.45f),new Color(.32f,.5f,.24f));
            Fill(new Rect(picture.x,picture.y+picture.height*.55f,picture.width,2),new Color(.5f,.66f,.38f));
            float tx=r.x+150,tw=r.width-160;
            if(u!=null)
            {
                var art=GuardPose(u)??UnitStanding(u);/* the unit as it is drawn on the map now, never the old code-drawn guard (owner, 13 Dec 2026) */GUI.DrawTexture(new Rect(picture.x+4,picture.y+2,picture.width-8,picture.height-4),art,ScaleMode.ScaleToFit,true);
                FitLabel(new Rect(tx,r.y+8,tw-6,24),world.UnitName(u).ToUpper(),hudTitle);
                Bar(new Rect(tx,r.y+36,tw-6,8),u.hp/10f,u.hp>6?UiAccent:u.hp>3?new Color(.95f,.75f,.3f):new Color(.9f,.3f,.25f));
                DrawIcon(PixelArt.IconRoad,new Rect(tx,r.y+49,20,20));GUI.Label(new Rect(tx+26,r.y+49,120,22),"Movement",hudLabel);GUI.Label(new Rect(tx,r.y+49,tw-8,22),u.moves+" / "+world.MaxMoves(u),hudNumber);
                DrawIcon(PixelArt.IconMilitary,new Rect(tx,r.y+70,20,20));GUI.Label(new Rect(tx+26,r.y+70,120,22),"Strength",hudLabel);GUI.Label(new Rect(tx,r.y+70,tw-8,22),World.Attack[u.type]+" / "+World.Defence[u.type],hudNumber);
                // What the unit is doing, on its own line (owner request), with the time left for jobs and journeys; rank below.
                string doing=world.Activity(u);if(!u.unfed&&(u.job>0||u.hasOrder))doing+=" — "+world.Remaining(u);if(u.stack!=0)doing=world.StackOf(u).Count+" in stack: "+doing;
                FitLines(new Rect(tx,r.y+91,tw-8,27),doing,new GUIStyle(hudLabel){fontSize=13,normal={textColor=UiGold}});
                // The whole line inside the card: first the short form of the victories, then without plain gear.
                {string rank=World.RankText(u),gear=world.GearText(u),tie=world.TieText(u);var least=new GUIStyle(hudSmall){fontSize=8,wordWrap=false};Func<string,bool> wide=t=>least.CalcSize(new GUIContent(t)).x>tw-8;
                 if(wide(rank+gear+tie))rank=rank.Replace("next rank at","next at");if(wide(rank+gear+tie)&&gear.Contains("Common"))gear="";if(wide(rank+gear+tie)&&rank.IndexOf(" (")>0)rank=rank.Substring(0,rank.IndexOf(" ("));
                 FitLabel(new Rect(tx,r.y+118,tw-8,16),rank+gear+tie,hudSmall,7);}
                DrawUnitActions(u,new Rect(r.x+10,r.y+136,r.width-20,56));
            }
            else if(c!=null)
            {
                DrawCardTown(c,picture);
                FitLabel(new Rect(tx,r.y+8,tw-6,24),c.name.ToUpper(),hudTitle);
                var y=world.Yield(c);{string sizeText="Size "+c.pop;float sizeW=hudLabel.CalcSize(new GUIContent(sizeText)).x+10;GUI.Label(new Rect(tx,r.y+36,sizeW,22),sizeText,hudLabel);string join=c.owner==0?CardJoinLine(c):"";if(join!=""){var keepJ=GUI.color;GUI.color=join.StartsWith("Cut off")?new Color(1f,.62f,.48f):new Color(.66f,.88f,.7f);FitLabel(new Rect(tx+sizeW,r.y+38,tw-sizeW-6,20),join,hudSmall,8);GUI.color=keepJ;}}
                DrawIcon(PixelArt.IconFood,new Rect(tx,r.y+60,20,20));GUI.Label(new Rect(tx+24,r.y+60,40,22),(y[0]>=0?"+":"")+y[0],hudLabel);
                DrawIcon(PixelArt.IconShields,new Rect(tx+70,r.y+60,20,20));GUI.Label(new Rect(tx+94,r.y+60,40,22),y[1].ToString(),hudLabel);
                DrawIcon(PixelArt.IconScience,new Rect(tx+140,r.y+60,20,20));GUI.Label(new Rect(tx+164,r.y+60,40,22),y[2].ToString(),hudLabel);
                int b=c.buildingProject>=0?c.buildingProject:c.build;int progress=c.buildingProject>=0?c.buildingProduction:c.production;
                GUI.Label(new Rect(tx,r.y+86,tw,22),b>=0?world.BuildNameFor(c,b):"Nothing in production",hudSmall);if(b>=0)Bar(new Rect(tx,r.y+108,tw-6,6),progress/(float)Math.Max(1,world.CostFor(c,b)),UiAccent);
                var row=new Rect(r.x+10,r.y+136,r.width-20,56);
                if(HudButton(new Rect(row.x,row.y,row.width/2-4,row.height),PixelArt.IconCities,"Open city"))OpenCity(c);
                if(HudButton(new Rect(row.x+row.width/2+4,row.y,row.width/2-4,row.height),PixelArt.IconNext,"Next unit"))NextUnit();
            }
        }
        void DrawUnitActions(Unit u,Rect row)
        {
            var actions=new List<KeyValuePair<int,string>>();bool idle=GUI.enabled&&world.result=="";
            // A worker standing in a city can only cancel, fortify or heal, keep sentry, move off or be disbanded (owner request, 8 Nov 2026).
            bool cityWorker=world.WorkerInCity(u);
            actions.Add(new KeyValuePair<int,string>(PixelArt.IconMove,"Move"));
            if(u.type==0)actions.Add(new KeyValuePair<int,string>(PixelArt.IconFound,"Found"));
            // Workers always show Road, Farm, Mine and Clear (woodland); a job the civilisation lacks the technology for is greyed
            // out (owner request). Fort and the rest are in More.
            if(u.type==1){actions.Add(new KeyValuePair<int,string>(PixelArt.IconRoad,"Road"));actions.Add(new KeyValuePair<int,string>(PixelArt.IconCities,"Connect"));actions.Add(new KeyValuePair<int,string>(PixelArt.IconFood,"Farm"));actions.Add(new KeyValuePair<int,string>(PixelArt.IconShields,"Mine"));if(World.Wooded(world.At(u.x,u.y)))actions.Add(new KeyValuePair<int,string>(PixelArt.IconAxe,"Clear"));else if(!cityWorker&&world.HighwayTechMissing(0)=="")actions.Add(new KeyValuePair<int,string>(PixelArt.IconRoad,"Highway"));}
            if(u.type==World.PriestUnit&&world.At(u.x,u.y)!=null&&world.At(u.x,u.y).gateLink>0&&!world.GateOpen(world.At(u.x,u.y)))actions.Add(new KeyValuePair<int,string>(PixelArt.IconRealms,"Unseal"));
            // Any unit standing on a sealed gateway can open the gateway panel (investigate, then choose how to open it). Until its seal is
            // read the place is only a landmark, so the order is "Examine" (GateLandmarks.cs).
            if(world.At(u.x,u.y)!=null&&world.At(u.x,u.y).gateLink>0)actions.Insert(Math.Min(1,actions.Count),new KeyValuePair<int,string>(PixelArt.IconRealms,world.GateExplained(0,world.At(u.x,u.y))?"Gateway":"Examine"));
            if(u.type==3&&world.ColonyGround(u)&&world.ColonyReason(u)=="")actions.Add(new KeyValuePair<int,string>(PixelArt.IconRealms,"Foothold"));
            // A ship with passengers: Offload wakes them so they can be sent ashore (owner order, 20 Dec 2026).
            if(World.CargoSpace(u.type)>0&&world.Cargo(u).Count>0)actions.Insert(1,new KeyValuePair<int,string>(PixelArt.IconNext,"Offload"));
            if(World.CanExplore(u.type))actions.Add(new KeyValuePair<int,string>(PixelArt.IconExplore,"Explore"));
            actions.Add(new KeyValuePair<int,string>(PixelArt.IconSkip,"Skip"));
            if(World.Power[u.type]>0&&!World.IsNaval(u.type)&&!world.KingdomNoFortify(u))actions.Add(new KeyValuePair<int,string>(PixelArt.IconFortify,u.fortified?"Wake":"Fortify"));
            else if(u.type!=1)actions.Add(new KeyValuePair<int,string>(PixelArt.IconSentry,u.sentry?"Wake":"Sentry"));
            bool canStack=!World.IsNaval(u.type)&&world.UnitsToStack(u).Count>1;if(canStack&&u.type!=1)actions.Insert(1,new KeyValuePair<int,string>(PixelArt.IconMilitary,u.stack!=0?"Unstack":"Stack"));
            // On a tile of mixed units, one click gathers every unit of this kind (owner request).
            bool sameKind=canStack&&u.type!=1&&world.SameTypeHere(u)>=2&&world.UnitsToStack(u).Count>world.SameTypeHere(u);if(sameKind)actions.Insert(2,new KeyValuePair<int,string>(PixelArt.IconCities,"All "+world.SameTypeHere(u)));
            actions=actions.Take(u.type==1?6:sameKind?6:canStack?5:4).ToList();actions.Add(new KeyValuePair<int,string>(PixelArt.IconMore,moreActions?"Less":"More"));
            float w=(row.width-(actions.Count-1)*6)/actions.Count;
            for(int i=0;i<actions.Count;i++)
            {
                var a=actions[i];bool active=a.Value=="Explore"&&u.exploring||a.Value=="Connect"&&u.connectOrder&&u.connectGoal<0||a.Value=="Road"&&u.connectOrder&&u.connectGoal>=0||a.Value=="Wake"||a.Value=="Less"||a.Value=="Move"&&moveMode||a.Value=="Road"&&roadMode&&!roadHigh||a.Value=="Highway"&&roadMode&&roadHigh||a.Value=="Unstack";
                int barJob=a.Value=="Road"?1:a.Value=="Farm"?2:a.Value=="Mine"?3:a.Value=="Clear"?5:0;
                bool enabled=GUI.enabled;GUI.enabled=enabled&&!(cityWorker&&(barJob>1||a.Value=="Skip"||barJob==1&&TownRoadWhy(u)!=""))&&(idle||a.Key==PixelArt.IconMore)&&(barJob==0||world.JobTechMissing(u.owner,barJob)=="");
                TutMark("act:"+a.Value,new Rect(row.x+i*(w+6),row.y,w,row.height));
                if(HudButton(new Rect(row.x+i*(w+6),row.y,w,row.height),a.Key,a.Value,active))
                {
                    switch(a.Value)
                    {
                        case "Move":moveMode=!moveMode;status=moveMode?"Click a destination for the "+world.UnitName(u)+" (right-click cancels).":"";break;
                        case "Found":Found();break;
                        case "Offload":{string why=world.OffloadReason(u);if(why!=""){status=why;break;}var ashore=world.Offload(u);var firstOff=ashore.FirstOrDefault(world.CanLand)??ashore[0];selected=firstOff.id;cityId=-1;moveMode=true;status=world.UnitName(firstOff)+" is awake: click the land beside the "+World.UnitNames[u.type]+" where it goes ashore."+(ashore.Count>1?" The others aboard are awake too.":"");break;}
                        case "Stack":status=world.JoinStack(u)?"These units now move together. Soldiers protect any civilians with them.":"";break;
                        case "Unstack":world.LeaveStack(u);status="Stack broken up.";break;
                        case var all when all.StartsWith("All "):world.JoinType(u);status="All the "+World.UnitNames[u.type]+" units here now move together.";break;
                        case "Road":if(roadMode&&roadHigh)HighwayKey(u);else RoadKey(u);break;
                        case "Highway":HighwayKey(u);break;
                        // Connect: join the cut-off towns to the capital, one after another (ConnectTowns.cs). A second click stops it.
                        case "Connect":if(u.connectOrder&&u.connectGoal<0){world.CancelActivity(u);status="The worker stops joining towns.";}else status=world.OrderConnect(u);break;
                        case "Farm":case "Mine":case "Clear":{int job=a.Value=="Farm"?2:a.Value=="Clear"?5:3;string reason=world.WorkerTeam(u).Select(m=>world.JobReason(m,job)).FirstOrDefault(s=>s!="")??"";if(OldRoadAsks(u,job))break;world.EndConnectOrder(u);if(!world.StartJob(u,job))status=reason;break;}
                        case "Gateway":case "Examine":OpenGatePanel(world.At(u.x,u.y));break;
                        case "Foothold":{var planted=world.FoundColony(u);status=planted!=null?"Foothold planted: "+planted.name+". It becomes a colony once supplies reach it.":world.ColonyReason(u);if(planted!=null)selected=-1;break;}
                    case "Unseal":{var gateTile=world.At(u.x,u.y);string why=world.RiteReason(u);if(why!=""||!world.PerformRite(u))status=why;else{status="The rite is done: the gateway opens.";StartGateScene(gateTile);}break;}
                        case "Explore":if(u.exploring)world.CancelActivity(u);else world.AutoExplore(u);break;
                        case "Skip":world.SkipTurn(u);status=world.UnitName(u)+" skips this turn.";break;
                        case "Fortify":case "Wake":if(World.Power[u.type]>0&&!World.IsNaval(u.type)&&!world.KingdomNoFortify(u)){bool fortify=!u.fortified;world.CancelActivity(u);u.fortified=fortify;}else{bool watch=!u.sentry;world.CancelActivity(u);u.sentry=watch;}break;
                        case "Sentry":world.CancelActivity(u);u.sentry=true;break;
                        default:moreActions=!moreActions;break;
                    }
                }
                GUI.enabled=enabled;
            }
        }
        // Why the Connect order cannot be given, worked out at most once a second (it searches for a way; never every event).
        string connectWhy="";long connectWhyKey=-1;float connectWhyAt=-99;
        string ConnectWhy(Unit u){float now=Time.realtimeSinceStartup;long key=((long)u.id*4001+world.turn)*8191+u.y*world.Width+u.x;if(connectWhyKey!=key||now-connectWhyAt>5f||now<connectWhyAt){connectWhy=world.ConnectReason(u);connectWhyKey=key;connectWhyAt=now;}return connectWhy;}
        // Every other action of the selected unit or city (the former side panel), in a framed panel above the card.
        void DrawMoreActions()
        {
            GUI.Box(MorePanel,"");GUILayout.BeginArea(new Rect(MorePanel.x+14,MorePanel.y+12,MorePanel.width-28,MorePanel.height-24));sideScroll=GUILayout.BeginScrollView(sideScroll);
            var c=world.cities.Find(a=>a.owner==0&&a.id==cityId);var u=Selected();
            if(u!=null)
            {
                GUILayout.Label("All orders",heading);
                bool enabled=GUI.enabled;GUI.enabled=enabled&&world.result=="";
                // Auto develop: the worker picks its own jobs each turn (roads, farms, mines, clearing) until told otherwise.
                if(u.type==1&&Button(u.autoWork?"Stop auto develop":"Auto develop")){bool on=!u.autoWork;world.SetAutoWork(u,on);status=on?"Worker set to auto develop.":"Auto develop stopped.";}if(u.type==1&&tutorialGame&&Event.current.type==EventType.Repaint)TutMark("more:auto",GUILayoutUtility.GetLastRect(),new Vector2(MorePanel.x+14,MorePanel.y+12)-sideScroll,MorePanel);
                if(world.WorkerInCity(u))GUI.enabled=false;
                if(u.type==1&&Button("Road to a destination [R, then click; Shift-click bends]"))RoadKey(u);if(u.type==1)HighwayOrders(u);
                if(u.type==1&&world.WorkerInCity(u)){bool wasR=GUI.enabled;bool laying=u.connectOrder&&u.connectGoal>=0;string whyR=laying?"":TownRoadWhy(u);GUI.enabled=enabled&&world.result==""&&whyR=="";if(Button(laying?"Stop laying the road":"Lay the road into this town")){if(laying){world.CancelActivity(u);status="The worker stops laying the road.";}else{status=world.OrderTownRoad(u);townRoadKey=-1;}}GUI.enabled=wasR;if(whyR!="")GUILayout.Label(whyR,small);}
                if(u.type==1){bool was=GUI.enabled;string whyNot=u.connectOrder&&u.connectGoal<0?"":ConnectWhy(u);GUI.enabled=enabled&&world.result==""&&whyNot=="";if(Button(u.connectOrder&&u.connectGoal<0?"Stop joining towns":"Connect towns to the capital")){if(u.connectOrder&&u.connectGoal<0){world.CancelActivity(u);status="The worker stops joining towns.";}else status=world.OrderConnect(u);}GUI.enabled=was;if(whyNot!="")GUILayout.Label(whyNot,small);}
                // Every worker activity stays listed; those needing an unknown technology are greyed out and say which (owner request).
                if(u.type==1){GUILayout.Label("Worker activities",body);int team=world.WorkerTeam(u).Count;foreach(int job in new[]{1,HighwayRules.Job,2,3,5,4,World.CampJob}){if(job==5&&!World.Wooded(world.At(u.x,u.y)))continue;if(job==World.CampJob&&(world.At(u.x,u.y).owner==u.owner||world.CampKind(u.owner,world.At(u.x,u.y))<0&&!World.Wooded(world.At(u.x,u.y))))continue;string missing=world.JobTechMissing(u.owner,job,world.At(u.x,u.y));bool was=GUI.enabled;GUI.enabled=was&&missing=="";bool clearFirst=missing==""&&world.ClearsFirst(u,job);string label=World.JobNames[job]+(missing!=""?" — "+missing:clearFirst?" (clears the trees first: "+((world.JobWork(u,5)+team-1)/team)+" + "+((world.JobWork(u,job)+team-1)/team)+" turns)":" ("+((world.JobWork(u,job)+team-1)/team)+" turns)");if(Button(label)){string reason=world.WorkerTeam(u).Select(a=>world.JobReason(a,job)).FirstOrDefault(r=>r!="")??"";if(!OldRoadAsks(u,job)){world.EndConnectOrder(u);if(!world.StartJob(u,job))status=reason;}}GUI.enabled=was;}}
                GUI.enabled=enabled&&world.result=="";
                if(u.hasOrder){GUILayout.Label("Destination: "+u.destinationX+", "+u.destinationY,body);if(Button("Cancel movement order [X]"))world.CancelActivity(u);}
                GUI.enabled=enabled;
            }
            DrawFoundationPanel(u);
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
        // The tile under the pointer (or under the selected unit): terrain, river, owner and yields.
        float tileCardGrow;GUIStyle tileCardText;
        void DrawTileCard()
        {
            tileCardGrow=0;Tile t=null;int x,y;var mouse=Event.current.mousePosition;
            // With the pointer on the strip above, the card stays small, so that it never grows up into the strip (RealmsUI.cs).
            if(OnRealmBanner(mouse)){GUI.Box(TileCard,"");GUI.Label(new Rect(TileCard.x,TileCard.y+15,TileCard.width,22),"Point at the map to inspect a tile",hudCentre);return;}
            if(InMap(mouse)&&MapTileAt(mouse,out x,out y))t=world.KnownTile(world.At(x,y));
            if(t==null){var u=Selected();if(u!=null)t=world.KnownTile(world.At(u.x,u.y));}
            // Units on the tile (owner request): a line each above the tile's own description, growing the card upwards.
            var present=t!=null&&t.seen?world.units.Where(a=>a.x==t.x&&a.y==t.y&&(a.owner==0||world.Visible(t.x,t.y))).OrderByDescending(a=>a.id==selected).ThenByDescending(a=>World.Power[a.type]).ToList():new List<Unit>();
            int unitLines=Math.Min(3,present.Count)+(present.Count>3?1:0);
            if(t==null||!t.seen){GUI.Box(TileCard,"");GUI.Label(new Rect(TileCard.x,TileCard.y+15,TileCard.width,22),t==null?"Point at the map to inspect a tile":"Unexplored",hudCentre);return;}
            var v=world.TileYield(t);bool known=t.resource>0&&world.ResourceKnown(0,t.resource);if(t.resource>0&&!known){v[0]-=World.ResourceFood[t.resource];v[1]-=World.ResourceShields[t.resource];v[2]-=World.ResourceTrade[t.resource];}
            var features=new List<string>{(world.SeaOf(world.At(t.x,t.y))>0?world.LandName(world.SeaOf(world.At(t.x,t.y)))+", shallow enough to stand in at the gateway":world.LandName(t.terrain,t.x,t.y))+(World.HillWoods(world.At(t.x,t.y))?(" with "+(world.FantasyLand?world.LandName(world.At(t.x,t.y).woods==2?11:1,t.x,t.y).ToLower():world.At(t.x,t.y).woods==2?"jungle":"woods")+" (+1 shield; clear before farming or mining)"):"")+(World.TerrainDefence(t.terrain)>0?" (defence +"+World.TerrainDefence(t.terrain)+")":"")};if(t.road)features.Add(world.HighwayHere(t)?"Highway"+(t.terrain==7&&world.HasBridges(0)?" and bridge":"")+" (+"+HighwayRules.Moves+" movement)":World.Forested(t.terrain)?"Trail":t.terrain==7?world.HasBridges(0)?"Road and bridge":"Road and ford (slow until Bridge Building)":"Road");if(t.farm)features.Add("Farm");else if(World.Desert(world.At(t.x,t.y))&&t.owner==0&&world.DesertFarmMissing(0)!="")features.Add("too dry to farm until "+TechnologyCatalog.Called(World.DesertFarmTech));if(t.mine)features.Add("Mine");if(t.fort)features.Add("Fort");if(known)features.Add(World.ResourceNames[t.resource]);
            {var beast=world.wildlife&&world.Visible(t.x,t.y)?world.AnimalAt(t.x,t.y):null;if(beast!=null)features.Add(world.AnimalLabel(beast));var den=world.wildlife?world.DenAt(t.x,t.y):null;if(den!=null&&(den.seen||world.Visible(t.x,t.y)))features.Add(world.DenLabel(den));}if(world.barbarians){var raider=world.Visible(t.x,t.y)?world.RaiderAt(t.x,t.y):null;if(raider!=null)features.Add(world.RaiderLabel(raider));var camp=world.CampAt(t.x,t.y);if(camp!=null&&(camp.seen||world.Visible(t.x,t.y)))features.Add(world.CampLabel(camp));}
            // Tribal villages (owner request): named on the card, with the civilisation they joined if any.
            {var ruinTile=world.At(t.x,t.y);if(ruinTile!=null&&ruinTile.oldSite>0)features.Add(world.OldSiteText(ruinTile,world.Visible(t.x,t.y)));else if(ruinTile!=null&&ruinTile.ruin)features.Add("Relic site");if(ruinTile!=null&&world.OldRoadShown(ruinTile,t))features.Add(world.OldRoadText(0)+" (+"+World.OldRoadBonus+" movement)");if(world.OldBridgeWays(ruinTile,t)!=0)features.Add(world.HasTech(0,OldRoads.Tech)?"Ruined bridge of the old world":"The Giants' Bridge, broken");}
            // Ancient gateways name their world once you have been there.
            {var gateTile=world.At(t.x,t.y);if(gateTile!=null&&gateTile.gateLink>0){int far=world.GateTwin(gateTile).realm;features.Add(gateTile.realm>0?"Ancient gateway home":!world.GateExplained(0,gateTile)?world.LandmarkTitle(0,gateTile):world.LandmarkTitle(0,gateTile)+" to the "+World.RealmNames[far]);}}
            if(t.blight>0){string sick=world.HushText(world.At(t.x,t.y));if(sick!="")features.Insert(1,sick);if(world.Visible(t.x,t.y)&&world.TroddenDown(world.At(t.x,t.y)))features.Add("Trodden down by a Hillback: easy to cross");}
            {string story=world.StoryText(t.x,t.y);if(story!="")features.Add(story);}
            {var live=world.At(t.x,t.y);if(live!=null&&live.village)features.Add(live.villageOwner>=0?"Village (joined "+world.NationName(live.villageOwner)+")":"Tribal village");}
            // Border influence: how far a rival has swung this tile (it changes hands at 90%).
            {var live=world.At(t.x,t.y);if(live!=null&&live.swayCiv>=0&&live.sway>0)features.Add("Influence "+live.sway+"% to "+world.NationName(live.swayCiv));}
            // The box grows upwards until every word shows: wrapped description lines first, then a line for each unit (owner request).
            if(tileCardText==null)tileCardText=new GUIStyle(hudCentre){wordWrap=true,clipping=TextClipping.Overflow};
            string described=string.Join("  •  ",features.ToArray());float wrapped=tileCardText.CalcHeight(new GUIContent(described),TileCard.width-16),extra=Mathf.Max(0,wrapped-20);tileCardGrow=extra+unitLines*19;
            {var grown=new Rect(TileCard.x,TileCard.y-tileCardGrow,TileCard.width,TileCard.height+tileCardGrow);
             GUI.Box(grown,"");TutMark("hud:tile",grown);GUI.Label(new Rect(TileCard.x+8,TileCard.y+4-extra,TileCard.width-16,20+extra),described,tileCardText);
             float ly=grown.y+4;foreach(var a in present.Take(3)){string line=(a.owner==0?"":world.NationName(a.owner)+" ")+world.UnitName(a)+"  •  Attack "+World.Attack[a.type]+" / Defence "+World.Defence[a.type]+"  •  Health "+a.hp+"/10"+(a.owner==0?"  •  "+world.Activity(a):"");var ink=new GUIStyle(hudCentre);ink.normal.textColor=a.owner==0?UiGold:nations[a.owner];FitLabel(new Rect(grown.x+6,ly,grown.width-12,18),line,ink,8);ly+=19;}
             if(present.Count>3)GUI.Label(new Rect(grown.x,ly,grown.width,18),"and "+(present.Count-3)+" more",hudCentre);}
            float cx=TileCard.center.x-96;
            DrawIcon(PixelArt.IconFood,new Rect(cx,TileCard.y+26,20,20));GUI.Label(new Rect(cx+22,TileCard.y+26,40,20),"+"+v[0],hudLabel);
            DrawIcon(PixelArt.IconShields,new Rect(cx+64,TileCard.y+26,20,20));GUI.Label(new Rect(cx+86,TileCard.y+26,40,20),"+"+v[1],hudLabel);
            DrawIcon(PixelArt.IconTrade,new Rect(cx+128,TileCard.y+26,20,20));GUI.Label(new Rect(cx+150,TileCard.y+26,40,20),"+"+v[2],hudLabel);
        }
        // City name plates on the map: framed navy plate, crown for a capital, name and size; your own cities also show what
        // they are building and how far it has come.
        GUIStyle plateLine,plateMaking;
        string CityMakingLine(City c){bool u=c.build>=0,b=c.buildingProject>=0;return !u&&!b?"Nothing in production":(u?world.BuildNameFor(c,c.build):"")+(u&&b?"  •  ":"")+(b?world.BuildNameFor(c,c.buildingProject):"");}
        void DrawCityPlate(City c,string name,Vector2 top,Color ink)
        {
            // Owner request (31 Oct): a small see-through plate, name and size on one line plus a thin production bar for
            // your cities; what is being built shows when the pointer is over the plate. Drawn in map order, so units on
            // the tiles in front stay on top of it.
            HudStyles();if(plateLine==null){plateLine=new GUIStyle(hudCaption){fontSize=11,wordWrap=false,clipping=TextClipping.Clip,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(0,0,0,0)};}
            bool own=c!=null&&c.owner==0;string label=name.ToUpper();bool capital=c!=null&&c.owner>=0&&world.nations[c.owner].capital==c.id;
            // The whole name always shows: the plate widens to fit it, and only very long names step the type down (owner request).
            var nameStyle=new GUIStyle(plateLine){clipping=TextClipping.Overflow};float lead=capital?33:22,tail=c!=null?26:6;float textW=nameStyle.CalcSize(new GUIContent(label)).x;
            while(nameStyle.fontSize>8&&lead+textW+tail>240){nameStyle.fontSize--;textW=nameStyle.CalcSize(new GUIContent(label)).x;}
            // What the city is making goes under its name, small, and the plate widens only as far as it must (owner request).
            string making=own?CityMakingLine(c):null;if(plateMaking==null)plateMaking=new GUIStyle(plateLine){fontSize=10,fontStyle=FontStyle.Normal,font=hudLabel.font,normal={textColor=UiText}};
            float w=Mathf.Max(70,lead+textW+tail);if(making!=null)w=Mathf.Min(240,Mathf.Max(w,plateMaking.CalcSize(new GUIContent(making)).x+12));float h=own?36:20;var r=new Rect(top.x-w/2,top.y,w,h);
            Fill(r,new Color(.04f,.06f,.12f,.72f));Fill(new Rect(r.x,r.y,2,r.height),ink);
            if(c!=null){var plateFlag=FlagTexture(c.owner);if(plateFlag!=null)GUI.DrawTexture(new Rect(r.x+4,r.y+5,15,10),plateFlag,ScaleMode.StretchToFill,true);}
            if(capital)DrawIcon(PixelArt.IconCrown,new Rect(r.x+20,r.y+4,12,12));
            GUI.Label(new Rect(r.x+lead,r.y+1,textW+4,19),label,nameStyle);
            if(c!=null)GUI.Label(new Rect(r.xMax-22,r.y+1,18,19),c.pop.ToString(),new GUIStyle(plateLine){alignment=TextAnchor.MiddleRight});
            if(own)
            {
                FitLabel(new Rect(r.x+6,r.y+18,w-10,14),making,plateMaking,7);
                int b=c.buildingProject>=0?c.buildingProject:c.build;int progress=c.buildingProject>=0?c.buildingProduction:c.production;
                if(b>=0)Bar(new Rect(r.x+4,r.yMax-3,w-8,2),progress/(float)Math.Max(1,world.CostFor(c,b)),UiAccent);
                if(plateHoverProbe||r.Contains(Event.current.mousePosition)){string line=PlateTurnsLine(c);// The note is as tall as its own text needs, so nothing is cut off at the bottom (owner report, 10 Nov 2026).
                    var tipStyle=new GUIStyle(hudSmall){wordWrap=false,clipping=TextClipping.Overflow,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(0,0,0,0)};var need=tipStyle.CalcSize(new GUIContent(line));float tipH=Mathf.Max(22,Mathf.Ceil(need.y)+8);
                    var tip=new Rect(r.x,r.yMax+2,Mathf.Max(w,need.x+14),tipH);Fill(tip,new Color(.04f,.06f,.12f,.94f));GUI.Label(new Rect(tip.x+7,tip.y,tip.width-10,tip.height),line,tipStyle);}
            }
        }
    }
}
