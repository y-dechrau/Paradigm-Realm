using UnityEngine;

namespace ParadigmRealm
{
    // One border for the whole game (owner request, 4 Dec 2026: "change all the in game borders to this style", pointing at
    // Military > Forces). The pieces are cut from that screen's own picture (Resources/UI/Military/military-screen):
    // frame-panel is a column panel's corner and edges (navy, fine gold double line, notched corners) as a 40 x 40 nine-slice
    // with a 13-pixel border; frame-edge is the same with the navy taken out, for drawing over a picture; frame-leaf is the gold
    // leaf flourish from the screen's outer corners, added to whole-screen frames. Every GUI.Box uses frame-panel too
    // (VisualOverhaul.ApplyVisualSkin). Missing files fall back to plain gold lines.
    public partial class RealmGame
    {
        const int RealmFrameBorder=13;
        GUIStyle realmFrameStyle,realmEdgeStyle;
        static readonly Color RealmFrameGold=new Color(.72f,.56f,.3f),RealmFrameNavy=new Color(.016f,.067f,.13f);

        GUIStyle RealmFrameStyle(bool edgeOnly)
        {
            var have=edgeOnly?realmEdgeStyle:realmFrameStyle;if(have!=null&&have.normal.background!=null)return have;
            var t=UiTex(edgeOnly?"frame-edge":"frame-panel");if(t==null)return null;
            t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;
            var s=new GUIStyle{border=new RectOffset(RealmFrameBorder,RealmFrameBorder,RealmFrameBorder,RealmFrameBorder)};s.normal.background=t;
            if(edgeOnly)realmEdgeStyle=s;else realmFrameStyle=s;return s;
        }

        // r: the frame's outer edge. alpha fades the whole panel; lit brightens the gold (chosen or hovered); edgeOnly leaves the
        // middle clear; leaves adds the corner flourishes (whole screens and large panels).
        void RealmFrame(Rect r,float alpha=1f,bool lit=false,bool edgeOnly=false,bool leaves=false)
        {
            if(Event.current.type!=EventType.Repaint||r.width<4||r.height<4)return;
            var old=GUI.color;var tint=lit?new Color(1.3f,1.18f,.95f,old.a*alpha):new Color(old.r,old.g,old.b,old.a*alpha);
            var s=RealmFrameStyle(edgeOnly);
            if(s==null||r.width<2*RealmFrameBorder+2||r.height<2*RealmFrameBorder+2)
            {
                // Small boxes (and no art): the same double line drawn in code, without the notch.
                GUI.color=tint;var g=lit?new Color(.9f,.74f,.42f):RealmFrameGold;
                if(!edgeOnly)Fill(r,RealmFrameNavy);
                Fill(new Rect(r.x,r.y,r.width,1.5f),g);Fill(new Rect(r.x,r.yMax-1.5f,r.width,1.5f),g);Fill(new Rect(r.x,r.y,1.5f,r.height),g);Fill(new Rect(r.xMax-1.5f,r.y,1.5f,r.height),g);
                if(r.width>14&&r.height>14){var f=new Color(g.r,g.g,g.b,.45f);var i=new Rect(r.x+3.5f,r.y+3.5f,r.width-7,r.height-7);
                    Fill(new Rect(i.x,i.y,i.width,1),f);Fill(new Rect(i.x,i.yMax-1,i.width,1),f);Fill(new Rect(i.x,i.y,1,i.height),f);Fill(new Rect(i.xMax-1,i.y,1,i.height),f);}
                GUI.color=old;return;
            }
            GUI.color=tint;s.Draw(r,false,false,false,false);
            if(leaves&&r.width>=160&&r.height>=120)
            {
                var leaf=UiTex("frame-leaf");
                if(leaf!=null)
                {
                    float w=leaf.width,h=leaf.height,inset=4;
                    GUI.DrawTextureWithTexCoords(new Rect(r.x+inset,r.y+inset,w,h),leaf,new Rect(0,0,1,1));
                    GUI.DrawTextureWithTexCoords(new Rect(r.xMax-inset-w,r.y+inset,w,h),leaf,new Rect(1,0,-1,1));
                    GUI.DrawTextureWithTexCoords(new Rect(r.x+inset,r.yMax-inset-h,w,h),leaf,new Rect(0,1,1,-1));
                    GUI.DrawTextureWithTexCoords(new Rect(r.xMax-inset-w,r.yMax-inset-h,w,h),leaf,new Rect(1,1,-1,-1));
                }
            }
            GUI.color=old;
        }
    }
}
