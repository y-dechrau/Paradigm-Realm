using UnityEngine;
namespace ParadigmRealm {
// The opening screen in the New Game pages' look (owner request, 1 Dec 2026: "the opening screen main menu UI needs to match that of
// the choose your civilisation and New game - the world screens"). Same frame and header (Resources/UI/Setup/setup2-menu is the
// Choose-your-civilisation picture with its words and dividers cleared), the same Cambria/Garamond lettering and gold capitals, and
// the same two large buttons along the foot (setup2-big-on, setup2-big, cut whole from that picture): New Game and Continue. The
// world painting (Visuals/title-world) sits in a gold-framed panel on the left; the other choices are the pages' option bars in a
// panel on the right. Laid out in the picture's own 1672 x 941 pixels (SetupMatrix), like both pages.
public partial class RealmGame {
 // A panel as on the world page: a gold rule, a dark line inside it, and a fainter gold rule inside that.
 void MenuPanel(Rect r){
  void Edge(Rect b,float t,Color c){Line(new Rect(b.x,b.y,b.width,t),c);Line(new Rect(b.x,b.yMax-t,b.width,t),c);Line(new Rect(b.x,b.y,t,b.height),c);Line(new Rect(b.xMax-t,b.y,t,b.height),c);}
  Edge(r,1.5f,new Color(.72f,.56f,.3f));Edge(new Rect(r.x+1.5f,r.y+1.5f,r.width-3,r.height-3),2.5f,new Color(.03f,.05f,.1f,.85f));
  Edge(new Rect(r.x+5,r.y+5,r.width-10,r.height-10),1,new Color(.55f,.43f,.24f));
 }
 // A large button from the pages' own art: the ends keep their shape, the middle stretches.
 bool MenuBig(Rect r,string art,string text,bool enabled){
  SetupBar(r,art,34);bool was=GUI.enabled;GUI.enabled=was&&enabled;
  if(!enabled)Line(new Rect(r.x+6,r.y+6,r.width-12,r.height-12),new Color(.02f,.04f,.08f,.5f));
  bool hit=SetupBig(new Rect(r.x+10,r.y+5,r.width-20,r.height-10),text);GUI.enabled=was;return hit&&enabled;
 }
 void DrawMainMenu(){
  SetupStyles();Wide();Fill(FullCanvas,new Color(.035f,.06f,.12f));
  GUI.matrix=SetupMatrix();var frame=SetupTex("setup2-menu");if(frame!=null)GUI.DrawTexture(new Rect(0,0,SetupW,SetupH),frame,ScaleMode.StretchToFill,false);
  bool open=!guide&&!confirmNew&&pendingUnit==-1&&!confirmQuit;GUI.enabled=open;
  {var t=new GUIStyle(setCap){fontSize=46};var c=new GUIContent("PARADIGM REALM");var r=new Rect(165,15,t.CalcSize(c).x+6,t.CalcHeight(c,9999));
   t.normal.textColor=t.hover.textColor=new Color(0,0,0,.6f);GUI.Label(new Rect(r.x+1.2f,r.y+1.6f,r.width,r.height),c,t);t.normal.textColor=t.hover.textColor=new Color(.97f,.94f,.84f);GUI.Label(r,c,t);}
  // ---------- the painting ----------
  var painting=new Rect(32,100,1040,692);MenuPanel(painting);
  var backdrop=Art("title-world");if(backdrop!=null&&Event.current.type==EventType.Repaint)GUI.DrawTexture(new Rect(painting.x+8,painting.y+8,painting.width-16,painting.height-16),backdrop,ScaleMode.ScaleAndCrop);
  // ---------- the other choices ----------
  var side=new Rect(1088,100,552,692);MenuPanel(side);
  SetupHeading(1112,116,"Earth: The First Age");
  Line(new Rect(1108,162,512,1.5f),new Color(.72f,.56f,.3f));Line(new Rect(1108,165,512,1),new Color(.55f,.43f,.24f,.7f));
  string welcome=hasSession?"Your game is paused. Save in the game to keep it after quitting.":HasSavedGame()?"A saved civilisation awaits your return.":"Found a settlement. Shape a civilisation. Your story begins on Earth.";
  SetupWrite(new Rect(1114,180,500,84),welcome,new GUIStyle(setBody){fontSize=21},14);
  bool load=SetupOption(new Rect(1122,300,484,52),"Load a saved game",false);
  bool howTo=SetupOption(new Rect(1122,384,484,52),"How to play",false);
  bool gallery=SetupOption(new Rect(1122,468,484,52),"Artwork gallery",false);
  bool quit=SetupOption(new Rect(1122,552,484,52),"Quit",false);
  if(status.StartsWith("Could not load")){var warn=new GUIStyle(setText){fontSize=17};warn.normal.textColor=warn.hover.textColor=new Color(1f,.72f,.6f);SetupWrite(new Rect(1114,630,500,90),status,warn,12);}
  {var foot=new GUIStyle(setText){fontSize=16,alignment=TextAnchor.MiddleCenter};foot.normal.textColor=foot.hover.textColor=new Color(.8f,.72f,.55f);SetupWrite(new Rect(1108,740,512,30),"Earth  ·  Pixel Realms Edition",foot,12);}
  // ---------- the foot, as on both New Game pages ----------
  Line(new Rect(32,806,1608,1.5f),new Color(.72f,.56f,.3f));Line(new Rect(32,809,1608,1),new Color(.55f,.43f,.24f,.7f));
  bool start=MenuBig(new Rect(124,825,702,66),"setup2-big-on","New game",true);
  bool canGoOn=hasSession||HasSavedGame();
  bool resume=MenuBig(new Rect(850,825,701,66),"setup2-big",hasSession?"Resume game":"Continue saved game",canGoOn);
  GUI.enabled=true;
  if(open){
   if(start){if(hasSession)confirmNew=true;else nameSetup=true;Centred();GUIUtility.ExitGUI();}
   if(resume){if(hasSession)mainMenu=false;else Load();Centred();GUIUtility.ExitGUI();}
   if(load){Centred();OpenLoadScreen();}
   if(howTo){guide=true;Centred();GUIUtility.ExitGUI();}
   if(gallery){artGallery=true;Centred();GUIUtility.ExitGUI();}
   if(quit){if(hasSession)confirmQuit=true;else QuitGame();Centred();GUIUtility.ExitGUI();}
  }
  // ---------- asking first ----------
  if(confirmNew||confirmQuit){
   Line(new Rect(0,0,SetupW,SetupH),new Color(0,0,0,.55f));
   var box=new Rect(486,340,700,214);Line(box,new Color(.035f,.06f,.12f));Line(new Rect(box.x,box.y,box.width,box.height),new Color(.05f,.08f,.15f));MenuPanel(box);
   SetupCaps(520,360,confirmQuit?"Quit Paradigm Realm?":"Start a new civilisation?",30);
   SetupWrite(new Rect(522,416,628,40),"Anything you have not saved will be lost.",new GUIStyle(setBody){fontSize=20},14);
   bool yes=SetupOption(new Rect(522,474,300,50),confirmQuit?"Quit without saving":"Start a new game",false);
   bool no=SetupOption(new Rect(850,474,300,50),"Cancel",false);
   if(yes){if(confirmQuit)QuitGame();else{confirmNew=false;nameSetup=true;}Centred();GUIUtility.ExitGUI();}
   if(no){confirmNew=false;confirmQuit=false;Centred();GUIUtility.ExitGUI();}
  }
  Centred();
  if(guide)DrawGuide();
 }
}
}
