using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Religion, simplified (owner request, 26 Nov 2026: "Religion is too complicated, simplify it further"). The Religion button
// opens one page with three things to know and at most one decision each:
//   Your faith        faith gathered, the one next step, and the choice that step needs (a pantheon, then a faith to found).
//   Your cities       which faith and tradition each city follows, and whether it has a temple.
//   Your tradition    the four traditions with their one gift; you may favour one of them (it costs gold a turn per follower).
// Since 29 Dec 2026 the first two are one tab and the traditions the other; "Full details" and its nested tabs are gone, and the
// deeper pages are listed on the tab they belong to.
// Commitments, conviction, practices, houses, vows, church and state, doctrines and the faith map are still in the game and are
// reached with "Full details" (the earlier Beliefs & Traditions and Organised Faiths screens); nothing on this page needs them.
// Doctrines are already learned automatically; a founded faith takes its usual beliefs (DefaultBeliefs) when founded here.
public partial class RealmGame {
 bool religionDetail;Vector2 religionCityScroll,religionFaithScroll;int religionTab;
 // The two tabs, in the banner under the title (29 Dec 2026). Each shows one simple page; everything deeper is a list on it.
 static readonly string[] ReligionTabs={"Your faith","Your people's ways"};
 void DrawReligionTabs(){for(int k=0;k<2;k++)if(WayButton(new Rect(k==0?300:660,38,320,28),ReligionTabs[k],religionTab==k)&&religionTab!=k){religionTab=k;religionDetail=faithsView=false;detailsScroll=Vector2.zero;GUIUtility.ExitGUI();}}
 void OpenFaithPage(int page){faithTab=page;faithTabScroll=Vector2.zero;religionDetail=faithsView=true;GUIUtility.ExitGUI();}
 void DrawSimpleReligion(){
  DiplomacyStyles();CourtStyles();waysHover=null;
  if(CourtChrome("Religion","")){detailsScreen="";GUIUtility.ExitGUI();}DrawReligionTabs();
  var me=world.nations[0];var mine=world.cities.Where(c=>c.owner==0).ToList();var nw=world.NationWayOf(0);
  if(religionTab==0){
  // ---- Your faith ----
  var a=new Rect(8,72,624,372);GoldFrame(a);{float x=a.x+44,w=a.width-88,y=a.y+26;
   CourtHeading(new Rect(x,y,w,22),"Your faith");y+=30;
   int state=world.StateReligion(0);bool god=world.GodsOn(0);float godTop=a.yMax-14-GodBandHeight;if(god)DrawGodBand(new Rect(x,godTop,w,GodBandHeight));float bottom=god?godTop-6:a.yMax-12;
   WayLabel(new Rect(x,y,w,22),"Faith "+me.faith+"  (+"+world.FaithPerTurn(0)+" a turn)"+(state>=0?"   ·   Your people follow "+world.TheFaith(state):me.pantheon>=0?"   ·   Pantheon: "+ReligionCatalog.PantheonNames[me.pantheon]:""),courtText,15,11);y+=28;
   var step=new Rect(x,y,w,52);Fill(step,new Color(.03f,.05f,.1f,.92f));Fill(new Rect(step.x,step.y,3,step.height),CourtGold);
   WayLabel(new Rect(step.x+12,step.y+6,step.width-20,step.height-10),"Next: "+world.FaithNextStep(0),courtItalic,15,11);y+=62;
   if(me.pantheon<0){
    string why=world.PantheonReason(0);WayLabel(new Rect(x,y,w,20),why==""?"Choose the gods of your people:":"Pantheons cost "+World.PantheonCost+" faith.",courtText,14,11);y+=24;
    for(int p=0;p<ReligionCatalog.PantheonNames.Length;p++){var row=new Rect(x,y,w,32);
     if(WayButton(new Rect(row.x,row.y,190,28),ReligionCatalog.PantheonNames[p],false,why))world.ChoosePantheon(0,p);
     WayLabel(new Rect(row.x+200,row.y+2,row.width-200,28),ReligionCatalog.PantheonText[p],courtText,12,9);y+=32;}}
   else if(me.founded<0&&state<0){
    var open=Enumerable.Range(0,ReligionCatalog.FoundableCount).Where(r=>world.FoundingReason(0,r)=="").ToList();
    if(open.Count==0){WayLabel(new Rect(x,y,w,Math.Min(60,bottom-y)),"Pantheon: "+ReligionCatalog.PantheonNames[me.pantheon]+" — "+ReligionCatalog.PantheonText[me.pantheon],courtText,13,10);}
    else{WayLabel(new Rect(x,y,w,20),"Found a faith for "+world.FoundingCost()+" faith (its holy city will be your best temple city):",courtText,14,11);y+=24;
     // Each with what its people believe and the gift it brings: these are not faiths a player knows by name (29 Dec 2026).
     var list=new Rect(x,y,w,bottom-y);float RowH=list.height/Math.Max(1,Mathf.Floor(list.height/54));/* whole rows only: none is cut at the edge */bool longer=open.Count*RowH>list.height;float lw=longer?w-18:w;religionFaithScroll=GUI.BeginScrollView(list,religionFaithScroll,new Rect(0,0,lw,Math.Max(list.height,open.Count*RowH)));
     for(int k=0;k<open.Count;k++){int r=open[k];var row=new Rect(0,k*RowH,lw,RowH-4);Fill(row,new Color(.06f,.09f,.17f,.9f));if(WayButton(new Rect(4,row.y+11,146,28),ReligionCatalog.Name(r))){if(world.FoundReligion(0,r))status="You founded "+world.TheFaith(r)+".";}
      WayLabel(new Rect(158,row.y+2,lw-164,30),ReligionCatalog.History(r),courtText,12,9);WayLabel(new Rect(158,row.y+32,lw-164,16),ReligionCatalog.TenetName(r)+": "+ReligionCatalog.TenetText(r),courtItalic,12,9);}
     GUI.EndScrollView();}}
   else{
    WayLabel(new Rect(x,y,w,bottom-y),(me.pantheon>=0?"Pantheon: "+ReligionCatalog.PantheonNames[me.pantheon]+" — "+ReligionCatalog.PantheonText[me.pantheon]+"\n":"")+
     "Doctrines are learned for you as faith comes in ("+world.DoctrineCount(0)+" so far). Temples raise faith and spread it to nearby cities; Missionaries carry it further.",courtText,14,10);}
  }
  // ---- Your cities ----
  var b=new Rect(8,450,624,294);GoldFrame(b);{float x=b.x+44,w=b.width-88,y=b.y+26;CourtHeading(new Rect(x,y,w,22),"Your cities");y+=30;
   var area=new Rect(x,y,w,b.yMax-14-y);religionCityScroll=GUI.BeginScrollView(area,religionCityScroll,new Rect(0,0,w-18,Math.Max(area.height,mine.Count*28)));
   for(int k=0;k<mine.Count;k++){var c=mine[k];var l=world.WayOf(c);var row=new Rect(0,k*28,w-20,26);Fill(row,new Color(.06f,.09f,.17f,.9f));if(l.tradition>=0)Fill(new Rect(row.x,row.y,4,row.height),WayInk[l.tradition]);
    string line=c.name+":  "+(c.religion>=0?world.FaithName(c.religion):"no faith yet")+"  ·  "+(l.tradition>=0?Lifeways.Names[l.tradition]:"no tradition yet")+"  ·  "+(world.HasBuilding(c,36)?"temple":"no temple");
    WayLabel(new Rect(row.x+10,row.y+4,row.width-14,20),line,courtText,13,9);}
   if(mine.Count==0)WayLabel(new Rect(0,0,w-18,24),"No cities yet.",courtItalic,13);
   GUI.EndScrollView();}
  DrawFaithActions(new Rect(640,72,632,240));DrawFaithLinks(new Rect(640,318,632,206));DrawWorldFaiths(new Rect(640,530,632,214));
  }else{
  // ---- Your tradition ----
  var d=new Rect(8,72,740,672);GoldFrame(d);{float x=d.x+44,w=d.width-88,y=d.y+26;CourtHeading(new Rect(x,y,w,22),"Traditions of your people");y+=30;
   WayLabel(new Rect(x,y,w,40),"Traditions grow in your cities on their own. Each gives its followers one gift. You may favour one: it spreads faster, for "+Lifeways.FavourCost+" gold a turn per city that follows it.",courtItalic,14,10);y+=50;
   float cardH=(d.yMax-16-y-3*10)/4;
   for(int t=0;t<Lifeways.Count;t++){var card=new Rect(x,y+t*(cardH+10),w,cardH);Fill(card,new Color(.05f,.07f,.14f,.95f));Fill(new Rect(card.x,card.y,4,card.height),WayInk[t]);
    bool favoured=nw.policy[t]==1;int follow=world.Followers(0,t).Count();
    GUI.Label(new Rect(card.x+16,card.y+8,card.width-200,26),Lifeways.Names[t].ToUpperInvariant(),new GUIStyle(courtCaps){fontSize=17,alignment=TextAnchor.MiddleLeft,wordWrap=false,normal={textColor=CourtCream}});
    WayLabel(new Rect(card.x+16,card.y+38,card.width-200,24),"Gift: "+Lifeways.Gifts[t].Replace(" (+2 while the commitment is held)",""),courtText,14,10);
    WayLabel(new Rect(card.x+16,card.y+64,card.width-200,card.height-70),(mine.Count==1?(follow==1?"Your city follows it.  ":"Your city does not follow it yet.  "):follow+" of your "+mine.Count+" cities follow it.  ")+Lifeways.Roots[t],courtItalic,13,9);
    if(WayButton(new Rect(card.xMax-170,card.y+card.height/2-16,154,32),favoured?"Favoured":"Favour",favoured)){
     if(favoured)world.SetWayPolicy(0,t,0);else{for(int k=0;k<Lifeways.Count;k++)if(k!=t&&nw.policy[k]==1)world.SetWayPolicy(0,k,0);world.SetWayPolicy(0,t,1);}}}
  }DrawWaysSide(new Rect(756,72,516,672),mine);}
  CourtFooter(new Rect(4,746,1272,52));
  GUI.Label(new Rect(44,758,960,34),religionTab==0?"Temples raise faith and spread it. Everything here can wait: a faith grows by itself.":"Traditions grow by themselves. Practices and vows are yours to choose, or to leave alone.",new GUIStyle(courtItalic){fontSize=14,alignment=TextAnchor.MiddleLeft,wordWrap=false});
  if(waysHover!=null)DrawWaysHover();
  if(CourtButton(new Rect(1030,758,226,34),"","Return to Map",CourtNavy)){detailsScreen="";GUIUtility.ExitGUI();}
 }
 // What faith can do this turn: the four actions that stood on the old overview.
 void DrawFaithActions(Rect a){
  GoldFrame(a);float x=a.x+36,w=a.width-72,y=a.y+22;CourtHeading(new Rect(x,y,w,22),"What faith can do now");y+=32;var me=world.nations[0];float bw=(w-10)/2,h=58;
  var target=world.cities.Where(c=>c.religion!=me.founded&&world.At(c.x,c.y).seen&&world.MissionReason(0,c)=="").OrderBy(c=>c.owner==0?0:1).ThenByDescending(c=>c.pop).FirstOrDefault();
  string mission=me.founded<0?"Found a faith first.":target==null?"No city within reach needs your missionaries.":"";
  var temple=world.cities.Where(c=>c.owner==0&&!world.HasBuilding(c,36)).OrderByDescending(c=>c.faith).FirstOrDefault();int part=temple!=null&&world.HasBuilding(temple,World.ShrineBuilding)?36:World.ShrineBuilding;string build=temple==null?"Every city has a Temple.":world.FaithBuildReason(temple,part);
  if(FaithDeed(new Rect(x,y,bw,h),"Send missionaries"+(target!=null&&mission==""?" to "+target.name:""),mission,"They carry your faith to the nearest city that needs it.")){world.SendMissionaries(0,target);status="Missionaries set out for "+target.name+".";}
  if(FaithDeed(new Rect(x+bw+10,y,bw,h),temple==null?"Build a temple":"Build a "+(part==36?"temple":"shrine")+" in "+temple.name,build,"Holy places raise faith and spread it.")){world.BuildWithFaith(temple,part);status=World.FaithBuildingName(part)+" consecrated in "+temple.name+".";}
  y+=h+10;
  if(FaithDeed(new Rect(x,y,bw,h),"Fund a pilgrimage (40 faith)",world.PilgrimageReason(0),"Pilgrims set out for the holy city.")){world.FundPilgrimage(0);status="Pilgrims set out for the holy city.";}
  if(FaithDeed(new Rect(x+bw+10,y,bw,h),"Reform your faith",me.founded<0?"Found a faith first.":"","Change what it teaches."))OpenFaithPage(2);}
 bool FaithDeed(Rect r,string text,string why,string note){bool hit=WayButton(new Rect(r.x,r.y,r.width,32),text,false,why);WayLabel(new Rect(r.x+4,r.y+35,r.width-8,r.height-35),why!=""?why:note,courtItalic,12,9);return hit&&why=="";}
 // The deeper pages, by name, each with a line on what is there.
 void DrawFaithLinks(Rect a){
  GoldFrame(a);float x=a.x+36,w=a.width-72,y=a.y+22;CourtHeading(new Rect(x,y,w,22),"Look closer");y+=30;float bw=(w-10)/2;
  for(int k=1;k<FaithPages.Length;k++){int col=(k-1)%2,row=(k-1)/2;var r=new Rect(x+col*(bw+10),y+row*46,bw,46);if(WayButton(new Rect(r.x,r.y,r.width,26),FaithPages[k]+" ▸"))OpenFaithPage(k);WayLabel(new Rect(r.x+4,r.y+27,r.width-8,16),FaithPageTexts[k],courtItalic,12,9);}}
 void DrawWorldFaiths(Rect a){
  GoldFrame(a);float x=a.x+36,w=a.width-72,y=a.y+22;CourtHeading(new Rect(x,y,w,22),"Faiths of the world");y+=30;
  var faiths=Enumerable.Range(0,ReligionCatalog.Count).Where(r=>world.Followers(r)>0||world.Record(r)!=null).OrderByDescending(r=>world.WorldShare(r)).Take(5).ToList();
  if(faiths.Count==0)WayLabel(new Rect(x,y,w,24),"No faith has been founded yet.",courtItalic,14);
  foreach(int r in faiths){Fill(new Rect(x,y+5,12,12),FaithColour(r));WayLabel(new Rect(x+20,y,w-90,20),world.FaithName(r)+(world.ReligionFounder(r)!=""?"  ·  "+world.ReligionFounder(r):""),courtText,13,9);GUI.Label(new Rect(x+w-66,y,66,20),(world.WorldShare(r)/10f).ToString("0.0")+"%",new GUIStyle(courtText){fontSize=13,alignment=TextAnchor.UpperRight,wordWrap=false});
   Fill(new Rect(x+20,y+20,w-20,4),new Color(.1f,.12f,.18f));Fill(new Rect(x+20,y+20,(w-20)*Mathf.Clamp01(world.WorldShare(r)/1000f),4),FaithColour(r));y+=30;}}
 // Beside the traditions: what your cities keep and have vowed, and the way to choose more.
 void DrawWaysSide(Rect a,System.Collections.Generic.List<City> mine){
  GoldFrame(a);float x=a.x+36,w=a.width-72,y=a.y+24;var kept=world.practices.Where(p=>p.owner==0&&p.status==0).ToList();var vows=world.vows.Where(v=>v.owner==0&&v.status==0).ToList();
  CourtHeading(new Rect(x,y,w,22),"What your cities keep");y+=30;
  if(kept.Count==0){WayLabel(new Rect(x,y,w,54),"No practices yet. One begins when a city is helped through a shortage and chooses how to remember it.",courtItalic,14,11);y+=60;}
  else foreach(var p in kept.Take(4)){var c=world.cities.Find(z=>z.id==p.city);WayLabel(new Rect(x,y,w,38),p.name+(c==null?"":" in "+c.name)+": "+world.PracticeCostText(p)+", due in "+Math.Max(0,p.nextDue-world.turn)+" turns.",courtText,14,10);y+=42;}
  if(kept.Count>4){WayLabel(new Rect(x,y,w,20),"and "+(kept.Count-4)+" more",courtItalic,13);y+=24;}
  y+=8;CourtHeading(new Rect(x,y,w,22),"What you have vowed");y+=30;
  if(vows.Count==0){WayLabel(new Rect(x,y,w,40),"Nothing. A vow is public and binding: kept, it brings trust; broken, every ruler remembers.",courtItalic,14,11);y+=46;}
  else foreach(var v in vows.Take(3)){WayLabel(new Rect(x,y,w,38),v.text+" ("+Math.Max(0,v.due-world.turn)+" turns left)",courtText,14,10);y+=42;}
  if(WayButton(new Rect(x,y,w,34),"Practices, vows and commitments ▸")){religionDetail=true;faithsView=false;detailsScroll=Vector2.zero;GUIUtility.ExitGUI();}y+=48;
  CourtHeading(new Rect(x,y,w,22),"Chronicle of beliefs");y+=28;var text=new GUIStyle(courtText){fontSize=13,wordWrap=true,alignment=TextAnchor.UpperLeft};bool any=false;
  foreach(var line in world.wayChronicle){float h=text.CalcHeight(new GUIContent(line),w)+4;if(y+h>a.yMax-20)break;GUI.Label(new Rect(x,y,w,h),line,text);y+=h;any=true;}
  if(!any)WayLabel(new Rect(x,y,w,22),"Nothing has been written yet.",courtItalic,13);}
}
}
