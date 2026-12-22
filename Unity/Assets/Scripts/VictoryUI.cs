using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm
{
    public partial class RealmGame
    {
        // One screen, a bar for each way of winning: how close each is.
        void DrawVictoryStatus()
        {
            float[] progress;var lines=world.VictoryText(out progress);
            bool faithOff=lines.Length==3&&world.religiousVictory==World.FaithOff;
            if(world.PlayedOn)GUILayout.Label("Decided on turn "+world.outcomeTurn+": "+world.outcome+" You chose to play on, so no victory ends this game now.",body);
            GUILayout.Label(world.result==""?(lines.Length==3&&!faithOff?"Three":"Two")+" ways to win. Whichever bar fills first ends the game."+(faithOff?" A religious victory is switched off for this game.":""):world.result,heading);
            var colours=new[]{new Color(.9f,.45f,.35f),new Color(.45f,.7f,.95f),new Color(.95f,.8f,.4f)};
            string[] names={"Conquest","Transcendence","Religion"};
            for(int i=0;i<lines.Length;i++)
            {
                GUILayout.Space(12);GUILayout.Label(names[i],heading);
                var r=GUILayoutUtility.GetRect(900,26);
                Fill(r,UiTrough);Fill(new Rect(r.x+2,r.y+2,(r.width-4)*Mathf.Clamp01(progress[i]),r.height-4),colours[i]);
                GUI.Label(r,Mathf.RoundToInt(progress[i]*100)+"%",small);
                GUILayout.Label(lines[i],body);
            }
            DrawMasteryStatus();
        }
    }
}
