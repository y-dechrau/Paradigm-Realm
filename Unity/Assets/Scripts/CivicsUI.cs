using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The Civics tab (owner request, 6 Nov 2026): the state of your civilisation on one page. The ranked table follows the
// Demographics screens of the Civilization series, measured only against the home civilisations you have met; the rest is what
// you need to run the empire: where the money goes, what the army costs, and the state of society.
public partial class RealmGame {
 static readonly string[] CivicsRows={"Population","Cities","Land (tiles)","Literacy","Approval","Life expectancy","Trade (GNP)","Goods (shields)","Crop yield (food)","Science","Soldiers","Army strength","Living in cities"};
 List<CivicStats> civicsRivals;CivicStats civicsMine;int civicsTurn=-1;float civicsAt;
 void RefreshCivics(){
  if(civicsMine!=null&&civicsTurn==world.turn&&Time.realtimeSinceStartup-civicsAt<1f)return;civicsTurn=world.turn;civicsAt=Time.realtimeSinceStartup;civicsMine=world.StatsFor(0);
  civicsRivals=Enumerable.Range(1,world.civCount-1).Where(o=>!world.IsNativeNation(o)&&world.met[o]&&world.cities.Any(c=>c.owner==o)).Select(world.StatsFor).ToList();
 }
 static long CivicValue(CivicStats s,int row){switch(row){case 0:return s.population;case 1:return s.cities;case 2:return s.land;case 3:return s.literacy;case 4:return s.approval;case 5:return s.lifeExpectancy;case 6:return s.gnp;case 7:return s.goods;case 8:return s.crops;case 9:return s.science;case 10:return s.soldiers;case 11:return s.strength;default:return s.urbanShare;}}
 static string CivicText(int row,long v){return row==0?v.ToString("N0"):row==3||row==4||row==12?v+"%":row==5?v+" years":v.ToString("N0");}
 // The page itself is now State of the Realm (RealmStateUI.cs, owner brief 12 Dec 2026); the figures above are still its source.
 // ---------- the Cities screen: what every city is making, and changing it from here (owner request, 6 Nov 2026) ----------
 int citiesPick=-1;bool citiesPickBuilding;
 // The table itself is now the Imperial City Ledger (CityLedgerUI.cs, owner brief 12 Dec 2026); it keeps these two fields.
 // ---------- the first sight of a sealed gateway (owner request, 6 Nov 2026) ----------
 Tile gateScene;float gateSceneStart;int gateSceneZoom;Texture2D gateScenePicture;
 // First sight of a sealed gateway is first sight of a landmark (owner decision, 6 Dec 2026): the scouts describe what its design's
 // picture shows and name the place (GateLandmarks.cs); what it is stays theirs to learn by reading its seal.
 GUIStyle gateRecord;
 void StartGateScene(Tile gate){gateScene=gate;gateScenePicture=null;gateSceneStart=Time.realtimeSinceStartup;gateSceneZoom=isoWidth;viewRealm=0;if(diamondView)isoWidth=128;FocusTile(gate.x,gate.y);ResetMapGesture();if(!world.GateOpen(gate)){string found="The "+world.LandmarkName(gate)+" has been found and marked on your map.";world.Note(found);status=found;}}
 string OpenGateTale(Tile gate){var twin=world.GateTwin(gate);int r=gate.realm>0?0:twin!=null?twin.realm:1;return "The seal has broken. The "+world.LandmarkName(gate)+" stands open, and its light spills across the land.\n\nThrough it lies "+(r==0?"your own world":"the "+World.RealmNames[r])+". Whatever was shut away is shut away no longer.\n\nYour people may pass, and so may anything on the other side.";}
 void DrawGateScene(){
  GUI.enabled=true;ChronicleStyles();float t=Time.realtimeSinceStartup-gateSceneStart,show=Mathf.Clamp01(t/1.2f),bar=120*show;
  var all=FullCanvas;Fill(all,new Color(0,0,0,.94f*show));Fill(new Rect(all.x,0,all.width,bar),Color.black);Fill(new Rect(all.x,800-bar,all.width,bar),Color.black);
  // The gateway's own sealed picture (or, once open, the owner's painting of it); the drawn door when the art is missing.
  if(gateScenePicture==null){bool open=world.GateOpen(gateScene);var painted=GatePanelArt(gateScene,open);if(painted!=null)gateScenePicture=OrganicPicture(painted);else{gateScenePicture=SoftTexture(PixelArt.Scale2x(PixelArt.GatewaySprite(PixelArt.SealedGate)));themeTextures.Add(gateScenePicture);}}
  float breath=1+.015f*Mathf.Sin(t*1.2f),size=(300+Mathf.Min(t,10)*6)*breath;var old=GUI.color;GUI.color=new Color(1,1,1,Mathf.Clamp01((t-.3f)/1.2f));var at=new Rect(330-size/2,410-size/2,size,size);
  GUI.color=new Color(1f,.8f,.3f,.12f*Mathf.Clamp01(t/1.5f)*(1+.4f*Mathf.Sin(t*1.8f)));GUI.DrawTexture(new Rect(at.x-30,at.y-30,at.width+60,at.height+60),gateScenePicture,ScaleMode.ScaleToFit,true);GUI.color=new Color(1,1,1,Mathf.Clamp01((t-.3f)/1.2f));GUI.DrawTexture(at,gateScenePicture,ScaleMode.ScaleToFit,true);if(world.GateOpen(gateScene))DrawPanelLiquid(gateScene,at);
  GUI.color=new Color(1,1,1,Mathf.Clamp01((t-.8f)/1f));GUI.Label(new Rect(560,150,660,60),world.LandmarkTitle(0,gateScene),chronicleTitle);
  GUI.color=new Color(1,1,1,Mathf.Clamp01((t-1.8f)/1.5f));GUI.Label(new Rect(560,216,660,320),world.GateOpen(gateScene)?OpenGateTale(gateScene):world.LandmarkDiscovery(gateScene),chronicleText);
  GUI.color=new Color(1,1,1,Mathf.Clamp01((t-3.5f)/1f));if(gateRecord==null){gateRecord=new GUIStyle(hudLabel){fontSize=18,wordWrap=true,fontStyle=FontStyle.Normal};var serif=Resources.Load<Font>("Fonts/EBGaramond-Regular");if(serif!=null)gateRecord.font=serif;gateRecord.normal.textColor=new Color(.86f,.78f,.58f);}
  GUI.Label(new Rect(560,540,660,46),world.GateOpen(gateScene)?"Where it leads is recorded in the Book of Legends.":"The "+world.LandmarkName(gateScene)+" has been marked on your map and recorded in the Book of Legends.",gateRecord);GUI.color=old;
  if(t>1f&&GUI.Button(new Rect(560,590,240,40),"Continue",button)){gateScene=null;gateScenePicture=null;isoWidth=gateSceneZoom;GUIUtility.ExitGUI();}
 }
 // Progress bars carry a pattern of the age you are in (owner request, 6 Nov 2026).
 readonly Texture2D[] eraHatches=new Texture2D[TechnologyCatalog.EraCount];
 void EraBar(Rect r,float fraction){
  Fill(r,UiTrough);int era=Mathf.Clamp(world.Era(0),0,eraHatches.Length-1);
  if(eraHatches[era]==null){var tex=PixelTexture(PixelArt.EraHatch(era));tex.wrapMode=TextureWrapMode.Repeat;tex.filterMode=FilterMode.Point;themeTextures.Add(tex);eraHatches[era]=tex;}
  float w=r.width*Mathf.Clamp01(fraction);if(w<=0)return;
  GUI.DrawTextureWithTexCoords(new Rect(r.x,r.y,w,r.height),eraHatches[era],new Rect(0,0,w/16f,r.height/16f));
 }
}
}
