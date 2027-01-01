using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Marking the way through on the map (owner, 1 Jan 2027), with the tool that marks land for a proposal (ValleyTalksUI.cs): press on a tile and
// drag; start on a marked tile to take tiles away; Done, a right click or Escape goes back to the leader.
public partial class RealmGame {
 const int WayGive=1,WayAnswer=2,WayGoal=3,WayShow=4;
 int wayFor,wayGuest,wayHost,wayOffer=-1,dealGoal=-1;readonly Dictionary<int,List<int>> wayAnswers=new Dictionary<int,List<int>>();List<int> wayTiles=new List<int>(),dealGiveWay=new List<int>(),dealAskWay=new List<int>();
 string dealAskKey,dealAskWhy="";bool dealAskOk;string wayProblem="",wayProblemKey;
 World wayAnswersOf;// the game the answers belong to
 List<int> WayAnswerFor(int offer){if(wayAnswersOf!=world){wayAnswers.Clear();wayAnswersOf=world;}List<int> way;return wayAnswers.TryGetValue(offer,out way)?way:new List<int>();}
 bool WayPicking(){return wayFor>0&&composePicking&&world!=null;}
 List<int> PaintedLand(){return WayPicking()?wayTiles:composeArea;}
 void StartWay(int purpose,int host,int guest,List<int> tiles,int offer=-1){
  wayFor=purpose;wayHost=host;wayGuest=guest;wayOffer=offer;wayTiles=tiles==null?new List<int>():new List<int>(tiles);composePicking=true;composePainting=false;composeErase=false;wayProblemKey=null;detailsScreen="";ResetMapGesture();
  Tile look=wayTiles.Count>0?world.tiles[wayTiles[wayTiles.Count/2]]:null;
  if(look==null){var seat=world.CapitalCity(guest);var town=world.cities.Where(c=>c.owner==host&&world.At(c.x,c.y).seen).OrderBy(c=>seat==null?0:world.Distance(c.x,c.y,seat.x,seat.y)).FirstOrDefault();if(town!=null)look=world.At(town.x,town.y);}
  if(look!=null)FocusTile(look.x,look.y);status=purpose==WayShow?"The agreed way is marked on the map.":purpose==WayGoal?"Click the place you want to reach.":"Drag across your land to mark the way they may take.";}
 void PaintWay(int c,Tile t){
  if(wayFor==WayShow)return;
  if(wayFor==WayGoal){if(c==dealGoal)return;if(!t.seen){status="You have not seen that land.";return;}dealGoal=c;dealAskKey=null;TheirWayNow(wayHost);wayTiles=new List<int>(dealAskWay);status=dealAskOk?"They would lead you there "+World.WayText(dealAskWay)+".":dealAskWhy;return;}
  if(composeErase){wayTiles.Remove(c);return;}
  if(wayTiles.Contains(c))return;
  if(t.owner!=0){status="The way must lie on your own land.";return;}if(World.IsImpassable(t.terrain)){status="Nobody can walk there.";return;}if(world.cities.Any(k=>k.x==t.x&&k.y==t.y)){status="The way goes round your towns, not through them.";return;}
  if(wayTiles.Count>=World.RouteMax){status="A way may be "+World.RouteMax+" tiles long at most.";return;}
  wayTiles.Add(c);}
 void FinishWay(){
  int f=wayFor;wayFor=0;composePicking=composePainting=false;ResetMapGesture();
  if(f==WayGive)dealGiveWay=wayTiles;else if(f==WayAnswer){WayAnswerFor(wayOffer);wayAnswers[wayOffer]=wayTiles;}
  detailsScreen="Diplomacy";researchScreen=false;if(f==WayShow){diplomacyChooser=true;councilView=2;return;}
  diplomacyChooser=false;diplomacyPartner=f==WayGoal?wayHost:wayGuest;claimsView=requestsView=false;customDeal=f!=WayAnswer;diplomacyDiscuss=f==WayAnswer;status=f==WayGoal?status:wayTiles.Count==0?"No way marked: all your land is open to them.":"Marked: a way of "+wayTiles.Count+" tiles.";}
 // Asked afresh only when something it rests on changes.
 void TheirWayNow(int host){string key=host+"|"+dealGoal+"|"+world.turn+"|"+world.Attitude(host,0);if(key==dealAskKey)return;dealAskKey=key;dealAskOk=world.TheirWay(host,0,dealGoal,out dealAskWay,out dealAskWhy);}
 string WayTrouble(int host,int guest,List<int> way){string key=host+"|"+guest+"|"+world.turn+"|"+string.Join(",",way.Select(c=>c.ToString()).ToArray());if(key!=wayProblemKey){wayProblemKey=key;wayProblem=world.WayProblem(host,guest,way);if(wayProblem==""&&!world.WayServes(guest,host,way))wayProblem="That way takes them no nearer their enemy.";}return wayProblem;}
 void DrawWayBar(){
  DiplomacyStyles();Wide();var r=ComposeBarRect;bool was=GUI.enabled;GUI.enabled=true;Fill(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),new Color(.86f,.7f,.39f,.9f));Fill(r,new Color(.04f,.06f,.13f,.97f));
  bool draw=wayFor==WayGive||wayFor==WayAnswer;string guest=world.NationName(wayGuest),host=world.NationName(wayHost);
  string say=wayFor==WayShow?(wayGuest==0?"The way you may take through "+host+"'s land.":"The way "+guest+" may take through your land.")
   :wayFor==WayGoal?(dealGoal<0?"Click where you want to go. "+host+" chooses the way; shown now: to their far side.":dealAskOk?(dealAskWay.Count>0?"They would lead you "+World.WayText(dealAskWay)+". Click another place to change it.":dealAskWhy):dealAskWhy)
   :wayTiles.Count==0?"Drag across your land from one border to the other: the way for "+guest+". None marked: all your land.":WayTrouble(0,wayGuest,wayTiles)!=""?wayTiles.Count+" tiles. "+wayProblem:wayTiles.Count+" tiles: a good way. Drag over marked tiles to remove them.";
  var st=new GUIStyle(dipRow){fontSize=14,wordWrap=true,alignment=TextAnchor.MiddleLeft};var text=new Rect(r.x+12,r.y+4,r.width-(wayFor==WayShow?130:230),r.height-8);while(st.fontSize>10&&st.CalcHeight(new GUIContent(say),text.width)>text.height)st.fontSize--;GUI.Label(text,say,st);
  Color navy=new Color(.1f,.16f,.3f),teal=new Color(.07f,.38f,.4f);
  if(wayFor!=WayShow&&DipButton(new Rect(r.xMax-212,r.y+10,96,34),"Clear",navy)){if(draw)wayTiles.Clear();else{dealGoal=-1;TheirWayNow(wayHost);wayTiles=new List<int>(dealAskWay);}}
  if(DipButton(new Rect(r.xMax-108,r.y+10,96,34),"Done",teal)){FinishWay();GUIUtility.ExitGUI();}
  GUI.enabled=was;}
 // The way being marked, or the one a chosen unit of yours may take.
 bool DrawWayTiles(float s){
  List<int> way=null;bool live=WayPicking();if(live)way=wayTiles;
  else if(detailsScreen==""&&selected>=0&&world.agreements!=null&&world.agreements.Count>0){var u=world.units.Find(a=>a.id==selected);if(u!=null&&u.owner==0)foreach(var g in world.agreements)if(g.guest==0&&World.HasWay(g.route)&&world.AgreementActive(g)){var m=world.tiles[g.route[g.route.Count/2]];if(world.Distance(m.x,m.y,u.x,u.y)<=g.route.Count+6){way=g.route;break;}}}
  if(way==null)return false;var old=GUI.color;float p=.6f+.4f*Mathf.Sin(Time.realtimeSinceStartup*3f);
  foreach(int c in way){if(c<0||c>=world.tiles.Length)continue;var t=world.tiles[c];if(t.realm!=viewRealm)continue;float sx,sy;IsoScreen(t.x,t.y,out sx,out sy);sy-=Lift(t.x,t.y,s);GUI.color=new Color(1f,.85f,.3f,live?.45f+.4f*p:.4f);GUI.DrawTexture(TileRect(sx,sy,s),SelectionPicture());}
  if(live&&wayFor==WayGoal&&dealGoal>=0){var t=world.tiles[dealGoal];if(t.realm==viewRealm){float sx,sy;IsoScreen(t.x,t.y,out sx,out sy);sy-=Lift(t.x,t.y,s);GUI.color=new Color(.5f,1f,1f,.6f+.4f*p);GUI.DrawTexture(TileRect(sx,sy,s),SelectionPicture());}}
  GUI.color=old;return live;}
 // The line under a passage clause in the deal table: which way, and the button that opens the map.
 void DealWayRow(Rect r,int side,int partner,Color navy){
  string say,press,tip;if(side==0){say=dealGiveWay.Count>0?"Way: "+dealGiveWay.Count+" tiles":"Way: all our land";press=dealGiveWay.Count>0?"Change on map":"Mark on map";tip="You decide the way they take: drag it across your land on the map. They may not leave it.";}
  else{TheirWayNow(partner);say=!dealAskOk?"No way there":dealAskWay.Count>0?"Their way: "+dealAskWay.Count+" tiles":"Way: all their land";press="Choose where to";tip=dealAskWhy!=""?dealAskWhy:"They decide the way. Click the place you want to reach and see where they would lead you.";}
  var label=new Rect(r.x,r.y,r.width*.5f-4,r.height);var st=new GUIStyle(dipRow){wordWrap=false,clipping=TextClipping.Overflow,fontSize=14,alignment=TextAnchor.MiddleLeft};while(st.fontSize>9&&st.CalcSize(new GUIContent(say)).x>label.width)st.fontSize--;GUI.Label(label,say,st);
  if(FitDipButton(new Rect(r.x+r.width*.5f,r.y,r.width*.5f,r.height),press,navy)){if(side==0)StartWay(WayGive,0,partner,dealGiveWay);else StartWay(WayGoal,partner,0,dealAskWay);GUIUtility.ExitGUI();}
  if(r.Contains(Event.current.mousePosition))Tip(r,tip);}
}
}
