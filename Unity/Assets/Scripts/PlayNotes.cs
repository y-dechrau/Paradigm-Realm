using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// Owner reports, 7 Dec 2026.
public partial class World {
 // The city project that reads a gateway's seal is only ever offered for a place its people cannot yet explain, so it is named
 // after the landmark ("Study the Broken Ring"), never as a gateway.
 public string BuildNameFor(City c,int b){if(c==null)return BuildName(b);if(b==InvestigateProject){var g=GateToInvestigate(c);return g!=null?"Study the "+LandmarkName(g):BuildName(b);}return BuildNameFor(c.owner,b);}
 // How the study is done, from what this people knows today. It never names a technology they have not learned.
 public string StudyMethodLine(int owner){int m=InvestigationMethod(owner);return m==0?"Done by watching and trial.":"Done by "+GateMethod.Names[m].ToLower()+", which is quicker than watching alone.";}
}
public partial class RealmGame {
 // The note under a city's plate on the map: every line under way with its turns, as the city screen counts them.
 string PlateTurnsLine(City c){
  var parts=new List<string>();
  if(c.build>=0){var t=world.LineTurns(c,false);parts.Add(world.BuildNameFor(c,c.build)+": "+TurnCount(t.Count>0?t[0]:1));}
  if(c.buildingProject>=0){var t=world.LineTurns(c,true);parts.Add(world.BuildNameFor(c,c.buildingProject)+": "+TurnCount(t.Count>0?t[0]:1));}
  return parts.Count==0?"Nothing in production":string.Join("   •   ",parts.ToArray());}
 // The discovery picture without its square edge (owner report, 7 Dec 2026): a copy whose outline wanders in and out like
 // the edge of a clearing and fades to nothing, in ragged blocks so it still reads as pixel art. The middle, where the
 // landmark stands, is untouched. Made once per picture.
 readonly Dictionary<Texture2D,Texture2D> organicPictures=new Dictionary<Texture2D,Texture2D>();
 internal Texture2D OrganicPicture(Texture2D src){
  if(src==null)return null;Texture2D made;if(organicPictures.TryGetValue(src,out made)&&made!=null)return made;
  int w=src.width,h=src.height;var rt=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);Graphics.Blit(src,rt);var before=RenderTexture.active;RenderTexture.active=rt;
  made=new Texture2D(w,h,TextureFormat.RGBA32,false);made.ReadPixels(new Rect(0,0,w,h),0,0);RenderTexture.active=before;RenderTexture.ReleaseTemporary(rt);
  var px=made.GetPixels32();int seed=0;foreach(char ch in src.name)seed=seed*31+ch;float p1=(seed&255)*.0246f,p2=((seed>>8)&255)*.0246f,p3=((seed>>16)&255)*.0246f;int block=Mathf.Max(2,w/126);
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   int bx=x/block,by=y/block;float fx=(bx*block+block*.5f)/w*2-1,fy=(by*block+block*.5f)/h*2-1;float r=Mathf.Sqrt(fx*fx+fy*fy),a=Mathf.Atan2(fy,fx);
   float edge=.9f+.06f*Mathf.Sin(3*a+p1)+.04f*Mathf.Sin(5*a+p2)+.025f*Mathf.Sin(11*a+p3);
   uint n=(uint)(bx*73856093)^(uint)(by*19349663)^(uint)seed;n^=n>>13;n*=1274126177u;n^=n>>16;float grain=((n&1023)/1023f-.5f)*.07f;
   float keep=Mathf.Clamp01((edge+grain-r)/.11f);keep=keep*keep*(3-2*keep);
   var c=px[y*w+x];c.a=(byte)(c.a*keep);px[y*w+x]=c;}
  made.SetPixels32(px);made.Apply(false);made.filterMode=FilterMode.Bilinear;made.wrapMode=TextureWrapMode.Clamp;made.name=src.name+"-organic";organicPictures[src]=made;themeTextures.Add(made);return made;}
 static string TurnCount(int n){n=Math.Max(1,n);return n==1?"1 turn":n+" turns";}
}
}
