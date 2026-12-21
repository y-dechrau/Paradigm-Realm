using System;
using System.Collections.Generic;
using UnityEngine;

namespace ParadigmRealm
{
    // Painted interface art (owner request, 8 Nov 2026: "make the UI like the picture"). SpriteCook pictures made in the style of
    // the owner's Religion mockup live in Resources/UI: icon-<name> (128 x 128) replaces each drawn interface icon by its id,
    // logo is the compass-rose emblem, panel is the gold-cornered navy frame every GUI.Box uses, button is the gold-trimmed
    // menu face of the left menu. The bottom bar of medallions was taken out on 24 Nov 2026: the left menu has every screen it opened. Missing files fall back to the drawn art.
    public partial class RealmGame
    {
        static readonly string[] IconArtNames={"empire","research","diplomacy","cities","military","realms","victory","chronicle","identity",
            "gold","science","age","order","turn","menu","crown","food","shields","explore","skip","fortify","found","more","zoomin","zoomout","layers",
            "sentry","road","trade","help","next","moodgood","moodneutral","moodbad","move","faith","axe","civics"};
        readonly Dictionary<string,Texture2D> uiArt=new Dictionary<string,Texture2D>();
        Texture2D UiTex(string name){Texture2D t;if(!uiArt.TryGetValue(name,out t)){t=Resources.Load<Texture2D>("UI/"+name);if(t!=null)t.filterMode=FilterMode.Trilinear;uiArt[name]=t;}return t;}
        // Painted building icons (owner request, 18 Dec 2026): UI/CityIcons/icon-<building number>; the drawn glyph stays as the fallback.
        Texture2D BuildingArt(int id){var t=UiTex("CityIcons/icon-"+id);if(t==null&&!looseIconTried.Contains(id)){looseIconTried.Add(id);try{string file=System.IO.Path.Combine(Application.dataPath,"CityIcons","icon-"+id+".png");if(System.IO.File.Exists(file)){t=new Texture2D(2,2,TextureFormat.RGBA32,true);t.LoadImage(System.IO.File.ReadAllBytes(file),true);t.filterMode=FilterMode.Trilinear;uiArt["CityIcons/icon-"+id]=t;}}catch(Exception){}}return t;}
        readonly HashSet<int> looseIconTried=new HashSet<int>();
        void DrawBuildingIcon(Rect r,int id){var art=BuildingArt(id);if(art!=null)GUI.DrawTexture(r,art,ScaleMode.ScaleToFit,true);else DrawIcon(new Rect(r.x+2,r.y+2,r.width-4,r.height-4),12+Array.IndexOf(World.BuildingIds,id));}
        Texture2D UiIcon(int k){return k>=0&&k<IconArtNames.Length?UiTex("icon-"+IconArtNames[k]):null;}

        // The left menu face: a gold-trimmed navy bar stretched sideways, its pointed ends kept whole.
        void DrawButtonFace(Rect r,bool lit)
        {
            // Menu-sized bars use one ready-made picture (button-menu, 3 x 156 x 41): drawing three stretched pieces left a
            // visible seam running down every bar at some screen sizes (owner report, 8 Nov 2026).
            var whole=UiTex("button-menu");
            if(whole!=null&&Mathf.Abs(r.width/r.height-whole.width/(float)whole.height)<.6f){var keep=GUI.color;if(lit)GUI.color=new Color(1.25f,1.12f,.85f,keep.a);GUI.DrawTexture(r,whole,ScaleMode.StretchToFill,true);GUI.color=keep;return;}
            var t=UiTex("button");if(t==null){GUI.Box(r,"");return;}
            float endTex=40f/t.width,endW=Mathf.Min(r.width/2,r.height*40f/t.height);
            var old=GUI.color;if(lit)GUI.color=new Color(1.25f,1.12f,.85f,old.a);
            GUI.DrawTextureWithTexCoords(new Rect(r.x,r.y,endW,r.height),t,new Rect(0,0,endTex,1));
            GUI.DrawTextureWithTexCoords(new Rect(r.x+endW,r.y,r.width-2*endW,r.height),t,new Rect(endTex,0,1-2*endTex,1));
            GUI.DrawTextureWithTexCoords(new Rect(r.xMax-endW,r.y,endW,r.height),t,new Rect(1-endTex,0,endTex,1));
            GUI.color=old;
        }
        void OpenRailScreen(string screen)
        {
            if(screen=="Research"){researchScreen=true;detailsScreen="";ResetMapGesture();GUI.FocusControl(null);GUIUtility.ExitGUI();}
            else OpenDetails(screen);
        }
    }
}
