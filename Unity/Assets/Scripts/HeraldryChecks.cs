using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Checks for Heraldry.cs: an older flag is drawn exactly as before, is kept as the ten older numbers while they can hold
// it, and becomes layers only when it needs them; layers survive saving; an older save loads unchanged.
public static class HeraldryChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Heraldry: "+what);}
 static int Differing(uint[] a,uint[] b){int n=0;for(int i=0;i<a.Length;i++)if(a[i]!=b[i])n++;return n;}
 // A made-up painted charge (a ring with a bar), so the charge path is checked without any picture file.
 static Heraldry.Art TestArt(int w,int h){var a=new Heraldry.Art{w=w,h=h,px=new uint[w*h]};for(int y=0;y<h;y++)for(int x=0;x<w;x++){double dx=(x+.5-w/2.0)/(w/2.0),dy=(y+.5-h/2.0)/(h/2.0),r=Math.Sqrt(dx*dx+dy*dy);bool on=r<.95&&r>.55||Math.Abs(dy)<.12&&Math.Abs(dx)<.9;int lum=60+(x*7+y*13)%190;a.px[y*w+x]=on?PixelArt.Rgb(lum,lum,lum):0u;}return a;}
 // The older game's own way of turning a charge picture into a mask (RealmGame.ChargeMask), repeated here to compare against.
 static void OldMask(Heraldry.Art art,int size,int pos,out bool[] mask,out float[] shade){
  int W=FlagArt.W,H=FlagArt.H;double cx,cy,k;FlagArt.EmblemBox(size,pos,out cx,out cy,out k);double box=22*k;float aspect=art.w/(float)Mathf.Max(1,art.h);double bw=aspect>=1?box:box*aspect,bh=aspect>=1?box/aspect:box;mask=new bool[W*H];shade=new float[W*H];
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){double u=(x+.5-(cx-bw/2))/bw,v=(y+.5-(cy-bh/2))/bh;if(u<0||v<0||u>=1||v>=1)continue;int sx=Mathf.Clamp((int)(u*art.w),0,art.w-1),sy=Mathf.Clamp((int)(v*art.h),0,art.h-1);uint p=art.px[sy*art.w+sx];
   if((p>>24)<128)continue;float lum=(((p>>16)&255)+((p>>8)&255)+(p&255))/765f;mask[y*W+x]=true;shade[y*W+x]=Mathf.Lerp(.62f,1.05f,lum);}
 }
 public static void Run(){
  // 1. Every older emblem, size, place and outline is drawn by the new code exactly as by the old.
  int drawn=0,wrong=0;
  foreach(int pattern in new[]{0,5,17,23})for(int emblem=0;emblem<FlagArt.Emblems.Length;emblem++)for(int size=0;size<3;size++)for(int pos=0;pos<4;pos++)for(int outline=0;outline<2;outline++){
   int a=(pattern*3+emblem)%32,b=(a+9)%32,c=(a+17)%32,ink=(emblem*5+3)%32;var old=FlagArt.Draw(pattern,a,b,c,emblem,ink,size,pos,outline);var now=Heraldry.Draw(Heraldry.FromLegacy(pattern,a,b,c,emblem,ink,size,pos,0,outline),FlagArt.W,FlagArt.H,null);
   drawn++;if(Differing(old.p,now.p)>0)wrong++;}
  Check(wrong==0,wrong+" of "+drawn+" older flags are drawn differently as a layer");
  // 2. The same for painted charges, wide and tall.
  foreach(var art in new[]{TestArt(40,48),TestArt(64,40),TestArt(128,128),TestArt(42,84),TestArt(106,128),TestArt(97,31)})for(int size=0;size<3;size++)for(int pos=0;pos<4;pos++)for(int outline=0;outline<2;outline++){
   bool[] mask;float[] shade;OldMask(art,size,pos,out mask,out shade);var old=FlagArt.Draw(7,2,14,9,0,3,size,pos,outline,mask,shade);var now=Heraldry.Draw(Heraldry.FromLegacy(7,2,14,9,0,3,size,pos,5,outline),FlagArt.W,FlagArt.H,n=>n==5?art:null);
   Check(Differing(old.p,now.p)==0,"a painted charge (picture "+art.w+" x "+art.h+", size "+size+", place "+pos+", outline "+outline+") is drawn as before");}
  // 3. The ten older numbers and a one-layer design turn into each other without loss.
  for(int emblem=0;emblem<FlagArt.Emblems.Length;emblem++)for(int charge=0;charge<=FlagArt.ChargeCount;charge+=8)for(int size=0;size<3;size++)for(int pos=0;pos<4;pos++)for(int outline=0;outline<2;outline++){
   if(emblem>0&&charge>0)continue;var d=Heraldry.FromLegacy(3,1,2,4,emblem,7,size,pos,charge,outline);int e2,i2,s2,p2,c2,o2;bool ok=Heraldry.ToLegacy(d,out e2,out i2,out s2,out p2,out c2,out o2);
   if(emblem==0&&charge==0){Check(ok&&d.layers.Count==0&&e2==0&&c2==0,"a flag with no emblem has no layer");continue;}
   Check(ok&&e2==emblem&&c2==charge&&i2==7&&s2==size&&p2==pos&&o2==outline,"an older emblem survives the round trip");}
  // 4. A flag in a game: applying it unchanged alters nothing, and it stays in the older form.
  var w=World.New(9131,"Heraldry",0,1,1,0,1,2,2,hex:true,natives:false);w.EnsureFlags();var n0=w.nations[0];n0.flagPattern=4;n0.flagA=1;n0.flagB=14;n0.flagC=10;n0.flagEmblem=0;n0.flagCharge=3;n0.flagInk=3;n0.flagSize=2;n0.flagPos=1;n0.flagOutline=1;
  Func<Nation,string> ten=n=>n.flagPattern+","+n.flagA+","+n.flagB+","+n.flagC+","+n.flagEmblem+","+n.flagInk+","+n.flagSize+","+n.flagPos+","+n.flagCharge+","+n.flagOutline;
  string before=ten(n0);var same=w.FlagDesignOf(0);Check(same.layers.Count==1&&same.layers[0].symbol==Heraldry.ChargeBase+3,"the older charge is read as one layer");
  w.ApplyFlagDesign(0,same);Check(ten(n0)==before&&n0.flagLayers.Count==0&&n0.flagVersion==0,"applying a flag unchanged leaves its ten numbers as they were, with no layers");
  for(int o=1;o<w.nations.Length;o++){string was=ten(w.nations[o]);w.ApplyFlagDesign(o,w.FlagDesignOf(o));Check(ten(w.nations[o])==was&&w.nations[o].flagLayers.Count==0,"a rival's generated flag is untouched by a round trip");}
  // 5. A design that needs layers is kept as layers, stays valid and survives a save.
  var rich=w.FlagDesignOf(0);rich.pattern=9;rich.a=11;rich.b=3;rich.layers.Clear();
  rich.layers.Add(new FlagLayer{symbol=16,ink=31,scale=150});rich.layers.Add(new FlagLayer{symbol=10,ink=7,scale=80,y=540});rich.layers.Add(new FlagLayer{symbol=5,ink=3,scale=45,y=210,rot=0});
  rich.layers.Add(new FlagLayer{symbol=1,ink=3,scale=40,x=170,rot=20,outline=2,outlineInk=15});rich.layers.Add(new FlagLayer{symbol=1,ink=3,scale=40,x=830,rot=340,flipX=true,outline=2,outlineInk=15});
  w.ApplyFlagDesign(0,rich);Check(n0.flagLayers.Count==5&&n0.flagVersion==Heraldry.Version,"a five-layer flag is kept as five layers");
  Check(w.FlagDesignOf(0).Key()==Heraldry.Clean(rich).Key(),"and is read back as the same design");
  Check(n0.flagPattern==9&&n0.flagA==11&&n0.flagEmblem==0&&n0.flagCharge==0&&n0.flagSize==2&&n0.flagPos==0,"the ten older numbers hold the nearest older flag (its first layer)");
  Check(w.Valid(),"a world with a layered flag is valid: "+w.WhyInvalid());
  n0.flagLayers.Add(new FlagLayer{symbol=999});Check(!w.Valid(),"a layer with a symbol that does not exist makes the world invalid");n0.flagLayers.RemoveAt(n0.flagLayers.Count-1);Check(w.Valid(),"and taking it away makes it valid again");
  {var bare=w.FlagDesignOf(1);bare.layers.Clear();var n1=w.nations[1];n1.flagEmblem=0;n1.flagCharge=0;n1.flagSize=2;n1.flagPos=2;n1.flagOutline=1;int inkWas=n1.flagInk;w.ApplyFlagDesign(1,w.FlagDesignOf(1));
   Check(n1.flagSize==2&&n1.flagPos==2&&n1.flagOutline==1&&n1.flagInk==inkWas&&n1.flagLayers.Count==0,"a flag with no emblem keeps the size, place and outline it had put by");}
  string json=JsonUtility.ToJson(w);var back=SaveCompaction.FromSave(json);back.UpgradeSave();Check(back.Valid(),"a save with a layered flag loads and is valid");
  Check(back.FlagDesignOf(0).Key()==w.FlagDesignOf(0).Key(),"the layered flag survives saving and loading");
  // 6. A save from before layers existed: the same text with the new fields taken out.
  w.ApplyFlagDesign(0,same);string plain=JsonUtility.ToJson(w);Check(plain.Contains("\"flagLayers\":[]"),"an older-form flag is saved with no layers");
  string past=System.Text.RegularExpressions.Regex.Replace(plain,"\"flagLayers\":\\[\\],?","");past=System.Text.RegularExpressions.Regex.Replace(past,"\"flagVersion\":\\d+,?","").Replace(",}","}");Check(!past.Contains("flagLayers")&&!past.Contains("flagVersion"),"the older-save text was made");
  var older=SaveCompaction.FromSave(past);older.UpgradeSave();Check(older.Valid(),"a save from before layers loads and is valid: "+older.WhyInvalid());
  Check(ten(older.nations[0])==before&&(older.nations[0].flagLayers==null||older.nations[0].flagLayers.Count==0)&&older.FlagDesignOf(0).Key()==same.Key(),"and its flag is exactly the flag it had");
  // 7. Anything out of range is made safe; too many layers are cut to eight.
  var wild=new FlagDesign{pattern=99,a=-4,b=77,c=3};for(int i=0;i<12;i++)wild.layers.Add(new FlagLayer{symbol=i==0?999:1+i,ink=400,x=-50,y=5000,scale=9999,rot=-725,outline=9,outlineInk=-9});
  var safe=Heraldry.Clean(wild);Check(safe.layers.Count==Heraldry.MaxLayers&&Heraldry.LayersValid(safe.layers)&&safe.pattern==FlagArt.Patterns.Length-1&&safe.a==0,"a wild design is cleaned to a valid one of eight layers");
  Check(safe.layers[0].rot==355&&safe.layers[0].scale==Heraldry.MaxScale&&safe.layers[0].x==0&&safe.layers[0].y==1000,"each number is brought inside its range");
  Check(!Heraldry.LayersValid(wild.layers),"and the wild one is seen to be invalid");
  // 8. Hidden layers draw nothing; a half turn is the same as mirroring both ways; mirroring changes a lopsided symbol.
  var one=new FlagDesign{pattern=1,a=2,b=14,c=2};one.layers.Add(new FlagLayer{symbol=3,ink=15,scale=120});var none=new FlagDesign{pattern=1,a=2,b=14,c=2};
  var shown=Heraldry.Draw(one,96,64,null);one.layers[0].hidden=true;Check(Differing(Heraldry.Draw(one,96,64,null).p,Heraldry.Draw(none,96,64,null).p)==0,"a hidden layer draws nothing");one.layers[0].hidden=false;
  one.layers[0].flipX=true;var mirrored=Heraldry.Draw(one,96,64,null);Check(Differing(shown.p,mirrored.p)>20,"mirroring a crescent changes the picture");
  one.layers[0].flipY=true;var both=Heraldry.Draw(one,96,64,null);one.layers[0].flipX=one.layers[0].flipY=false;one.layers[0].rot=180;Check(Differing(both.p,Heraldry.Draw(one,96,64,null).p)<=6,"a half turn matches mirroring both ways");
  one.layers[0].rot=90;Check(Differing(shown.p,Heraldry.Draw(one,96,64,null).p)>20,"a quarter turn changes the picture");one.layers[0].rot=0;
  one.layers[0].outline=3;one.layers[0].outlineInk=0;var thick=Heraldry.Draw(one,96,64,null);one.layers[0].outline=1;Check(Differing(thick.p,Heraldry.Draw(one,96,64,null).p)>20,"a thicker outline covers more");one.layers[0].outline=0;
  // 9. Larger pictures are the same design: the field at the same places, and three times the size.
  var big=Heraldry.Draw(rich,288,192,null);Check(big.w==288&&big.h==192,"the large preview is 288 x 192");
  {var smallOne=Heraldry.Draw(rich,96,64,null);int far=0,seen=0;for(int y=4;y<60;y+=4)for(int x=4;x<92;x+=4){uint s=smallOne.Get(x,y),b=big.Get(x*3+1,y*3+1);seen++;int dr=Math.Abs((int)((s>>16)&255)-(int)((b>>16)&255)),dg=Math.Abs((int)((s>>8)&255)-(int)((b>>8)&255)),db=Math.Abs((int)(s&255)-(int)(b&255));if(dr+dg+db>60)far++;}
   Check(far<=seen/8,"the large and small pictures show the same flag ("+far+" of "+seen+" sample points differ)");}
  // 10. Advice is given for what is hard to read, and not otherwise.
  var hard=new FlagDesign{pattern=0,a=11,b=14,c=11};hard.layers.Add(new FlagLayer{symbol=1,ink=11});Check(Heraldry.Advice(hard).Any(t=>t.Contains("close in colour")),"a navy star on navy is remarked on");
  hard.layers[0].ink=3;Check(Heraldry.Advice(hard).Count==0,"a gold star on navy is not");hard.layers[0].scale=30;Check(Heraldry.Advice(hard).Any(t=>t.Contains("small")),"a tiny symbol is remarked on");
  hard.layers[0].scale=20;hard.layers[0].x=60;Check(!Heraldry.Advice(hard).Any(t=>t.Contains("edge")),"a small symbol near the edge, but inside it, is not said to be cut off");
  hard.layers[0].scale=300;hard.layers[0].x=500;Check(Heraldry.Advice(hard).Any(t=>t.Contains("edge")),"a symbol larger than the flag is said to be cut off");
  // 11. Chance: the same seed gives the same flag; what is kept is kept; the result is always valid.
  for(int seed=1;seed<=60;seed++){var r=Heraldry.Randomised(seed,rich,false,false,false);Check(Heraldry.LayersValid(r.layers)&&r.layers.Count>=1&&r.pattern>=0&&r.pattern<FlagArt.Patterns.Length,"a random flag is valid");
   Check(Heraldry.Randomised(seed,rich,false,false,false).Key()==r.Key(),"the same seed gives the same flag");
   var kc=Heraldry.Randomised(seed,rich,true,false,false);Check(kc.a==rich.a&&kc.b==rich.b&&kc.c==rich.c&&kc.layers.All(l=>l.ink==rich.layers[0].ink),"keeping colours keeps the field colours and the symbol colour");
   Check(Heraldry.Randomised(seed,rich,false,true,false).pattern==rich.pattern,"keeping the layout keeps it");
   var ks=Heraldry.Randomised(seed,rich,false,false,true);Check(ks.layers.Count==rich.layers.Count&&ks.layers.Select(l=>l.symbol+"."+l.x+"."+l.y+"."+l.scale+"."+l.rot).SequenceEqual(Heraldry.Clean(rich).layers.Select(l=>l.symbol+"."+l.x+"."+l.y+"."+l.scale+"."+l.rot)),"keeping symbols keeps each symbol and its placing");
   Check(Heraldry.Randomised(seed,rich,true,true,true).Key()==Heraldry.Clean(rich).Key(),"keeping everything changes nothing");}
  // 12. The library: every symbol has a name of its own and a shelf, every older layout a group; saved designs round-trip.
  var names=Heraldry.AllSymbols().Select(Heraldry.SymbolName).ToList();Check(names.Count==FlagArt.Emblems.Length-1+Heraldry.NewShapes.Length+FlagArt.ChargeCount&&names.Distinct().Count()==names.Count&&!names.Contains("None"),"every symbol has its own name ("+names.Count+")");
  foreach(int s in Heraldry.AllSymbols())Check(Enumerable.Range(1,Heraldry.Categories.Length-1).Any(c=>Heraldry.InCategory(s,c)),Heraldry.SymbolName(s)+" stands on a shelf");
  for(int c=1;c<Heraldry.Categories.Length;c++)Check(Heraldry.AllSymbols().Count(s=>Heraldry.InCategory(s,c))>=3,"the "+Heraldry.Categories[c]+" shelf has symbols on it");
  for(int p=0;p<FlagArt.Patterns.Length;p++)Check(Enumerable.Range(1,Heraldry.FieldGroups.Length-1).Any(g=>Heraldry.InFieldGroup(p,g)),"the layout "+FlagArt.Patterns[p]+" is in a group");
  for(int s=FlagArt.Emblems.Length;s<=Heraldry.ShapeCount;s++){int on=0;for(int y=-10;y<=10;y++)for(int x=-10;x<=10;x++)if(Heraldry.ShapeAt(s,x,y))on++;Check(on>30&&on<330,"the new shape "+Heraldry.SymbolName(s)+" draws something of a sensible size ("+on+")");}
  var book=new FlagPresetBook();book.presets.Add(new FlagPreset{name="Royal banner",design=Heraldry.Clean(rich)});var read=JsonUtility.FromJson<FlagPresetBook>(JsonUtility.ToJson(book));
  Check(read.presets.Count==1&&read.presets[0].name=="Royal banner"&&read.presets[0].design.Key()==Heraldry.Clean(rich).Key(),"a saved design is read back exactly");
  // 13. Cost: a full eight-layer flag at the large preview size, timed (reported, and held to a generous limit).
  var heavy=new FlagDesign{pattern=24,a=11,b=3,c=14};for(int i=0;i<8;i++)heavy.layers.Add(new FlagLayer{symbol=1+i*2,ink=(3+i*4)%32,x=150+i*100,y=300+(i%2)*400,scale=90,rot=i*40,outline=2});
  var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<5;i++)Heraldry.Draw(heavy,288,192,null);clock.Stop();long each=clock.ElapsedMilliseconds/5;Debug.Log("Heraldry: an eight-layer flag at 288 x 192 takes "+each+" ms to draw (it is drawn once per change and kept).");
  Check(each<400,"drawing the large preview is quick enough ("+each+" ms)");
 }
}
}
