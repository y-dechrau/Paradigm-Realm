using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// The towns of each people in its own materials and forms (TownDress.cs), made from the shared pictures the first time each is drawn and kept.
public partial class RealmGame {
 readonly Dictionary<TownDress,Dictionary<string,Texture2D>> dressedBy=new Dictionary<TownDress,Dictionary<string,Texture2D>>();
 TownDress DressOf(int owner){if(owner<0||owner>=world.civCount)return null;var n=world.nations[owner];var c=(uint)FlagArt.Hex(n.flagA);return TownDress.Of(n.civ,c);}
 int TownForm(int owner){var d=DressOf(owner);return d==null?TownDress.Settled:d.Form;}
 static int DressAge(string age){return age.StartsWith("dawn")?0:age.StartsWith("classic")?1:age.StartsWith("industrial")?3:age.StartsWith("modern")?4:2;}
 // The age whose pictures an owner builds from: its own, or the one its people's forms belong to.
 // A family's own painted shapes for that age, as the head of their names ("sun-"); "" where there are none: the Dawn Age, the
 // Modern Age, the settled kingdoms.
 string TownHead(int owner,string age){if(age.StartsWith("dawn")||age.StartsWith("modern"))return "";var d=DressOf(owner);string head=d==null?"":d.Head;return head!=""&&LookArtOf(head+age+"open-0")!=null?head:"";}
 string BuildHead(int owner){return TownHead(owner,LookAgeName(owner))+"build-"+ReliefAge(owner)+"-";}
 string TownFormAge(int owner,string age){if(TownHead(owner,age)!="")return age;int f=TownForm(owner);if(f==TownDress.East)f=TownDress.North;return f==TownDress.Sun&&age==""?"classic-":f==TownDress.North&&age=="classic-"?"":f==TownDress.Felt&&age=="classic-"?"dawn-":f==TownDress.Felt&&age==""?"classic-":age;}
 // A town picture, or one house of a hill or river town, as this owner's people would build it.
 Texture2D Dressed(string name,int owner)
 {
  var art=LookArt(name);var d=art==null?null:DressOf(owner);if(d==null)return art;Dictionary<string,Texture2D> dressed;if(!dressedBy.TryGetValue(d,out dressed))dressedBy[d]=dressed=new Dictionary<string,Texture2D>();Texture2D t;if(dressed.TryGetValue(name,out t)&&t!=null)return t;
  try{var cv=new PixelCanvas(art.width,art.height);Array.Copy(ReadArtPixels(art),cv.p,cv.p.Length);d.Paint(cv.p,cv.w,cv.h,DressAge(TownDress.AgePart(name)));t=SoftTexture(cv);t.name=name;t.mipMapBias=-.7f;themeTextures.Add(t);}catch(Exception x){Debug.LogException(x);t=art;}
  dressed[name]=t;return t;
 }
 // The great castle belongs to the Medieval Age alone: a people of the north has its hall instead while it is still Classical.
 // And the desert's domed hall and its tall wind tower do not stand in one town: together they would read as a real faith's building.
 int HouseKind(int owner,int kind,int pop){string age=LookAgeName(owner);if(TownHead(owner,age)!="")return kind==5&&pop>7&&age==""&&TownForm(owner)==TownDress.Sun?4:kind;return kind==7&&TownForm(owner)==TownDress.North&&age=="classic-"?6:kind;}
}
}
