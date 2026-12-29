using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ParadigmRealm
{
    public partial class RealmGame
    {
        bool loadScreen,researchScreen;
        string detailsScreen="",loadError="",deleteCandidate;
        internal float cityLandZoom=1f;Vector2 buildingListScroll,unitListScroll,loadScroll,researchScroll,detailsScroll,cityMapScroll,builtScroll,unitQueueScroll,buildingQueueScroll;
        GUIStyle tileLabel;
        void OpenLoadScreen(){loadScreen=true;loadError="";deleteCandidate=null;loadScroll=Vector2.zero;ResetMapGesture();GUI.FocusControl(null);GUIUtility.ExitGUI();}
        void DrawLoadScreen()
        {
            GUI.Box(new Rect(250,100,780,600),"");GUI.Label(new Rect(280,125,600,40),"Load game",title);
            GUI.Label(new Rect(280,170,700,32),"Choose a manual save or autosave. Loading replaces the current session.",body);
            string[] files=new string[0];try{files=Directory.GetFiles(Application.persistentDataPath,"earth-*.json").OrderByDescending(File.GetLastWriteTimeUtc).ToArray();}catch(Exception e){loadError=e.Message;}
            GUILayout.BeginArea(new Rect(280,215,720,365));loadScroll=GUILayout.BeginScrollView(loadScroll);
            if(files.Length==0)GUILayout.Label("No saved games found.",body);
            foreach(var file in files){
                string shown=Path.GetFileNameWithoutExtension(file);
                if(deleteCandidate==file){
                    GUILayout.BeginHorizontal();GUILayout.Label("Delete "+shown+"? This cannot be undone.",body);
                    if(GUILayout.Button("Yes, delete",button,GUILayout.Width(120),GUILayout.Height(30))){DeleteSaveFile(file);GUIUtility.ExitGUI();}
                    if(GUILayout.Button("Cancel",button,GUILayout.Width(90),GUILayout.Height(30)))deleteCandidate=null;
                    GUILayout.EndHorizontal();continue;
                }
                string label=shown+" — "+File.GetLastWriteTime(file).ToString("dd MMM yyyy HH:mm");
                GUILayout.BeginHorizontal();
                if(Button(label)){LoadFile(file);if(status.StartsWith("Could not load"))loadError=status;else{loadScreen=false;pauseMenu=false;GUIUtility.ExitGUI();}}
                if(GUILayout.Button("Delete",button,GUILayout.Width(90),GUILayout.Height(30)))deleteCandidate=file;
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();GUILayout.EndArea();GUI.Label(new Rect(280,590,720,55),loadError,small);
            if(GUI.Button(new Rect(780,645,220,35),"Back",button)||(Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Escape)){loadScreen=false;GUI.FocusControl(null);GUIUtility.ExitGUI();}
        }
        // Deletes one saved game (and its backup copy). Only files in the saves folder named earth-*.json are accepted.
        void DeleteSaveFile(string file){
            try{
                string name=Path.GetFileName(file);
                if(!name.StartsWith("earth-")||!name.EndsWith(".json"))throw new Exception("Only saved games can be deleted.");
                if(File.Exists(file))File.Delete(file);
                if(File.Exists(file+".bak"))File.Delete(file+".bak");
                if(File.Exists(file+".tmp"))File.Delete(file+".tmp");
                loadError="Deleted "+Path.GetFileNameWithoutExtension(file)+".";
            }catch(Exception e){loadError="Could not delete: "+e.Message;}
            deleteCandidate=null;
        }
        void OpenDetails(string name){detailsScreen=name;if(name=="Religion")religionTab=0;faithsView=false;religionDetail=false;diplomacyDiscuss=false;diplomacyChooser=name=="Diplomacy"&&!diplomacyDirect;diplomacyDirect=false;researchScreen=false;detailsScroll=Vector2.zero;ResetMapGesture();GUI.FocusControl(null);GUIUtility.ExitGUI();}
        void DrawDetailsScreen()
        {
            if(detailsScreen=="Diplomacy"){DrawDiplomacyScreen();return;}
            if(detailsScreen=="Civics"){DrawRealmState();return;}
            if(detailsScreen=="Cities"){DrawCityLedger();return;}
            if(detailsScreen=="Heraldry"){DrawHeraldry();return;}
            if(detailsScreen=="Religion"&&world.lifeways&&!religionDetail){DrawSimpleReligion();return;}if(detailsScreen=="Religion"&&world.lifeways&&!faithsView){DrawTraditionsScreen();return;}
            if(detailsScreen=="Religion"&&world.modernRules){DrawFaithScreen();return;}
            if(detailsScreen=="Economy"&&empireTab==2){detailsScreen="Military";militaryTab=0;empireTab=0;}
            if(detailsScreen=="Economy"&&empireTab==3&&world.statecraft){DrawStatecraftScreen();return;}if(empireTab==3&&!world.statecraft)empireTab=0;
            if(detailsScreen=="Military"&&militaryTab==0&&world.nationalForces){DrawForcesScreen();return;}
            ChronicleStyles();GUI.Box(new Rect(24,100,1232,630),"");GUI.Label(new Rect(50,detailsScreen=="Chronicle"?107:115,800,detailsScreen=="Chronicle"?56:40),detailsScreen=="Atlas"?"Realms":detailsScreen=="Dimensions"?"Gates and colonies":detailsScreen=="Economy"?"Empire":detailsScreen,detailsScreen=="Chronicle"?chronicleTitle:title);
            if(GUI.Button(new Rect(1040,115,190,34),"Back",button)){detailsScreen="";GUI.FocusControl(null);GUIUtility.ExitGUI();}
            if(detailsScreen=="Atlas")DrawRealmsTabs();
            GUILayout.BeginArea(new Rect(55,175,1160,520));detailsScroll=GUILayout.BeginScrollView(detailsScroll);
            if(detailsScreen=="Identity"){detailsScreen="Economy";empireTab=1;}
            if(detailsScreen=="Economy"){
                GUILayout.BeginHorizontal();if(GUILayout.Button((empireTab==0?"▸ ":"")+"Overview",button,GUILayout.Width(220)))empireTab=0;if(GUILayout.Button((empireTab==1?"▸ ":"")+"Flag and identity",button,GUILayout.Width(220))){empireTab=1;flagUndo=null;}if(world.statecraft&&GUILayout.Button("Statecraft",button,GUILayout.Width(220))){empireTab=3;GUIUtility.ExitGUI();}GUILayout.EndHorizontal();GUILayout.Space(6);
                if(empireTab==1)DrawIdentityPage();else{
                DrawRulerAndDifficulty();
                var b=world.Budget(0);GUILayout.Label("Income +"+b[0]+" | Upkeep -"+b[1]+" | Net "+b[2],heading);
                DrawEmpireBalance();
                // The treasurer's advice whenever the treasury is empty or about to be (DebtAdviser.cs).
                if(world.NeedsTreasurer(0)){GUILayout.Label("Your treasurer: "+(world.nations[0].arrears>0?world.DebtState(0):"the treasury will be empty after this turn."),heading);foreach(var a in world.DebtAdvice(0).Take(5))GUILayout.Label("• "+a.text+(a.gain>0?"  (+"+a.gain+" gold a turn)":""),body);}
                for(int r=2;r<World.ResourceNames.Length;r++){if(r>19&&!world.HasResource(0,r))continue;/* the catalogue's resources appear once connected */GUILayout.Label(World.ResourceNames[r]+": "+(world.HasResource(0,r)?"connected":"not connected"),body);}
            GUILayout.Label(world.AgeLine(0),body);
            DrawEmpireEconomy();}
            }else if(detailsScreen=="Settlement adviser"){DrawSettlementAdviser();
            }else if(detailsScreen=="Citizens"){DrawCitizenManagement();
            }else if(detailsScreen=="Religion"){DrawReligion();
            }else if(detailsScreen=="Victory"){DrawVictoryStatus();
            }else if(detailsScreen=="Diplomacy"){
                DrawAdvancedDiplomacy();
            }else if(detailsScreen=="Dimensions"){DrawDimensions();
  }else if(detailsScreen=="Atlas"){if(realmsTab==1&&world.HasRealms)DrawRealmGateways();else DrawAtlas();
            }else if(detailsScreen=="Military"){if(world.nationalForces){GUILayout.BeginHorizontal();if(GUILayout.Button("Forces",button,GUILayout.Width(220),GUILayout.Height(30))){militaryTab=0;GUIUtility.ExitGUI();}GUILayout.Button("▸ Units",button,GUILayout.Width(220),GUILayout.Height(30));GUILayout.EndHorizontal();GUILayout.Space(6);}DrawMilitaryAdviser();
            }else {GUILayout.Label(world.result==""?"Your civilisation's history":world.result,chronicleHeading);foreach(var line in world.log)GUILayout.Label(line,chronicleText);
                // What other peoples have done (WorldNews.cs), newest first.
                if(world.news!=null&&world.news.Count>0){GUILayout.Space(14);GUILayout.Label("News from the wider world",chronicleHeading);foreach(var n in world.news)GUILayout.Label("Turn "+n.turn+": "+n.text,chronicleText);}}
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
        void DrawUnitLabels()
        {
            if(tileLabel==null)tileLabel=new GUIStyle(small){fontSize=10,alignment=TextAnchor.MiddleCenter,wordWrap=false};
            foreach(var stack in world.units.Where(u=>u.owner==0||world.Visible(u.x,u.y)).GroupBy(u=>new {u.x,u.y})){
                string label=World.StackLabel(stack);if(label=="")continue;var unit=stack.First();var cell=ClassicRect(unit.x,unit.y);float x=cell.x,y=cell.y;
                if(x<mapScroll.x-tilePixels||x>mapScroll.x+MapW||y<mapScroll.y-tilePixels||y>mapScroll.y+MapH)continue;
                float width=Mathf.Max(tilePixels,label.Length*6+6);var r=new Rect(x+(tilePixels-width)/2,y+cell.height-2,width,14);
                Fill(r,UiLabelBack);GUI.Label(r,label,tileLabel);
            }
        }
        // Stage 7 (CORE-DESIGN-16BIT.md): one city screen in three panels. Left, the 5 x 5 tile ring (click to lock a citizen);
        // middle, totals, growth, happiness and citizens; right, the build queue. The Governor sits along the bottom.
        bool cityBuildingTab;
        static readonly string[] FocusNames={"Balanced","Growth (food)","Build (shields)","Science","Commerce (gold)"};
        static readonly string[] FocusHelp={"Works tiles for a mix, food first.","Works the best food tiles: faster growth.","Works the best shield tiles: faster building.","Works trade tiles and turns all of the city's trade into science.","Works trade tiles and turns all of the city's trade into gold."};
        void DrawCityScreen()
        {
            var c=world.cities.Find(a=>a.owner==0&&a.id==cityId);if(c==null){cityScreen=false;return;}
            GUI.Box(new Rect(24,100,1232,630),"");if(GUI.Button(new Rect(865,110,180,34),"Zoom to city",button)){cityScreen=false;GUI.FocusControl(null);if(world.Hex||diamondView)isoWidth=128;else tilePixels=96;FocusTile(c.x,c.y);GUIUtility.ExitGUI();}GUI.Label(new Rect(40,106,700,38),c.name+" — size "+c.pop+(world.Disorder(c)?"   DISORDER":"")+(c.occupation>0?"   occupied "+c.occupation+" turns":""),title);
            // Arrows step through your cities (owner request, 8 Nov 2026); Back to map returns to the city first opened.
            {var mine=world.cities.Where(a=>a.owner==0).OrderBy(a=>a.id).ToList();int at=mine.IndexOf(c);bool many=mine.Count>1,was=GUI.enabled;GUI.enabled=was&&many;
             if(GUI.Button(new Rect(780,110,38,34),"◀",button)){OpenCityKeepOrigin(mine[(at-1+mine.Count)%mine.Count]);}
             if(GUI.Button(new Rect(822,110,38,34),"▶",button)){OpenCityKeepOrigin(mine[(at+1)%mine.Count]);}
             GUI.enabled=was;}
            TutMark("city:back",new Rect(1055,110,180,34));
            if(GUI.Button(new Rect(1055,110,180,34),"Back to map",button)){CloseCityPage();GUIUtility.ExitGUI();}
            BeginCityFrame(c);DrawCityTiles(c,new Rect(40,150,440,520));
            if(moodPanel)DrawMoodPanel(c,new Rect(40,150,440,520));else if(resourcePanel)DrawResourcePanel(c,new Rect(40,150,440,520));
            DrawCityOverview(c,new Rect(495,150,370,520));DrawCityProduction(c,new Rect(880,150,355,520));
            GUI.Label(new Rect(40,682,110,30),"Focus",heading);
            {bool was=GUI.enabled;GUI.enabled=was&&!c.autoManage;c.focus=GUI.SelectionGrid(new Rect(150,678,885,34),c.focus,FocusNames,5);GUI.enabled=was;
             // Hovering a focus shows what the city would make with it (owner report, 16 Nov 2026: the choice seemed to change nothing).
             var mouse=Event.current.mousePosition;var bar=new Rect(150,678,885,34);
             if(bar.Contains(mouse)){int hovered=Mathf.Clamp((int)((mouse.x-bar.x)/(bar.width/5)),0,4);int keep=c.focus;
              c.focus=keep;var now=world.Yield(c);int sNow=world.ScienceShare(c),gNow=world.GoldShare(c);c.focus=hovered;var then=world.Yield(c);int sThen=world.ScienceShare(c),gThen=world.GoldShare(c);c.focus=keep;
              Func<int,int,string> d=(a,b)=>b+(b==a?"":" ("+(b>a?"+":"")+(b-a)+")");
              string tip=FocusNames[hovered]+": food "+d(now[0],then[0])+", shields "+d(now[1],then[1])+", science "+d(sNow,sThen)+", gold "+d(gNow,gThen)+".  "+FocusHelp[hovered];
              var ts=new GUIStyle(small){wordWrap=true};float th=ts.CalcHeight(new GUIContent(tip),560)+10;var box=new Rect(Mathf.Clamp(mouse.x-280,20,700),bar.y-th-8,580,th);
              Fill(box,new Color(.05f,.08f,.16f,.97f));Fill(new Rect(box.x,box.yMax-1,box.width,1),UiGold);GUI.Label(new Rect(box.x+10,box.y+5,box.width-20,th-10),tip,ts);}
             if(world.nations[0].priority>0&&!c.autoManage)GUI.Label(new Rect(150,712,885,18),"The imperial priority (Empire screen) sets every city's focus at the end of each turn.",new GUIStyle(small){fontSize=11,normal={textColor=new Color(1f,.8f,.45f)}});}
            if(GUI.Button(new Rect(1045,678,190,34),c.autoManage?"● Auto-manage on":"Auto-manage off",button)){world.SetAutoManage(c,!c.autoManage);status=c.autoManage?c.name+" now manages itself: focus, order, buildings, and units only when gold and food stay at zero or above.":c.name+" is back under your control.";}
            GUI.Label(new Rect(24,744,1232,42),status,body);
            EndCityFrame(c);
        }
        // The land around the city as one continuous piece of the pixel-art map (owner request: organic, no rigid cells with
        // text). Worked tiles carry small pips (green food, orange shields, gold trade); locked tiles a blue marker. Hover shows
        // a soft outline and a one-line description; click locks or releases a citizen. Land beyond the city's reach is dimmed.
        void DrawCityTiles(City c,Rect area)
        {
            cityHoverTile=null;GUI.Box(area,"");FitLabel(new Rect(area.x+12,area.y+6,area.width-122,26),"The land around "+c.name,heading,12);
            var view=new Rect(area.x+8,area.y+36,area.width-16,374);
            // The tiles stay one size (fitted to a new city's land). As the city's influence spreads past the window, scroll bars
            // appear; the wheel (with Shift for sideways) and dragging with the right or middle button also move it (owner request).
            int reach=World.WorkRadius(c),show=world.TerritoryRadius(c)+1;const int FitRings=3;var e=Event.current;
            // Zoom (owner request, 13 Dec 2026): the wheel over the land, or the two buttons beside the heading, from half size to
            // two and a half times; what is under the middle of the view stays there. Dragging and the scroll bars move it.
            {var minus=new Rect(area.xMax-98,area.y+7,24,22);var plus=new Rect(area.xMax-36,area.y+7,24,22);float before=cityLandZoom;
             if(GUI.Button(minus,"-",button))cityLandZoom-=.25f;if(GUI.Button(plus,"+",button))cityLandZoom+=.25f;
             if(view.Contains(e.mousePosition)&&e.type==EventType.ScrollWheel&&!e.shift){cityLandZoom-=Mathf.Sign(e.delta.y)*.125f;e.Use();}
             cityLandZoom=Mathf.Clamp(Mathf.Round(cityLandZoom*8)/8f,.5f,2.5f);if(cityLandZoom!=before)cityMapScroll*=cityLandZoom/before;
             GUI.Label(new Rect(minus.xMax,area.y+7,plus.x-minus.xMax,22),Mathf.RoundToInt(cityLandZoom*100)+"%",new GUIStyle(small){alignment=TextAnchor.MiddleCenter,wordWrap=false});
             if(minus.Contains(e.mousePosition)||plus.Contains(e.mousePosition))SetCityTip("Zoom the land in or out. The mouse wheel over the land does the same; drag with the right or middle button to move it.");}
            float tw=(world.Hex?Mathf.Min(96f,Mathf.Floor(Mathf.Min(view.width/(2*FitRings+1),374f/(2*FitRings*PixelArt.HR/(float)PixelArt.HW+PixelArt.HH/(float)PixelArt.HW)))):Mathf.Min(96f,Mathf.Floor(2*374f/(2*FitRings+1))))*cityLandZoom,th=world.Hex?tw*PixelArt.HH/PixelArt.HW:tw*PixelArt.DH/PixelArt.DW,s=tw/64f;var worked=world.Worked(c);var workable=world.Workable(c);
            float landW=world.Hex?(2*show+1)*tw:(2*show+1)*tw,landH=world.Hex?2*show*tw*PixelArt.HR/PixelArt.HW+th:(2*show+1)*th;
            bool scrollX=landW>view.width,scrollY=landH>view.height;if(scrollX||scrollY){scrollX=scrollY=true;view.width-=14;view.height-=14;}
            float maxX=Mathf.Max(0,(landW-view.width)/2),maxY=Mathf.Max(0,(landH-view.height)/2);
            if(view.Contains(e.mousePosition)&&(scrollX||scrollY)){
             if(e.type==EventType.ScrollWheel&&e.shift){cityMapScroll.x+=e.delta.y*12;e.Use();}
             if(e.type==EventType.MouseDrag&&(e.button==1||e.button==2)){cityMapScroll-=e.delta;e.Use();}
            }
            cityMapScroll.x=Mathf.Clamp(cityMapScroll.x,-maxX,maxX);cityMapScroll.y=Mathf.Clamp(cityMapScroll.y,-maxY,maxY);
            if(scrollX){cityMapScroll.x=GUI.HorizontalScrollbar(new Rect(view.x,view.yMax,view.width,14),cityMapScroll.x,view.width,-maxX,maxX+view.width);cityMapScroll.y=GUI.VerticalScrollbar(new Rect(view.xMax,view.y,14,view.height),cityMapScroll.y,view.height,-maxY,maxY+view.height);}
            int frame=(int)(Time.realtimeSinceStartup*2.5f)%3;string hover=null;Rect hoverRect=new Rect();
            GUI.BeginGroup(view);pixelOrigin=view.position;
            Fill(new Rect(0,0,view.width,view.height),scrollX?MistDeep:new Color(.2f,.25f,.31f));
            float cx=Mathf.Round(view.width/2-cityMapScroll.x),cy=Mathf.Round(view.height/2-cityMapScroll.y);var viewLocal=new Rect(0,0,view.width,view.height);
            // The main map is not drawn behind the city screen, so what its tile painter reads is gathered here.
            viewCities.Clear();foreach(var city in world.cities)viewCities[city.y*world.Width+city.x]=city;
            viewColonies.Clear();if(world.colonies!=null)foreach(var colony in world.colonies)viewColonies[colony.y*world.Width+colony.x]=colony;
            if(e.type==EventType.Repaint)BuildSuburbs();lookCityB.Clear();
            int homeRealm=world.At(c.x,c.y).realm,rows=Mathf.Max(show,Mathf.CeilToInt((view.height/2+Mathf.Abs(cityMapScroll.y))/(tw*PixelArt.HR/PixelArt.HW))+2),cols=Mathf.Max(show,Mathf.CeilToInt((view.width/2+Mathf.Abs(cityMapScroll.x))/tw)+1);
            for(int pass=0;pass<2;pass++)
            // Diagonal layout, back to front by diagonal so scenery overlaps the tiles behind it.
            // Hex maps go row by row instead.
            // On a hexagon map the land is drawn out to the edges of the view at any zoom, not only the city's own land and one ring
            // round it (owner report, 18 Dec 2026: zoomed out, the land stood alone on an empty panel).
            for(int sum=world.Hex?-rows:-2*show;sum<=(world.Hex?rows:2*show);sum++)for(int first=world.Hex?-cols-Mathf.FloorToInt(sum/2f)-1:-show,last=world.Hex?cols-Mathf.FloorToInt(sum/2f)+1:show,dx=first;dx<=last;dx++)
            {
                if(pass==1&&sum==(world.Hex?-rows:-2*show)&&dx==first&&LookOnMap)LookCityLand(c,s,cx,cy,viewLocal,scrollX?0:show);// the new look lays roads, shade and scenery once all the ground is down
                int dy=world.Hex?sum:sum-dx;if(!world.Hex&&(dy<-show||dy>show))continue;
                var t=world.StepIn(c.x,c.y,dx,dy,world.Hex?9999:show);if(t==null||t.realm!=homeRealm||!world.Hex&&world.Distance(c.x,c.y,t.x,t.y)>show)continue;
                float sx=world.Hex?cx+(dx+dy*.5f)*tw:cx+(dx-dy)*tw/2,sy=world.Hex?cy+dy*tw*PixelArt.HR/PixelArt.HW:cy+(dx+dy)*th/2;var r=new Rect(sx-tw/2,sy-th/2,tw,th);
                if(r.xMax<0||r.x>view.width||r.yMax<0||r.y>view.height+th)continue;
                bool ring=world.Distance(c.x,c.y,t.x,t.y)<=reach&&(dx!=0||dy!=0?workable.Contains(t):true),mine=t.owner==c.owner;
                var known=t.seen?world.KnownTile(t):null;var old=GUI.color;
                if(pass==0)
                {
                    if(known==null){GUI.color=MistDeep;GUI.DrawTexture(r,IsoPicture(4,5,0));GUI.color=old;continue;}
                    bool shaded=known.owner!=c.owner&&(scrollX||world.Distance(c.x,c.y,t.x,t.y)>show);
                    // The tile exactly as the main map paints it (farms, farmsteads, trees, mines, resources, the city).
                    if(LookOnMap){DrawTileGround(t,known,world.Visible(t.x,t.y),c.x+dx,c.y+dy,sx,sy,s,frame,false,false);LookCityCell(t,known,world.Visible(t.x,t.y),c.x+dx,c.y+dy,sx,sy);}else DrawTileScene(t,known,world.Visible(t.x,t.y),c.x+dx,c.y+dy,sx,sy,s,frame);
                    // Once the view scrolls there is no soft edge to fade the land out, so land outside the territory is shaded.
                    if(shaded&&!LookOnMap){GUI.color=new Color(.04f,.05f,.08f,.55f);GUI.DrawTexture(new Rect(r.x-.6f,r.y-.6f,r.width+1.2f,r.height+1.2f),IsoPicture(4,9,0));/* the new look lays one sheet with a curved edge over all of it (DrawCityShade) */}
                    GUI.color=old;continue;
                }
                // Second pass: the city's markers, over all the scenery.
                if(known==null)continue;
                bool centre=dx==0&&dy==0;
                // Tiles in reach that another of your cities works can be taken over by locking them here (owner request).
                bool reachable=centre||world.InReach(c,t);if(!reachable||!mine)continue;
                // Tiles the building hovered in the production list would improve are lit in gold (city screen redesign, 16 Nov 2026).
                if(cityHighlight.Contains(t)){var lit=GUI.color;GUI.color=new Color(1f,.82f,.3f,.95f);GUI.DrawTexture(r,SelectionPicture());GUI.DrawTexture(new Rect(r.x+2,r.y+2,r.width-4,r.height-4),SelectionPicture());GUI.color=lit;}
                int[] v=centre?world.CityCentreYield(c):world.EffectiveTileYield(c,t);bool active=centre||worked.Contains(t),locked=world.IsLocked(c,t);
                if(active)DrawYieldPips(new Rect(sx-tw/2+5,sy+th/2-14,tw-10,10),v);
                if(locked){Fill(new Rect(sx+tw/2-16,sy-th/2+5,11,11),new Color(.08f,.16f,.3f,.9f));Fill(new Rect(sx+tw/2-14,sy-th/2+7,7,7),UiAccent);}
                if((world.Hex?PixelArt.InHex(e.mousePosition.x-sx,e.mousePosition.y-sy,tw):Mathf.Abs(e.mousePosition.x-sx)/(tw/2)+Mathf.Abs(e.mousePosition.y-sy)/(th/2)<=1)&&viewLocal.Contains(e.mousePosition)){
                    hoverRect=r;if(!centre)cityHoverTile=t;hover=world.LandName(known.terrain,t.x,t.y)+(known.resource>0?" with "+World.ResourceNames[known.resource]:"")+": "+v[0]+" food, "+v[1]+" shields, "+v[2]+" trade — "+(centre?"city centre":locked?"locked citizen (click to release)":active?"worked (click to lock)":"not worked (click to lock a citizen here)")+(!centre&&known.resource>0&&world.modernRules&&world.ResourceKnown(0,known.resource)?" — "+World.ResourceKindNames[World.ResourceKind[known.resource]]+" resource"+(world.ResourceDeveloped(c,t)?", developed":", develop it for its full effect"):"");
                    if(!ring&&!centre){var ctl=world.TileController(t,c.owner);if(ctl!=null&&ctl!=c)hover+=" — worked by "+ctl.name+"; click to take it over";}
                    if(!centre&&e.type==EventType.MouseDown&&e.button==0&&GUI.enabled){bool ok=world.ToggleLock(c,t);status=ok?(world.IsLocked(c,t)?"Citizen locked on "+world.LandName(known.terrain,t.x,t.y)+".":"Tile released to the city."):"Cannot lock: every working citizen is already locked here.";e.Use();}
                }
            }
            // A soft round vignette, rather than dimmed squares, fades the land beyond the city's reach.
            FlushBorders();
            if(!scrollX)GUI.DrawTexture(new Rect(0,0,view.width,view.height),CityVignette());
            // The hover outline follows the tile's own shape: a hexagon on hex maps, a diamond otherwise (owner request, 13 Nov 2026).
            if(hover!=null){var h=hoverRect;var was=GUI.color;GUI.color=new Color(1,1,1,.95f);GUI.DrawTexture(h,SelectionPicture());GUI.DrawTexture(new Rect(h.x+1,h.y+1,h.width-2,h.height-2),SelectionPicture());GUI.color=was;}pixelOrigin=Vector2.zero;
            GUI.EndGroup();
            // The tile painter notes names and gateways for the main map's plates; none of them belong to this view.
            isoCityNames.Clear();isoCityPos.Clear();isoCityInk.Clear();isoCityRefs.Clear();isoGates.Clear();isoGateStyles.Clear();lateGates.Clear();isoGateLand.Clear();isoGateFit.Clear();
            GUI.Label(new Rect(area.x+12,area.y+414,area.width-24,40),hover??"Hover over the land to see what it yields. Click to lock a citizen on a tile; the city works the rest.",small);
            float lx=area.x+12,ly=area.y+466;
            DrawYieldPips(new Rect(lx,ly+6,30,10),new[]{1,0,0});GUI.Label(new Rect(lx+16,ly,60,22),"food",small);
            DrawYieldPips(new Rect(lx+70,ly+6,30,10),new[]{0,1,0});GUI.Label(new Rect(lx+86,ly,70,22),"shields",small);
            DrawYieldPips(new Rect(lx+150,ly+6,30,10),new[]{0,0,1});GUI.Label(new Rect(lx+166,ly,60,22),"trade",small);
            Fill(new Rect(lx+222,ly+6,9,9),UiAccent);GUI.Label(new Rect(lx+236,ly,140,22),"locked citizen",small);
            // How far until the city's influence next spreads (owner request): a bar with the numbers on it.
            {var g=world.NextBorderGrowth(c);var bar=new Rect(lx,area.y+503,area.width-24,14);
             string growthLine=g.full?"Influence "+g.radius+" tiles: fully expanded":"Influence "+g.radius+" tiles: next ring "+(g.turnsLeft>=0?"in "+g.turnsLeft+(g.turnsLeft==1?" turn":" turns")+", or at size "+g.citizensAt+" if sooner":"at size "+g.citizensAt);
             GUI.Label(new Rect(lx,area.y+484,area.width-24,20),growthLine,small);
             EraBar(bar,g.full?1f:g.done/(float)Math.Max(1,g.span));
             if(!g.full){string count=g.done+" / "+g.span+(g.turnsLeft>=0?" turns":" citizens");var countStyle=new GUIStyle(hudCentre){fontSize=11};float cw=countStyle.CalcSize(new GUIContent(count)).x+10;var plate=new Rect(bar.center.x-cw/2,bar.y,cw,bar.height);Fill(plate,new Color(.04f,.06f,.12f,.72f));GUI.Label(plate,count,countStyle);}}
        }
        Texture2D cityVignette;
        // Clear in the middle, shading smoothly to the panel's slate colour towards the edges (an ellipse, not a square).
        Texture2D CityVignette(){
            if(cityVignette!=null)return cityVignette;cityVignette=new Texture2D(64,48,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<48;y++)for(int x=0;x<64;x++){float u=(x+.5f-32)/32f,v=(y+.5f-24)/24f,d=Mathf.Sqrt(u*u+v*v),t=Mathf.Clamp01((d-.95f)/.4f);cityVignette.SetPixel(x,y,new Color(.2f,.25f,.31f,t*t*(3-2*t)*.82f));}
            cityVignette.Apply();themeTextures.Add(cityVignette);return cityVignette;
        }
        // Small square pips in a row: green food, orange shields, gold trade (at most six of each).
        Texture2D[] yieldPips;
        void DrawYieldPips(Rect r,int[] v)
        {
            // Owner request, 7 Dec 2026: a wheat ear, a hammer and a coin (SpriteCook, Resources/UI/Pips) in place of coloured squares.
            // Icons overlap a little, and close up further when a rich tile would run past its own width.
            if(yieldPips==null){yieldPips=new Texture2D[3];string[] names={"food","shields","trade"};for(int k=0;k<3;k++){yieldPips[k]=Resources.Load<Texture2D>("UI/Pips/pip-"+names[k]);if(yieldPips[k]!=null){yieldPips[k].filterMode=FilterMode.Point;yieldPips[k].wrapMode=TextureWrapMode.Clamp;}}}
            Color[] colours={new Color(.42f,.8f,.32f),new Color(.93f,.55f,.22f),new Color(1f,.83f,.25f)};float x=r.x;const float size=13;
            int count=0,kinds=0;for(int k=0;k<3;k++){count+=Math.Min(6,v[k]);if(v[k]>0)kinds++;}if(count==0)return;
            float step=Mathf.Clamp((r.width-size-(kinds-1)*3)/Math.Max(1,count-1),4,9),y=r.y+r.height/2-size/2;
            for(int k=0;k<3;k++){for(int n=0;n<Math.Min(6,v[k]);n++){if(yieldPips[k]!=null)GUI.DrawTexture(new Rect(x,y,size,size),yieldPips[k]);else{Fill(new Rect(x,r.y,8,8),new Color(.1f,.1f,.1f,.85f));Fill(new Rect(x+1,r.y+1,6,6),colours[k]);}x+=step;}if(v[k]>0)x+=3;}
        }        void DrawBar(Rect r,float fraction,Color colour){Fill(r,UiTrough);Fill(new Rect(r.x,r.y,r.width*Mathf.Clamp01(fraction),r.height),colour);}
        // Why citizens are content or unhappy, and what can be done (owner request, 8 Nov 2026). Drawn over the land view.
        bool moodPanel,resourcePanel;int cityOrigin=-1;Vector2 moodScroll;
        // Owner request (13 Nov 2026): what each resource in the city's land does for it (CityResources.cs).
        void DrawResourcePanel(City c,Rect area)
        {
            GUI.Box(area,"");GUI.Box(area,"");float x=area.x+14,w=area.width-28,y=area.y+10;
            GUI.Label(new Rect(x,y,w-70,26),"Resources of "+c.name,heading);if(GUI.Button(new Rect(area.xMax-74,y,60,24),"Close",button))resourcePanel=false;y+=30;
            var rep=world.CityResources(c);
            GUI.Label(new Rect(x,y,w,22),rep.inUse.Count+" in use"+(rep.growth>0?"  •  population limit +"+rep.growth:"")+(rep.content!=0?"  •  content "+(rep.content>0?"+":"")+rep.content:"")+(rep.productionPercent>0?"  •  shields +"+rep.productionPercent+"%":"")+(rep.goldPercent>0?"  •  gold +"+rep.goldPercent+"%":""),body);y+=28;
            var lines=world.ResourceLines(c);
            moodScroll=GUI.BeginScrollView(new Rect(x,y,w,area.yMax-y-8),moodScroll,new Rect(0,0,w-18,lines.Count*38+150));float iy=0;
            foreach(var l in lines){GUI.Label(new Rect(0,iy,w-24,36),"• "+l,small);iy+=38;}
            iy+=6;GUI.Label(new Rect(0,iy,w-18,24),"How resources work",heading);iy+=24;
            GUI.Label(new Rect(0,iy,w-24,120),"Worked: food resources +1 food, luxuries +1 trade, Iron, Horses and oil +1 shield. Developed (farm or mine; at sea a Harbour or linked port): food +2 population limit, luxury +1 content, Iron +20%, Horses +10%, oil +25% shields. Three kinds in use: +1 content, +10% gold; five: +2, +20%. A city of size 6 with none loses 1 content.",small);
            GUI.EndScrollView();
        }
        void OpenCityKeepOrigin(City next){OpenCity(next);}
        void DrawMoodPanel(City c,Rect area)
        {
            GUI.Box(area,"");GUI.Box(area,"");float x=area.x+14,w=area.width-28,y=area.y+10;
            GUI.Label(new Rect(x,y,w-70,26),"Mood in "+c.name,heading);if(GUI.Button(new Rect(area.xMax-74,y,60,24),"Close",button))moodPanel=false;y+=30;
            GUI.Label(new Rect(x,y,w,22),world.MoodSummary(c),body);y+=26;
            var reasons=world.MoodReasons(c);var tips=world.MoodRemedies(c);
            float inner=reasons.Count*20+30+tips.Count*38+10;
            moodScroll=GUI.BeginScrollView(new Rect(x,y,w,area.yMax-y-8),moodScroll,new Rect(0,0,w-18,inner));float iy=0;
            foreach(var r in reasons){GUI.Label(new Rect(0,iy,w-80,20),r.Key,small);var keep=GUI.color;GUI.color=r.Value>0?new Color(.55f,.9f,.6f):new Color(1f,.55f,.45f);GUI.Label(new Rect(w-76,iy,50,20),(r.Value>0?"+":"")+r.Value,small);GUI.color=keep;iy+=20;}
            iy+=6;GUI.Label(new Rect(0,iy,w-18,24),"What you can do",heading);iy+=24;
            foreach(var t in tips){GUI.Label(new Rect(0,iy,w-24,36),"• "+t,small);iy+=38;}
            GUI.EndScrollView();
        }
        void DrawCityTotals(City c,Rect area)
        {
            GUI.Box(area,"");float x=area.x+12,w=area.width-24,y=area.y+8;
            GUI.SetNextControlName("cityrename");c.name=GUI.TextField(new Rect(x,y,w,28),c.name,32);y+=38;
            var v=world.Yield(c);int trade=world.Trade(c),need=world.FoodNeeded(c);
            GUI.Label(new Rect(x,y,w,24),"Food "+(v[0]>=0?"+":"")+v[0]+"   Shields "+v[1]+"   Trade "+trade,heading);y+=28;
            GUI.Label(new Rect(x,y,w,22),"Trade at "+world.nations[0].scienceRate+"% science: Science "+v[2]+"  Gold "+v[3]+(world.nations[0].militaryRate>0?"  Army +"+world.ArmyBudget(c)+" shields":"")+(world.LinkTrade(c)>0?"  (joined cities +"+world.LinkTrade(c)+" Trade)":world.modernRules&&world.CutOff(c)?"  Not joined to your other cities: -1 content, -"+World.CutOffGold+" gold":""),small);y+=26;
            GUI.Label(new Rect(x,y,w,22),"Faith +"+world.FaithYield(c)+""+"  •  "+(world.modernRules?FaithShareText(c):c.religion>=0?"Follows "+world.TheFaith(c.religion)+(world.IsHolyCity(c)?" (holy city)":""):"No majority faith")+"  •  Influence "+world.CityInfluence(c),small);y+=22;
            GUI.Label(new Rect(x,y,w,22),"Growth  "+c.food+" / "+need+" food   •   "+World.PeopleText(world.CityPeople(c))+" people",body);y+=22;DrawBar(new Rect(x,y,w,12),c.food/(float)Math.Max(1,need),new Color(.45f,.75f,.35f));y+=16;
            GUI.Label(new Rect(x,y,w,40),world.GrowthStatus(c),small);y+=42;
            int content=world.ContentCitizens(c),unhappy=world.UnhappyCitizens(c),workers=Math.Max(1,world.Workers(c));
            GUI.Label(new Rect(x,y,w-64,22),"Content "+content+"   Unhappy "+unhappy+(world.Disorder(c)?"   — disorder: no shields or gold":"")+(world.ReligiousUnrest(c)>0?"   (religious unrest -"+world.ReligiousUnrest(c)+")":""),body);
            if(GUI.Button(new Rect(x+w-60,y-1,60,22),moodPanel?"Close":"Why?",button)){moodPanel=!moodPanel;resourcePanel=false;}y+=22;
            Fill(new Rect(x,y,w,12),UiTrough);Fill(new Rect(x,y,w*content/workers,12),new Color(.4f,.72f,.5f));Fill(new Rect(x+w*content/workers,y,w*unhappy/workers,12),new Color(.9f,.45f,.35f));y+=22;
            GUI.Label(new Rect(x,y,w,24),"Citizens",heading);y+=26;
            GUI.Label(new Rect(x,y,w,22),"Working "+world.Workers(c)+"  Entertainers "+c.entertainers+"  Scientists "+c.scientists+"  Tax collectors "+c.merchants,small);y+=24;
            bool enabled=GUI.enabled;float half=(w-6)/2;
            GUI.enabled=enabled&&c.entertainers>0;
            if(GUI.Button(new Rect(x,y,half,26),"Entertainer → Scientist",button))world.ConvertSpecialist(c,2,0);
            if(GUI.Button(new Rect(x+half+6,y,half,26),"Entertainer → Tax collector",button))world.ConvertSpecialist(c,2,1);y+=30;
            GUI.enabled=enabled&&c.scientists+c.merchants>0;
            if(GUI.Button(new Rect(x,y,half,26),"Scientist → Entertainer",button))world.ConvertSpecialist(c,0,2);
            if(GUI.Button(new Rect(x+half+6,y,half,26),"Tax collector → Entertainer",button))world.ConvertSpecialist(c,1,2);y+=30;
            GUI.enabled=enabled;
            // Specialists can always be sent back to work the land (owner request: a size 1 city with its only citizen a
            // specialist works no tile and cannot grow).
            GUI.enabled=enabled&&world.Workers(c)>0;if(GUI.Button(new Rect(x,y,half,26),"Worker → Entertainer",button))world.AdjustSpecialist(c,2,1);
            GUI.enabled=enabled&&c.entertainers+c.scientists+c.merchants>0;if(GUI.Button(new Rect(x+half+6,y,half,26),"Specialist → back to work",button))world.ReturnToWork(c);GUI.enabled=enabled;y+=32;
            GUI.Label(new Rect(x,y,w,36),"Entertainers +2 content • Scientists +3 science\nTax collectors +3 gold",small);y+=38;
            GUI.Label(new Rect(x,y,w,24),"Buildings",heading);if(world.modernRules&&GUI.Button(new Rect(x+w-100,y,100,22),resourcePanel?"Close":"Resources",button)){resourcePanel=!resourcePanel;moodPanel=false;moodScroll=Vector2.zero;}y+=26;
            var buildings=World.BuildingIds.Where(b=>world.HasBuilding(c,b)).Concat(World.FaithBuildingIds.Where(b=>b!=36&&world.HasBuilding(c,b))).Select(World.BuildName).ToArray();
            GUI.Label(new Rect(x,y,w,area.yMax-y-6),buildings.Length==0?"None yet.":string.Join(", ",buildings),small);
        }        void DrawProductionLine(City c,bool building,Rect area)
        {
            GUI.Box(area,"");int current=building?c.buildingProject:c.build,progress=building?c.buildingProduction:c.production;var queue=building?c.buildingQueue:c.queue;
            GUI.Label(new Rect(area.x+10,area.y+8,area.width-20,25),(building?"BUILDINGS":"UNIT TRAINING")+" — "+queue.Count+" queued",heading);
            // The next three items with their cost and turns left (turns count up through the queue).
            int output=world.LineShare(c,building),turns=0;var lines=new System.Collections.Generic.List<string>();
            if(current<0)lines.Add("Idle — choose below");
            else{turns=Math.Max(1,(world.CostFor(c,current)-progress+output-1)/output);lines.Add("1. "+world.BuildNameFor(c,current)+"  "+progress+" / "+world.CostFor(c,current)+" — "+turns+" turns");var reason=world.BuildReason(c,current);if(reason!="")lines.Add("   Paused: "+reason);}
            for(int i=0;i<queue.Count;i++){turns+=Math.Max(1,(world.CostFor(c,queue[i])+output-1)/output);lines.Add((i+2)+". "+world.BuildNameFor(c,queue[i])+"  "+world.CostFor(c,queue[i])+" — "+turns+" turns");}
            // The list stays in the space above Rush; a longer one gets a scroll bar there (owner request).
            {var listRect=new Rect(area.x+10,area.y+32,area.width-20,70);string listText=string.Join("\n",lines.ToArray());float listH=small.CalcHeight(new GUIContent(listText),listRect.width-18);
             if(listH<=listRect.height)GUI.Label(listRect,listText,small);
             else{var listScroll=building?buildingListScroll:unitListScroll;listScroll=GUI.BeginScrollView(listRect,listScroll,new Rect(0,0,listRect.width-18,listH));GUI.Label(new Rect(0,0,listRect.width-18,listH),listText,small);GUI.EndScrollView();if(building)buildingListScroll=listScroll;else unitListScroll=listScroll;}}
            if(current>=0&&GUI.Button(new Rect(area.x+10,area.y+105,area.width-20,24),"Rush: "+world.RushPrice(c,building)+" gold",button))status=world.Rush(c,building)?"Paid; completes next turn if space permits.":"Cannot rush: insufficient gold, blocked, or already funded.";
            var e=Event.current;if(e.type==EventType.MouseDown&&e.button==1&&e.control&&GUI.enabled&&world.result==""&&area.Contains(e.mousePosition)){world.RemoveLastProject(c,building);status="Removed the last "+(building?"building":"unit")+" order.";e.Use();GUIUtility.ExitGUI();}

            // Only what the civilisation's current technology allows (and is not already built) is listed (owner request).
            int[] options=(building?World.BuildingIds:Enumerable.Range(0,World.UnitNames.Length).Select(World.UnitBuild).ToArray()).Where(p=>world.TechAllows(c,p)).ToArray();
            Vector2 scroll=building?buildingQueueScroll:unitQueueScroll;
            // Religious buildings (owner request, 8 Nov 2026): bought with the faith this city has gathered, listed under the others.
            int[] holy=building&&world.modernRules?World.FaithBuildingIds.Where(b=>world.FaithAllows(c,b)).ToArray():new int[0];
            scroll=GUI.BeginScrollView(new Rect(area.x+8,area.y+130,area.width-16,area.height-140),scroll,new Rect(0,0,area.width-34,options.Length*67+4+(holy.Length>0?30+holy.Length*67:0)));
            for(int i=0;i<options.Length;i++){
                int project=options[i];float y=i*67;if(building)DrawBuildingIcon(new Rect(2,y+3,30,30),project);
                if(!building)GUI.DrawTexture(new Rect(4,y+5,26,26),people[World.BuildUnit(project)]);
                var r=new Rect(37,y,area.width-78,32);string reason=world.BuildReason(c,project);bool enabled=GUI.enabled;bool ordered=building&&(current==project||queue.Contains(project));
                // A building already chosen is greyed out until it is built; right-clicking it still cancels it (owner request).
                if(ordered&&e.type==EventType.MouseDown&&e.button==1&&!e.control&&r.Contains(e.mousePosition)&&world.result==""){world.CancelProject(c,project);status="Cancelled "+world.BuildNameFor(c,project)+".";e.Use();GUIUtility.ExitGUI();}
                GUI.enabled=enabled&&reason==""&&world.result==""&&!ordered;
                bool append=e.control;if(GUI.Button(r,world.BuildNameFor(c,project),button)){bool ok=world.ChooseProject(c,project,append);status=ok?(append?"Added to queue.":"Selected one "+world.BuildNameFor(c,project)+"."):"Already built/queued or queue full.";GUIUtility.ExitGUI();}
                GUI.enabled=enabled;GUI.Label(new Rect(37,y+34,area.width-78,31),reason!=""?reason:world.CostFor(c,project)+" production"+(building&&world.BuildingGold(project)>0?" + "+world.BuildingGold(project)+" gold":"")+(building?" | "+World.BuildingEffect(project):"")+(ordered?" | Ordered: right-click to cancel":""),small);
            }
            if(holy.Length>0){float hy=options.Length*67+4;GUI.Label(new Rect(4,hy,area.width-40,24),"Religious buildings — paid from your "+world.nations[0].faith+" faith (+"+world.FaithPerTurn(0)+" a turn)",heading);hy+=30;
                for(int i=0;i<holy.Length;i++){int b=holy[i];float y=hy+i*67;if(BuildingArt(b)!=null)GUI.DrawTexture(new Rect(2,y+3,30,30),BuildingArt(b),ScaleMode.ScaleToFit,true);else DrawIcon(PixelArt.IconFaith,new Rect(4,y+5,26,26));var r=new Rect(37,y,area.width-78,32);string reason=world.FaithBuildReason(c,b);bool enabled=GUI.enabled;
                    GUI.enabled=enabled&&reason==""&&world.result=="";if(GUI.Button(r,World.FaithBuildingName(b)+" — "+world.FaithBuildingCost(b)+" faith",button)){status=world.BuildWithFaith(c,b)?World.FaithBuildingName(b)+" consecrated.":world.FaithBuildReason(c,b);GUIUtility.ExitGUI();}
                    GUI.enabled=enabled;int faithTurns=world.FaithTurns(c,b);GUI.Label(new Rect(37,y+34,area.width-78,31),(reason!=""?reason+(faithTurns>0&&reason.StartsWith("Needs ")&&reason.Contains("faith in")?" — about "+faithTurns+" turns":""):"Ready")+" | "+World.FaithBuildingTexts[Array.IndexOf(World.FaithBuildingIds,b)],small);}}
            GUI.EndScrollView();if(building)buildingQueueScroll=scroll;else unitQueueScroll=scroll;
        }
        void DrawResearchScreen(){GUI.tooltip="";DrawExpandedResearch();}// only this screen's own hints (27 Nov 2026: the flag designer's "Tricolour" followed the pointer here)
        // Distinct original 8x8 pixel glyphs, drawn with the existing code-based art system.
        static readonly string[] IconPatterns={
            "...#..../.#.#.#../..###.../.#.##.#./..###.../...#..../...#..../..###...", // wheat
            "..##..../.#..#.../....#.../#####.../....#.../.#..#.../..##..../........", // bow
            "######../#.#..#../#.##.#../#.#..#../#.##.#../#.#..#../######../........", // book
            "..##..../.#..#.../##..##../#....#../########/.#..#.../..##..../........", // gear
            "#.#.#.../#####.../#...#.../#.###.../#.#.#.../#####.../########/........", // factory
            "....##../...##.../..##..../.#####../...##.../..##..../.##...../........", // lightning
            "...#..../..###.../.#.#.#../...#..../...#..../..###.../.#####../........", // spear
            "..###.../.#..##../##...#../..####../..#..#../.#...#../##...##./........", // horse
            "...##.../..##..../.##...../#####.../...#..../#######./.#...#../........", // catapult
            "..##..../..##..../######../######../..##..../..##..../........ /........", // cross
            "..###.../.#...#../#..#..#./#.#.#.#./#..#..#./.#...#../..###.../........", // coin
            "######../#....#../#.##.#../#....#../#.##.#../#....#../######../...##...", // charter
            "...#..../..###.../.#####../#######./#.#.#.#./#.#.#.#./#######./........", // granary
            "#..#..#./##.##.#./#..#..#./#######./#..#..#./##.##.#./#######./........", // library
            "##.##.##/########/#..#..#./########/..#..#../########/#..#..#./........", // walls
            ".###..../..#...../..#..#../..####../..#..#../.###.#../.....#../........", // workshop
            "########/.#.#.#.#/########/.#....#./.#.##.#./.#.##.#./.######./........", // market
            "#.....#./.#...#../..#.#.../...#..../..#.#.../.#...#../#.....#./........", // barracks
            "..#..#../.###.##./..#..#../....#.../.#..#.../###.#.../.#..#.../########", // gardens
            "...#..../#######./.#.#.#../.#.#.#../#..#..#./#######./...#..../.#####..", // courthouse
            "########/#..##..#/#..##..#/#.####.#/#..##..#/#..##..#/########/........" // hospital
        };
        void DrawIcon(Rect rect,int id){if(id>=IconPatterns.Length){DrawEmpireGlyph(rect,id);return;}if(id<0)return;Fill(rect,new Color(.12f,.19f,.22f));string pixels=IconPatterns[id].Replace("/","").Replace(" ","");float size=rect.width/8;for(int i=0;i<Math.Min(64,pixels.Length);i++)if(pixels[i]=='#')Fill(new Rect(rect.x+i%8*size,rect.y+i/8*size,size,size),new Color(.87f,.76f,.43f));}
    }
}
