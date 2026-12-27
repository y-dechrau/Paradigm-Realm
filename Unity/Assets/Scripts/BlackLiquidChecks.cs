using System;
namespace ParadigmRealm {
// The black liquid of open gateways (27 Dec 2026). Run with -ruleChecks; the painter only, not what the screen shows.
public static class BlackLiquidChecks {
 public static void Run(Action<bool,string> check)
 {
  // The Broken Ring: nothing of the open picture is left beyond the owner's line, all of it on the arch and in its half-circle.
  check(GateTrim.Trims(4)&&GateTrim.Back(105,125)==1&&GateTrim.Back(150,120)==1&&GateTrim.Back(170,95)==1&&GateTrim.Back(146,60)==1,"the Broken Ring is bare beyond its line");
  check(GateTrim.Back(90,90)==0&&GateTrim.Back(110,75)==0&&GateTrim.Back(60,60)==0&&GateTrim.Back(120,45)==0,"and open within its arch");
  foreach(double k in new[]{.4,.8,1.5}){var s=BlackLiquid.Make(4,k);double far=-99;foreach(int p in s.px)far=Math.Max(far,(81*(s.y0+(p/s.w+.5)/k-153)+75*(s.x0+(p%s.w+.5)/k-61))/110.4);check(far<.5+.8/k,"no liquid of the Broken Ring lies beyond the line at "+k+" ("+far+" pixels)");}
  for(int d=1;d<=BlackLiquid.Designs;d++)foreach(double scale in new[]{.28,1.0})
  {
   string who="gateway "+d+" at "+scale+": ";var s=BlackLiquid.Make(d,scale);int n=s.px.Length;check(n>150&&s.w>0&&s.h>0,who+"has an opening to fill");
   var H=new float[s.wide*(s.h+2)];byte[] a=new byte[n],b=new byte[n],c=new byte[n];
   foreach(double t in new[]{20.0,400000.0})
   {
    BlackLiquid.Paint(s,t,H,a);BlackLiquid.Paint(s,t+1/15.0,H,b);BlackLiquid.Paint(s,t+3,H,c);int dark=0,lit=0,step=0,later=0;
    for(int k=0;k<n;k++){if(a[k]<=2)dark++;if(a[k]>=4)lit++;if(Math.Abs(a[k]-b[k])>1)step++;if(a[k]!=c[k])later++;}
    check(dark>n*.6,who+"is mostly black at "+t+" ("+dark*100/n+"%)");check(lit>0,who+"catches some light at "+t);
    check(step<n*.12,who+"moves smoothly from one picture to the next at "+t+" ("+step*100/n+"% jump)");check(later>n*.1,who+"has flowed on three seconds later at "+t+" ("+later*100/n+"%)");
   }
   BlackLiquid.Paint(s,20,H,c);BlackLiquid.Paint(s,20,new float[H.Length],a);bool same=true;for(int k=0;k<n;k++)same&=a[k]==c[k];check(same,who+"is the same at the same moment");
  }
 }
}
}
