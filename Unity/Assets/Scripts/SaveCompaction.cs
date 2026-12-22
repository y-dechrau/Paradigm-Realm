using System;
using UnityEngine;
namespace ParadigmRealm {
// Smaller saves (save version 46; owner report 29 Nov 2026, "slow End Turn"). Each civilisation's map knowledge (Nation.known,
// one flag per tile) was written as a list of true/false words: 100,872 tiles times 76 civilisations made 46 of an 86 MB save,
// and the autosave every 10 turns held End Turn up by 1-1.6 s. It is now written as packed bits (Nation.knownBits, about 17 KB
// a civilisation). The live list never changes shape, so nothing that reads it is touched.
public partial class Nation : ISerializationCallbackReceiver {
 public void OnBeforeSerialize(){knownBits=SaveCompaction.Pack(known);}
 public void OnAfterDeserialize(){if(!string.IsNullOrEmpty(knownBits))known=SaveCompaction.Unpack(knownBits);else if(known==null)known=new bool[0];}
}
public static class SaveCompaction {
 // "<length>:<base64 of the bits, lowest bit first>".
 public static string Pack(bool[] flags){
  if(flags==null)return "0:";var bytes=new byte[(flags.Length+7)/8];
  for(int i=0;i<flags.Length;i++)if(flags[i])bytes[i>>3]|=(byte)(1<<(i&7));
  return flags.Length+":"+Convert.ToBase64String(bytes);
 }
 public static bool[] Unpack(string packed){
  int colon=packed.IndexOf(':');int length;if(colon<0||!int.TryParse(packed.Substring(0,colon),out length)||length<0)return new bool[0];
  var bytes=Convert.FromBase64String(packed.Substring(colon+1));var flags=new bool[length];
  for(int i=0;i<length&&(i>>3)<bytes.Length;i++)flags[i]=(bytes[i>>3]&(1<<(i&7)))!=0;
  return flags;
 }
 [Serializable] class LegacyNation{public bool[] known;}
 [Serializable] class LegacySave{public LegacyNation[] nations;}
 // Reads a save from its text. Saves before version 46 hold each civilisation's knowledge as a plain list, which the packed
 // field no longer reads; it is taken from the text once here, before UpgradeSave (which would pad a missing list with
 // "unknown" and lose the explored map).
 public static World FromSave(string json){
  var w=JsonUtility.FromJson<World>(json);if(w==null||w.nations==null)return w;
  bool legacy=false;foreach(var n in w.nations)if(n!=null&&string.IsNullOrEmpty(n.knownBits)){legacy=true;break;}
  if(legacy&&json.Contains("\"known\":[")){var old=JsonUtility.FromJson<LegacySave>(json);
   if(old!=null&&old.nations!=null)for(int i=0;i<w.nations.Length&&i<old.nations.Length;i++)if(w.nations[i]!=null&&string.IsNullOrEmpty(w.nations[i].knownBits)&&old.nations[i]!=null&&old.nations[i].known!=null)w.nations[i].known=old.nations[i].known;}
  return w;
 }
}
public static class SaveCompactionChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Save compaction: "+what);}
 static bool Same(bool[] a,bool[] b){if(a==null||b==null||a.Length!=b.Length)return false;for(int i=0;i<a.Length;i++)if(a[i]!=b[i])return false;return true;}
 public static void Run(){
  var odd=new bool[13];odd[0]=odd[7]=odd[8]=odd[12]=true;Check(Same(SaveCompaction.Unpack(SaveCompaction.Pack(odd)),odd),"bits survive packing at a length that is not a whole byte");
  var w=World.New(4601,"Compact",hex:true);w.EndTurn();w.EndTurn();
  int seen=0;foreach(var n in w.nations)foreach(var k in n.known)if(k)seen++;Check(seen>0,"the test world has explored tiles");
  string json=JsonUtility.ToJson(w);Check(!json.Contains("\"known\":[true")&&!json.Contains("\"known\":[false"),"a new save holds no plain true/false lists");/* local knowledge keeps a list of numbers under the same name, which is not what this looks for (22 Dec 2026) */
  var back=SaveCompaction.FromSave(json);back.UpgradeSave();Check(back.Valid(),"a packed save loads and is valid");
  for(int i=0;i<w.nations.Length;i++)Check(Same(back.nations[i].known,w.nations[i].known),"civilisation "+i+" keeps exactly the tiles it knew");
  // An older save: the plain list where the packed field now is.
  int at=0;string legacy=System.Text.RegularExpressions.Regex.Replace(json,"\"knownBits\":\"[^\"]*\"",m=>{var k=w.nations[at++].known;var sb=new System.Text.StringBuilder("\"known\":[");for(int i=0;i<k.Length;i++){if(i>0)sb.Append(',');sb.Append(k[i]?"true":"false");}return sb.Append(']').ToString();});
  Check(at==w.nations.Length&&legacy.Length>json.Length,"the older-save text was made ("+at+" civilisations)");
  var old=SaveCompaction.FromSave(legacy);old.UpgradeSave();Check(old.Valid(),"an older save still loads");
  for(int i=0;i<w.nations.Length;i++)Check(Same(old.nations[i].known,w.nations[i].known),"an older save keeps civilisation "+i+"'s explored map");
  Check(JsonUtility.ToJson(old).Length<legacy.Length,"and is smaller when saved again");
 }
}
}
