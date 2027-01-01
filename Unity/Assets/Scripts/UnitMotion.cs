using System;
namespace ParadigmRealm {
// How a unit without painted clips moves (owner, 1 Jan 2027: "every single unit type in the payers starting world needs to be animated,
// refer to human physiology"). Until its clips are painted it at least moves as a body or a machine would, not slide like a counter:
//   on foot   the body is an upside-down pendulum: lowest when both feet are down, highest as it passes over the standing leg, so it
//             rises twice in every stride of two steps, leans a little into the walk and sways from leg to leg
//   riding    a canter rocks: the forehand lifts as the hind legs land, once a stride
//   engines   wheels and tracks do not bounce, they shudder
//   a blow    is wound up behind and driven from the legs through the hips to the arm: back first, then through, then recovered
//   a shot    kicks: all its speed at once, then a slow settling, the muzzle rising with it
// Offsets are in widths of the figure, angles in degrees, clockwise for a figure facing right. Nothing here touches the rules.
public static class UnitMotion
{
 public const int Foot=0,Rider=1,Engine=2,Ship=3;
 public struct Pose{public float along,up,turn;}// along: towards what is struck; up: off the ground
 public static int KindOf(int type){return World.IsNaval(type)?Ship:World.Mounted(type)?Rider:World.IsSiege(type)||type==World.TankUnit||type==World.WarWagonUnit||type==11||type==39?Engine:Foot;}
 // Small arms, great guns, and engines that throw a stone.
 public static bool SmallGun(int t){return t==6||t==20||t==38;}
 public static bool GreatGun(int t){return t==21||t==36||t==39||t==40||t==23||t==41||t==42;}
 public static bool Throws(int t){return t==9||t==19;}
 public static bool Bow(int t){return t==18||t==24;}
 public const float FireAt=.3f;
 // walk: tiles gone, as the painted walks count it (four frames a tile, six frames a stride).
 public static Pose Walking(int type,float walk)
 {
  double th=walk*4/6*2*Math.PI;var p=new Pose();int kind=KindOf(type);
  if(kind==Foot){p.up=(float)(.032*Math.Abs(Math.Sin(th)));p.turn=(float)(2.5+2.0*Math.Sin(th));}
  else if(kind==Rider){p.up=(float)(.02*(1-Math.Cos(th)));p.turn=(float)(-3.2*Math.Sin(th));}
  else if(kind==Engine){p.up=(float)(.007*Math.Abs(Math.Sin(th*3.1)));p.turn=(float)(.55*Math.Sin(th*2.3));}
  return p;
 }
 public static Pose Striking(int type,float t)
 {
  var p=new Pose();int kind=KindOf(type);
  if(SmallGun(type)||GreatGun(type)||Bow(type)||Throws(type))
  {
   if(t<FireAt){if(Throws(type))p.turn=-1.6f*Smooth(t/FireAt);return p;}
   float e=(float)Math.Exp(-(t-FireAt)*9)*Smooth((t-FireAt)/.03f),kick=Bow(type)?.02f:Throws(type)?.03f:SmallGun(type)?.045f:kind==Ship?.02f:type==40?.05f:.085f;
   p.along=-kick*e;p.turn=Throws(type)?-1.6f+1.6f*Smooth((t-FireAt)/.12f)+2.4f*e:kind==Ship?0:Bow(type)?-1.5f*e:SmallGun(type)?-4f*e:-2.2f*e;return p;
  }
  float back=kind==Ship?.04f:.10f,through=kind==Ship?.16f:kind==Rider?.44f:.34f,wind=kind==Foot?-7:kind==Rider?-5:0,swing=kind==Foot?10:kind==Rider?5:0;
  if(t<.28f){float k=Smooth(t/.28f);p.along=-back*k;p.turn=wind*k;}
  else if(t<.48f){float k=Smooth((t-.28f)/.2f);p.along=-back+(through+back)*k;p.turn=wind+(swing-wind)*k;}
  else{float k=1-Smooth((t-.48f)/.52f);p.along=through*k;p.turn=swing*k;}
  return p;
 }
 // One who is struck gives way as the blow lands, and comes back.
 public static float Flinch(float t){return t<.44f||t>.8f?0:.055f*(float)Math.Sin((t-.44f)/.36f*Math.PI);}
 static float Smooth(float k){k=k<0?0:k>1?1:k;return k*k*(3-2*k);}
}
}
