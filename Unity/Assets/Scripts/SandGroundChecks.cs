using System;
using System.Linq;
namespace ParadigmRealm {
// The desert sand's own checks (SandGround.cs), run from ContentChecks.
public static class SandGroundChecks {
 public static void Run(Action<bool,string> check)
 {
  Func<int,int,SandGround.Site> at=(c,r)=>new SandGround.Site{col=c,row=r,width=40,scale=2};
  var a=SandGround.Paint(at(4,6));var b=SandGround.Paint(at(5,6));int w=SandGround.Wide(at(4,6)),h=SandGround.Tallness(at(4,6)),same=0,other=0;
  for(int y=0;y<h;y++)for(int x=128;x<w;x++){uint p=a[y*w+x],q=b[y*w+x-128];if(p==0||q==0)continue;if(p==q)same++;else other++;}
  check(same>60&&other==0,"desert sand runs on across a tile's edge without a seam ("+same+" pixels alike, "+other+" not)");
  // Grains are laid by the screen's pixel, so a few may differ; the swells and ripples may not.
  int apart=0;for(int r=0;r<6;r++){var west=SandGround.Paint(at(0,r));var east=SandGround.Paint(at(40,r));for(int i=0;i<west.Length;i++)if(west[i]!=east[i])apart++;}
  check(apart*40<a.Length*6,"and where a round world meets itself ("+apart+" of "+a.Length*6+" pixels differ)");
  var edge=at(4,6);edge.room=Enumerable.Repeat(99f,FarmFields.RW*FarmFields.RH).ToArray();edge.ends=new bool[6];edge.ends[0]=true;var cut=SandGround.Paint(edge);check(Enumerable.Range(h/2-12,24).All(y=>cut[y*w+w-5]>>24<90)&&cut[h/2*w+10]>>24==255,"the swells are gone at a side that faces other land, and only there");
  var shore=at(4,6);shore.room=new float[FarmFields.RW*FarmFields.RH];check(SandGround.Paint(shore).All(p=>p==0),"no sand is painted on water or other land");
  check(a.Count(p=>p>>24==255)>w*h/2,"a desert tile is covered with sand");
  // Where two lands meet (owner, 27 Dec 2026): both tiles draw one line, each land is whole up to it, and nothing is thinned out.
  int apart2=0,alike=0,thin=0,pairs=0;for(int one=0;one<=8;one++)for(int two=0;two<=8;two++)
  {
   if(one==two||two<one&&one-two>1)continue;pairs++;var left=at(4,6);left.kind=one;left.lands=new[]{two,two,one,one,one,two};var right=at(5,6);right.kind=two;right.lands=new[]{two,two,two,one,two,two};/* their common neighbours: NE of the left is NW of the right, SE is SW */
   var p1=SandGround.Paint(left);var p2=SandGround.Paint(right);for(int y=0;y<h;y++)for(int x=128;x<w;x++){uint p=p1[y*w+x],q=p2[y*w+x-128];if(p==0||q==0)continue;if(p==q)alike++;else apart2++;}thin+=p1.Concat(p2).Count(p=>p>>24!=0&&p>>24!=255);
  }
  check(apart2==0&&alike>pairs*40&&thin==0,"two lands meet along one line, whole up to it ("+pairs+" pairs, "+alike+" alike, "+apart2+" not, "+thin+" thinned)");
  // The same with any lands round a corner, some of them unknown, on a small round world, over its seam and at the map's top and bottom.
  {const int CW=8,CH=6;var land=new int[CW*CH];for(int k=0;k<land.Length;k++){land[k]=(int)(SandGround.Hash(k,7,31)*10)-1;if(land[k]>8)land[k]=8;}
   int[] step={2,1,-1,-2,-1,1},down={0,1,1,0,-1,-1};Func<int,int,int,int[]> beside=(c,r,k)=>{int y2=r+down[k];if(y2<0||y2>=CH)return null;int x2=(c*2+(r&1)+step[k]-(y2&1))/2;return new[]{(x2+CW)%CW,y2};};
   var tiles=new uint[CW*CH][];for(int r=0;r<CH;r++)for(int c=0;c<CW;c++){int own=land[r*CW+c];if(own<0)continue;var s2=new SandGround.Site{col=c,row=r,width=CW,scale=2,kind=own,lands=new int[6]};for(int k=0;k<6;k++){var n=beside(c,r,k);s2.lands[k]=n==null?-1:land[n[1]*CW+n[0]];}tiles[r*CW+c]=SandGround.Paint(s2);}
   int good=0,bad=0;for(int r=0;r<CH;r++)for(int c=0;c<CW;c++)for(int k=0;k<3;k++){var n=beside(c,r,k);if(n==null)continue;var p=tiles[r*CW+c];var q=tiles[n[1]*CW+n[0]];if(p==null||q==null)continue;int mx=step[k]*64,my=down[k]*60;for(int y=0;y<h;y++)for(int x=0;x<w;x++){int x2=x-mx,y2=y-my;if(x2<0||y2<0||x2>=w||y2>=h||p[y*w+x]==0||q[y2*w+x2]==0)continue;if(p[y*w+x]==q[y2*w+x2])good++;else bad++;}}
   check(bad==0&&good>3000,"so do lands round a corner, beside unknown land and over the world's seam ("+good+" alike, "+bad+" not)");}
  // No chequer: hardly a pixel of sand or dust differs from all four beside it.
  foreach(int kind in new[]{0,5}){var s1=at(4,6);s1.kind=kind;var dust=SandGround.Paint(s1);int lone=0,seen=0;for(int y=4;y<h-4;y+=1)for(int x=4;x<w-4;x++){uint p=dust[y*w+x];if(p>>24!=255||kind==5&&(p&0xffffff)!=0xccb87a&&(p&0xffffff)!=0xd6c386)continue;seen++;if(dust[y*w+x-1]!=p&&dust[y*w+x+1]!=p&&dust[(y-1)*w+x]!=p&&dust[(y+1)*w+x]!=p)lone++;}check(lone*200<=seen,"no tiny squares in "+(kind==0?"sand":"the steppe's dust")+" ("+lone+" lone pixels of "+seen+")");}
 }
}
}
