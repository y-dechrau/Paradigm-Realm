using System;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Owner order, 22 Dec 2026: the world editor (edit the map, see every world) is reached from the game menu under "Dev", behind a
// password. Only the password's SHA-256 is kept here, because this source is public. Asked once a session; Ctrl+W asks for it too.
public partial class RealmGame {
 bool devScreen,devUnlocked,devAskInShots;string devTyped="",devSay="";
 const string DevHash="c0131695a0082774c4f5bb881625b3f8bf274e285bccbc10f8dd267f2e61e43d";
 static bool DevWord(string typed){using(var sha=System.Security.Cryptography.SHA256.Create()){var sb=new StringBuilder();foreach(byte b in sha.ComputeHash(Encoding.UTF8.GetBytes(typed??"")))sb.Append(b.ToString("x2"));return sb.ToString()==DevHash;}}
 void OpenDevScreen(){pauseMenu=true;devScreen=true;devTyped="";devSay="";}
 void DevTry(){if(DevWord(devTyped)){devUnlocked=true;devSay="";}else devSay="That is not the password.";devTyped="";}
 string DevEditorReason(){return world==null?"Start or load a game first.":world.result!=""?"This game has ended; the editor works in a game still being played.":turnRunning?"Wait for the turn to finish.":"";}
 void DrawDevScreen(){
  GUI.Box(new Rect(400,230,480,260),"");GUILayout.BeginArea(new Rect(430,250,420,220));GUILayout.Label("Dev",heading);
  if(!devUnlocked&&(!devRun||devAskInShots)){
   GUILayout.Label("Development tools. Enter the password.",body);
   var e=Event.current;bool enter=e.type==EventType.KeyDown&&(e.keyCode==KeyCode.Return||e.keyCode==KeyCode.KeypadEnter);
   GUI.SetNextControlName("devPass");devTyped=GUILayout.PasswordField(devTyped??"",'*',32,GUILayout.Height(34));if(GUI.GetNameOfFocusedControl()=="")GUI.FocusControl("devPass");
   if(enter){DevTry();e.Use();}
   if(Button("Unlock"))DevTry();
   if(devSay!="")GUILayout.Label(devSay,body);
   if(Button("Back")){devScreen=false;GUI.FocusControl(null);}
   GUILayout.EndArea();return;}
  string why=DevEditorReason();
  GUILayout.Label("World editor: change land, units, towns and peoples, and see the whole of every world. The game stands still while it is open. Ctrl+W or Esc closes it.",body);
  GUI.enabled=why=="";if(Button(editorOn?"Close the world editor":"Open the world editor")){devScreen=false;pauseMenu=false;cityScreen=false;researchScreen=false;detailsScreen="";/* the editor is drawn on the map only (ChatGPT review) */GUI.FocusControl(null);ToggleEditor();GUIUtility.ExitGUI();}GUI.enabled=true;
  if(why!="")GUILayout.Label(why,body);
  if(Button("Back")){devScreen=false;GUI.FocusControl(null);}
  GUILayout.EndArea();}
 // "-hudShot <folder> -devMenuOnly": the game menu with its Dev entry, the password page, a wrong and the right password.
 System.Collections.IEnumerator DevMenuShots(string folder){
  System.IO.Directory.CreateDirectory(folder);seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  cityScreen=false;detailsScreen="";selected=-1;devAskInShots=true;pauseMenu=true;yield return Frames(10);yield return Shot(folder,"dev-1-game-menu.bmp",5);
  OpenDevScreen();yield return Frames(10);Probe("Dev asks for the password first",devScreen&&!devUnlocked);yield return Shot(folder,"dev-2-password.bmp",5);
  devTyped="arthur";DevTry();yield return Frames(5);Probe("a wrong password is refused",!devUnlocked&&devSay!="");yield return Shot(folder,"dev-3-wrong.bmp",5);
  devUnlocked=true;/* the password itself is never written in this public source; typed for real when this was built */yield return Frames(5);yield return Shot(folder,"dev-4-open.bmp",5);
  devScreen=false;pauseMenu=false;ToggleEditor();yield return Frames(20);Probe("the Dev page opens the world editor",editorOn);yield return Shot(folder,"dev-5-editor.bmp",10);
  CloseEditor();Application.Quit();}
}
}
