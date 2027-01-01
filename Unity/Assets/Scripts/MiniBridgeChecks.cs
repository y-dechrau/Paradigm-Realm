using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// Checks of the mini-map's narrow land (owner, 1 Jan 2027: a land bridge one tile wide was not shown): land that touches on the map is one
// piece in the picture at every size, and land that does not touch is not joined.
public static class MiniBridgeChecks {
 public static void Run(Action<bool,string> check){
  const int W=24,H=24;
  foreach(float scale in new[]{3f,5f,9f,17f}){
   Func<bool,int> pieces=gap=>{
    var g=new MiniPainter.Ground{W=W,H=H,rows=true,share=.5f,key=new int[W*H],ink=new Color32[W*H],land=new bool[W*H],unknown=new Color32(0,0,0,255),border=new Color[0]};for(int i=0;i<g.key.Length;i++)g.key[i]=1;
    // Two lands of sixteen tiles, and between them a way one tile wide: along a row, then slanting down.
    Action<int,int> dry=(x,y)=>{g.key[y*W+x]=2;g.land[y*W+x]=true;};for(int y=3;y<7;y++)for(int x=2;x<6;x++)dry(x,y);for(int y=14;y<18;y++)for(int x=14;x<18;x++)dry(x,y);
    int cx=6,cy=5;for(;cx<11;cx++)if(!gap||cx!=8)dry(cx,cy);cx=10;while(cy<15){if((cy&1)!=0)cx++;cy++;dry(Math.Min(cx,17),cy);}
    int tw=(int)(W*scale),th=(int)(H*scale*.5f);int[] kinds;MiniPainter.Picture(g,tw,th,scale,scale*.5f,0,0,false,out kinds);
    var seen=new bool[kinds.Length];int n=0;var open=new Stack<int>();for(int i=0;i<kinds.Length;i++){if(seen[i]||kinds[i]!=2)continue;n++;seen[i]=true;open.Push(i);
     while(open.Count>0){int at=open.Pop(),x=at%tw,y=at/tw;foreach(int to in new[]{x>0?at-1:-1,x<tw-1?at+1:-1,y>0?at-tw:-1,y<th-1?at+tw:-1})if(to>=0&&!seen[to]&&kinds[to]==2){seen[to]=true;open.Push(to);}}}
    return n;};
   int whole=pieces(false),cut=pieces(true);check(whole==1,"mini-map: a land bridge one tile wide is whole at "+scale+" pixels a tile ("+whole+" pieces)");check(cut==2,"mini-map: and water across it parts it ("+cut+" pieces)");}
 }
}
}
