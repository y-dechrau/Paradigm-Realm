using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ParadigmRealm
{
    public partial class RealmGame : MonoBehaviour
    {
        int dragUnit=-1,pressX,pressY,pendingUnit=-1,pendingX,pendingY; bool dragging,mapPointerDown; Vector2 pressMouse; int[] pendingWars=new int[0];
        World world; int selected=-1,cityId=-1; Vector2 mapScroll,sideScroll,logScroll;
        Texture2D[] terrain,people; Texture2D cityTexture; GUIStyle title,heading,body,small,button;
        bool nameSetup; string proposedName="Verdant Union";
        bool guide=false,confirmNew; bool mainMenu=true,hasSession,confirmQuit; GUIStyle menuTitle,menuSubtitle,menuButton; string status="Select your Settler, then Found city.";
        int setupPeoples=4,setupGroup=0,setupLevel=DifficultyTable.Steward,setupFaith=2,setupProfile=AiProfiles.WorldSimulation;float tilePixels=56; readonly Color[] nations=MoreInks(new[]{new Color(.55f,.86f,.61f),new Color(.9f,.65f,.35f),new Color(.4f,.7f,.88f),new Color(.9f,.4f,.4f),new Color(.78f,.6f,.92f),new Color(.95f,.88f,.4f),new Color(.4f,.85f,.8f),new Color(.9f,.55f,.75f),new Color(.7f,.75f,.4f),new Color(.95f,.75f,.55f),new Color(.55f,.6f,.95f),new Color(.6f,.9f,.5f),new Color(.85f,.85f,.85f),new Color(.75f,.5f,.4f),new Color(.4f,.55f,.55f),new Color(.95f,.5f,.2f)});
        // Colours after the first sixteen step round the wheel, so no two peoples of a sealed world share one.
        static Color[] MoreInks(Color[] first){var all=new Color[World.MaxNations];for(int i=0;i<all.Length;i++)all[i]=i<first.Length?first[i]:Color.HSVToRGB((i*.618034f)%1,.55f+(i%3)*.15f,.95f-(i%2)*.15f);return all;}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot(){if(FindFirstObjectByType<RealmGame>()==null)new GameObject("Paradigm Realm").AddComponent<RealmGame>();}
        void OnApplicationFocus(bool on){FreezeWatch.Focus(on);}
        void Awake(){FreezeWatch.Start(Application.persistentDataPath);zoomSensitivity=PlayerPrefs.GetFloat("RealmZoomSensitivity",2f);LoadTutorialSettings();tooltips=PlayerPrefs.GetInt("RealmTooltips",1)!=0;var cameraObject=new GameObject("World Camera");var camera=cameraObject.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=UiBackground;camera.orthographic=true;Application.targetFrameRate=60;QualitySettings.vSyncCount=1;world=World.New(Environment.TickCount&int.MaxValue,hex:true,wild:true,rations:true);selected=world.units.First(u=>u.owner==0).id;MakeArt();Center();}
        Unit Selected(){return world.units.Find(u=>u.owner==0&&u.id==selected);}
        void Center(){var u=Selected();if(u!=null&&diamondView){FocusTile(u.x,u.y);return;}if(u!=null)FocusTile(u.x,u.y);}
        string SavePath {get{return Path.Combine(probeFolder??Application.persistentDataPath,"earth-save.json");}}
        void Save(){SaveTo(activeSavePath??SavePath);}
        bool HasSavedGame(){return File.Exists(SavePath)||NamedSaves().Length>0;}
        string[] NamedSaves(){try{return Directory.GetFiles(Application.persistentDataPath,"earth-named-*.json").OrderByDescending(File.GetLastWriteTimeUtc).ToArray();}catch{return new string[0];}}
        void Load(){var candidates=NamedSaves().Concat(File.Exists(SavePath)?new[]{SavePath}:new string[0]);LoadFile(activeSavePath??candidates.OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault()??SavePath);}
        void LoadFile(string path){try{var next=SaveCompaction.FromSave(File.ReadAllText(path));if(next!=null)next.UpgradeSave();if(next==null||!next.Valid())throw new Exception("Invalid or incompatible save.");TutDrop();world=next;world.dormantWorlds=true;world.EnableStatecraft();world.EnableDiplomacyTech();world.EnableGarrisons();world.ForgetRumouredGates();world.PartRaiders();world.RetireMegatheriums();world.SettleFauna();world.RetireConcord();world.RebalanceOpinion();world.EnableMaterials();if(!devRun)world.StartGoals(true);ResetDiplomacyUI();openingStory=false;renameText=world.civilisationName;selected=world.units.Where(u=>u.owner==0).Select(u=>u.id).DefaultIfEmpty(-1).First();cityId=-1;cityScreen=false;researchScreen=false;detailsScreen="";pauseMenu=false;loadScreen=false;Center();hasSession=true;mainMenu=false;activeSavePath=Path.GetFileName(path).StartsWith("earth-auto-")?null:path;status="Game loaded.";}catch(Exception e){status="Could not load: "+e.Message;}}
        void NextUnit(){idleDue=false;ShowIdle(true);}
        void EndTurn(){if(turnRunning||world.result!="")return;turnRunning=true;StartCoroutine(RunTurn());}
        void Styles(){if(title!=null)return;title=new GUIStyle(GUI.skin.label){fontSize=26,fontStyle=FontStyle.Bold};heading=new GUIStyle(GUI.skin.label){fontSize=17,fontStyle=FontStyle.Bold};body=new GUIStyle(GUI.skin.label){fontSize=14,wordWrap=true};small=new GUIStyle(body){fontSize=12};button=new GUIStyle(GUI.skin.button){fontSize=13,wordWrap=true};}
        bool Button(string text){return GUILayout.Button(text,button,GUILayout.Height(30));}
        // Timers for the -frameProbe development run; nothing reads them in play.
        internal readonly System.Diagnostics.Stopwatch guiClock=new System.Diagnostics.Stopwatch(),mapClock=new System.Diagnostics.Stopwatch(),hudClock=new System.Diagnostics.Stopwatch();
        internal int guiPasses;
        // The two frames the screen is drawn in: the full display (map and HUD) and a 1280-wide frame centred on it.
        Matrix4x4 wideMatrix=Matrix4x4.identity,centredMatrix=Matrix4x4.identity;
        void Wide(){GUI.matrix=wideMatrix;centredNow=false;}
        void Centred(){GUI.matrix=centredMatrix;centredNow=true;}
        void OnGUI(){if(Event.current.type!=EventType.Layout&&Event.current.type!=EventType.Repaint)FreezeWatch.Where(Event.current.type+" at "+Event.current.mousePosition+" on "+(cityScreen?"city screen":researchScreen?"research":detailsScreen!=""?detailsScreen:mainMenu?"main menu":"map")+(turnRunning?" during End Turn":"")+", turn "+(world!=null?world.turn:0));guiClock.Start();guiPasses++;NoteHudAsk(Event.current);try{if(!DrawStill()){if(tutorialGame&&Event.current.type==EventType.Repaint)tutMarks.Clear();DrawInterface();if(tutorialGame)DrawTutorialGame();}}finally{Lap.End();guiClock.Stop();mapClock.Stop();hudClock.Stop();}}
        void DrawInterface()
        {
            if(world!=null)world.EndVisibilityCache();compositeBudgetOn=false;SyncLandSkin();
            ApplyVisualSkin();Styles();HudStyles();
            if(Event.current.type==EventType.Repaint)keysToText=GUI.GetNameOfFocusedControl()!="";
            // The whole display is used (owner request, 15 Nov 2026): wider than 16:10, the canvas widens instead of leaving bars at the
            // sides. A narrower display keeps the 1280 x 800 canvas, fitted and centred as before.
            // Interface size (UiScale.cs): on the playing screen the canvas is 800 / size units tall, so everything on it is smaller.
            float canvasH=PlayViewNow()?800f/EffectiveUiScale():800f;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f),wideW=Screen.width/(Screen.height/canvasH);
            if(wideW>1280.5f){scale=Screen.height/canvasH;MapW=Mathf.Floor(wideW);MapH=canvasH;wideMatrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(scale,scale,1));}
            else{MapW=1280;MapH=800;wideMatrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));}
            // Under the tutorial a full page leaves a strip at the bottom for the step in hand (TutorialGameUI.cs).
            if(TutStrip()){float room=Screen.height*TutPageShare,s=Mathf.Min(Screen.width/1280f,room/800f);MapH=800;MapW=Mathf.Max(1280,Mathf.Floor(Screen.width/s));wideMatrix=Matrix4x4.TRS(new Vector3(Mathf.Max(0,(Screen.width-MapW*s)/2),(room-800*s)/2,0),Quaternion.identity,new Vector3(s,s,1));}
            centredMatrix=wideMatrix*Matrix4x4.Translate(new Vector3(MidShift,VShift,0));Wide();
            if(probeEvent!=null&&Event.current.type==EventType.Repaint){var injected=probeEvent;probeEvent=null;var at=injected.mousePosition;Event.current=injected;injected.mousePosition=at;}
            GUI.DrawTexture(FullCanvas,Texture2D.whiteTexture,ScaleMode.StretchToFill,false,0,UiBackground,0,0);
            Centred();
            if(galleryGround!=null&&world!=null){DrawResourceGallery();return;}
            if(spriteCompare&&world!=null){DrawSpriteCompare();return;}
            if(motionSheet!=null){DrawSpeciesMotionSheet();return;}
            if(artGallery){DrawGallery();return;}
            if(nameSetup){DrawNameSetup();return;}
            if(loadScreen){DrawLoadScreen();return;}
            if(mainMenu&&tutorialPage){DrawTutorialPage();return;}
            if(mainMenu){DrawMainMenu();return;}
            Wide();
            HandleGlobalInput();
            if(pauseMenu){GUI.enabled=false;DrawMap();GUI.enabled=true;Centred();DrawPauseMenu();DrawSaveToast();return;}
            MapKeyboardInput();
            BuildHudRects();
            NoteTutorialScreens();
            MasteryWatch();/* written down at once, whatever page is open (an achievement can be earned from a full page); its panel waits for the map */
            if(researchScreen){tutorialResearchSeen=true;Wide();DrawResearchScreen();DrawSaveToast();return;}
            if(detailsScreen!=""){DrawTopBar();Centred();if(legendsOpen)DrawLegends();else DrawDetailsScreen();DrawSaveToast();return;}
            if(cityScreen){DrawTopBar();Centred();DrawCityScreen();DrawSaveToast();return;}
            NavigationInput();
            GUI.enabled=!guide&&!confirmNew&&pendingUnit==-1&&!PromptOpen()&&!turnRunning;
            FollowGateArrival();mapClock.Start();DrawMap();mapClock.Stop();hudClock.Start();if(editorOn)DrawEditor();else DrawHud();hudClock.Stop();DrawRealmBanner();DrawComposePickBar();DrawValleyMarkBar();DrawRealmMenu();
            // Prompts, the tutorial and the guide keep their 1280 design, centred on the display.
            if(tilePicker&&gateScene==null&&gatePanel==null&&!CampPanelOpen()&&!SitePanelOpen()&&!ValleyTalkOpen()&&!ComposeOpen()&&foundStage<=0)DrawTilePicker();
            Centred();if(StoryOpen()){DrawStory();DrawSaveToast();return;}if(GoalPageOpen()){DrawGoalPage();DrawSaveToast();return;}if(!guide)DrawTutorial();
            if(guide)DrawGuide();if(confirmNew){GUI.Box(new Rect(420,270,440,190),"");GUILayout.BeginArea(new Rect(445,290,390,145));GUILayout.Label("Start a new world?",heading);GUILayout.Label("Save first if you want to keep your current game.",body);if(Button("Start new game")){confirmNew=false;nameSetup=true;GUIUtility.ExitGUI();}if(Button("Cancel"))confirmNew=false;GUILayout.EndArea();}
            MasteryWatch();if(MasteryPanelOpen()){DrawMasteryPanel();DrawSaveToast();return;}
            if(GameEndOpen()){DrawGameEnd();DrawSaveToast();return;}
            if(pendingUnit!=-1){DrawWarPrompt();return;}
            if(gateScene!=null)DrawGateScene();else if(gatePanel!=null)DrawGatePanel();else if(CampPanelOpen())DrawCampPanel();else if(SitePanelOpen())DrawSitePanel();else if(ValleyTalkOpen())DrawValleyTalk();else if(ComposeOpen())DrawCompose();else if(DebtAdviserOpen())DrawDebtAdviser();else if(foundStage>0)DrawFoundPrompt();else if(oldRoadUnit!=-1)DrawOldRoadPrompt();else if(HighwayAsking())DrawHighwayPrompt();else if(tilePicker){}else if(GuidePromptOpen())DrawGuidePrompt();
            DrawSaveToast();
        }
        // Meeting a civilisation opens Diplomacy with them straight away, one meeting at a time. This runs between frames, not
        // inside OnGUI, so the screen never changes between Unity's layout and repaint passes.
        void Update()
        {
            FreezeWatch.Beat();TutTick();MenuMusicStep();GameMusicStep();MapDrift();StillWatch();
            if(turnRunning||world==null||editorOn||mainMenu||nameSetup||pauseMenu||guide||confirmNew||pendingUnit!=-1||cityScreen||researchScreen||detailsScreen!=""||world.result!="")return;
            if(gateScene==null&&world.gatesLocked){var found=world.NextNewGate();if(found!=null)StartGateScene(found);}
            // A seal one of your investigators has just read opens the gateway panel.
            if(gateScene==null&&gatePanel==null&&world.gateNotices!=null&&world.gateNotices.Count>0){int cell=world.gateNotices[0];world.gateNotices.RemoveAt(0);var read=world.tiles[cell];if(!world.GateOpen(read)){FocusTile(read.x,read.y);OpenGatePanel(read);}}
            if(world.newContacts!=null&&world.newContacts.Count>0){int met=world.newContacts[0];world.newContacts.RemoveAt(0);if(met>0&&met<world.civCount){diplomacyPartner=met;diplomacyChooser=false;diplomacyDiscuss=false;detailsScreen="Diplomacy";researchScreen=false;detailsScroll=Vector2.zero;ResetMapGesture();status="First contact: "+world.NationName(met)+".";}}
            if(detailsScreen=="")UpdateIdlePrompt();
        }
        void MapKeyboardInput(){
            if(turnRunning||cityScreen||researchScreen||detailsScreen!=""||pauseMenu||mainMenu||loadScreen)return;
            var ev=Event.current;if(!PromptOpen()&&GUI.GetNameOfFocusedControl()!="rename"&&GUI.GetNameOfFocusedControl()!="cityrename"&&ev.type==EventType.KeyDown&&!ev.control&&!ev.alt&&!ev.command&&world.result==""&&!guide&&!confirmNew&&pendingUnit==-1){var u=Selected();if(ev.keyCode==KeyCode.X&&u!=null){world.CancelActivity(u);ResetMapGesture();status="Activity and route cancelled.";ev.Use();}else if(ev.keyCode==KeyCode.Tab){NextUnit();ev.Use();}else if(ev.keyCode==KeyCode.Space){if(u!=null){world.SkipTurn(u);status=world.UnitName(u)+" skips this turn.";}ev.Use();}else if(ev.keyCode==KeyCode.Return||ev.keyCode==KeyCode.KeypadEnter){RequestEndTurn();ev.Use();}else if(ev.keyCode==KeyCode.B){Found();ev.Use();}else if(ev.keyCode==KeyCode.R){RoadKey(u);ev.Use();}else if(ev.keyCode==KeyCode.H&&u!=null&&u.type==1){HighwayKey(u);ev.Use();}else if(ev.keyCode==KeyCode.Y){ToggleTileYields();ev.Use();}else if(ev.keyCode==KeyCode.G&&u!=null){if(u.stack!=0){world.LeaveStack(u);status="Stack broken up.";}else status=world.JoinStack(u)?"These units now move together. Soldiers protect any civilians with them.":"There is nothing here to stack with.";ev.Use();}}
        }

        void StartGame()
        {
            TutDrop();
            if(setupCiv>=0&&setupCiv<CivilisationCatalog.Count&&!PeopleOpen(setupCiv)){setupCiv=CivilisationCatalog.Offered(false).First();setupGroup=0;}/* a people whose world is not yet mastered cannot be led (WorldMastery.cs) */int parsed; int chosenSeed=int.TryParse(seedText,out parsed)?parsed:Environment.TickCount&int.MaxValue; bool custom=setupCiv>=CivilisationCatalog.Count;World.variedStarts=true;world=World.New(chosenSeed,custom?proposedName:CivilisationCatalog.Names[setupCiv],setupMap,setupSpeed,1,0,setupSize,setupShape,setupCivs,custom?-1:setupCiv,customLeader,customPortrait,customTraitA,customTraitB,civGroupReal,hex:true,peoplesPerWorld:setupPeoples,level:setupLevel,wild:setupAnimals>0,rations:true,animalShare:World.AnimalShares[setupAnimals],climate:setupClimate,worlds:World.WorldsInPlay,fantasyRivals:setupFantasyRivals,hushed:HushedOffered?devRun&&setupHushed==Hushed.Surprise?Hushed.Never/* a test's world must not hang on luck */:setupHushed:Hushed.Never);World.variedStarts=false;world.aiProfile=setupProfile;world.religiousVictory=World.ReligiousChoices[Mathf.Clamp(setupFaith,0,World.ReligiousChoices.Length-1)];world.barbarians=setupBarbarians;world.nationalForces=true;world.dormantWorlds=true;world.EnableStatecraft();world.EnableDiplomacyTech();world.EnableGarrisons();world.EnableMaterials();world.EnableDimensions();setupPage=0;ResetDiplomacyUI();renameText=world.civilisationName;nameSetup=false;
            selected=world.units.First(u=>u.owner==0).id;cityId=-1;
            sideScroll=Vector2.zero;researchScreen=false;detailsScreen="";cityScreen=false;pauseMenu=false;activeSavePath=null;Center();hasSession=true;mainMenu=false;
            // With the tutorial on, its guide replaces the opening help page.
            guide=!tutorialOn;confirmNew=false;status="Select your Settler, then Found city.";StartTutorialForNewGame();BeginStory();if(!devRun)world.StartGoals(false);
        }
        void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        // DrawMainMenu is in MainMenuUI.cs (the New Game pages' look, 1 Dec 2026).
        // Stage 7: a clearer New Game screen. Two columns (your civilisation, your world), each choice explained, and a one-line
        // summary of the game about to start.
        // Two pages: choose a civilisation (12 premade or custom), then the world.
        int setupPage,setupCiv,customPortrait=7,customTraitA=6,customTraitB=8;string customLeader="";
        GUIStyle cardLabel;
        // Step through the portraits that exist (pictures still to be supplied are skipped).
        int NextPortrait(int from,int step){for(int k=1;k<=CivilisationCatalog.PortraitCount;k++){int i=((from+step*k)%CivilisationCatalog.PortraitCount+CivilisationCatalog.PortraitCount)%CivilisationCatalog.PortraitCount;if(CustomFace(i))return i;}return from;}
        // The faces "Create your own" offers: on the First Peoples' page theirs, elsewhere everybody else's.
        bool CustomFace(int p){bool first=setupGroup==FirstPage&&!CivilisationCatalog.RealWorldOffered;return FirstPeoples.Is(p)==first&&(first||CivilisationCatalog.RealPortrait(p)==civGroupReal)&&Portrait(p)!=null;}
        bool civGroupReal;
        // New Game (19 Dec 2026): setupGroup is the page of cards on show (0 the kingdoms, 1 elves, 2 orcs, 3 dwarves);
        // setupFantasyRivals draws the rivals from the elf, orc and dwarf civilisations.
        bool setupFantasyRivals;
        void SelectCivilisationGroup(){var first=CivilisationCatalog.Offered(civGroupReal).FirstOrDefault();setupCiv=first;proposedName=CivilisationCatalog.Names[first];civLoreOpen=false;customPortrait=NextPortrait(civGroupReal?CivilisationCatalog.FirstReal-1:CivilisationCatalog.PortraitCount-1,1);GUIUtility.ExitGUI();}
        bool CustomValid(){return setupCiv<CivilisationCatalog.Count||(!string.IsNullOrWhiteSpace(proposedName)&&customTraitA!=customTraitB);}
        void DrawNameSetup()
        {
            if(setupPage!=0){DrawWorldSetup();return;}
            DrawCivSetup();// the owner's picture of 27 Nov 2026 (SetupCivUI.cs); DrawCivilisationChoice is the older page
        }
        void DrawCivilisationChoice()
        {
            if(cardLabel==null)cardLabel=new GUIStyle(small){alignment=TextAnchor.UpperCenter,wordWrap=true};
            GUI.Label(new Rect(76,70,560,44),"Choose your civilisation",title);
            // Two groups (owner request): Fantasy Kingdoms and Real World Civilisations, each ending with a card to create your own.
            // With the real-world group set aside there is nothing to choose between, so the two tabs are not shown.
            if(!CivilisationCatalog.RealWorldOffered)civGroupReal=false;
            else{
            if(GUI.Button(new Rect(660,78,270,32),(civGroupReal?"":"▸ ")+"Fantasy Kingdoms",button)&&civGroupReal){civGroupReal=false;SelectCivilisationGroup();}
            if(GUI.Button(new Rect(940,78,270,32),(civGroupReal?"▸ ":"")+"Real World Civilisations",button)&&!civGroupReal){civGroupReal=true;SelectCivilisationGroup();}
            Fill(new Rect(civGroupReal?940:660,108,270,2),UiAccent);}
            var e=Event.current;
            var cards=CivilisationCatalog.Offered(civGroupReal).Concat(new[]{CivilisationCatalog.Count}).ToList();
            if(setupCiv<CivilisationCatalog.Count&&(!CivilisationCatalog.Enabled[setupCiv]||CivilisationCatalog.IsReal(setupCiv)!=civGroupReal))setupCiv=cards[0];
            if(CivilisationCatalog.RealPortrait(customPortrait)!=civGroupReal)customPortrait=NextPortrait(civGroupReal?CivilisationCatalog.FirstReal-1:CivilisationCatalog.PortraitCount-1,1);
            for(int k=0;k<cards.Count;k++)
            {
                int i=cards[k],col=k%13,row=k/13;var r=new Rect(68+col*88,120+row*160,84,152);
                if(setupCiv==i)Fill(new Rect(r.x-4,r.y-4,r.width+8,r.height+8),UiAccent);
                GUI.Box(r,"");
                var tex=Portrait(i<CivilisationCatalog.Count?CivilisationCatalog.Portraits[i]:customPortrait);
                if(tex!=null)DrawPortrait(new Rect(r.x+3,r.y+3,78,104),tex);
                GUI.Label(new Rect(r.x+2,r.y+109,80,42),i<CivilisationCatalog.Count?CivilisationCatalog.Names[i]:"Create your own",cardLabel);
                if(e.type==EventType.MouseDown&&e.button==0&&r.Contains(e.mousePosition)){setupCiv=i;if(i<CivilisationCatalog.Count)proposedName=CivilisationCatalog.Names[i];e.Use();}
            }
            if(setupCiv<CivilisationCatalog.Count){DrawCivilisationSummary(setupCiv);if(civLoreOpen){DrawCivilisationLore(setupCiv);return;}}
            else
            {
                GUI.Label(new Rect(185,532,260,20),"Civilisation name",small);GUI.SetNextControlName("customname");proposedName=GUI.TextField(new Rect(185,552,260,28),proposedName,32);
                GUI.Label(new Rect(455,532,260,20),"Leader",small);customLeader=GUI.TextField(new Rect(455,552,260,28),customLeader,32);
                GUI.Label(new Rect(725,532,370,20),"Portrait: "+CivilisationCatalog.PortraitTitles[customPortrait],small);
                if(GUI.Button(new Rect(725,552,44,28),"<",button))customPortrait=NextPortrait(customPortrait,-1);
                {var group=Enumerable.Range(0,CivilisationCatalog.PortraitCount).Where(p=>CivilisationCatalog.RealPortrait(p)==civGroupReal&&Portrait(p)!=null).ToList();GUI.Label(new Rect(775,556,70,24),(group.IndexOf(customPortrait)+1)+" / "+group.Count,body);}
                if(GUI.Button(new Rect(845,552,44,28),">",button))customPortrait=NextPortrait(customPortrait,1);
                GUI.Label(new Rect(185,584,455,20),"First trait",small);customTraitA=GUI.SelectionGrid(new Rect(185,603,450,69),customTraitA,CivilisationCatalog.TraitNames,4);
                GUI.Label(new Rect(645,584,450,20),"Second trait",small);customTraitB=GUI.SelectionGrid(new Rect(645,603,450,69),customTraitB,CivilisationCatalog.TraitNames,4);
                GUI.Label(new Rect(185,673,910,20),customTraitA==customTraitB?"Choose two different traits.":CivilisationCatalog.TraitLine(new[]{customTraitA,customTraitB}),small);
            }
            bool enabled=GUI.enabled;GUI.enabled=enabled&&CustomValid();
            if(GUI.Button(new Rect(185,696,450,38),"Next: choose the world",button)){setupPage=1;GUIUtility.ExitGUI();}
            GUI.enabled=enabled;
            if(GUI.Button(new Rect(645,696,450,38),"Back",button)){nameSetup=false;setupPage=0;GUIUtility.ExitGUI();}
        }
        void DrawRoad(Tile t,Rect rect)
        {
            Color edge=new Color(.27f,.2f,.12f),sand=new Color(.82f,.68f,.43f);
            float half=rect.width/2,cx=rect.x+half,cy=rect.y+half;int reach=(int)(half/2)*2;
            // Straight arms are one long strip each; diagonal arms are short chains of squares. Colours are set once per layer.
            var old=GUI.color;
            for(int layer=0;layer<2;layer++){
                GUI.color=layer==0?edge:sand;float pad=layer==0?2:1;
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)if((dx!=0||dy!=0)&&world.RoadConnects(t,dx,dy)){
                    if(dx==0||dy==0){
                        float x0=dx<0?cx-reach-pad:cx-pad,y0=dy<0?cy-reach-pad:cy-pad;
                        float w=dx==0?pad*2:reach+pad*2,h=dy==0?pad*2:reach+pad*2;
                        GUI.DrawTexture(new Rect(x0,y0,w,h),Texture2D.whiteTexture);
                    }else for(int step=0;step<=half;step+=3){GUI.DrawTexture(new Rect(cx+dx*step-pad,cy+dy*step-pad,pad*2,pad*2),Texture2D.whiteTexture);}
                }
            }
            Fill(new Rect(cx-2,cy-2,4,4),sand);
            GUI.color=old;
        }
        // A resource's miniature in a tile's ground box, at its registry scale (Sprites/res-NN; ResourceRegistry.Scale). Also used by
        // the resource gallery (-resourceGallery). False when the picture is missing.
        bool DrawResourceArt(int r,Rect rect,int spot)
        {
            var mini=SpriteSlot("res-"+r.ToString("00"));if(mini==null)return false;
            float k=rect.width/61f,ms=22*k*(r>0&&r<ResourceRegistry.Count?ResourceRegistry.Scale[r]:1f);float ox=((spot%3)-1)*9*k,oy=((spot/3%2))*4*k;
            GUI.DrawTexture(new Rect(rect.x+36*k-ms/2+ox,rect.y+61*k-15*k-ms+6*k+oy,ms,ms),mini,ScaleMode.ScaleToFit,true);return true;
        }
        static readonly string[] ResourceArtNames={"resource-00","resource-01","resource-02","resource-03","resource-04","resource-05"};
        void DrawResource(Tile t,Rect rect)
        {
            if(t.resource<=0||!world.ResourceSeen(0,t.resource))return;
            // Miniature sprites (owner request, 9 Nov 2026): no badge; each sits at its own spot on the tile, front half, so it reads
            // as part of the land. The old icons are the fallback for the first resources; a catalogue resource without its picture
            // is simply not drawn (never a wrong icon or an error).
            if(DrawResourceArt(t.resource,rect,(t.x*73+t.y*151)&0x7fffffff))return;
            if(t.resource>19)return;
            float size=rect.width*.36f;var badge=new Rect(rect.xMax-size,rect.yMax-size,size,size);
            Fill(badge,new Color(1,1,1,.5f));
            if(World.IsSeaResource(t.resource)){var icon=IsoPicture(5,t.resource,0);if(icon!=null)GUI.DrawTexture(badge,icon);}
            else DrawArt(ResourceArtNames[Math.Max(0,Math.Min(5,t.resource))],badge);

        }
        void DrawTileTooltip()
        {
            Vector2 mouse=Event.current.mousePosition;
            if(!InMap(mouse))return;
            int x,y;if(!MapTileAt(mouse,out x,out y))return;
            var t=world.KnownTile(world.At(x,y));if(t==null)return;
            string text="Unexplored territory";
            if(t.seen){var v=world.TileYield(t);if(t.resource>0&&!world.ResourceKnown(0,t.resource)){v[0]-=World.ResourceFood[t.resource];v[1]-=World.ResourceShields[t.resource];v[2]-=World.ResourceTrade[t.resource];}text=world.LandName(t.terrain,t.x,t.y)+"  ("+x+", "+y+")";
                text+="\n"+(t.owner<0?"Unclaimed":world.met[t.owner]?world.NationName(t.owner):"Unknown territory");text+="\n"+(World.IsImpassable(t.terrain)?"Impassable to land units":"Movement: "+(World.RoughGround(t)&&!(world.Visible(x,y)&&world.TroddenDown(world.At(x,y)))?3:2));if(World.TerrainDefence(t.terrain)>0)text+="\nDefence: +"+World.TerrainDefence(t.terrain)+" for units standing here";
                if(t.blight>0){string sick=world.HushText(world.At(x,y));if(sick!="")text+="\n"+sick;}
                text+="\nFood "+v[0]+" | Production "+v[1]+" | Trade "+v[2];
                if(t.resource>0&&world.ResourceKnown(0,t.resource))text+="\nResource: "+World.ResourceNames[t.resource]+" (+"+World.ResourceFood[t.resource]+" food, +"+World.ResourceShields[t.resource]+" shields, +"+World.ResourceTrade[t.resource]+" trade when worked"+(t.resource==15?"; +3 shields more with "+TechnologyCatalog.Called("chemistry")+"":"")+")";
                else if(t.resource>0&&world.ResourceSeen(0,t.resource)){int k=TechnologyCatalog.Index(World.ResourceTech[t.resource]);text+="\nResource: "+World.ResourceNames[t.resource]+" (yields and use need "+(k>=0?World.TechNames[k]:"its technology")+")";}
                if(t.road)text+=(world.HighwayHere(t)?"\nHighway: a road, and +"+HighwayRules.Moves+" movement to a unit that begins its turn on it":"\nRoad: 1 movement between connected roads")+(t.terrain==7?world.HasBridges(0)?"; a bridge crosses the river":"; the river must be forded until "+TechnologyCatalog.Called("m_arches")+"":"")+(World.RoadTrade(t.terrain)&&world.HighwayHere(t)?"; +1 trade":"");if(world.OldRoadShown(t,t))text+="\n"+world.OldRoadText(0)+": a road, and +"+World.OldRoadBonus+" movement to a unit that begins its turn on it";if(t.farm)text+="\nFarm / pasture: +2 food";if(t.mine)text+="\nMine: +2 production";if(t.fort)text+="\nFort: +2 defence";
                if(world.Visible(x,y)){var city=world.cities.Find(c=>c.x==x&&c.y==y);if(city!=null)text+="\n"+city.name+" - "+world.NationName(city.owner);var units=world.units.Where(u=>u.x==x&&u.y==y);foreach(var unit in units.OrderByDescending(a=>a.id==selected).Take(3))text+="\n\n"+world.NationName(unit.owner)+": "+World.UnitNames[unit.type]+" — "+UnitDescription(unit)+"\nAttack "+(World.Attack[unit.type]+unit.promotion)+" / Defence "+(World.Defence[unit.type]+unit.promotion)+" ("+World.RankNames[Math.Max(0,Math.Min(2,unit.promotion))]+") | Health "+unit.hp+"/10 | Movement "+unit.moves+"/"+World.Moves[unit.type]+"\n"+world.Activity(unit)+" | "+world.Remaining(unit);if(units.Count()>3)text+="\n+ "+(units.Count()-3)+" more units; select to inspect.";}
                else text+="\nOutside current sight; last-known information"+(string.IsNullOrEmpty(t.rememberedCity)?"":"\nLast seen city: "+t.rememberedCity);
            }
            var settler=Selected();if(t.seen&&settler!=null&&settler.type==0){
                var site=world.AssessSettlement(settler.owner,x,y,settler.x,settler.y);
                if(!site.Suitable)text+="\n\nSettlement: "+site.reason;
                else{var centre=World.CentreYield(t.terrain);text+="\n\nSettlement: centre "+centre[0]+" food / "+centre[1]+" production; early population limit "+site.housing+(site.freshWater?" (fresh water)":" (no known fresh water)")+". Estimated initial city upkeep "+site.upkeep+" gold/turn.";}
            }
            string preview=world.CombatPreview(Selected(),x,y);if(preview!="")text+="\n\n"+preview;
            float height=body.CalcHeight(new GUIContent(text),392)+20;
            var box=new Rect(Mathf.Min(mouse.x+18,854),Mathf.Max(4,Mathf.Min(mouse.y+18,790-height)),416,height);
            Fill(box,UiPanel);GUI.Box(box,"");GUI.Label(new Rect(box.x+10,box.y+8,396,height-16),text,body);
        }
        void DrawMap()
        {
            // Pictures are only painted on Repaint events; Layout and mouse events skip all the drawing work.
            if(globeZoom){DrawGlobeZoom();return;}
            if(diamondView){DrawIsoMap();return;}
            bool repaint=Event.current.type==EventType.Repaint;
            mapScroll=new Vector2(Mathf.Round(mapScroll.x),Mathf.Round(mapScroll.y));
            if(repaint){world.BeginVisibilityCache();PrepareTerrainView();}
            // A sphere gets one extra screen of content to the east, filled with the western edge of the world again, so panning
            // past the date line shows the same land coming round; ClampMapScroll then wraps the position back.
            float worldPixels=world.Width*tilePixels;if(world.Sphere)ClampMapScroll();
            mapScroll=GUI.BeginScrollView(MapView,mapScroll,new Rect(0,0,worldPixels+(world.Sphere?MapW:0),ClassicHeight()),GUIStyle.none,GUIStyle.none);
            if(repaint){DrawMapContents();if(world.Sphere&&mapScroll.x+MapW>worldPixels){var keep=mapScroll;GUI.BeginGroup(new Rect(worldPixels,0,MapW,ClassicHeight()));mapScroll.x-=worldPixels;PrepareTerrainView();DrawMapContents();mapScroll=keep;GUI.EndGroup();}}
            GUI.EndScrollView();
            world.EndVisibilityCache();
            HandleMapInput();
            if(dragging){var m=Event.current.mousePosition;var u=world.units.Find(a=>a.id==dragUnit);if(u!=null)DrawOrderLine(new Vector2(MapX+ClassicRect(u.x,u.y).center.x-mapScroll.x,MapY+ClassicRect(u.x,u.y).center.y-mapScroll.y),m);GUI.Label(new Rect(m.x+15,m.y+12,220,30),roadMode?"Release to build a road there":"Release to send the unit here",body);}
        }
        void DrawMapContents()
        {
            compositeBudgetOn=true;compositeClock.Reset();compositeClock.Start();
            int mapWidth=world.Width;viewTiles.Clear();viewVisible.Clear();int pooled=0;
            // Work out what the player knows about each visible tile once, instead of once per drawing pass.
            foreach(var source in TilesInView()){if(source.realm!=viewRealm)continue;
                bool seenNow=world.Visible(source.x,source.y);Tile known=source;
                if(source.seen&&!seenNow){if(pooled==knownPool.Count)knownPool.Add(new Tile());known=knownPool[pooled++];world.CopyKnown(source,known);}
                viewTiles.Add(known);viewVisible.Add(seenNow);
            }
            viewStacks.Clear();
            foreach(var unit in world.units){List<Unit> stackAt;int cell=unit.y*mapWidth+unit.x;if(!viewStacks.TryGetValue(cell,out stackAt)){stackAt=new List<Unit>(2);viewStacks[cell]=stackAt;}stackAt.Add(unit);}
            viewCities.Clear();foreach(var city in world.cities)viewCities[city.y*mapWidth+city.x]=city;
            float right=mapScroll.x+MapW,bottom=mapScroll.y+MapH;
            // Draw terrain before raised scenery. Use remembered tiles, never unseen live state.
            for(int n=0;n<viewTiles.Count;n++){var t=viewTiles[n];var r=ClassicRect(t.x,t.y);
                if(r.xMax<mapScroll.x||r.x>right||r.yMax<mapScroll.y||r.y>bottom)continue;
                if(!t.seen){Fill(r,new Color(.2f,.25f,.31f));continue;}
                GUI.DrawTexture(r,TerrainAppearance(t));
            }
            for(int n=0;n<viewTiles.Count;n++){var t=viewTiles[n];var rect=ClassicRect(t.x,t.y);
                if(!t.seen||rect.xMax<mapScroll.x||rect.x>right||rect.yMax<mapScroll.y||rect.y>mapScroll.y+ClassicRowHeight()+MapH)continue;
                bool visible=viewVisible[n];var old=GUI.color;if(!visible)GUI.color=new Color(.48f,.51f,.6f,1);
                DrawLandscape(t,rect);DrawTerritory(t,rect);
                if(!visible&&!string.IsNullOrEmpty(t.rememberedCity))GUI.DrawTexture(rect,cityTexture,ScaleMode.ScaleToFit,true);
                GUI.color=old;
                City c;if(viewCities.TryGetValue(t.y*mapWidth+t.x,out c)&&(c.owner==0||visible)){DrawCityArt(c,new Rect(rect.x-rect.width*.08f,rect.y-rect.height*.3f,rect.width*1.16f,rect.height*1.3f));Fill(new Rect(rect.x+rect.width*.35f,rect.y+2,rect.width*.3f,3),nations[c.owner]);}
            }
            for(int n=0;n<viewTiles.Count;n++){var t=viewTiles[n];var rect=ClassicRect(t.x,t.y);
                if(rect.xMax<mapScroll.x||rect.x>right||rect.yMax<mapScroll.y||rect.y>bottom)continue;
                if(!t.seen){Fill(rect,new Color(.2f,.25f,.31f));continue;}
                bool visible=viewVisible[n];if(!visible)Fill(rect,new Color(.015f,.025f,.055f,.4f));DrawResource(t,rect);
                int cell=t.y*mapWidth+t.x;Unit first=null,picked=null;int count=0;List<Unit> stackAt;
                if(viewStacks.TryGetValue(cell,out stackAt))foreach(var a in stackAt){if(!(a.owner==0||visible))continue;count++;if(first==null)first=a;if(a.id==selected)picked=a;}
                var u=picked??first;
                if(u!=null)DrawUnitArt(u,new Rect(rect.x+rect.width*.1875f,rect.y+rect.height*.08f,rect.width*.625f,rect.height*.625f),count);
                City c;viewCities.TryGetValue(cell,out c);if(c!=null&&!(c.owner==0||visible))c=null;
                if((u!=null&&u.id==selected)||(c!=null&&c.id==cityId))DrawSelection(rect);
            }
            DrawUnitLabels();
            foreach(var city in world.cities){if(!(city.owner==0||world.Visible(city.x,city.y)))continue;var plateAt=ClassicRect(city.x,city.y);float cx=plateAt.center.x,cy=plateAt.y+plateAt.height*.82f;
                if(cx<mapScroll.x-80||cx>right+80||cy<mapScroll.y-20||cy>bottom)continue;DrawCityPlate(city,city.name,new Vector2(cx,cy),nations[city.owner]);}
            var chosen=Selected();if(chosen!=null){DrawSiteSuggestion(chosen,tilePixels/64f);DrawRouteLine(chosen,tilePixels/64f);DrawRoutePreview(chosen,tilePixels/64f);}if(chosen!=null&&chosen.hasOrder){
                var destRect=ClassicRect(chosen.destinationX,chosen.destinationY);var marker=new Rect(destRect.center.x-10,destRect.center.y-10,20,20);
                Fill(marker,new Color(1,.8f,0,.55f));GUI.Label(marker,"X",small);
            }
            compositeBudgetOn=false;
        }
        void HandleMapInput()
        {
            var e=Event.current;if(EditorMapInput(e))return;if(RealmMenuBlocks(e))return;if(MiniResBlocks(e))return;
            // A press on the bar shown after "Show the land" belongs to its buttons: before move mode, road plotting or anything else
            // could read it as a click on the map beneath (ChatGPT's review, 13 Dec 2026). A drag let go over it ends there.
            if(ValleyMarkInput(e)&&(e.type==EventType.MouseDown||e.type==EventType.MouseUp)){if(e.type==EventType.MouseUp){dragUnit=-1;dragging=false;mapPointerDown=false;}return;}
            bool inside=InMap(e.mousePosition);
            int x,y;if(!MapTileAt(e.mousePosition,out x,out y)){x=-1;y=-1;inside=false;}SetRoutePreviewTarget(inside?x:-1,y);
            // A double click on your city opens it, whatever stands on the tile; the first click may have opened the chooser (owner request).
            if(e.type==EventType.MouseDown&&e.button==0&&e.clickCount==2&&inside&&!guide&&!confirmNew&&pendingUnit==-1&&foundStage==0&&world.result==""&&!GuidePromptOpen()){var twice=world.cities.Find(c=>c.owner==0&&c.x==x&&c.y==y);if(twice!=null){tilePicker=false;e.Use();OpenCity(twice);return;}var far=OwnColonyAt(x,y);if(far!=null){e.Use();OpenColony(far);return;}}
            if(!GUI.enabled||world.result!=""){dragUnit=-1;dragging=false;mapPointerDown=false;return;}
            // Move mode (the unit card's Move button): the next click on the map is the selected unit's destination.
            if(moveMode&&e.type==EventType.MouseDown&&e.button==0&&inside){var mover=Selected();moveMode=false;if(mover!=null&&!(mover.x==x&&mover.y==y))IssueOrder(mover,x,y);e.Use();return;}
            if(moveMode&&e.type==EventType.MouseDown&&e.button==1){moveMode=false;e.Use();return;}
            if(roadMode&&PlotRoadInput(e,inside,x,y))return;
            if(ComposeAreaInput(e,inside,x,y))return;// painting the land for your own proposal (ValleyTalksUI.cs)
            // Owner request (31 Oct): the left button selects, the right button directs. Right-click a tile, or hold the right
            // button and drag to it, to send the selected unit there (a worker in road mode builds a road along the way).
            if(e.type==EventType.MouseDown&&e.button==0&&inside){
                var city=world.cities.Find(c=>c.owner==0&&c.x==x&&c.y==y);
                if(e.clickCount==2&&city!=null){e.Use();OpenCity(city);return;}
                mapPointerDown=true;pressX=x;pressY=y;pressMouse=e.mousePosition;e.Use();
            }
            if(e.type==EventType.MouseUp&&e.button==0&&mapPointerDown){if(inside&&x==pressX&&y==pressY)Click(x,y);mapPointerDown=false;e.Use();}
            if(e.type==EventType.MouseDown&&e.button==1&&inside){var mover=Selected();if(mover!=null){dragUnit=mover.id;dragging=true;pressMouse=e.mousePosition;e.Use();}}
            // While the right button holds a destination, holding the middle button (the wheel) as well pans the map, so a goal
            // beyond the screen can be reached without letting go (owner request, 8 Nov 2026).
            if(dragging&&(e.type==EventType.MouseDrag||e.type==EventType.MouseMove)&&(e.button==2||Input.GetMouseButton(2))){if(diamondView)IsoPan(-e.delta.x,-e.delta.y);else{mapScroll-=e.delta;ClampMapScroll();}if(diamondView)ClampCamera();e.Use();return;}
            if(dragging&&e.type==EventType.MouseDown&&e.button==2){e.Use();return;}
            if(dragging&&e.type==EventType.MouseUp&&e.button==2){e.Use();return;}
            if(e.type==EventType.MouseDrag&&e.button==1&&dragging)e.Use();
            if(e.type==EventType.MouseUp&&e.button==1&&dragging){var mover=world.units.Find(u=>u.id==dragUnit);dragUnit=-1;dragging=false;if(inside&&mover!=null&&!(mover.x==x&&mover.y==y)){if(roadMode&&mover.type==1)OrderRoad(mover,x,y);else IssueOrder(mover,x,y);}roadMode=false;e.Use();}
        }
        void IssueOrder(Unit u,int x,int y)
        {
            if(u==null)return;if(world.AsleepAboard(u)){var under=world.ShipUnder(u);status=world.UnitName(u)+" is asleep aboard the "+World.UnitNames[under.type]+". Select the "+World.UnitNames[under.type]+" and choose Offload to send it ashore.";return;}world.CancelActivity(u);
            if(u.x==x&&u.y==y){status="Movement order cancelled.";return;}
            // No early route check: orders into unexplored land or water find their own way, or stop at the coast (World.Order).
            if(world.At(x,y)==null){status="That is beyond the edge of the world.";return;}
            world.MeetWhoIsSeen(x,y);var rivals=world.PeaceOwners(u,x,y);
            if(rivals.Length>0){pendingUnit=u.id;pendingX=x;pendingY=y;pendingWars=rivals;return;}
            OrderTeam(u,x,y);
        }
        void DrawWarPrompt()
        {
            Fill(FullCanvas,UiDim);GUI.Box(new Rect(340,200,600,390),"");
            GUILayout.BeginArea(new Rect(365,220,550,345));GUILayout.Label("Declare war?",heading);
            GUILayout.Label("This attack will declare war on "+string.Join(" and ",pendingWars.Select(i=>world.NationName(i)).ToArray())+". Proceed?",body);
            string blocked=string.Join(" ",pendingWars.Where(i=>!world.AtWar(0,i)).Select(i=>world.WarReason(0,i)).Where(r=>r!="").ToArray());
            string causes=string.Join(" ",pendingWars.Where(i=>!world.AtWar(0,i)).Select(i=>world.CasusBelli(0,i)!=""?"Just cause against "+world.NationName(i)+": "+world.CasusBelli(0,i)+".":"No just cause against "+world.NationName(i)+": every civilisation that knows you will fear and dislike you for it.").ToArray());
            GUILayout.Label(blocked!=""?blocked:"War ends every agreement and trade deal with them, and their defensive partners join. "+causes,body);
            bool prior=GUI.enabled;GUI.enabled=prior&&blocked=="";
            if(Button(pendingUnit==-2?"Yes — declare war":"Yes — declare war and attack")){
                bool attack=pendingUnit>=0;var u=world.units.Find(a=>a.id==pendingUnit);foreach(int owner in pendingWars)if(!world.AtWar(0,owner))world.SetWar(owner,true);
                pendingUnit=-1;status=!attack?"War declared.":OrderTeam(u,pendingX,pendingY)?"War declared. Attack order issued.":"Attack order could not proceed.";
            }
            GUI.enabled=prior;
            if(Button("No — cancel attack")){pendingUnit=-1;status="Attack cancelled. Peace maintained.";}
            GUILayout.EndArea();
        }
        void Click(int x,int y)
        {
            if(ComposePick(x,y))return;// choosing a place for your own proposal (ValleyTalksUI.cs)
            var own=world.units.Where(u=>u.owner==0&&u.x==x&&u.y==y).ToList();var c=world.cities.Find(a=>a.owner==0&&a.x==x&&a.y==y);
            // Your city and your units on one tile: ask which is meant (owner request).
            var far=c==null?OwnColonyAt(x,y):null;if((c!=null||far!=null)&&own.Count>0){OpenTilePicker(x,y);return;}if(far!=null){OpenColony(far);return;}/* ColonySight.cs */
            if(c!=null&&cityId!=c.id){cityId=c.id;selected=-1;return;}
            if(own.Count>0){int i=own.FindIndex(u=>u.id==selected);selected=own[(i+1)%own.Count].id;cityId=-1;return;}
            // A barbarian camp you have found, or its raiders, will hear an offer.
            if(OpenCampAt(x,y))return;
            // Left-clicking an empty tile only selects; orders are given with the right button.
        }
        void DrawGuide()
        {
            Fill(FullCanvas,UiDim);GUI.Box(new Rect(330,150,620,485),"");GUILayout.BeginArea(new Rect(358,175,564,435));GUILayout.Label("Welcome to Paradigm Realm",title);
            logScroll=GUILayout.BeginScrollView(logScroll);GUILayout.Label("1. Found a city with your Settler. Double-click your city to open its screen. Units and buildings have separate simultaneous production lines. Click once for a single project; Ctrl+left-click appends, Ctrl+right-click removes the last item from that line. Each building type may exist once per city.\n\n2. Drag units to destinations. Orders continue each turn. Peaceful borders and attacks require permission or a war confirmation. Six troops plus two civilians fit per tile, with any number of workers; your own cities shelter any number of civilians. Stack units with G to move them as one: a soldier stacked with a worker or settler is its escort.\n\n3. Workers build roads in 2 turns at home, 3 outside your borders (4 on hills). Farms, mines and forts take 3 worker-turns. Group workers on one tile to share construction; each contributes one work per turn. Research Agriculture for farms, Mining for mines, and The Wheel for roads. Connect improved resources to your capital by owned roads.\n\n4. Open Economy to set taxes and inspect upkeep. A city in disorder (more unhappy than content citizens) makes no production or gold and cannot grow. New projects have costs and locked-requirement explanations.\n\n5. Archers and catapults can fire at visible enemies using their panel. Infantry capture cities. Promotions and upgrades are available when eligible.\n\nWASD / middle drag pan. Mouse wheel zooms at the pointer. Zoom buttons also change scale. X cancels the selected unit or worker team activity / route. Escape opens the game menu; Ctrl+S quick saves. Research opens the technology tree from the top bar. Upgrades require an owned city. Arrows move the selected unit; Tab selects an idle unit. B founds a city. Enter (including keypad Enter) ends a turn. Space skips only the selected unit. F1 opens help. Manual saves keep a backup; three autosaves rotate.\n\nFoundation alpha: Earth, 3 civilisations, 124 technologies across 14 eras. The research screen distinguishes active effects from planned content. Naval units, aircraft and realms remain planned. See Design/MASTER-DESIGN.md for the full specification.",body);
            GUILayout.EndScrollView();GUILayout.FlexibleSpace();if(Button(mainMenu?"Back to menu":"Begin your story")){guide=false;GUIUtility.ExitGUI();}GUILayout.EndArea();
        }
        static void Fill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
        static Texture2D Texture(Color background){var t=new Texture2D(16,16,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};for(int y=0;y<16;y++)for(int x=0;x<16;x++)t.SetPixel(x,y,background);return t;}
        static void Paint(Texture2D t,int x,int y,int w,int h,Color c){for(int yy=y;yy<y+h;yy++)for(int xx=x;xx<x+w;xx++)t.SetPixel(xx,15-yy,c);}
        void MakeArt()
        {
            Color[] baseColors={new Color(.4f,.5f,.27f),new Color(.23f,.38f,.25f),new Color(.55f,.51f,.36f),new Color(.71f,.64f,.43f),new Color(.14f,.3f,.42f),new Color(.42f,.46f,.44f)};terrain=new Texture2D[World.TerrainNames.Length];
            for(int i=0;i<6;i++){var t=Texture(baseColors[i]);var r=new System.Random(i+15);for(int n=0;n<14;n++)Paint(t,r.Next(15),r.Next(15),1,1,baseColors[i]*1.15f);if(i==1)foreach(int x in new[]{2,8}){Paint(t,x+2,8,1,5,new Color(.4f,.3f,.2f));Paint(t,x,5,5,5,new Color(.13f,.25f,.18f));Paint(t,x+1,3,3,3,new Color(.2f,.4f,.23f));}if(i==5){Paint(t,2,10,12,4,new Color(.3f,.34f,.29f));Paint(t,4,7,8,4,baseColors[i]*1.15f);Paint(t,6,4,4,4,baseColors[i]*1.4f);if(i==5)Paint(t,7,2,2,4,new Color(.88f,.89f,.8f));}if(i==0){for(int x=2;x<15;x+=5){Paint(t,x,11,1,3,new Color(.25f,.43f,.14f));Paint(t,x+1,10,1,2,new Color(.66f,.77f,.34f));}}
                if(i==2){Paint(t,1,11,14,4,new Color(.38f,.34f,.2f));Paint(t,3,9,10,3,new Color(.62f,.58f,.32f));Paint(t,5,7,6,3,new Color(.76f,.7f,.44f));}
                if(i==3){for(int y=4;y<15;y+=5){Paint(t,2,y,8,1,new Color(.9f,.78f,.49f));Paint(t,7,y+1,7,1,new Color(.56f,.4f,.2f));}}
                if(i==4){for(int y=3;y<15;y+=5){Paint(t,2,y,5,1,new Color(.37f,.66f,.83f));Paint(t,9,y+2,5,1,new Color(.37f,.66f,.83f));}}
                t.Apply();terrain[i]=t;}
            LoadTerrainArt();
            people=new Texture2D[World.UnitNames.Length];for(int i=0;i<World.UnitNames.Length;i++){var t=Texture(Color.clear);Paint(t,5,5,6,7,new Color(.15f,.2f,.2f));Paint(t,6,2,4,4,new Color(.92f,.8f,.59f));Paint(t,5,11,2,3,new Color(.75f,.68f,.5f));Paint(t,9,11,2,3,new Color(.75f,.68f,.5f));if(i==0){Paint(t,4,1,8,2,new Color(.7f,.5f,.25f));Paint(t,2,6,3,5,new Color(.6f,.4f,.2f));}else{Paint(t,12,3,1,10,Color.gray);if(i==1)Paint(t,10,3,5,2,Color.gray);if(i==4)Paint(t,13,4,1,6,new Color(.6f,.35f,.2f));if(i==6)Paint(t,11,5,3,2,Color.black);}if(i==11){for(int yy=0;yy<16;yy++)for(int xx=0;xx<16;xx++)t.SetPixel(xx,yy,Color.clear);Paint(t,2,6,12,6,new Color(.6f,.37f,.18f));Paint(t,3,3,10,5,new Color(.9f,.82f,.6f));Paint(t,3,12,3,3,new Color(.16f,.17f,.16f));Paint(t,10,12,3,3,new Color(.16f,.17f,.16f));Paint(t,4,4,8,1,new Color(1,.94f,.75f));}t.Apply();people[i]=t;}
            cityTexture=Texture(Color.clear);Paint(cityTexture,2,7,12,7,new Color(.83f,.76f,.58f));Paint(cityTexture,1,5,14,3,new Color(.5f,.3f,.2f));Paint(cityTexture,6,10,3,4,new Color(.2f,.22f,.19f));Paint(cityTexture,3,1,2,6,new Color(.8f,.8f,.65f));cityTexture.Apply();LoadVisualArt();
        }
        void OnDestroy(){DropMusicLoad();EndPiece();ReleaseVisuals();ClearTerrainComposites();if(terrain!=null)foreach(var t in terrain)if(t!=null&&!loadedTerrain.Contains(t))Destroy(t);if(people!=null)foreach(var t in people)if(t!=null&&!visualArt.ContainsValue(t))Destroy(t);if(cityTexture!=null&&!visualArt.ContainsValue(cityTexture))Destroy(cityTexture);}
    }
}
