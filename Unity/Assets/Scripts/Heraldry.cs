using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Layered heraldry (owner brief, 12 Dec 2026, section 8): a flag is its field (layout and three colours, as before) and up
// to eight emblem layers, each a symbol with its own colour, place, size, turn, mirroring and outline.
// Nothing older is lost. The ten numbers a Nation has always kept (flagPattern ... flagOutline) stay, and a flag that
// those numbers can hold exactly is still saved as those numbers alone (Nation.flagLayers empty), so it is drawn by the
// old code, pixel for pixel. Only a design that needs more is saved as layers (Nation.flagLayers, flagVersion), and then
// the ten numbers hold the nearest older flag so anything that still reads them stays valid.
// Whole numbers throughout (place in thousandths of the flag, size in percent, turn in degrees): one older emblem turned
// into a layer (FromLegacy) is drawn by Heraldry.Draw exactly as FlagArt.Draw drew it; HeraldryChecks holds that.
[Serializable] public class FlagLayer {
 // symbol: 1-15 the older drawn shapes (FlagArt.Emblems), 16-23 the newer ones (Heraldry.NewShapes), 100+n painted charge n.
 public int symbol=1,ink=14,x=500,y=500,scale=100,rot,outline,outlineInk=-1;public bool flipX,flipY,hidden;
 public FlagLayer Copy(){return (FlagLayer)MemberwiseClone();}
 public string Key(){return symbol+"."+ink+"."+x+"."+y+"."+scale+"."+rot+"."+outline+"."+outlineInk+"."+(flipX?1:0)+(flipY?1:0)+(hidden?1:0);}
}
[Serializable] public class FlagDesign {
 public int version=Heraldry.Version,pattern,a,b=14,c;public List<FlagLayer> layers=new List<FlagLayer>();
 public FlagDesign Copy(){return new FlagDesign{version=version,pattern=pattern,a=a,b=b,c=c,layers=layers.Select(l=>l.Copy()).ToList()};}
 public string Key(){return pattern+"."+a+"."+b+"."+c+"|"+string.Join("|",layers.Select(l=>l.Key()).ToArray());}
}
[Serializable] public class FlagPreset {public string name="";public FlagDesign design=new FlagDesign();}
[Serializable] public class FlagPresetBook {public List<FlagPreset> presets=new List<FlagPreset>();}
public static class Heraldry {
 public const int Version=2,MaxLayers=8,ChargeBase=100,MinScale=20,MaxScale=300,MaxOutline=3,MaxPresets=10;
 public static readonly string[] NewShapes={"Shield","Coin","Scales","Arch","Rune","Spiral","Seal","Sceptre"};
 public static int ShapeCount{get{return FlagArt.Emblems.Length-1+NewShapes.Length;}}
 public static bool IsCharge(int s){return s>ChargeBase&&s<=ChargeBase+FlagArt.ChargeCount;}
 public static bool ValidSymbol(int s){return s>=1&&s<=ShapeCount||IsCharge(s);}
 public static string SymbolName(int s){return IsCharge(s)?FlagArt.Charges[s-ChargeBase]:s>=1&&s<FlagArt.Emblems.Length?FlagArt.Emblems[s]:s>=FlagArt.Emblems.Length&&s<=ShapeCount?NewShapes[s-FlagArt.Emblems.Length]:"None";}
 public static IEnumerable<int> AllSymbols(){for(int s=1;s<=ShapeCount;s++)yield return s;for(int c=1;c<=FlagArt.ChargeCount;c++)yield return ChargeBase+c;}
 // The library's shelves. A symbol may stand on more than one.
 public static readonly string[] Categories={"All","Animals","Nature","Celestial","Authority","Warfare","Maritime","Trade","Sacred","Otherworldly"};
 static readonly string[][] Shelves={
  new[]{"Lion","Eagle","Dragon","Horse","Wolf","Bear","Stag","Bull","Serpent","Owl","Phoenix","Fish"},
  new[]{"Leaf","Tree","Mountain","Rose","Lotus","Oak","Wheat","Grapes","Flame","Lightning","Waves"},
  new[]{"Star","Sun","Moon","Comet","Lightning"},
  new[]{"Crown","Seal","Sceptre","Tower","Castle","Key","Scroll","Book","Ring","Shield"},
  new[]{"Sword","Crossed swords","Axe","Bow","Hammer","Skull","Shield","Tower"},
  new[]{"Anchor","Waves","Ship","Fish"},
  new[]{"Wheel","Coin","Scales","Diamond","Wheat","Grapes","Hammer","Ship"},
  new[]{"Cross","Hand","Eye","Lotus","Flame","Book","Sun"},
  new[]{"Arch","Rune","Spiral","Eye","Comet","Phoenix","Dragon"}};
 public static bool InCategory(int symbol,int category){return category<=0||category<=Shelves.Length&&Array.IndexOf(Shelves[category-1],SymbolName(symbol))>=0;}
 // The field layouts by kind, for the pattern library (every older layout is on at least one shelf).
 public static readonly string[] FieldGroups={"All","Bands","Halves","Crosses","Quarters","Triangles","Borders","Patterns"};
 static readonly int[][] FieldShelves={new[]{0,1,12,14,22},new[]{2,3,4,10,15},new[]{5,6,7,17,24},new[]{8,13,23},new[]{11,16,18},new[]{9,24},new[]{19,20,21,18}};
 public static bool InFieldGroup(int pattern,int group){return group<=0||group<=FieldShelves.Length&&Array.IndexOf(FieldShelves[group-1],pattern)>=0;}
 // How many of the three field colours a layout shows.
 public static int FieldColours(int pattern){return pattern==0?1:pattern==3||pattern==4||pattern==16||pattern==17||pattern==23||pattern==24?3:2;}
 // A drawn shape about 20 units across, measured from its centre (y runs down), as FlagArt's own emblems are.
 public static bool ShapeAt(int s,double x,double y){
  if(s<FlagArt.Emblems.Length)return FlagArt.EmblemAt(s,x,y);
  double r=Math.Sqrt(x*x+y*y),ax=Math.Abs(x);
  switch(s-FlagArt.Emblems.Length){
   case 0:return ax<7.5&&y>-8.5&&y<=0||y>0&&y<9.5&&ax<7.5*Math.Sqrt(Math.Max(0,1-(y/9.5)*(y/9.5)));
   case 1:return r<8&&!(r>5.5&&r<6.5);
   case 2:return Math.Abs(y+6)<.9&&ax<8.5||ax<.9&&y>-8&&y<7||Math.Abs(y-7.5)<1&&ax<4.5||Math.Abs(ax-7)<.45&&y>-6&&y<0||y>=0&&Math.Sqrt((ax-7)*(ax-7)+y*y)<3.3;
   case 3:{double ry=Math.Sqrt(x*x+(y+1)*(y+1));return y>-1&&y<9&&ax<8&&ax>4.6||y<=-1&&ry<8&&ry>4.6;}
   case 4:return Math.Abs(x+2)<1.1&&Math.Abs(y)<9||x>-2&&x<5&&(Math.Abs(y+1.5+(x+2)*.9)<1.1||Math.Abs(y-3+(x+2)*.9)<1.1);
   case 5:{if(r>9)return false;if(r<1.3)return true;double t=r/3.0-(Math.Atan2(y,x)+Math.PI)/(2*Math.PI);t-=Math.Floor(t);return t<.45;}
   case 6:return r<7.7+.9*Math.Cos(10*Math.Atan2(y,x))&&!(r>4.3&&r<5.3);
   case 7:return ax<1.1&&y>-4&&y<9.5||Math.Sqrt(x*x+(y+6)*(y+6))<2.9||Math.Abs(y+2.4)<.8&&ax<2.6||Math.Abs(y-8.9)<.8&&ax<2.4||ax<.7&&y>-10&&y<-8.4;
  }
  return false;
 }
 // A painted charge's picture: rows from the top, each pixel alpha, red, green, blue.
 public sealed class Art {public int w,h;public uint[] px;}
 static int Clamp(double v){return Math.Max(0,Math.Min(255,(int)v));}
 // Which pixels of a W x H flag one layer covers, and for a painted charge how light each is (its inner lines).
 public static bool[] LayerMask(FlagLayer L,int W,int H,Func<int,Art> art,float[] shade){
  var mask=new bool[W*H];if(L.hidden||!ValidSymbol(L.symbol))return mask;
  double f=FlagArt.W/(double)W,cx=FlagArt.W*(L.x/1000.0),cy=FlagArt.H*(L.y/1000.0),k=(FlagArt.W/48.0)*(L.scale/100.0);
  // An upright layer in one of the older sizes and places, on a flag of the older size, is measured with the older code's
  // own numbers and its own order of arithmetic, so that not one pixel can differ from the flag as it was.
  int oldSize,oldPos;bool exact=LegacySlot(L,out oldSize,out oldPos)&&W==FlagArt.W&&H==FlagArt.H&&L.rot==0&&!L.flipX&&!L.flipY;if(exact)FlagArt.EmblemBox(oldSize,oldPos,out cx,out cy,out k);
  double turn=L.rot*Math.PI/180.0,cos=L.rot==0?1:Math.Cos(turn),sin=L.rot==0?0:Math.Sin(turn);
  Art a=null;double bw=0,bh=0;
  if(IsCharge(L.symbol)){a=art==null?null:art(L.symbol-ChargeBase);if(a==null||a.px==null)return mask;double box=22*k;float aspect=a.w/(float)Math.Max(1,a.h);bw=aspect>=1?box:box*aspect;bh=aspect>=1?box/aspect:box;}
  // Nothing of the symbol lies farther out than this, so most of the flag is passed over at once.
  double reach=(a!=null?Math.Sqrt(bw*bw+bh*bh)/2:15*k)+1;
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){
   if(exact){
    if(a==null){if(ShapeAt(L.symbol,(x+.5-cx)/k,(y+.5-cy)/k))mask[y*W+x]=true;continue;}
    double eu=(x+.5-(cx-bw/2))/bw,ev=(y+.5-(cy-bh/2))/bh;if(eu<0||ev<0||eu>=1||ev>=1)continue;
    int ex=Math.Max(0,Math.Min(a.w-1,(int)(eu*a.w))),ey=Math.Max(0,Math.Min(a.h-1,(int)(ev*a.h)));uint ep=a.px[ey*a.w+ex];
    if((ep>>24)<128)continue;float el=(((ep>>16)&255)+((ep>>8)&255)+(ep&255))/765f;mask[y*W+x]=true;if(shade!=null)shade[y*W+x]=.62f+(1.05f-.62f)*Math.Max(0f,Math.Min(1f,el));continue;}
   double px=(x+.5)*f-cx,py=(y+.5)*f-cy;if(px>reach||px<-reach||py>reach||py<-reach)continue;
   // Into the symbol's own upright frame: undo the turn, then the mirroring.
   double lx=L.rot==0?px:px*cos+py*sin,ly=L.rot==0?py:-px*sin+py*cos;if(L.flipX)lx=-lx;if(L.flipY)ly=-ly;
   if(a==null){if(ShapeAt(L.symbol,lx/k,ly/k))mask[y*W+x]=true;continue;}
   double u=(lx+bw/2)/bw,v=(ly+bh/2)/bh;if(u<0||v<0||u>=1||v>=1)continue;
   int sx=Math.Max(0,Math.Min(a.w-1,(int)(u*a.w))),sy=Math.Max(0,Math.Min(a.h-1,(int)(v*a.h)));uint p=a.px[sy*a.w+sx];
   if((p>>24)<128)continue;float lum=(((p>>16)&255)+((p>>8)&255)+(p&255))/765f;mask[y*W+x]=true;if(shade!=null)shade[y*W+x]=.62f+(1.05f-.62f)*Math.Max(0f,Math.Min(1f,lum));
  }
  return mask;
 }
 // Whether a layer stands in one of the three older sizes and four older places.
 public static bool LegacySlot(FlagLayer L,out int size,out int pos){size=L.scale==100?0:L.scale==70?1:L.scale==135?2:-1;pos=L.x==500&&L.y==500?0:L.x==250&&L.y==500?1:L.x==230&&L.y==300?2:L.x==750&&L.y==500?3:-1;return size>=0&&pos>=0;}
 // The whole flag at any size: the field, each layer in turn with its outline, a dark rim and the soft fold of cloth.
 // At 96 x 64 a flag of one older emblem comes out exactly as FlagArt.Draw makes it.
 public static PixelCanvas Draw(FlagDesign d,int W,int H,Func<int,Art> art){
  var cv=new PixelCanvas(W,H);var fields=new[]{FlagArt.Colour(d.a),FlagArt.Colour(d.b),FlagArt.Colour(d.c)};double f=FlagArt.W/(double)W;int px=Math.Max(1,(int)Math.Round(W/(double)FlagArt.W));
  for(int y=0;y<H;y++)for(int x=0;x<W;x++)cv.Set(x,y,fields[FlagArt.Field(d.pattern,(x+.5)/W,(y+.5)/H)]);
  foreach(var L in d.layers){
   if(L.hidden||!ValidSymbol(L.symbol))continue;bool painted=IsCharge(L.symbol);var shade=painted?new float[W*H]:null;var mask=LayerMask(L,W,H,art,shade);uint E=FlagArt.Colour(L.ink);
   for(int i=0;i<mask.Length;i++){if(!mask[i])continue;uint col=E;if(painted){float s=shade[i];col=PixelArt.Rgb(Clamp(((E>>16)&255)*s),Clamp(((E>>8)&255)*s),Clamp((E&255)*s));}cv.p[i]=col;}
   if(L.outline<=0)continue;
   // The outline: by its own colour, or dark round a light symbol and light round a dark one. Each pass grows it one pixel.
   uint line=L.outlineInk>=0?FlagArt.Colour(L.outlineInk):((E>>16)&255)+((E>>8)&255)+(E&255)>380?PixelArt.Rgb(24,20,16):PixelArt.Rgb(240,232,214);
   var grown=(bool[])mask.Clone();var edge=new List<int>();
   for(int pass=0;pass<Math.Min(MaxOutline,L.outline)*px;pass++){edge.Clear();
    for(int y=1;y<H-1;y++)for(int x=1;x<W-1;x++){int i=y*W+x;if(grown[i])continue;if(grown[i-1]||grown[i+1]||grown[i-W]||grown[i+W])edge.Add(i);}
    foreach(int i in edge){grown[i]=true;cv.p[i]=line;}}
  }
  uint rim=PixelArt.Rgb(20,16,12);for(int t=0;t<px;t++){for(int x=0;x<W;x++){cv.Set(x,t,rim);cv.Set(x,H-1-t,rim);}for(int y=0;y<H;y++){cv.Set(t,y,rim);cv.Set(W-1-t,y,rim);}}
  for(int y=px;y<H-px;y++)for(int x=px;x<W-px;x++){double fold=Math.Sin(x*f*.16)*.07;uint col=cv.Get(x,y);int r=(int)((col>>16)&255),g=(int)((col>>8)&255),bl=(int)(col&255);double m=1+fold;cv.Set(x,y,PixelArt.Rgb(Clamp(r*m),Clamp(g*m),Clamp(bl*m)));}
  return cv;
 }
 // An older flag as a design: its one emblem or charge becomes one layer in the same place, size, colour and outline.
 public static FlagDesign FromLegacy(int pattern,int a,int b,int c,int emblem,int ink,int size,int pos,int charge,int outline){
  var d=new FlagDesign{pattern=pattern,a=a,b=b,c=c};int s=charge>0?ChargeBase+charge:emblem;
  if(s>0)d.layers.Add(new FlagLayer{symbol=s,ink=ink,scale=size==1?70:size==2?135:100,x=pos==1?250:pos==2?230:pos==3?750:500,y=pos==2?300:500,outline=outline>0?1:0,outlineInk=-1});
  return d;
 }
 // True when the ten older numbers can hold the design exactly; they are given back (ink is -1 when there is no emblem).
 public static bool ToLegacy(FlagDesign d,out int emblem,out int ink,out int size,out int pos,out int charge,out int outline){
  emblem=0;ink=-1;size=0;pos=0;charge=0;outline=0;if(d.layers.Count==0)return true;if(d.layers.Count>1)return false;var L=d.layers[0];
  if(L.hidden||L.rot!=0||L.flipX||L.flipY||L.outline>1||L.outlineInk!=-1||!(L.symbol>=1&&L.symbol<FlagArt.Emblems.Length||IsCharge(L.symbol)))return false;
  if(!LegacySlot(L,out size,out pos)){size=0;pos=0;return false;}
  if(IsCharge(L.symbol))charge=L.symbol-ChargeBase;else emblem=L.symbol;ink=L.ink;outline=L.outline;return true;
 }
 // Any design made safe to keep: every number inside its range, no more than eight layers.
 public static FlagDesign Clean(FlagDesign d){
  var o=new FlagDesign();if(d==null)return o;int colours=FlagArt.ColourNames.Length;
  o.pattern=Math.Max(0,Math.Min(FlagArt.Patterns.Length-1,d.pattern));o.a=Math.Max(0,Math.Min(colours-1,d.a));o.b=Math.Max(0,Math.Min(colours-1,d.b));o.c=Math.Max(0,Math.Min(colours-1,d.c));
  if(d.layers!=null)foreach(var l in d.layers){if(l==null||!ValidSymbol(l.symbol)||o.layers.Count>=MaxLayers)continue;var n=l.Copy();
   n.ink=Math.Max(0,Math.Min(colours-1,n.ink));n.x=Math.Max(0,Math.Min(1000,n.x));n.y=Math.Max(0,Math.Min(1000,n.y));n.scale=Math.Max(MinScale,Math.Min(MaxScale,n.scale));n.rot=((n.rot%360)+360)%360;
   n.outline=Math.Max(0,Math.Min(MaxOutline,n.outline));n.outlineInk=Math.Max(-1,Math.Min(colours-1,n.outlineInk));o.layers.Add(n);}
  return o;
 }
 public static bool LayersValid(List<FlagLayer> layers){
  if(layers==null)return true;if(layers.Count>MaxLayers)return false;int colours=FlagArt.ColourNames.Length;
  foreach(var l in layers)if(l==null||!ValidSymbol(l.symbol)||l.ink<0||l.ink>=colours||l.x<0||l.x>1000||l.y<0||l.y>1000||l.scale<MinScale||l.scale>MaxScale||l.rot<0||l.rot>=360||l.outline<0||l.outline>MaxOutline||l.outlineInk<-1||l.outlineInk>=colours)return false;
  return true;
 }
 // How far apart two colours are to the eye: the lighter's brightness over the darker's (1 the same, 21 black on white).
 public static double Contrast(int colourA,int colourB){double a=Luminance(FlagArt.Hex(colourA)),b=Luminance(FlagArt.Hex(colourB));return (Math.Max(a,b)+.05)/(Math.Min(a,b)+.05);}
 static double Luminance(int hex){double r=Channel((hex>>16)&255),g=Channel((hex>>8)&255),b=Channel(hex&255);return .2126*r+.7152*g+.0722*b;}
 static double Channel(int v){double c=v/255.0;return c<=.03928?c/12.92:Math.Pow((c+.055)/1.055,2.4);}
 // The field colour lying under a point of the flag.
 public static int FieldColourAt(FlagDesign d,int x,int y){int f=FlagArt.Field(d.pattern,Math.Max(.001,Math.Min(.999,x/1000.0)),Math.Max(.001,Math.Min(.999,y/1000.0)));return f==0?d.a:f==1?d.b:d.c;}
 // Advice, never a rule: what may be hard to read, and why.
 public static List<string> Advice(FlagDesign d){
  var list=new List<string>();int used=FieldColours(d.pattern);
  if(used>=2&&Contrast(d.a,d.b)<1.5)list.Add("The first and second field colours are close: the layout may not show at a distance.");
  if(used>=3&&(Contrast(d.c,d.a)<1.5||Contrast(d.c,d.b)<1.5))list.Add("The third field colour is close to another: that part of the layout may not show.");
  for(int i=0;i<d.layers.Count;i++){var L=d.layers[i];if(L.hidden)continue;string name="The "+SymbolName(L.symbol).ToLower()+" symbol";
   if(L.outline==0&&Contrast(L.ink,FieldColourAt(d,L.x,L.y))<1.6)list.Add(name+" is close in colour to the field behind it. An outline or another colour would make it stand out.");
   if(L.scale<50)list.Add(name+" is small: on the map, where a flag is a few pixels high, it will be a speck.");
   else if(IsCharge(L.symbol)&&L.scale<85)list.Add(name+" is a detailed picture at a small size: its shape will blur on the map.");
   // How far the symbol reaches from its middle, in thousandths of the flag (a symbol at 100% is a little over half the flag's height).
   double reachX=1.8*L.scale,reachY=2.7*L.scale;if(L.rot%180!=0){reachX=Math.Max(reachX,reachY*.67);reachY=Math.Max(reachY,reachX*1.5);}
   if(L.x-reachX<-30||L.x+reachX>1030||L.y-reachY<-30||L.y+reachY>1030)list.Add(name+" runs past the edge of the flag: part of it is cut off.");}
  if(d.layers.Count(l=>!l.hidden)>=5)list.Add("Five or more symbols make a busy flag: at city-plate size they run together.");
  return list.Distinct().ToList();
 }
 // A fresh design from a seed; what is locked is kept from the present one.
 public static FlagDesign Randomised(int seed,FlagDesign now,bool keepColours,bool keepPattern,bool keepSymbols){
  var r=new System.Random(seed);var d=now.Copy();int colours=FlagArt.ColourNames.Length;
  if(!keepPattern)d.pattern=r.Next(FlagArt.Patterns.Length);
  if(!keepColours){d.a=r.Next(colours);do d.b=r.Next(colours);while(Contrast(d.a,d.b)<1.8);do d.c=r.Next(colours);while(d.c==d.a||d.c==d.b);}
  if(!keepSymbols){d.layers.Clear();var all=AllSymbols().ToList();int count=1+(r.Next(4)==0?1:0)+(r.Next(6)==0?1:0);int[][] places={new[]{500,500},new[]{250,500},new[]{230,300},new[]{750,500}};
   int main=r.Next(5)==0?1+r.Next(3):0;d.layers.Add(new FlagLayer{symbol=all[r.Next(all.Count)],x=places[main][0],y=places[main][1],scale=main==0?new[]{100,135,160}[r.Next(3)]:new[]{70,85,100}[r.Next(3)],outline=r.Next(2)});
   if(count>=2)d.layers.Add(new FlagLayer{symbol=new[]{5,1,2,3}[r.Next(4)],x=d.layers[0].x,y=Math.Max(120,d.layers[0].y-330),scale=45});
   if(count>=3){int star=new[]{1,8,9}[r.Next(3)];d.layers.Add(new FlagLayer{symbol=star,x=Math.Max(80,d.layers[0].x-330),y=d.layers[0].y,scale=40});d.layers.Add(new FlagLayer{symbol=star,x=Math.Min(920,d.layers[0].x+330),y=d.layers[0].y,scale=40});}}
  // Colours of the symbols: kept when colours are locked (new symbols take the colour the first one had); otherwise one
  // that stands out from the field under each.
  int[] inks={14,3,15,4,31,11,0};int kept=now.layers.Count>0?now.layers[0].ink:-1;
  foreach(var L in d.layers){
   if(keepColours&&keepSymbols)break;int under=FieldColourAt(d,L.x,L.y);if(keepColours&&kept>=0){L.ink=kept;continue;}
   var good=inks.Where(c=>Contrast(c,under)>=3).ToList();L.ink=good.Count>0?good[r.Next(good.Count)]:inks.OrderByDescending(c=>Contrast(c,under)).First();}
  return Clean(d);
 }
}
public partial class World {
 // The flag a civilisation flies, as a design: its layers where it has them, otherwise its older emblem as one layer.
 public FlagDesign FlagDesignOf(int owner){
  var n=nations[owner];if(n.flagPattern<0)EnsureFlags();
  if(n.flagLayers!=null&&n.flagLayers.Count>0)return Heraldry.Clean(new FlagDesign{pattern=n.flagPattern,a=n.flagA,b=n.flagB,c=n.flagC,layers=n.flagLayers});
  return Heraldry.FromLegacy(n.flagPattern,n.flagA,n.flagB,n.flagC,n.flagEmblem,n.flagInk,n.flagSize,n.flagPos,n.flagCharge,n.flagOutline);
 }
 // Makes a design the civilisation's flag. One the older numbers hold exactly is kept as those numbers alone.
 public void ApplyFlagDesign(int owner,FlagDesign design){
  if(owner<0||owner>=nations.Length||design==null)return;var d=Heraldry.Clean(design);var n=nations[owner];n.flagPattern=d.pattern;n.flagA=d.a;n.flagB=d.b;n.flagC=d.c;n.flagStamp++;
  int emblem,ink,size,pos,charge,outline;
  if(Heraldry.ToLegacy(d,out emblem,out ink,out size,out pos,out charge,out outline)){
   // A flag with no emblem keeps the size, place, colour and outline it last had for one (they show nothing, and a later emblem takes them up).
   n.flagEmblem=emblem;n.flagCharge=charge;if(d.layers.Count>0){n.flagInk=ink;n.flagSize=size;n.flagPos=pos;n.flagOutline=outline;}n.flagLayers=new List<FlagLayer>();n.flagVersion=0;return;}
  n.flagLayers=d.layers.Select(l=>l.Copy()).ToList();n.flagVersion=Heraldry.Version;
  // The nearest older flag, for anything that still reads the ten numbers: the first layer in sight.
  var first=d.layers.FirstOrDefault(l=>!l.hidden);n.flagEmblem=0;n.flagCharge=0;n.flagSize=0;n.flagPos=0;n.flagOutline=0;if(first==null)return;
  if(Heraldry.IsCharge(first.symbol))n.flagCharge=first.symbol-Heraldry.ChargeBase;else if(first.symbol<FlagArt.Emblems.Length)n.flagEmblem=first.symbol;
  n.flagInk=first.ink;n.flagSize=first.scale<85?1:first.scale>117?2:0;n.flagOutline=first.outline>0?1:0;
  n.flagPos=first.x<380?(first.y<400?2:1):first.x>620?3:0;
 }
}
}
