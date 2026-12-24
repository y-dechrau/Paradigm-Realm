using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // Dunes keep to their own ground (owner, 24 Dec 2026: "the dunes over run into the sea and overlap each other"). A tile of
 // the sand sea had two dune pictures up to 44 design pixels wide, laid over each other and over the next tile's, and only the
 // middle of each was held back from a watery side, so half a dune lay on the water.
 //  - No overlap: the tiles' middles lie 64 apart along a row and 30 from row to row, so the boxes 64 x 30 round them cover the
 //    map like bricks. A dune's whole picture stays inside its tile's box (DuneSide, DuneHigh); where a tile has two, the box is
 //    shared out between them, a broad part and a narrow one. So no dune can touch another, on its own tile or the next.
 //  - The shore: where the tile has water beside it, the painted sea itself is asked (SeaGround.IsSea, as Shoreline.cs does),
 //    never the tile's edge. A dune that would lie on water is moved inside its part of the box, then drawn smaller, and left
 //    out if nothing fits. The other desert pieces (mesas, stones, scrub) are left out where they would stand on water.
 // Worked out once for a tile and kept until what the player knows round it changes. Drawing only.
 const float DuneSide=31f,DuneHigh=14f,DuneTall=25f,DuneSink=.02f;
 internal int duneShoreMoves,duneShoreDrops;internal bool lookAllDunes;
 // The sea over a tile's box, asked every second design pixel and kept as running sums, so "is any of this water" is four reads.
 sealed class ShoreMask
 {
  public const int NX=37,NY=21;public const float X0=-36,Y0=-20,Step=2;public long known;public bool any;readonly int[] sum=new int[(NX+1)*(NY+1)];
  public ShoreMask(SeaGround.Site s){for(int j=0;j<NY;j++){int row=0;for(int i=0;i<NX;i++){if(SeaGround.IsSea(s,X0+i*Step,Y0+j*Step)){row++;any=true;}sum[(j+1)*(NX+1)+i+1]=sum[j*(NX+1)+i+1]+row;}}}
  // Whether any asked place in the box x0..x1, y0..y1 (design pixels from the tile's middle) is water. Beyond the mask counts as land.
  public bool Wet(float x0,float y0,float x1,float y1)
  {
   if(!any)return false;int a=Mathf.Max(0,Mathf.CeilToInt((x0-X0)/Step)),b=Mathf.Min(NX-1,Mathf.FloorToInt((x1-X0)/Step)),c=Mathf.Max(0,Mathf.CeilToInt((y0-Y0)/Step)),d=Mathf.Min(NY-1,Mathf.FloorToInt((y1-Y0)/Step));
   if(a>b||c>d)return false;return sum[(d+1)*(NX+1)+b+1]-sum[c*(NX+1)+b+1]-sum[(d+1)*(NX+1)+a]+sum[c*(NX+1)+a]>0;
  }
 }
 readonly Dictionary<int,ShoreMask> shoreMasks=new Dictionary<int,ShoreMask>();World shoreMasksWorld;
 // The painted sea round a tile, or null where the player knows no water beside it.
 ShoreMask ShoreMaskOf(Tile t)
 {
  if(shoreMasksWorld!=world){shoreMasks.Clear();duneSpots.Clear();shoreMasksWorld=world;}
  int cell=t.y*world.Width+t.x;SeaShown e;if(!seas.TryGetValue(cell,out e)||e.land==null)return null;
  ShoreMask m;if(shoreMasks.TryGetValue(cell,out m)&&m.known==e.known)return m;
  if(shoreMasks.Count>500)shoreMasks.Clear();
  m=new ShoreMask(new SeaGround.Site{col=t.x,row=t.y,width=world.Sphere?world.Width:0,land=e.land,scale=1}){known=e.known};shoreMasks[cell]=m;return m;
 }
 // A picture w wide and h high with its foot at (x, feet): the part that must lie on land. The upper corners of a dune
 // picture are empty, so the crest is asked a little narrower; two pixels of beach are kept below it.
 static bool DuneWet(ShoreMask m,float x,float feet,float w,float h){return m.Wet(x-w*.46f,feet-h*.5f,x+w*.46f,feet+h*DuneSink+2)||m.Wet(x-w*.3f,feet-h*.92f,x+w*.3f,feet-h*.5f);}
 sealed class DuneSpot{public long key;public int count;public readonly int[] art=new int[2];public readonly float[] x=new float[2],feet=new float[2],w=new float[2];}
 readonly Dictionary<int,DuneSpot> duneSpots=new Dictionary<int,DuneSpot>();
 void LookDunes(Tile t,float sx,float gy,float s)
 {
  var mask=ShoreMaskOf(t);bool pair=s>=.75f&&LookHash(t.x,t.y,33)%5<3;int cell=t.y*world.Width+t.x;
  long key=((mask==null?0:mask.known)*31+PixelArt.Skin)*8+(pair?4:0)+(t.road?2:0)+1;
  DuneSpot d;if(!duneSpots.TryGetValue(cell,out d)||d.key!=key){if(duneSpots.Count>3000)duneSpots.Clear();d=DuneLay(t,mask,pair);d.key=key;duneSpots[cell]=d;}
  // The dunes have their places already: LookPut's rule for a watery side would push them out of their boxes again.
  lookWet=0;for(int n=0;n<d.count;n++)LookPut(LookArt("dune-"+d.art[n]),sx+d.x[n]*s,gy+d.feet[n]*s,d.w[n]*s,DuneSink);
 }
 DuneSpot DuneLay(Tile t,ShoreMask mask,bool pair)
 {
  var d=new DuneSpot();bool broadLeft=(LookHash(t.x,t.y,34)&1)==0;const float broad=37,narrow=2*DuneSide-broad;
  for(int n=0;n<(pair?2:1);n++)
  {
   if(pair&&n==1&&t.road)continue;int hh=LookHash(t.x,t.y,31+n),art=(hh>>5)%6;var tex=LookArt("dune-"+art);if(tex==null)continue;float a=tex.height/(float)Mathf.Max(1,tex.width);
   // The dune's part of the box, and the width it would like there.
   float x0=-DuneSide,x1=DuneSide,want=46+hh%7;
   if(pair){if(n==0){want=33+hh%5;x0=broadLeft?-DuneSide:-DuneSide+narrow;x1=x0+broad;}else{want=20+hh%5;x0=broadLeft?-DuneSide+broad:-DuneSide;x1=x0+narrow;}}
   float w=Mathf.Min(want,Mathf.Min(x1-x0,DuneTall/a)),px=((hh>>9)%16)/15f,py=((hh>>13)%16)/15f;
   float x=0,feet=0;bool placed=false;
   foreach(float scale in new[]{1f,.82f,.66f,.52f})
   {
    float ww=w*scale,h=ww*a;if(ww<17)break;
    float xa=x0+ww/2,xb=x1-ww/2,fa=-DuneHigh+h*(1-DuneSink),fb=DuneHigh-h*DuneSink,wantX=Mathf.Lerp(xa,xb,px),wantF=Mathf.Lerp(fa,fb,py);
    if(mask==null||!DuneWet(mask,wantX,wantF,ww,h)){x=wantX;feet=wantF;w=ww;placed=true;break;}
    float best=1e9f;
    for(float f=fa;f<=fb+.01f;f+=2)for(float c=xa;c<=xb+.01f;c+=2){if(DuneWet(mask,c,f,ww,h))continue;float far=(c-wantX)*(c-wantX)+(f-wantF)*(f-wantF)*4;if(far<best){best=far;x=c;feet=f;}}
    if(best<1e9f){w=ww;placed=true;duneShoreMoves++;break;}
   }
   if(!placed){duneShoreDrops++;continue;}
   d.art[d.count]=art;d.x[d.count]=x;d.feet[d.count]=feet;d.w[d.count]=w;d.count++;
  }
  return d;
 }
}}
