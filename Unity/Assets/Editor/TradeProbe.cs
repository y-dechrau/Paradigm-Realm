using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
namespace ParadigmRealm {
// Development aid (owner order, 18 Dec 2026: roads, rivers and the sea should matter more to an economy): plays new Small games
// headless and reports, every 50 turns, where each home rival's gold comes from and how many of its towns are joined to its capital.
// Unity -batchmode -executeMethod ParadigmRealm.TradeProbe.Run -probeOut <file> [-probeTurns 150] [-probeSeeds 4242,777]
public static class TradeProbe {
 static string Arg(string[] a,string k,string d){int i=Array.IndexOf(a,k);return i>=0&&i+1<a.Length?a[i+1]:d;}
 public static void Run(){
  var args=Environment.GetCommandLineArgs();var sb=new StringBuilder();int turns=int.Parse(Arg(args,"-probeTurns","150"));
  foreach(string seed in Arg(args,"-probeSeeds","4242,777").Split(',')){
   try{
    var w=World.New(int.Parse(seed),"Trade",1,1,1,0,1,2,4,hex:true,natives:false,rations:true,wild:true);w.EnableMaterials();w.EnableStatecraft();w.nationalForces=true;w.lifeways=true;
    sb.AppendLine("seed "+seed);
    for(int t=1;t<=turns;t++){w.EndTurn();if(w.result!=""){sb.AppendLine(" game over at turn "+w.turn+": "+w.result);break;}if(t%50!=0)continue;sb.AppendLine(" turn "+w.turn);
     for(int o=1;o<w.civCount;o++){var own=w.cities.Where(c=>c.owner==o).ToList();if(own.Count==0)continue;var b=w.BudgetDetail(o);
      sb.AppendLine("  "+w.NationName(o)+": cities "+own.Count+" (size "+own.Sum(c=>c.pop)+"), joined "+own.Count(c=>w.Connected(c))+", cut off "+own.Count(c=>w.CutOff(c))+", roads "+w.tiles.Count(x=>x.road&&x.owner==o)+", trade "+own.Sum(c=>w.Trade(c))+", science "+own.Sum(c=>w.Yield(c)[2])+", city gold "+b.cityGold+", link gold "+b.cityBonus+", ports "+b.ports+", routes "+b.routes+", income "+b.Income+", expense "+b.Expense+", treasury "+w.nations[o].gold+", techs "+w.nations[o].tech.Count(x=>x)+", age "+w.Era(o)+", sailing "+w.HasTech(o,"sailing")+", soldiers "+w.units.Count(u=>u.owner==o&&World.Power[u.type]>0));}}
   }catch(Exception e){sb.AppendLine("FAILED: "+e);}
  }
  File.WriteAllText(Arg(args,"-probeOut","trade.txt"),sb.ToString());EditorApplication.Exit(0);
 }
}
}
