"""Cuts the twelve gateway designs (owner's archive, 1 Dec 2026) into map sprites: the same box from the dormant and active
panels (so activation never moves the site), a soft superelliptic edge so the patch melts into the tile, the baked-in warrior
painted out where a box would catch it, and a glow layer that is the active picture only where it differs from the dormant one
(the aperture). Also copies the whole panels for the discovery screen and gate panels. usage: gate_cut.py <out Resources dir> [preview]"""
import os,sys,json
import numpy as np
from PIL import Image
G="/mnt/c/Users/Matth/AppData/Local/Temp/claude/gateways-zip/Gateways/"
OUT=sys.argv[1];HERE=os.path.dirname(os.path.abspath(__file__))
# folder: (box x0,y0,x1,y1), erase boxes, anchor (ground point in panel pixels)
D={"01-Broken-Arch":((160,165,355,325),[],(255,292)),
   "02-Sunken-Steps":((100,150,360,440),[],(245,305)),
   "03-Mountain-Shutter":((150,120,340,390),[],(240,335)),
   "04-Broken-Ring":((170,115,385,305),[],(262,282)),
   "05-Jungle-Blades":((160,120,335,290),[],(247,268)),
   "06-Shoreline-Iris":((105,185,315,320),[],(210,255)),
   "07-Old-Shaft":((120,135,385,355),[],(258,300)),
   "08-Buried-Frames":((60,90,450,350),[],(258,315)),
   "09-Unsealed-Barrow":((110,165,445,355),[],(278,300)),
   "10-Drowned-Passage":((70,120,400,380),[],(235,300)),
   "11-Deep-Lift":((90,135,440,330),[(90,135,140,174)],(245,255)),
   "12-Weightless-Seal":((130,80,410,330),[],(262,300))}
os.makedirs(OUT+"/Gates",exist_ok=True);meta={}
def feather(w,h):
    y,x=np.mgrid[0:h,0:w];nx=(x+.5)/w*2-1;ny=(y+.5)/h*2-1;r=(np.abs(nx)**3+np.abs(ny)**3)**(1/3)
    t=np.clip((r-.72)/(1-.72),0,1);return 1-t*t*(3-2*t)
for n,(box,erase,anc) in D.items():
    k=int(n[:2]);x0,y0,x1,y1=box;dm=np.asarray(Image.open(G+n+"/Dormant.png").convert("RGB")).astype(np.float32);ac=np.asarray(Image.open(G+n+"/Active.png").convert("RGB")).astype(np.float32)
    dm=dm[y0:y1,x0:x1];ac=ac[y0:y1,x0:x1];h,w=dm.shape[:2];a=feather(w,h)
    for ex0,ey0,ex1,ey1 in erase:a[max(0,ey0-y0):ey1-y0,max(0,ex0-x0):ex1-x0]=0
    diff=np.abs(ac-dm).max(-1);glow=np.clip((diff-28)/50,0,1)
    # one pixel of growth so the glow covers the aperture's edge, then softened
    g2=glow.copy();g2[1:]=np.maximum(g2[1:],glow[:-1]*.7);g2[:-1]=np.maximum(g2[:-1],glow[1:]*.7);g2[:,1:]=np.maximum(g2[:,1:],glow[:,:-1]*.7);g2[:,:-1]=np.maximum(g2[:,:-1],glow[:,1:]*.7)
    for name,rgb,al in (("dormant",dm,a),("active",ac,a),("glow",ac,a*g2)):
        Image.fromarray(np.dstack([rgb,al*255]).astype(np.uint8),"RGBA").save(f"{OUT}/Gates/gate-{k:02d}-{name}.png")
    Image.open(G+n+"/Dormant.png").save(f"{OUT}/Gates/gate-{k:02d}-panel-dormant.png");Image.open(G+n+"/Active.png").save(f"{OUT}/Gates/gate-{k:02d}-panel-active.png")
    meta[k]={"w":w,"h":h,"ax":anc[0]-x0,"ay":anc[1]-y0,"aperture":float((glow>.5).mean())}
    print(k,n,w,h,"anchor",anc[0]-x0,anc[1]-y0,"aperture %.1f%%"%(100*meta[k]["aperture"]))
json.dump(meta,open(HERE+"/gate_meta.json","w"),indent=1)
if len(sys.argv)>2:
    C=260;im=Image.new("RGB",(C*6,C*4),(60,80,55))
    for i,k in enumerate(range(1,13)):
        for j,name in enumerate(("dormant","active")):
            s=Image.open(f"{OUT}/Gates/gate-{k:02d}-{name}.png");s.thumbnail((C-6,C-6));im.paste(s,((i%6)*C+3,(i//6*2+j)*C+3),s)
    im.save(HERE+"/gate-cuts.png")
