using System;
using System.Collections.Generic;

namespace ParadigmRealm
{
    // Procedural 16-bit style art for the horizontal three-quarter map: square-grid tiles drawn as 64 x 48 rectangles in level
    // rows, with raised scenery standing up over the row behind. Land and water are level; biomes and coasts blend organically.
    // Pure C#, no Unity types, so the harness can run it.
    // Colours are packed 0xAARRGGBB. Light comes from the top left; every ramp runs dark to light; shapes get a dark outline.
    public sealed class PixelCanvas
    {
        public readonly int w,h;public readonly uint[] p;
        public PixelCanvas(int w,int h){this.w=w;this.h=h;p=new uint[w*h];}
        public uint Get(int x,int y){return x>=0&&y>=0&&x<w&&y<h?p[y*w+x]:0u;}
        public void Set(int x,int y,uint c){if(x>=0&&y>=0&&x<w&&y<h)p[y*w+x]=c;}
        public void Over(int x,int y,uint c){if(x>=0&&y>=0&&x<w&&y<h&&(c>>24)>0)p[y*w+x]=c;}
    }

    public static partial class PixelArt
    {
        // TW x TH = one tile on screen at zoom 64; CW x CH = composed ground (the same size: land and water are level);
        // sprites are SW x SH with the tile centre at (AX,AY). Elev stays 0 (no step between land and sea, owner request).
        public const int TW=48,TH=48,SW=64,SH=64,AX=32,AY=40,CW=TW,CH=TH,Elev=0;
        // Diagonal (isometric) view, as in the owner's mockup (30 Oct 2026): each square grid tile of TW x TH is drawn as a DW x DH diamond.
        public const int DW=64,DH=32;
        // Screen mapping shared by the renderer and the checks: tile (i,j) centre relative to the camera, and its inverse.
        // Diagonal view: moving east (i) goes down-right on screen, moving south (j) goes down-left; tw is a diamond's screen width.
        // Staggered rows (World.mapShape 2): tile (x,y) is centred at column x + y%2/2 and half-row y; cx, cy is the camera in
        // the same units. Picking tries the rows around the point and keeps the diamond the point lies deepest inside.
        public static void StaggerScreenOf(double x,int y,double cx,double cy,double tw,out double sx,out double sy){sx=(x+(y&1)*.5-cx)*tw;sy=(y-cy)*tw*DH/DW/2;}
        public static void StaggerPickOf(double dx,double dy,double cx,double cy,double tw,out int x,out int y)
        {
            double th=tw*DH/DW,fy=cy+dy/(th/2),best=double.MaxValue;x=0;y=(int)Math.Round(fy);
            for(int r=(int)Math.Floor(fy)-1;r<=(int)Math.Floor(fy)+2;r++)
            {
                int c=(int)Math.Round(cx+dx/tw-(r&1)*.5);double ox=(c+(r&1)*.5-cx)*tw-dx,oy=(r-cy)*th/2-dy,m=Math.Abs(ox)/(tw/2)+Math.Abs(oy)/(th/2);
                if(m<best){best=m;x=c;y=r;}
            }
        }
        // Hex grid: a pointed-top hexagon HW wide and HH tall, foreshortened for the three-quarter view; rows are HR apart.
        public const int HW=64,HH=40,HR=30;
        const double HexYScale=HW*0.8660254/HR; // stretches y so hexagons become regular: nearest centre is then the tile under a point
        public static void HexScreenOf(double x,int y,double cx,double cy,double tw,out double sx,out double sy){sx=(x+(y&1)*.5-cx)*tw;sy=(y-cy)*tw*HR/HW;}
        public static void HexPickOf(double dx,double dy,double cx,double cy,double tw,out int x,out int y)
        {
            double row=tw*HR/HW,fy=cy+dy/row,best=double.MaxValue;x=0;y=(int)Math.Round(fy);
            for(int r=(int)Math.Floor(fy)-1;r<=(int)Math.Floor(fy)+2;r++)
            {
                int c=(int)Math.Round(cx+dx/tw-(r&1)*.5);double ox=(c+(r&1)*.5-cx)*tw-dx,oy=((r-cy)*row-dy)*HexYScale,m=ox*ox+oy*oy;
                if(m<best){best=m;x=c;y=r;}
            }
        }
        // Inside a hexagon of screen width tw, for a point relative to its centre.
        public static bool InHex(double dx,double dy,double tw,double reach=0){double k=tw/HW;return Math.Abs(dy)+Math.Abs(dx)*10.0/32<=20*k+reach&&Math.Abs(dx)<=32*k+reach;}
        // Reshapes a square tile picture (farms, fog, tints) into the hexagon, nearest pixel.
        public static PixelCanvas ToHex(PixelCanvas square)
        {
            var d=new PixelCanvas(HW,HH);
            for(int py=0;py<HH;py++)for(int px=0;px<HW;px++)
            {
                if(!InHex(px+.5-HW/2.0,py+.5-HH/2.0,HW,.6))continue;
                d.Set(px,py,square.Get(Math.Min(square.w-1,(px*square.w)/HW),Math.Min(square.h-1,(py*square.h)/HH)));
            }
            return d;
        }
        static readonly int[] HexEdgeX={32,16,-16,-32,-16,16},HexEdgeY={0,15,15,0,-15,-15}; // edge midpoints: E, SE, SW, W, NW, NE
        // How far along towards an edge a point is: 0 at the centre, 1 on the edge.
        static double HexReach(double x,double y,int k){double ny=HexEdgeY[k]*HexYScale,nx=HexEdgeX[k];return (x*nx+y*HexYScale*ny)/(nx*nx+ny*ny);}
        static readonly Dictionary<int,PixelCanvas> hexMisc=new Dictionary<int,PixelCanvas>();
        // Border along one edge (0..5: E, SE, SW, W, NW, NE; white, tinted when drawn), or 6 the selection outline.
        public static PixelCanvas HexEdge(int kind)
        {
            PixelCanvas cv;if(hexMisc.TryGetValue(kind,out cv))return cv;cv=new PixelCanvas(HW,HH);
            for(int py=0;py<HH;py++)for(int px=0;px<HW;px++)
            {
                double x=px+.5-HW/2.0,y=py+.5-HH/2.0;if(!InHex(x,y,HW,.6))continue;
                double top=0;int side=0;for(int k=0;k<6;k++){double e=HexReach(x,y,k);if(e>top){top=e;side=k;}}
                if(kind==6){if(top>.9)cv.Set(px,py,Rgb(255,222,120));continue;}
                if(side!=kind)continue;double core=1-top;
                // Bold borders (owner request, 6 Nov 2026): a thick bright band, a dark rim on its inner side, then the glow.
                if(core<.17)cv.Set(px,py,Rgb(255,255,255));
                else if(core<.21)cv.Set(px,py,Rgb(30,30,30,250));
                else if(core<.40)cv.Set(px,py,Rgb(255,255,255,(int)(160*(1-(core-.21)/.19))));
            }
            hexMisc[kind]=cv;return cv;
        }
        static readonly System.Collections.Concurrent.ConcurrentDictionary<int,PixelCanvas> hexRoads=new System.Collections.Concurrent.ConcurrentDictionary<int,PixelCanvas>();
        // mask bits follow the six directions E, SE, SW, W, NW, NE.
        // high: the arms of mask that are highway (Highways.cs); 64 where only the middle of the tile is.
        public static PixelCanvas HexRoad(int mask,int era=0,int look=0,int fine=1,int high=0)
        {
            int key=mask|era<<8|look<<12|fine<<20|high<<24;PixelCanvas cv;if(hexRoads.TryGetValue(key,out cv))return cv;
            var ex=new double[6];var ey=new double[6];for(int k=0;k<6;k++){ex[k]=HW/2.0+HexEdgeX[k];ey[k]=HH/2.0+HexEdgeY[k];}
            cv=PaintRoad(HW,HH,HW/2.0,HH/2.0,ex,ey,mask,era,1.25,look,null,null,null,0,0,false,null,0,0,fine,high);hexRoads[key]=cv;return cv;
        }
        // ---------- roads through the ages (owner request, 11 Nov 2026) ----------
        // A road is built the way its owner's age built roads, after the history of road making (History of road transport and
        // Roman roads, Wikipedia; Pavement Interactive, "Pavement history"):
        //  0 Dawn Age: a beaten earth track worn by feet, hooves and sledges; nothing is built, the edges are ragged.
        //  1 Classical Age: the Roman paved road: fitted stone slabs on a deep bed, cambered, between raised kerb stones.
        //  2 Medieval Age: the paving is no longer kept up: a rutted cart road of mud with stretches of cobble.
        //  3 Industrial Age: macadam (McAdam, about 1820): graded crushed stone, cambered, a drainage ditch on each side.
        //  4 Modern Age: asphalt with painted edge lines and centre dashes, on gravel shoulders.
        //  5 Dimensional Age: a seamless pale causeway edged with strips of light.
        // The line itself is laid out as a road is: two arms join in one smooth bend through the tile, and any others branch from it.
        public const int RoadEras=6;
        // Roads are drawn at this share of their design width. 1.05 until 27 Nov 2026, then a third narrower (owner request: "they're too
        // imposing on the landscape"); the pattern along the road (paving slabs, dashes, rails) keeps its old spacing (RoadPattern).
        const double RoadWidth=.70,RoadPattern=1.05;
        // Thinner, and moving with the land (owner request, 11 Nov 2026, later): the line wanders from side to side as a road does
        // that follows the lie of the ground, in one of four ways chosen by its tile (look bits 0-1), and still meets the next tile at
        // the middle of the shared edge. On a river tile (look bit 2) the road runs straight and the stretch over the middle of the
        // tile is a bridge with rails: timber in the Dawn Age, stone until the Industrial Age, steel after.
        public const int RoadBridge=4;
        // A town's own tile (owner request, 27 Nov 2026: "roads should not cross over cities"): each road arrives from its edge and
        // stops at the outskirts, under the edge of the town picture; nothing runs through the middle.
        public const int RoadStub=8;
        static PixelCanvas PaintRoad(int w,int h,double cx,double cy,double[] ex,double[] ey,int mask,int era,double squash,int look=0,PixelCanvas river=null,double[] riverDist=null,Func<int,int,bool> onTile=null,double dryX=0,double dryY=0,bool ford=false,List<List<double[]>> laid=null,double laidX=0,double laidY=0,int fine=1,int high=0)
        {
            // Which arms are highway, point by point: a road through the tile may change from one to the other at its middle.
            var ph=new List<bool>();Func<int,bool> hi=k=>k>=0&&k<6?(high>>k&1)!=0:high!=0;int headArm=-1,tailArm=-1;
            // fine: how many pixels of the picture to one design pixel. The map's roads are painted at RoadFine, in whole tones and with a
            // smooth outline (RoadTexel); until 29 Dec 2026 they were painted finer and softened
            // (owner, 13 Dec 2026, night: "the roads look extremely pixelated"); the checks read the plain 1:1 picture.
            var cv=new PixelCanvas(w*fine,h*fine);var arms=new List<int>();for(int k=0;k<ex.Length;k++)if((mask&(1<<k))!=0)arms.Add(k);
            // Where three or more roads meet, a crossroads (owner, 13 Dec 2026, after Carcassonne, where roads end and meet at a
            // marked place): a small widened patch of the road's own surface where the branches join, with a milestone beside it.
            bool hub=false;double hx=cx,hy=cy;
            var px=new List<double>();var py=new List<double>();var pa=new List<double>();var pt=new List<double>();
            Action<double,double,double,double,double,double> curve=(x0,y0,x1,y1,x2,y2)=>
            {double along=0,lx=x0,ly=y0;bool bridge=(look&RoadBridge)!=0;double sway=bridge?0:((look&1)==0?1:-1)*((look&2)==0?2.3:3.3);
             for(int i=0;i<=80;i++){double t=i/80.0,a=(1-t)*(1-t),b=2*t*(1-t),c=t*t,x=a*x0+b*x1+c*x2,y=a*y0+b*y1+c*y2;
                {double tx=2*(1-t)*(x1-x0)+2*t*(x2-x1),ty=2*(1-t)*(y1-y0)+2*t*(y2-y1),tl=Math.Sqrt(tx*tx+ty*ty),sw=Math.Sin(t*Math.PI);sw=sw*sw*Math.Sin(t*Math.PI*2)*sway;if(tl>0){x+=-ty/tl*sw;y+=tx/tl*sw/squash;}}
                along+=Math.Sqrt((x-lx)*(x-lx)+(y-ly)*(y-ly)*squash*squash);
                double gx=2*(1-t)*(x1-x0)+2*t*(x2-x1),gy=(2*(1-t)*(y1-y0)+2*t*(y2-y1))*squash;lx=x;ly=y;px.Add(x);py.Add(y);pa.Add(along);pt.Add(Math.Atan2(gy,gx));ph.Add(hi(i<=40?headArm:tailArm));}};
            // On a river tile the line is found, not drawn: the cheapest way over ground that is dear near the water and dearest on
            // it (see RiverRoad). line() lays a found way down as the road's centre line.
            Action<List<double[]>> line=pts=>{double along=0;for(int i=0;i<pts.Count;i++){var a=pts[Math.Max(0,i-1)];var b=pts[Math.Min(pts.Count-1,i+1)];if(i>0)along+=Math.Sqrt((pts[i][0]-pts[i-1][0])*(pts[i][0]-pts[i-1][0])+(pts[i][1]-pts[i-1][1])*(pts[i][1]-pts[i-1][1])*squash*squash);px.Add(pts[i][0]);py.Add(pts[i][1]);pa.Add(along);pt.Add(Math.Atan2((b[1]-a[1])*squash,b[0]-a[0]));ph.Add(hi(i*2<=pts.Count?headArm:tailArm));}};
            // On a farm tile the lines are found beforehand, round the fields (FarmRoads.cs), and only laid down here.
            if(laid!=null){for(int k=0;k<laid.Count;k++)if(laid[k].Count>1){headArm=tailArm=k;line(laid[k]);}if(arms.Count>=3&&NewLook.On){hub=true;hx=laidX;hy=laidY;}}
            else if(river!=null)
            {
                if(arms.Count==0)return cv;
                headArm=tailArm=arms[0];if(arms.Count==1)line(BankPath(riverDist,onTile,w,h,ex[arms[0]],ey[arms[0]],dryX,dryY,squash));
                else
                {
                    int a0=arms[0],a1=arms[1];double best=9;
                    foreach(int i in arms)foreach(int j in arms){if(j<=i)continue;double ix=ex[i]-cx,iy=ey[i]-cy,jx=ex[j]-cx,jy=ey[j]-cy,dot=(ix*jx+iy*jy)/Math.Sqrt((ix*ix+iy*iy)*(jx*jx+jy*jy));if(dot<best){best=dot;a0=i;a1=j;}}
                    var main=BankPath(riverDist,onTile,w,h,ex[a0],ey[a0],ex[a1],ey[a1],squash);headArm=a0;tailArm=a1;line(main);var mid=main[main.Count/2];
                    foreach(int k in arms)if(k!=a0&&k!=a1&&(headArm=tailArm=k)>=0)line(BankPath(riverDist,onTile,w,h,ex[k],ey[k],mid[0],mid[1],squash));
                }
            }
            else if((look&RoadStub)!=0){foreach(int k in arms){headArm=tailArm=k;double tx=ex[k]+(cx-ex[k])*.3,ty=ey[k]+(cy-ey[k])*.3;curve(ex[k],ey[k],(ex[k]+tx)/2,(ey[k]+ty)/2,tx,ty);}}
            else if(arms.Count==0)curve(cx-3,cy,cx,cy,cx+3,cy);
            else if(arms.Count==1&&(headArm=tailArm=arms[0])>=0)curve(ex[arms[0]],ey[arms[0]],(ex[arms[0]]+cx)/2,(ey[arms[0]]+cy)/2,cx,cy);
            else
            {
                // The through road is the pair of arms most nearly opposite each other; the others branch from its middle.
                int a0=arms[0],a1=arms[1];double best=9;
                foreach(int i in arms)foreach(int j in arms){if(j<=i)continue;double ix=ex[i]-cx,iy=ey[i]-cy,jx=ex[j]-cx,jy=ey[j]-cy,dot=(ix*jx+iy*jy)/Math.Sqrt((ix*ix+iy*iy)*(jx*jx+jy*jy));if(dot<best){best=dot;a0=i;a1=j;}}
                headArm=a0;tailArm=a1;curve(ex[a0],ey[a0],cx,cy,ex[a1],ey[a1]);double mx=.25*ex[a0]+.5*cx+.25*ex[a1],my=.25*ey[a0]+.5*cy+.25*ey[a1];
                if(arms.Count>=3&&NewLook.On&&(look&(RoadBridge|RoadStub))==0){hub=true;hx=mx;hy=my;}
                foreach(int k in arms)if(k!=a0&&k!=a1&&(headArm=tailArm=k)>=0)curve(ex[k],ey[k],(ex[k]+cx)/2,(ey[k]+cy)/2,mx,my);
            }
            if((high&64)!=0)for(int i=0;i<px.Count;i++)ph[i]=arms.TrueForAll(k=>{double dx=px[i]-ex[k],dy=(py[i]-ey[k])*squash;return dx*dx+dy*dy>100;});
            bool crisp=fine>1,hexagon=squash!=1;double stoneX=0,stoneY=0;
            if(crisp)
            {
                // Each road runs straight on a little past the edge of its tile, where the picture is cut: so its sides meet the next tile's, with no end drawn round.
                if((look&RoadStub)==0||arms.Count>0){int laidTo=px.Count;foreach(int k in arms){double ux=ex[k]-cx,uy=(ey[k]-cy)*squash,mx=0,my=0;int near=0;for(int i=0;i<laidTo;i++){double dx=ex[k]-px[i],dy=(ey[k]-py[i])*squash;if(dx*dx+dy*dy<9){mx+=dx;my+=dy;near++;}}double turn=mx*ux+my*uy;if(near>2&&turn>0&&turn*turn>.4*(mx*mx+my*my)*(ux*ux+uy*uy)){ux=mx;uy=my;}/* the way it was going, unless it had turned sharply there */double ul=Math.Sqrt(ux*ux+uy*uy);if(ul<1)continue;ux/=ul;uy/=ul;for(int j=1;j<=8;j++){px.Add(ex[k]+ux*j*.5);py.Add(ey[k]+uy*j*.5/squash);pa.Add(j*.5);pt.Add(Math.Atan2(uy,ux));ph.Add(hi(k));}}}
                // The milestone stands clear of every road: up and to the right of the crossroads if there is room, or the nearest place that has it.
                if(hub){double most=-1;foreach(var at in new[]{new[]{3.6,-2.6},new[]{-3.6,-2.6},new[]{0,-3.8},new[]{4.6,2.4},new[]{-4.6,2.4}}){double near=99;for(int i=0;i<px.Count;i++){double dx=hx+at[0]-px[i],dy=(hy+at[1]-py[i])*squash;near=Math.Min(near,Math.Sqrt(dx*dx+dy*dy));}if(near>most+.8){most=near;stoneX=hx+at[0];stoneY=hy+at[1];}}}
            }
            // Which points of the line can be the nearest to a pixel, block by block of the picture; none where the line is too far off to be
            // seen. Every pixel used to be measured against every point, up to 25 ms for one picture (30 Dec 2026). RoadsChecks: the same picture.
            int blocks=(w*fine+7)/8;var nearby=new int[blocks][];var points=new int[px.Count];int blockRow=-1;for(int i=0;i<points.Length;i++)points[i]=i;var off=new double[px.Count];
            for(int Y=0;Y<h*fine;Y++)for(int X=0;X<w*fine;X++)
            {
                int x=X/fine,y=Y/fine;double fx=(X+.5)/fine,fy=(Y+.5)/fine;
                double best=99,near=99,along=0,side=1,ox=0,oy=0,way=0;bool grand=false;if(crisp&&hexagon&&!InHex(fx-cx,fy-cy,HW,.35))continue;
                if(blockRow!=Y/8){blockRow=Y/8;for(int b=0;b<blocks;b++)nearby[b]=null;}
                var some=nearby[X/8];
                if(some==null)
                {
                    if(RoadPlainly)some=points;
                    else
                    {
                        double mx=(X/8*8+4.0)/fine,my=(Y/8*8+4.0)/fine,reach=Math.Sqrt(1+squash*squash)*4.0/fine+.01,least=1e9,close=1e9;int count=0;
                        for(int i=0;i<px.Count;i++){double dx=mx-px[i],dy=(my-py[i])*squash,d=Math.Sqrt(dx*dx+dy*dy);close=Math.Min(close,d);off[i]=ph[i]?d/HighwayWide:d;least=Math.Min(least,off[i]);}
                        if(close-reach>5.5)some=new int[0];else{for(int i=0;i<px.Count;i++)if(off[i]<=least+2*reach)count++;some=new int[count];count=0;for(int i=0;i<px.Count;i++)if(off[i]<=least+2*reach)some[count++]=i;}
                    }
                    nearby[X/8]=some;
                }
                if(some.Length==0)continue;
                foreach(int i in some){double dx=fx-px[i],dy=(fy-py[i])*squash,d=dx*dx+dy*dy,by=ph[i]?d/(HighwayWide*HighwayWide):d;if(by<near){near=by;grand=ph[i];best=d;ox=dx;oy=dy;way=pt[i];along=pa[i];side=Math.Cos(pt[i])*dy-Math.Sin(pt[i])*dx>=0?1:-1;}}
                if(best>30)continue;double dd=Math.Sqrt(best)/RoadWidth;uint c;
                if(crisp)
                {
                    // The line is known by points: between two of them the distance is taken to the line itself, or thin marks came and went like a bar code.
                    double run=Math.Cos(way)*ox+Math.Sin(way)*oy;if(Math.Abs(run)<.7){dd=Math.Abs(Math.Cos(way)*oy-Math.Sin(way)*ox)/RoadWidth;along+=run;}
                    double half=grand?HighwayHalf:RoadHalf(era,along),inset=half-dd,low=ox*.5+oy*.86;bool plain=false;
                    if(hub){double qx=fx-hx,qy=(fy-hy)*squash,r=Math.Sqrt(qx*qx+qy*qy)/RoadWidth,round=half+.8-r;plain=r<half+.4;if(round>inset){inset=round;low=qx*.5+qy*.86;}}
                    c=inset<=0?0:grand?HighwayTexel(era,dd,inset,low>0,side,along/RoadPattern,plain,fx,fy):RoadTexel(era,dd,inset,low>0,side,along/RoadPattern,plain,fx,fy);
                    if(hub){double mx=fx-stoneX,my=fy-stoneY;if(Math.Abs(mx)<.5&&my<=.5&&my>-1.5)c=my<-1?Rgb(240,236,222):mx<0?Rgb(196,192,180):Rgb(150,146,136);else if(mx>=-.5&&mx<1&&my>.5&&my<1)c=Rgb(52,48,44);}
                }
                else c=RoadPixel(era,dd,side,along/RoadPattern,X,Y);
                if(hub&&!crisp)
                {
                    double qx=fx-hx,qy=(fy-hy)*squash,r=Math.Sqrt(qx*qx+qy*qy)/RoadWidth;
                    // The patch: plain surface inside, the road's own edge (kerb, ditch or ragged earth) round its rim.
                    if(c==0&&r<=4.4){double half=era==0?1.6:era==1?2.7:era==2?2.2:2.9;c=r<=3.5?RoadPixel(era,.7,1,2.0,X,Y):RoadPixel(era,half-.3+(r-3.5)/.9*.25,1,2.0,X,Y);}
                    // The milestone, just off the carriageway to the north-east: two pixels of pale stone on a dark foot.
                    int sx0=(int)Math.Floor(hx+5.5*RoadWidth),sy0=(int)Math.Floor(hy-4.5*RoadWidth/squash);
                    if(x==sx0&&(y==sy0||y==sy0-1))c=y==sy0?Rgb(150,146,136):Rgb(226,222,208);else if(x==sx0&&y==sy0+1)c=Rgb(52,48,44);
                }
                // A ford (no Bridge Building yet): the road stops at each bank and a line of stepping stones crosses the water.
                if(ford&&river!=null&&riverDist[y*w+x]<=1.2){if((river.Get(x,y)>>24)!=0&&dd<=1.5&&((int)Math.Floor(along/1.7)&1)==0)cv.Set(X,Y,dd<=.8?Rgb(172,168,158):Rgb(116,114,110));continue;}
                if(river!=null?riverDist[y*w+x]<=1.7:(look&RoadBridge)!=0){double bx=(fx-cx)/11.0,by=(fy-cy)*squash/9.0;if((river!=null||bx*bx+by*by<=1)&&dd<=(grand?HighwayHalf+.8:3.4)){
                    if(dd>(grand?HighwayHalf-.1:2.5))c=era==0?Rgb(86,60,36):era<3?Rgb(120,116,112):Rgb(66,72,84);
                    else if(era==0&&!grand)c=((int)Math.Floor(along/1.2)&1)==0?Rgb(152,114,72):Rgb(126,92,56);
                    else if(c==0)c=era<3?Rgb(150,146,140):Rgb(96,100,108);}}
                if(c!=0)cv.Set(X,Y,c);
            }
            return cv;
        }
        // Two pixels to a design pixel, the size of the ground's own grain (SandGround.Texel). Owner, 29 Dec 2026: "Sharpen the roads", after the
        // farms; they had been painted at four and smoothed since "the roads look extremely pixelated" (13 Dec), which was the coarse, speckled
        // picture of one pixel: so no speckle, no holes in an edge and a smooth outline here.
        public const int RoadFine=2;internal static bool RoadPlainly;/* for the check: measure every point */internal static void ForgetRoads(){hexRoads.Clear();}
        // Half a road's width in RoadWidths: it wanders gently on the two earth roads.
        static double RoadHalf(int era,double along){switch(era){case 0:return 1.75+.4*VNoise(along/8.0,1,813);case 1:return 2.7;case 2:return 2.4+.3*VNoise(along/8.0,1,817);case 3:return 2.8;case 4:return 3.0;default:return 2.9;}}
        // A highway (owner order, 30 Dec 2026): half as wide again as a road and dressed with pale kerb stones on both sides, so that the main
        // arteries of a realm are told from its plain roads at any zoom. Each age builds its own: fitted slabs, cobbles between kerbs, a
        // turnpike with worn wheel ways, a motorway with a middle strip, a causeway with three lines of light.
        const double HighwayWide=1.5,HighwayHalf=4.1;
        static uint HighwayTexel(int era,double d,double inset,bool low,double side,double along,bool plain,double x,double y)
        {
            if(inset<.75)return low?(era==5?Rgb(40,120,160):Rgb(92,84,74)):era==5?Rgb(108,226,238):Rgb(214,206,186);
            if(inset<1.5&&era<5)return era==4?Rgb(226,224,212):Rgb(240,234,216);
            switch(era)
            {
                case 0:case 1:
                {
                    if(plain)return Rgb(190,180,158);double row=Math.Floor((d*side+HighwayHalf)/1.35),slab=along/3.0+row*.5;int id=(int)Math.Floor(slab);if(slab-id<.2)return Rgb(146,136,118);
                    double tone=Hsh(id,(int)row,815);return tone>.6?Rgb(204,194,172):tone>.25?Rgb(190,180,158):Rgb(174,164,144);
                }
                case 2:
                {
                    if(plain)return Rgb(154,148,140);double row=Math.Floor((d*side+HighwayHalf)/.95),stone=along/1.6+row*.5;double tone=Hsh((int)Math.Floor(stone),(int)row,817);return tone>.66?Rgb(168,162,152):tone>.3?Rgb(152,146,138):Rgb(132,126,120);
                }
                case 3:return !plain&&Math.Abs(d-1.35)<.5?Rgb(142,134,118):Rgb(178,170,152);
                case 4:return plain?Rgb(62,64,70):d<.6?Rgb(196,200,180):Math.Abs(d-1.7)<.36&&along/3.6-Math.Floor(along/3.6)<.5?Rgb(232,230,220):Rgb(62,64,70);
                default:return !plain&&d<.6?Rgb(108,226,238):d<1.2?Rgb(244,248,252):Rgb(210,218,232);
            }
        }
        // One pixel of a road on the map, in whole tones (ChatGPT advised on the colours). d: how far from the centre line; inset: how far inside
        // the edge; low: on the side away from the light, which has the dark rim; plain: at a crossroads, where no marks are laid.
        static uint RoadTexel(int era,double d,double inset,bool low,double side,double along,bool plain,double x,double y)
        {
            bool rim=inset<.8;double patch=VNoise(x/3.0,y/2.2,811);
            switch(era)
            {
                case 0:if(rim)return low?Rgb(112,82,52):Rgb(140,106,68);return !plain&&d<.55||patch>.78?Rgb(184,148,100):Rgb(160,124,80);
                case 1:
                {
                    if(rim)return low?Rgb(104,100,92):Rgb(206,202,188);if(plain)return Rgb(158,154,144);
                    double slab=along/2.8+(side>0?.5:0);int id=(int)Math.Floor(slab);if(slab-id<.22)return Rgb(122,119,112);double tone=Hsh(id,side>0?1:0,815);return tone>.6?Rgb(174,170,158):tone>.25?Rgb(158,154,144):Rgb(142,138,130);
                }
                case 2:if(rim)return low?Rgb(88,66,44):Rgb(120,94,62);if(!plain&&Math.Abs(d-1.0)<.4)return Rgb(98,74,50);return VNoise(along/9.0,3,819)>.55?Rgb(150,136,112):Rgb(146,116,78);
                case 3:if(rim)return low?Rgb(98,92,80):Rgb(150,142,126);return !plain&&d<.8||patch>.8?Rgb(188,180,162):Rgb(168,160,144);
                case 4:if(rim)return low?Rgb(176,172,158):Rgb(222,220,206);return !plain&&d<.5&&along/4.2-Math.Floor(along/4.2)<.55?Rgb(232,200,92):low&&inset<1.6?Rgb(48,50,56):Rgb(62,64,70);
                default:if(rim)return low?Rgb(48,150,184):Rgb(108,226,238);return !plain&&d<.5?Rgb(242,246,252):Rgb(204,212,226);
            }
        }
        // ---------- roads beside rivers (owner report, 11 Nov 2026: a road was painted along the river, on the water) ----------
        // Road builders keep a road off the water: it runs along the valley on the dry ground beside the river, clear of the bank,
        // and where it must cross it does so by the shortest way, square to the flow, because a square crossing is the shortest
        // and cheapest bridge and stands best against the current (highway location guidance, e.g. Texas DOT Hydraulic Design
        // Manual, "Location selection and orientation": align the crossing normal to the stream wherever possible).
        // So on a river tile the road is the cheapest path between its ends over a cost field: open ground is cheap, the strip
        // by the bank dear, the water dearest. The path therefore stays on one bank where both ends allow it and otherwise
        // crosses once, at right angles, and only that crossing is drawn as a bridge.
        // Two river tiles joined by both river and road cannot both use the middle of their shared edge, where the river runs, so
        // on such an edge (bit set in shifted) the road crosses the edge RoadBankShift pixels to one side: the same side seen from
        // either tile.
        public const double RoadBankShift=9;
        static readonly System.Collections.Concurrent.ConcurrentDictionary<string,PixelCanvas> riverRoads=new System.Collections.Concurrent.ConcurrentDictionary<string,PixelCanvas>();
        public static PixelCanvas RiverRoad(bool hex,int roadMask,int era,int riverMask,int variant,int shifted,bool ford=false,int fine=1,int high=0)
        {
            string key=(high>0?"H"+high+".":"")+(hex?"h":"s")+roadMask+"."+era+"."+riverMask+"."+variant+"."+shifted+(ford?"f":"")+(fine>1?"x"+fine:"");PixelCanvas cv;if(riverRoads.TryGetValue(key,out cv))return cv;
            int n=hex?6:8,w=hex?HW:TW,h=hex?HH:TH;double cx=w/2.0,cy=h/2.0,squash=hex?1.25:1;var ex=new double[n];var ey=new double[n];
            // The side it steps to is the river's left bank looking downstream, so a road following a river keeps to one bank and does
            // not cross back and forth. Bits 8 and up of shifted mark the edge the river leaves by; with none set the flow is not
            // known and a fixed side is used.
            bool flowKnown=(riverMask>>RiverDownShift&7)!=0;
            for(int k=0;k<n;k++){ex[k]=hex?cx+HexEdgeX[k]:RoadX[k]+.5;ey[k]=hex?cy+HexEdgeY[k]:RoadY[k]+.5;
                if((shifted&(1<<k))!=0){double vx=ex[k]-cx,vy=ey[k]-cy,vl=Math.Sqrt(vx*vx+vy*vy),sign=flowKnown?((shifted&(256<<k))!=0?1:-1):k<n/2?1:-1;ex[k]+=-vy/vl*RoadBankShift*sign;ey[k]+=vx/vl*RoadBankShift*sign/squash;}}
            var river=hex?HexRiver(riverMask,variant):River(riverMask,variant);var dist=RiverDistance(river);double fx,fy,room;DrySpot(hex,riverMask,variant,out fx,out fy,out room);
            Func<int,int,bool> on=(x,y)=>!hex||InHex(x+.5-HW/2.0,y+.5-HH/2.0,HW,-1.5);
            cv=PaintRoad(w,h,cx,cy,ex,ey,roadMask,era,squash,RoadBridge,river,dist,on,hex?fx*w:cx,hex?fy*h:cy,ford,null,0,0,fine,high);riverRoads[key]=cv;return cv;
        }
        // The cheapest way from one point of a river tile to another, as a smoothed line of points.
        static List<double[]> BankPath(double[] dist,Func<int,int,bool> onTile,int w,int h,double x0,double y0,double x1,double y1,double squash,double block=18,double outside=8)
        {
            Func<double,int,int> clamp=(v,max)=>Math.Max(0,Math.Min(max-1,(int)Math.Floor(v)));int sx=clamp(x0,w),sy=clamp(y0,h),gx=clamp(x1,w),gy=clamp(y1,h);
            var cost=new double[w*h];var from=new int[w*h];var done=new bool[w*h];for(int i=0;i<cost.Length;i++){cost[i]=1e18;from[i]=-1;}cost[sy*w+sx]=0;var open=new SortedSet<(double,int)>{(0,sy*w+sx)};// cheapest first, then the lowest place
            while(true)
            {
                if(open.Count==0)break;var first=open.Min;open.Remove(first);double low=first.Item1;int at=first.Item2;
                if(at==gy*w+gx)break;done[at]=true;int ax=at%w,ay=at/w;
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                {
                    if(dx==0&&dy==0)continue;int qx=ax+dx,qy=ay+dy;if(qx<0||qy<0||qx>=w||qy>=h)continue;int q=qy*w+qx;if(done[q])continue;
                    double near=dist[q],dear=near<=0?block:near<2.6?6:near<4.6?1.4:0;if(onTile!=null&&!onTile(qx,qy))dear+=outside;
                    double step=Math.Sqrt(dx*dx+dy*dy*squash*squash)*(1+dear),c=low+step;if(c<cost[q]){open.Remove((cost[q],q));cost[q]=c;from[q]=at;open.Add((c,q));}
                }
            }
            var pts=new List<double[]>();for(int at=gy*w+gx;at>=0;at=from[at])pts.Add(new[]{at%w+.5,at/w+.5});pts.Reverse();
            if(pts.Count==0)pts.Add(new[]{x0,y0});pts[0]=new[]{x0,y0};pts.Add(new[]{x1,y1});
            for(int pass=0;pass<6;pass++){var next=new List<double[]>(pts);for(int i=1;i<pts.Count-1;i++)next[i]=new[]{(pts[i-1][0]+2*pts[i][0]+pts[i+1][0])/4,(pts[i-1][1]+2*pts[i][1]+pts[i+1][1])/4};pts=next;}
            return pts;
        }
        // One pixel of road: d is the distance from the road's centre line, side which side of it, along the distance travelled.
        static uint RoadPixel(int era,double d,double side,double along,int x,int y)
        {
            double n=Hsh(x,y,811);
            switch(era)
            {
                case 0:{double half=1.6+.6*VNoise(along/5.0,side,813);if(d>half)return 0;if(d>half-.55)return n>.5?0:Rgb(108,82,52);
                    return d<.6?Rgb(178,142,94):n>.8?Rgb(122,94,60):Rgb(152,118,76);}
                case 1:{if(d>2.7)return 0;if(d>1.9)return ((int)Math.Floor(along/2.0)&1)==0?Rgb(208,204,190):Rgb(176,172,160);
                    double slab=along/2.6+(side>0?.5:0);int id=(int)Math.Floor(slab);if(slab-id<.2||d<.4&&(id&1)==0)return Rgb(86,84,86);
                    double tone=Hsh(id,side>0?1:0,815);return tone>.66?Rgb(162,160,154):tone>.33?Rgb(142,140,136):Rgb(126,124,122);}
                case 2:{double half=2.2+.4*VNoise(along/6.0,1,817);if(d>half)return 0;if(d>half-.6)return n>.5?Rgb(92,74,52):Rgb(110,90,62);
                    if(Math.Abs(d-.95)<.38)return Rgb(84,66,46);
                    if(VNoise(along/9.0,3,819)>.42)return n>.66?Rgb(166,154,134):n>.33?Rgb(140,128,110):Rgb(114,104,90);
                    return n>.7?Rgb(152,124,86):Rgb(134,108,74);}
                case 3:{if(d>2.9)return 0;if(d>2.3)return Rgb(74,66,54);
                    uint c=d<.8?Rgb(180,172,156):Rgb(160,152,138);return n>.85?Shade(c,1.1):n<.12?Shade(c,.88):c;}
                case 4:{if(d>3.0)return 0;if(d>2.6)return n>.5?Rgb(152,148,136):Rgb(132,128,118);
                    if(Math.Abs(d-2.05)<.3)return Rgb(228,228,220);
                    if(d<.5&&((int)Math.Floor(along/3.0)&1)==0)return Rgb(238,208,86);
                    return n>.9?Rgb(74,76,82):Rgb(56,58,64);}
                default:{if(d>2.9)return 0;if(d>2.3)return Rgb(40,60,92);
                    if(Math.Abs(d-1.6)<.35)return ((int)Math.Floor(along/2.0)&3)==0?Rgb(204,255,255):Rgb(92,222,236);
                    return d<.5?Rgb(238,242,250):Rgb(208,214,228);}
            }
        }
        // ---------- gateways set into the land (owner report, 11 Nov 2026) ----------
        // The ground a gateway stands on: a soft-edged clearing of trodden earth in the land's own colours, with a few worn
        // flagstones in the middle. 64 x 32, drawn under the gateway.
        static readonly Dictionary<int,PixelCanvas> gateGround=new Dictionary<int,PixelCanvas>();
        public static PixelCanvas GateClearing(int t)
        {
            PixelCanvas cv;if(gateGround.TryGetValue(t,out cv))return cv;cv=new PixelCanvas(64,32);if(t<0||t>=TerrainRamp.Length)t=0;var ramp=TerrainRamp[t];
            bool snow=t==8||t==13||t==14||t==15,dry=t==3||t==10||t==5||t==17||t==18;
            uint earth=snow?MixC(ramp[2],Rgb(150,152,156),.3):dry?Shade(ramp[1],.92):MixC(ramp[1],Rgb(104,84,58),.55);
            for(int y=0;y<32;y++)for(int x=0;x<64;x++)
            {
                double u=(x+.5-32)/32,v=(y+.5-16)/16,d=Math.Sqrt(u*u+v*v)+(VNoise(x/6.0,y/4.0,901+t)-.5)*.34;if(d>=1)continue;
                double a=Math.Min(1,(1-d)*2.1);a=a*a*(3-2*a)*.88;
                uint c=MixC(earth,ramp[2],VNoise(x/4.0,y/3.0,903)*.6);if(Hsh(x,y,905)>.93)c=Shade(c,.8);
                if(d<.5&&Hsh(x>>1,y>>1,907+t)>.74)c=MixC(c,Rgb(128,124,120),.5);
                cv.Set(x,y,Rgb(R(c),G(c),B(c),(int)(a*255)));
            }
            gateGround[t]=cv;return cv;
        }
        // What grows or drifts against the foot of a gateway: clumps of the land's own cover (ferns and bushes, sand, snow, loose
        // rock) along the two front edges of its platform, thickest at the corners and thinning toward the steps, which stay
        // clear. 64 x 32, drawn over the gateway.
        static readonly Dictionary<int,PixelCanvas> gateGrowth=new Dictionary<int,PixelCanvas>();
        public static PixelCanvas GateOvergrowth(int t)
        {
            PixelCanvas cv;if(gateGrowth.TryGetValue(t,out cv))return cv;cv=new PixelCanvas(64,32);if(t<0||t>=TerrainRamp.Length)t=0;var ramp=TerrainRamp[t];
            bool leafy=t==0||t==1||t==2||t==7||t==9||t==11||t==16||t==19||t==20;
            double[] along={-.2,-.06,.06,.18,.3,.42,.54,.64};
            for(int edge=0;edge<2;edge++)for(int n=0;n<along.Length;n++)
            {
                double f=along[n]+(Hsh(n,edge,911+t)-.5)*.07,x0=edge==0?9.5:54.5,cx=x0+(32-x0)*f+(Hsh(n,edge,913+t)-.5)*2,cy=9.5+(20.6-9.5)*f+2.2+(Hsh(n,edge,915+t)-.5)*2;
                double r=Math.Max(1.8,4.4-3.4*Math.Max(0,f))*(.8+.4*Hsh(n,edge,917+t));if(Hsh(n,edge,919+t)>.82&&f>.2)continue;
                for(int dy=-6;dy<=6;dy++)for(int dx=-6;dx<=6;dx++)
                {
                    double q=dx*dx/(r*r)+dy*dy/(r*r*.62);if(q>1)continue;int x=(int)Math.Round(cx)+dx,y=(int)Math.Round(cy)+dy;
                    double lit=.42-(dx+dy*1.3)/(r*3.2)+(Hsh(x,y,921)-.5)*.3;uint c=RampPick(ramp,lit);if(q>.72&&dy>0)c=Shade(c,.72);
                    cv.Set(x,y,c);
                }
                if(leafy)for(int b=0;b<3;b++){int bx=(int)Math.Round(cx+(b-1)*r*.6),top=(int)Math.Round(cy-r*.75)-1-(int)(Hsh(n*3+b,edge,923+t)*2.4);for(int y=top;y<=top+2;y++)cv.Set(bx,y,y==top?ramp[4]:ramp[3]);}
            }
            gateGrowth[t]=cv;return cv;
        }
        public static void ScreenOf(double i,double j,double camI,double camJ,double tw,out double sx,out double sy){double di=i-camI,dj=j-camJ;sx=(di-dj)*tw/2;sy=(di+dj)*tw*DH/DW/2;}
        public static void PickOf(double dx,double dy,double camI,double camJ,double tw,out int i,out int j){double a=dx/(tw/2),b=dy/(tw*DH/DW/2);i=(int)Math.Floor(camI+(a+b)/2+.5);j=(int)Math.Floor(camJ+(b-a)/2+.5);}
        // Reshapes a square grid-space tile picture (ground, roads, farms, borders) into its DW x DH diamond, nearest pixel, so
        // the pixel art stays crisp. The diamond reaches half a pixel past its edges so neighbouring tiles leave no gaps.
        public static PixelCanvas ToDiamond(PixelCanvas square)
        {
            var d=new PixelCanvas(DW,DH);double reach=.5+1.0/DH;
            for(int py=0;py<DH;py++)for(int px=0;px<DW;px++)
            {
                double x=px+.5-DW/2.0,y=py+.5-DH/2.0,fu=x/DW+y/DH,fv=y/DH-x/DW;
                if(Math.Abs(fu)>reach||Math.Abs(fv)>reach)continue;
                int sx=Math.Max(0,Math.Min(square.w-1,(int)((fu+.5)*square.w))),sy=Math.Max(0,Math.Min(square.h-1,(int)((fv+.5)*square.h)));
                d.Set(px,py,square.Get(sx,sy));
            }
            return d;
        }

        // ---------- colour and noise helpers ----------
        public static uint Rgb(int r,int g,int b,int a=255){return (uint)((a<<24)|(r<<16)|(g<<8)|b);}
        static int R(uint c){return (int)((c>>16)&255);}
        static int G(uint c){return (int)((c>>8)&255);}
        static int B(uint c){return (int)(c&255);}
        static int Clamp255(double v){return v<0?0:v>255?255:(int)v;}
        public static uint Shade(uint c,double f){return Rgb(Clamp255(R(c)*f),Clamp255(G(c)*f),Clamp255(B(c)*f));}
        static uint MixC(uint a,uint b,double t){return Rgb((int)(R(a)+(R(b)-R(a))*t),(int)(G(a)+(G(b)-G(a))*t),(int)(B(a)+(B(b)-B(a))*t));}
        static double Hsh(int x,int y,int s)
        {
            unchecked
            {
                uint h=(uint)(x*374761393+y*668265263+s*1442695041);
                h=(h^(h>>13))*1274126177u;h^=h>>16;
                return (h&0xFFFF)/65535.0;
            }
        }
        static double Smooth(double t){return t*t*(3-2*t);}
        static double VNoise(double x,double y,int s)
        {
            int ix=(int)Math.Floor(x),iy=(int)Math.Floor(y);double fx=Smooth(x-ix),fy=Smooth(y-iy);
            double a=Hsh(ix,iy,s),b=Hsh(ix+1,iy,s),c=Hsh(ix,iy+1,s),d=Hsh(ix+1,iy+1,s);
            return (a+(b-a)*fx)*(1-fy)+(c+(d-c)*fx)*fy;
        }
        static readonly int[,] Bayer={{0,8,2,10},{12,4,14,6},{3,11,1,9},{15,7,13,5}};
        static double Bay(int x,int y){return (Bayer[y&3,x&3]+.5)/16.0;}
        public static bool Inside(int x,int y){return x>=0&&y>=0&&x<TW&&y<TH;}
        static uint RampPick(uint[] r,double v){int i=(int)(Math.Max(0,Math.Min(.999,v))*r.Length);return r[i];}
        static uint[] Ramp(int a,int b,int c,int d,int e,int f,int g,int h,int i,int j,int k,int l,int m,int n,int o)
        {return new[]{Rgb(a,b,c),Rgb(d,e,f),Rgb(g,h,i),Rgb(j,k,l),Rgb(m,n,o)};}

        // ---------- palettes ----------
        static readonly uint[] Grass=Ramp(38,96,40,62,132,44,96,164,52,138,192,64,190,218,96);
        static readonly uint[] ForestGround=Ramp(22,62,36,32,84,42,46,108,48,66,130,54,96,152,64);
        static readonly uint[] Sand=Ramp(168,132,76,196,162,98,222,190,124,238,212,152,248,228,178);
        static readonly uint[] Water=Ramp(14,48,140,20,72,178,30,102,208,64,146,232,186,228,250);
        static readonly uint[] Lake=Ramp(20,70,100,28,96,124,40,122,142,66,150,160,116,186,182);
        static readonly uint[] Rock=Ramp(66,62,70,92,86,92,120,112,112,150,140,130,180,170,156);
        static readonly uint[] Mount=Ramp(84,78,64,110,102,80,134,124,96,158,146,112,184,170,130);
        static readonly uint[] Tundra=Ramp(96,110,100,122,136,122,150,162,146,184,194,180,222,230,224);
        static readonly uint[] Bog=Ramp(40,52,36,56,70,42,76,88,50,98,108,60,60,92,88);
        static readonly uint[] Waste=Ramp(70,58,50,94,80,66,120,104,84,148,130,104,176,156,126);
        static readonly uint[] Jungle=Ramp(16,52,36,24,76,44,34,100,52,50,126,56,76,150,66);
        static readonly uint[] SnowForest=Ramp(120,140,150,150,170,176,182,198,200,210,222,224,240,246,246);
        static readonly uint[] Ice=Ramp(150,184,206,176,204,222,204,226,238,230,242,248,250,254,255);
        static readonly uint[] Glacier=Ramp(110,150,184,140,178,208,176,208,230,210,230,244,240,250,255);
        static readonly uint[] Savanna=Ramp(150,126,56,178,152,66,202,176,80,222,198,104,238,218,134);
        static readonly uint[] Volcanic=Ramp(30,26,30,46,38,40,64,50,46,88,64,50,190,70,30);
        static readonly uint[] Mangrove=Ramp(30,66,52,42,88,60,60,110,64,84,132,72,60,120,120);
        static readonly uint[] Steppe=Ramp(122,128,64,148,154,76,172,176,92,196,198,112,218,214,138);
        static readonly uint[][] TerrainRamp={Grass,ForestGround,Grass,Sand,Water,Mount,Lake,Grass,Tundra,Bog,Waste,Jungle,Water,SnowForest,Ice,Glacier,Savanna,Volcanic,Rock,Mangrove,Steppe};
        static readonly int[] RampGroup={0,1,0,2,3,4,5,0,6,7,8,9,3,10,11,12,13,14,15,16,17}; // terrains sharing a group blend into each other without a seam
        public static bool IsWater(int t){return t==4||t==6||t==12;}
        public static int Group(int t){return RampGroup[t];}

        // The meadow painter's colours, shadow to sunlight, and a smooth mix between them.
        static readonly uint[] GrassPaint={Rgb(26,74,54),Rgb(42,104,50),Rgb(68,136,48),Rgb(102,164,54),Rgb(148,190,66),Rgb(198,216,104)};
        static uint PaintMix(uint[] paints,double v){double f=Math.Max(0,Math.Min(.9999,v))*(paints.Length-1);int i=(int)f;return MixC(paints[i],paints[i+1],f-i);}
        // Gently rolling ground under the grass: broad swells with smaller rises on them (0..1).
        static double GrassHeight(int x,int y,int s){return .62*VNoise(x/30.0,y/19.0,s+51)+.38*VNoise(x/12.0,y/8.0,s+53);}
        // ---------- ground textures (64 x 40 rectangles; noise is only slightly squashed vertically for the 3/4 view) ----------
        static uint BasePixel(int t,int x,int y,int variant,int frame)
        {
            var r=TerrainRamp[t];int s=t*131+variant*17;
            if(t==4||t==12||t==6)
            {
                double n=.6*VNoise(x/7.0,y/5.0,s)+.4*VNoise(x/2.5,y/2.0,s+3);
                double v=.2+n*.5+(Bay(x,y)-.5)*.14;
                uint c=RampPick(r,v);
                // short horizontal ripple dashes drifting with the frame
                int ph=(x+y*3+frame*3)%24;
                double wv=VNoise((x+frame*2)/9.0,y/3.0,s+9);
                if(ph<4&&wv>.5&&Hsh(x>>2,y,s+4)>.45)c=(ph>0&&ph<3)?r[3]:r[4];
                else if(ph>=4&&ph<6&&wv>.55&&Hsh(x>>2,y,s+4)>.45)c=r[0];
                // Small white wave marks scattered over open water, as in the gallery seas.
                if(Hsh(x+frame*3,y,s+11)>.99)c=Rgb(235,248,252);
                else if(VNoise(x/5.0,y/3.0,s+13)>.62&&Hsh(x>>1,y,s+14)>.86&&(y+frame)%3==0)c=Rgb(200,232,250);
                return c;
            }
            // Grassland, river meadows and hill turf (owner request, 31 Oct 2026: more natural, like a painting): soft broad patches
            // of warmer and cooler green, diagonal brush strokes, short grass-blade dabs and a few wild flowers, instead of
            // per-pixel speckle.
            if(t==0||t==7||t==2)
            {
                // Painted with depth (owner request, 11 Nov 2026: "more depth with a paint art design"), the way a landscape painter
                // builds a meadow: a smooth underpainting of rolling ground lit from the north-west, so rises catch the light and
                // hollows fall into cool shadow; over it two layers of short brush dabs, each one flat tone with a lit upper edge;
                // warm sunlit and cool clover-green passages; then grass tufts and drifts of wild flowers. Colours are mixed
                // smoothly between six paints instead of being picked from five flat steps.
                const int gs=3301;
                double h0=GrassHeight(x,y,gs),light=1+((GrassHeight(x+2,y,gs)-h0)+(GrassHeight(x,y+2,gs)-h0)*1.25)*3.4;
                double under=.62*VNoise(x/21.0,y/13.0,gs+41)+.38*VNoise(x/8.0,y/5.0,gs+43);
                // Large dabs run down and to the right, the small ones across them.
                double u=(x*.89+y*.68+5*VNoise(x/14.0,y/14.0,gs+63))/7.5,v=(-x*.45+y*1.34+4*VNoise(x/11.0,y/11.0,gs+65))/2.8;int row=(int)Math.Floor(v);u+=Hsh(row,7,gs+67);int cell=(int)Math.Floor(u);
                double dab=(Hsh(cell,row,gs+69)-.5)*.3+(.5-(v-row))*.1;
                double u2=(x*.6-y*1.1+3*VNoise(x/9.0,y/9.0,gs+75))/4.2,v2=(x*.75+y*.9)/1.9;int row2=(int)Math.Floor(v2);u2+=Hsh(row2,3,gs+77);int cell2=(int)Math.Floor(u2);double pick=Hsh(cell2,row2,gs+79);
                if(pick>.62)dab+=(Hsh(cell2,row2,gs+81)-.5)*.34;
                double tone=Math.Max(0,Math.Min(1,.12+.74*under+dab+(h0-.5)*.22));
                uint g=PaintMix(GrassPaint,tone);
                double warm=VNoise(x/34.0,y/22.0,gs+71);
                if(warm>.6)g=MixC(g,Rgb(178,176,74),Math.Min(.42,(warm-.6)*1.2));else if(warm<.32)g=MixC(g,Rgb(34,104,84),Math.Min(.4,(.32-warm)*1.3));
                g=Shade(g,Math.Max(.78,Math.Min(1.22,light)));
                // Tufts: a lit blade over a dark root. Flowers gather in drifts.
                if(Hsh(x,y,gs+47)>.982)g=MixC(g,Rgb(206,226,116),.5);else if(Hsh(x,y-1,gs+47)>.982)g=Shade(g,.7);
                if(t!=2&&(Hsh(x,y,gs+21)>.997||VNoise(x/9.0,y/6.0,gs+73)>.74&&Hsh(x,y,gs+23)>.9))g=Flowers[(int)(Hsh(x,y,gs+22)*4)%4];
                return g;
            }
            // Dry steppe: pale straw and sage grass combed by the wind into long horizontal streaks, with bare earth showing
            // through in patches and dark dry tufts.
            if(t==20)
            {
                double broad=VNoise(x/17.0,y/8.0,s+51),streak=VNoise(x/10.0,y/1.7,s+53),fine=VNoise(x/2.3,y/1.9,s+55);
                double sv=.12+.82*(.42*broad+.38*streak+.2*fine)+(Bay(x,y)-.5)*.08;
                uint g=RampPick(Steppe,sv);
                double earth=VNoise(x/7.0,y/4.0,s+57);if(earth>.68)g=MixC(g,Rgb(168,142,98),Math.Min(.6,(earth-.68)*3));
                if(broad<.35)g=MixC(g,Rgb(120,140,92),.3);
                double tuft=Hsh(x,y,s+59);if(tuft>.985)g=MixC(g,Rgb(104,108,56),.7);else if(Hsh(x,y+1,s+59)>.985)g=MixC(g,Rgb(232,222,160),.6);
                return g;
            }
            double q=.45*VNoise(x/4.0,y/3.0,s)+.3*VNoise(x/1.8,y/1.4,s+1)+.25*Hsh(x,y,s+2);
            double val=q+(Bay(x,y)-.5)*.30;
            if(t==3)val=.55*val+.45*(.5+.5*Math.Sin((x+y*1.4)*.45+VNoise(x/8.0,y/6.0,s)*4));
            uint col=RampPick(r,val);
            double h=Hsh(x,y,s+5);
            if(t==0||t==2||t==7||t==16||t==20||t==1||t==11||t==19||t==9)
            {
                if(h>.955)col=h>.978?r[4]:r[0];
                if((t==0||t==2||t==7)&&Hsh(x,y,s+21)>.994)col=Flowers[(int)(Hsh(x,y,s+22)*4)%4];
                if((t==0||t==2||t==7)&&x>0&&Hsh(x-1,y,s+5)>.955&&h<=.955&&Hsh(x,y,s+23)>.5)col=r[1];
            }
            // Rocky coast as in the gallery maps: green turf with pale rock breaking through, not bare grey stone.
            if(t==18){double st=.6*VNoise(x/5.0,y/4.0,s+31)+.4*VNoise(x/2.2,y/2.2,s+34);if(st>.6)col=Hsh(x,y,s+32)>.35?Rock[3]:Rock[4];else if(st>.56)col=Rock[1];else col=RampPick(Grass,val*.9);}
            if(t==17&&Hsh(x>>1,y,s+7)>.93&&VNoise(x/3.0,y/2.0,s+8)>.55)col=Rgb(236,120,40);
            if(t==10){double w=VNoise(x/6.0,y/3.0,s+11);if(w>.5&&Math.Abs(w-.55)<.02)col=Shade(col,.6);}
            if((t==14||t==15||t==13||t==8)&&h>.97)col=Rgb(255,255,255);
            if(t==9&&VNoise(x/5.0,y/3.0,s+12)>.68)col=MixC(Bog[4],Water[2],.4);
            return col;
        }
        static readonly uint[] Flowers={Rgb(240,226,96),Rgb(246,246,240),Rgb(230,130,170),Rgb(150,140,230)};
        static readonly Dictionary<int,PixelCanvas> baseCache=new Dictionary<int,PixelCanvas>();
        public static PixelCanvas BaseTex(int t,int variant,int frame)
        {
            int key=t*1000+variant*10+frame;PixelCanvas cv;
            if(baseCache.TryGetValue(key,out cv))return cv;
            cv=new PixelCanvas(TW,TH);
            for(int y=0;y<TH;y++)for(int x=0;x<TW;x++)if(Inside(x,y))cv.Set(x,y,BasePixel(t,x,y,variant,frame));
            baseCache[key]=cv;return cv;
        }

        // ---------- raised sprites (64 x 64, anchored at the tile centre AX,AY) ----------
        static void Outline(PixelCanvas cv,uint col)
        {
            var src=(uint[])cv.p.Clone();int w=cv.w,h=cv.h;
            int[] dx={1,-1,0,0},dy={0,0,1,-1};
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                if((src[y*w+x]>>24)!=0)continue;
                for(int k=0;k<4;k++){int nx=x+dx[k],ny=y+dy[k];if(nx>=0&&ny>=0&&nx<w&&ny<h&&(src[ny*w+nx]>>24)>0){cv.p[y*w+x]=col;break;}}
            }
        }
        static readonly uint Ink=Rgb(18,22,26);
        static uint Lit(uint[] r,double nx,double ny,int x,int y,double bias)
        {
            double v=.5+.5*(-.55*nx-.8*ny)+bias+(Bay(x,y)-.5)*.28;return RampPick(r,v);
        }
        static void Disk(PixelCanvas cv,double cx,double cy,double rx,double ry,uint[] r,double bias)
        {
            for(int y=(int)(cy-ry)-1;y<(int)(cy+ry)+2;y++)for(int x=(int)(cx-rx)-1;x<(int)(cx+rx)+2;x++)
            {
                double nx=(x+.5-cx)/rx,ny=(y+.5-cy)/ry;
                if(nx*nx+ny*ny<=1)cv.Over(x,y,Lit(r,nx,ny,x,y,bias));
            }
        }
        static bool PIn(double[][] pts,double px,double py)
        {
            bool c=false;int n=pts.Length,j=n-1;
            for(int i=0;i<n;i++)
            {
                double xi=pts[i][0],yi=pts[i][1],xj=pts[j][0],yj=pts[j][1];
                if((yi>py)!=(yj>py)&&px<(xj-xi)*(py-yi)/(yj-yi+1e-9)+xi)c=!c;
                j=i;
            }
            return c;
        }
        static void Poly(PixelCanvas cv,double[][] pts,Func<int,int,uint> fn)
        {
            double minX=1e9,maxX=-1e9,minY=1e9,maxY=-1e9;
            foreach(var p in pts){minX=Math.Min(minX,p[0]);maxX=Math.Max(maxX,p[0]);minY=Math.Min(minY,p[1]);maxY=Math.Max(maxY,p[1]);}
            for(int y=(int)minY;y<=(int)maxY;y++)for(int x=(int)minX;x<=(int)maxX;x++)if(PIn(pts,x+.5,y+.5))cv.Over(x,y,fn(x,y));
        }
        static double[] P(double x,double y){return new[]{x,y};}
        static void RectFill(PixelCanvas cv,int x0,int y0,int x1,int y1,uint c){for(int y=y0;y<y1;y++)for(int x=x0;x<x1;x++)cv.Over(x,y,c);}
        // Ancient ruins on a 64 x 64 scenery canvas (tile centre at 32,40): two broken columns, a fallen lintel and rubble,
        // lit from the top left with dark outlines.
        static PixelCanvas ruins;
        public static PixelCanvas Ruins(){
            if(ruins!=null)return ruins;var cv=new PixelCanvas(SW,SH);uint ink=Rgb(40,34,30),lit=Rgb(214,204,178),mid=Rgb(176,164,138),shade=Rgb(128,116,98),moss=Rgb(96,128,64);
            foreach(var col in new[]{new[]{22,22,17},new[]{40,26,11}}){int x=col[0],top=col[1],h=col[2];RectFill(cv,x-4,top-1,x+4,44,ink);RectFill(cv,x-3,top,x+3,43,mid);RectFill(cv,x-3,top,x-1,43,lit);RectFill(cv,x+1,top,x+3,43,shade);for(int y=top+3;y<43;y+=4)cv.Set(x,y,shade);RectFill(cv,x-4,42,x+4,45,shade);cv.Set(x-2,top,moss);cv.Set(x+2,top+1,moss);}
            RectFill(cv,24,45,46,49,ink);RectFill(cv,25,45,45,48,mid);RectFill(cv,25,45,45,46,lit);
            foreach(var p in new[]{new[]{16,46},new[]{30,50},new[]{47,44},new[]{36,48}}){RectFill(cv,p[0]-2,p[1]-2,p[0]+3,p[1]+2,ink);RectFill(cv,p[0]-1,p[1]-1,p[0]+2,p[1]+1,shade);cv.Set(p[0]-1,p[1]-1,lit);}
            for(int x=14;x<50;x+=3)cv.Over(x,44+((x*7)%3),moss);
            return ruins=cv;
        }
        static List<double[]> Spots(int seed,int n,double rx,double ry,double minSep)
        {
            var pts=new List<double[]>();int tries=0;
            while(pts.Count<n&&tries<200)
            {
                tries++;
                // Spread over the rectangular footprint (taller than the old diamond, hence the 1.4 on ry), keeping clear of the edges.
                double u=Hsh(tries,seed,1)*2-1,v=Hsh(tries,seed,2)*2-1;
                if(Math.Abs(u)>.88||Math.Abs(v)>.85)continue;
                double x=AX+u*rx,y=AY+v*ry*1.4;bool ok=true;
                foreach(var q in pts)if(!(Math.Abs(x-q[0])+Math.Abs(y-q[1])*1.4>minSep)){ok=false;break;}
                if(ok)pts.Add(P(x,y));
            }
            pts.Sort((a,b)=>a[1].CompareTo(b[1]));return pts;
        }
        static readonly uint[] Tree0=Ramp(22,62,30,36,92,36,56,124,42,88,156,50,140,192,72);
        static readonly uint[] Tree1=Ramp(12,44,38,20,66,50,32,92,60,52,122,68,92,156,84);
        static readonly uint[] Tree2=Ramp(60,60,28,92,86,34,128,112,40,168,136,48,212,160,60);
        static readonly uint[] Tree3=Ramp(70,44,24,112,62,28,160,86,30,204,118,36,236,160,60);
        static readonly uint[] JungleTree=Ramp(16,52,36,26,84,48,40,116,54,62,146,60,110,176,80);
        static readonly uint[] MangroveTree=Ramp(30,66,52,44,92,62,62,116,66,88,140,74,128,170,96);
        static readonly uint[] RockBrown=Ramp(60,54,50,88,80,70,118,106,90,148,134,112,178,162,134);
        static void Broadleaf(PixelCanvas cv,double x,double y,double sz,uint[] p)
        {
            RectFill(cv,(int)x,(int)y-2,(int)x+2,(int)y+1,Rgb(64,42,28));
            double cx=x+1,cy=y-sz*1.1;
            Disk(cv,cx,cy,sz,sz*.85,p,0);
            double[][] lobes={new[]{-.45,-.35,.62},new[]{.4,-.1,.5},new[]{-.1,-.65,.5}};
            for(int k=0;k<3;k++)Disk(cv,cx+lobes[k][0]*sz,cy+lobes[k][1]*sz,sz*lobes[k][2],sz*lobes[k][2]*.85,p,.08+.06*k);
            for(int k=0;k<4;k++){int px=(int)(cx-sz*.7+Hsh((int)x,k,3)*sz*1.2),py=(int)(cy-sz*.8+Hsh(k,(int)y,4)*sz*.9);cv.Over(px,py,p[4]);}
        }
        static void Pine(PixelCanvas cv,double xd,double yd,bool snow,double sz,uint[] p)
        {
            int x=(int)xd,y=(int)yd;
            RectFill(cv,x,y-2,x+2,y+1,Rgb(58,38,26));
            int H=(int)(17*sz);double th=H/3.0;
            for(int row=0;row<H;row++)
            {
                int k=(int)(row/th);double rr=row-k*th;
                double w=1.0+(rr/th)*(2.4+k*1.3)*sz*1.25+(rr>=th-1?.6:0);
                int yy=y-H+row-1;
                for(int dx=-(int)w-1;dx<(int)w+2;dx++)
                {
                    double e=Math.Abs(dx)-w+(Hsh(dx,yy,k+3)-.5)*.9;if(e>0)continue;
                    double side=dx/Math.Max(1.0,w);
                    double v=.55+.5*(-side)-.25*(rr/th)+(Bay(x+dx,yy)-.5)*.25;
                    if(rr>=th-1.2)v-=.25;
                    uint c=RampPick(p,v);
                    if(snow&&(rr<th*.55||(Hsh(dx,yy,9)>.6&&side<.4)))c=side<.2?Rgb(232,242,248):Rgb(190,208,224);
                    cv.Over(x+1+dx,yy,c);
                }
            }
        }
        static void Palm(PixelCanvas cv,double x,double y,uint[] r)
        {
            for(int k=0;k<3;k++)RectFill(cv,(int)(x+k),(int)(y-k*4)-6,(int)(x+k)+2,(int)(y-k*4),Rgb(112,84,52));
            double tx=x+4,ty=y-16;
            for(int ang=0;ang<360;ang+=45)
            {
                double a=ang*Math.PI/180.0;
                for(int t=1;t<9;t++)
                {
                    double px=tx+Math.Cos(a)*t*1.15,py=ty+Math.Sin(a)*t*.5+t*t*.04;
                    cv.Over((int)px,(int)py,Shade(r[3],t<5?1.0:.8));cv.Over((int)px,(int)py+1,r[1]);
                }
            }
        }
        static PixelCanvas ForestSprite(int kind,int variant)
        {
            var cv=new PixelCanvas(SW,SH);int s=variant*31+kind;
            if(kind==13){foreach(var q in Spots(s,24,27,12,3.6))Pine(cv,q[0],q[1]+2,true,.6+Hsh((int)q[0],(int)q[1],1)*.3,Tree1);}
            else if(kind==1)
            {
                // Dense mixed woodland: dark conifers and round broadleaf trees, with autumn colour here and there.
                foreach(var q in Spots(s,34,31,14,3.2))
                {
                    double h=Hsh((int)q[0],(int)q[1],2);
                    if(h<.5)Pine(cv,q[0],q[1]+2,false,.6+h*.6,Tree1);
                    else Broadleaf(cv,q[0],q[1]+1,3.6+h*2.2,h<.93?Tree0:(h<.97?Tree2:Tree3));
                }
            }
            else if(kind==11)
            {
                int i=0;foreach(var q in Spots(s,17,27,12,4.5)){if(i%3==0)Palm(cv,q[0],q[1],Jungle);else Broadleaf(cv,q[0],q[1]+1,5,JungleTree);i++;}
            }
            else if(kind==19){foreach(var q in Spots(s,13,25,11,4.5))Broadleaf(cv,q[0],q[1],4,MangroveTree);}
            Outline(cv,Rgb(14,22,20));return cv;
        }
        // Open grassland in the gallery maps is dotted with small groves and lone trees; variant 2 stays open meadow.
        static PixelCanvas GroveSprite(int variant)
        {
            // Variants 0-1 a small grove, 2-3 one or two lone trees, 4-7 open meadow; each placed differently.
            if(variant>=4)return null;
            var cv=new PixelCanvas(SW,SH);int s=variant*41+5;bool grove=variant<2;
            double ox=(Hsh(s,1,3)-.5)*18,oy=(Hsh(s,2,3)-.5)*10;
            foreach(var q in Spots(s,grove?6:1+variant%2,grove?13:22,grove?5:9,4.2))
            {
                double h=Hsh((int)q[0],(int)q[1],6);
                if(h<.45)Pine(cv,q[0]+ox,q[1]+oy+2,false,.55+h*.4,Tree1);
                else Broadleaf(cv,q[0]+ox,q[1]+oy+1,3.4+h*1.6,h<.94?Tree0:Tree2);
            }
            Outline(cv,Rgb(14,22,20));return cv;
        }
        static double Bump(double x,double c,double w,double h){double d=Math.Abs(x-c);return d>=w?0.0:h*(.5+.5*Math.Cos(Math.PI*d/w));}
        static readonly uint[] Earth={Rgb(70,52,34),Rgb(98,74,46),Rgb(128,98,60),Rgb(156,124,78)};
        static readonly uint[] Shrub=Ramp(20,56,34,30,78,42,46,104,50,70,130,58,104,156,70);
        // Rolling ridge: two layers of smooth bumps, lit left slopes, shaded right slopes, earth banks, boulders and shrubs.
        static PixelCanvas HillsSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);int s=variant*7;
            int[] bases={AY+6,AY+10};double[] darks={.9,1.0};
            double[][][] layers={new[]{new[]{AX+1.0,17,19},new[]{AX-13.0,11,11},new[]{AX+16.0,10,12}},new[]{new[]{AX-7.0,12,9},new[]{AX+9.0,12,8}}};
            for(int li=0;li<2;li++)
            {
                int bas=bases[li];double dark=darks[li];var bumps=layers[li];int layer=li;
                Func<int,double> H=xx=>{double sum=0;foreach(var b in bumps)sum+=Bump(xx,b[0],b[1],b[2]);return sum+(VNoise(xx/3.2,layer*9,s)-.5)*1.6;};
                for(int x=AX-24;x<=AX+24;x++)
                {
                    double top=bas-H(x);if(bas-top<1.2)continue;
                    double sl=(H(x+1)-H(x-1))/2.0;
                    for(int y=(int)top;y<=bas;y++)
                    {
                        double u=(y-top)/Math.Max(1.0,bas-top);
                        double v=.52+Math.Max(-.3,Math.Min(.3,sl*.45))-.28*u+(Bay(x,y)-.5)*.3;
                        uint c=RampPick(Grass,v*dark);
                        if(y<top+1.5)c=sl>=-.15?Grass[4]:Grass[3];
                        else if(u>.72&&sl<.4)
                        {
                            c=Earth[Math.Min(3,(int)((1-u)*8+Hsh(x>>1,y>>1,s+3)*1.4))];
                            if(Hsh(x,y,s+8)>.9)c=Shade(c,.8);
                        }
                        cv.Over(x,y,c);
                    }
                }
            }
            foreach(var q in Spots(variant*5+3,3,16,4,9))Disk(cv,(int)q[0],(int)q[1]+AY/10+1,2.2,1.8,Shrub,0);
            foreach(var q in Spots(variant*5+9,2,16,4,12))Disk(cv,q[0],q[1]+7,3.2,2.3,RockBrown,0);
            Outline(cv,Rgb(22,44,24));return cv;
        }
        static readonly uint[] VolcanoRock={Rgb(36,30,34),Rgb(58,46,46),Rgb(84,64,56),Rgb(112,84,68),Rgb(140,104,80)};
        // Raised mountains for the three-quarter view (owner request): a cluster of peaks standing up from the rocky ground.
        // Each peak has a jagged ridged-noise silhouette, a lit north-west face and a shaded south-east face split by a
        // wandering crest line, gullies running down the slopes, snow on the upper slopes reaching down the gullies, and a
        // dithered foot so the rock melts into the relief on the ground instead of ending in a hard line.
        static PixelCanvas MountainSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);int s=variant*29+3;
            double[][][] sets={
                new[]{new[]{AX-13.0,AY+0,30,18},new[]{AX+14.0,AY+1,32,17},new[]{AX+0.0,AY+10,46,25},new[]{AX-20.0,AY+13,20,12},new[]{AX+20.0,AY+14,18,11}},
                new[]{new[]{AX-10.0,AY+4,42,22},new[]{AX+12.0,AY+6,38,20},new[]{AX-21.0,AY+12,20,11},new[]{AX+4.0,AY+14,22,15}},
                new[]{new[]{AX+9.0,AY+2,34,19},new[]{AX-7.0,AY+9,46,24},new[]{AX+21.0,AY+12,20,11},new[]{AX-21.0,AY+13,17,10}}};
            foreach(var pk in sets[variant%3])
            {
                double px=pk[0],baseY=pk[1],h=pk[2],hw=pk[3];int pid=(int)(px*7+h);
                double crest=px+(Hsh(pid,s,1)-.5)*hw*.3;
                for(int x=(int)(px-hw);x<=(int)(px+hw);x++)
                {
                    double d=Math.Abs(x-px)/hw;if(d>=1)continue;
                    double jag=(1-Math.Abs(2*VNoise(x/3.0,pid,s)-1))*3.2+(Hsh(x,pid,s+2)-.5)*1.4;
                    double top=baseY-h*Math.Pow(1-d,1.15)+jag*(1-d)*.9+(d<.08?-1:0);
                    for(int y=(int)Math.Ceiling(top);y<=(int)baseY;y++)
                    {
                        double down=(y-top)/Math.Max(1.0,baseY-top),u=(y-(baseY-h))/h;
                        // Foot: dither out over the last few rows so the peak sinks into the ground relief.
                        if(baseY-y<4&&Bay(x,y)*4>baseY-y+.3)continue;
                        double ridge=crest+(VNoise(y/4.0,pid,s+3)-.5)*4*(1-u*.5);bool lit=x<ridge;
                        double gully=VNoise((x-px)/2.2+y*.12,y/7.0,s+pid);
                        double v=(lit?.66:.28)-down*.18+(gully-.5)*.34+(Bay(x,y)-.5)*.12;
                        if(Math.Abs(x-ridge)<.9&&down>.05)v=lit?v+.18:v-.1;
                        double snow=.42+(VNoise(x/3.5,y/3.0,s+7)-.5)*.18+(gully>.6?.16:0);
                        uint c;
                        if(u<snow*1.0&&h>16)c=lit?(gully<.35?Snow[3]:Snow[4]):(gully<.4?Snow[1]:Snow[2]);
                        else c=RampPick(Rock,v);
                        cv.Set(x,y,c);
                    }
                }
            }
            // Dark outline only along the silhouette's upper edge and sides, never at the dithered foot.
            var src=(uint[])cv.p.Clone();
            for(int y=1;y<SH-1;y++)for(int x=1;x<SW-1;x++)
            {
                if((src[y*SW+x]>>24)!=0)continue;
                bool below=(src[(y+1)*SW+x]>>24)!=0,side=((src[y*SW+x-1]>>24)!=0||(src[y*SW+x+1]>>24)!=0)&&y<AY+2;
                if(below&&y<AY+4||side)cv.p[y*SW+x]=Rgb(30,30,40);
            }
            return cv;
        }
        static PixelCanvas GlacierSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);
            double[][] blocks={new[]{AX-10.0,16,8},new[]{AX+8.0,22,9},new[]{AX-1.0,28,7},new[]{AX+16.0,12,6}};
            for(int i=0;i<blocks.Length;i++)
            {
                double cx=blocks[i][0],h=blocks[i][1],w=blocks[i][2],bas=AY+8-(i%2)*2;
                var pts=new[]{P(cx-w,bas),P(cx-w*.6,bas-h*.7),P(cx-1,bas-h),P(cx+w*.7,bas-h*.6),P(cx+w,bas)};
                Poly(cv,pts,(X,Y)=>RampPick(Glacier,.55+.55*(-(X-cx)/w)*.6+(Bay(X,Y)-.5)*.25));
            }
            Outline(cv,Rgb(40,70,110));return cv;
        }
        static readonly uint[] RockPal={Rgb(70,68,76),Rgb(106,102,106),Rgb(142,136,132),Rgb(178,170,160),Rgb(212,204,190)};
        static void RockForm(PixelCanvas cv,double x,double y,double w,double h,int seed)
        {
            Func<int,double> j=k=>Hsh(k,seed,7)-.5;
            var pts=new[]{P(x-w,y),P(x-w*.9+j(1)*2,y-h*.4),P(x-w*.55+j(2)*2,y-h*.75),P(x-w*.2+j(3),y-h),P(x+w*.1,y-h*.8+j(4)*2),P(x+w*.35,y-h*.95),P(x+w*.8+j(5)*2,y-h*.45),P(x+w,y),P(x+w*.4,y+2),P(x-w*.5,y+2)};
            double ridge=x-w*.1+j(6)*w*.4;
            Poly(cv,pts,(X,Y)=>
            {
                double side=(X-ridge)/w;
                double v=(side<0?.7:.26)+.2*(1-(y-Y)/Math.Max(1.0,h))+(Bay(X,Y)-.5)*.3;
                if((Y+seed)%3==0&&Hsh(X,Y,seed)>.35)v-=.2;
                if(Hsh(X,Y>>1,seed+1)>.92)v+=.28;
                if(Math.Abs(X-ridge)<1)v-=.2;
                return RampPick(RockPal,v);
            });
        }
        static PixelCanvas RocksSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);int s=variant*3+1;int i=0;
            foreach(var q in Spots(s,5,26,10,7))
            {
                double d=1.0-Math.Abs(q[0]-AX)/30.0;
                double w=3+Hsh(i,s,1)*4+d*3,h=5+Hsh(i,s,2)*7+d*6;
                RockForm(cv,q[0],q[1]+3,w,h,s+i);i++;
            }
            foreach(var q in Spots(s+9,16,27,12,2.5)){cv.Over((int)q[0],(int)q[1]+3,RockPal[3]);cv.Over((int)q[0]+1,(int)q[1]+3,RockPal[1]);}
            Outline(cv,Rgb(20,20,26));return cv;
        }
        static PixelCanvas BogSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);
            foreach(var q in Spots(variant*5+2,9,22,9,5))
            {
                int x=(int)q[0],y=(int)q[1];
                for(int k=0;k<3;k++){RectFill(cv,x+k-1,y-6-k%2*2,x+k,y,Rgb(96,112,56));cv.Over(x+k-1,y-7-k%2*2,Rgb(150,110,60));}
            }
            Outline(cv,Rgb(30,40,24));return cv;
        }
        static readonly uint[] AcaciaRamp={Rgb(70,90,40),Rgb(100,120,50),Rgb(128,146,60),Rgb(156,170,76),Rgb(190,196,100)};
        static PixelCanvas AcaciaSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);int x=AX+(variant%3-1)*8,y=AY+2;
            foreach(var q in Spots(variant*13+7,6,22,9,6)){int tx=(int)q[0],ty=(int)q[1];for(int k=0;k<3;k++)RectFill(cv,tx+k-1,ty-3-k%2,tx+k,ty,Rgb(214,186,84));cv.Over(tx,ty-4,Rgb(240,220,120));}
            RectFill(cv,x,y-12,x+2,y,Rgb(110,84,56));
            for(int dx=-8;dx<=8;dx+=4)Disk(cv,x+1+dx,y-14+Math.Abs(dx)/4,5,2.6,AcaciaRamp,0);
            Outline(cv,Ink);return cv;
        }
        static PixelCanvas CactusSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);uint g=Rgb(64,128,70);
            foreach(var q in Spots(variant*9+4,2,16,6,14))
            {
                int x=(int)q[0],y=(int)q[1];
                RectFill(cv,x,y-10,x+3,y,g);RectFill(cv,x-3,y-7,x,y-5,g);RectFill(cv,x-3,y-10,x-1,y-7,g);RectFill(cv,x+3,y-8,x+6,y-6,g);RectFill(cv,x+5,y-11,x+7,y-8,g);
                for(int k=0;k<10;k+=2)cv.Over(x+1,y-10+k,Rgb(110,176,100));
            }
            Outline(cv,Ink);return cv;
        }
        static PixelCanvas DeadTreeSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);int x=AX-6+variant*4,y=AY+3;uint c=Rgb(84,64,52);
            RectFill(cv,x,y-14,x+2,y,c);RectFill(cv,x-4,y-12,x,y-10,c);RectFill(cv,x+2,y-9,x+6,y-7,c);RectFill(cv,x+5,y-12,x+7,y-8,c);
            Outline(cv,Ink);return cv;
        }
        static PixelCanvas TuftSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);uint c=Rgb(150,150,70);
            foreach(var q in Spots(variant*11+6,7,22,9,6)){int x=(int)q[0],y=(int)q[1];for(int k=0;k<3;k++)RectFill(cv,x+k-1,y-3-k%2,x+k,y,c);}
            return cv;
        }
        // ---------- settlements that grow with the city (owner request) ----------
        // A city is drawn from small buildings in the style of its age: round thatched huts (Stone Age), mud-brick blocks
        // (Bronze Age), whitewashed houses with terracotta roofs (Classical), timber houses with red and blue roofs (Medieval
        // onwards). More houses appear as the population grows; walls with towers appear only once Walls are built; a castle
        // keep appears for the capital from size 4 and for walled cities from size 8; temple, market, granary and library
        // appear once built. Canvas 64 x 64 with the tile centre at (32,44), so large towns rise above their tile.
        public const int CityCX=32,CityCY=44;
        public const int FlagWalls=1,FlagCastle=2,FlagTemple=4,FlagMarket=8,FlagGranary=16,FlagLibrary=32;
        static readonly uint Stone0=Rgb(96,92,96),Stone1=Rgb(140,134,130),Stone2=Rgb(178,172,162),Stone3=Rgb(208,202,190);
        static readonly uint[] RoofRed={Rgb(120,38,32),Rgb(176,58,44),Rgb(214,90,62)},RoofBlue={Rgb(30,52,120),Rgb(52,88,170),Rgb(90,130,214)},RoofTerra={Rgb(140,64,36),Rgb(190,92,52),Rgb(224,128,80)},Thatch={Rgb(110,80,40),Rgb(160,120,64),Rgb(206,166,96)};
        static void Gable(PixelCanvas cv,int x,int yBase,int w,int rows,uint[] roof)
        {
            for(int r=0;r<rows;r++){int half=Math.Max(0,(w/2)-r*(w/2)/rows);for(int dx=-half;dx<=half;dx++)cv.Over(x+dx,yBase-r,dx<0?roof[2]:dx==0?roof[1]:roof[1]);if(half>0)cv.Over(x+half,yBase-r,roof[0]);}
        }
        static void House(PixelCanvas cv,int x,int y,int style,int v)
        {
            if(style==0)
            {
                // Round hut: thatched cone over a low mud wall, dark doorway.
                RectFill(cv,x-4,y-3,x+4,y,Rgb(140,104,66));RectFill(cv,x+2,y-3,x+4,y,Rgb(112,80,50));
                for(int r=0;r<7;r++){int half=4-r*4/7+(r<2?1:0);for(int dx=-half;dx<=half;dx++)cv.Over(x+dx,y-3-r,dx<-half/3?Thatch[2]:dx>half/2?Thatch[0]:Thatch[1]);}
                RectFill(cv,x-1,y-2,x+1,y,Rgb(50,32,22));return;
            }
            if(style==1)
            {
                // Mud-brick block with a flat roof and a dark doorway.
                RectFill(cv,x-4,y-6,x+4,y,Rgb(200,152,96));RectFill(cv,x+2,y-6,x+4,y,Rgb(170,124,76));RectFill(cv,x-4,y-8,x+4,y-6,Rgb(228,190,132));
                RectFill(cv,x-2,y-3,x,y,Rgb(70,44,30));cv.Over(x+2,y-4,Rgb(70,44,30));
                if(v%3==0){RectFill(cv,x-4,y-10,x,y-8,Rgb(214,170,112));}
                return;
            }
            uint[] roof=style==2?RoofTerra:(v%3==0?RoofBlue:RoofRed);
            uint wall=style==2?Rgb(232,226,208):Rgb(226,206,160),wallDark=style==2?Rgb(196,190,174):Rgb(188,166,120);
            RectFill(cv,x-4,y-5,x+4,y,wall);RectFill(cv,x+2,y-5,x+4,y,wallDark);
            if(style>=3){uint timber=Rgb(92,62,40);for(int yy=y-5;yy<y;yy++){cv.Over(x-4,yy,timber);cv.Over(x,yy,timber);}for(int xx=x-4;xx<x+4;xx++)cv.Over(xx,y-3,timber);}
            RectFill(cv,x-2,y-3,x,y,Rgb(70,44,30));cv.Over(x+2,y-3,Rgb(70,96,130));
            Gable(cv,x,y-6,10,style==2?3:5,roof);
            if(style>=3&&v%2==0){cv.Over(x+2,y-10,Rgb(120,110,104));cv.Over(x+2,y-11,Rgb(150,150,150,170));cv.Over(x+3,y-13,Rgb(180,180,180,120));}
        }
        static void Tower(PixelCanvas cv,int x,int y,int h,bool cone)
        {
            RectFill(cv,x-3,y-h,x+3,y,Stone2);RectFill(cv,x-3,y-h,x-2,y,Stone3);RectFill(cv,x+1,y-h,x+3,y,Stone1);
            cv.Over(x,y-h+4,Rgb(40,36,40));cv.Over(x,y-h+5,Rgb(40,36,40));
            if(cone){for(int r=0;r<7;r++){int half=4-r*4/7;for(int dx=-half;dx<=half;dx++)cv.Over(x+dx,y-h-r,dx<0?RoofBlue[2]:dx==0?RoofBlue[1]:RoofBlue[0]);}cv.Over(x,y-h-7,Rgb(60,50,40));cv.Over(x+1,y-h-8,Rgb(214,60,50));cv.Over(x+2,y-h-8,Rgb(214,60,50));}
            else{RectFill(cv,x-4,y-h-2,x+4,y-h,Stone2);for(int dx=-4;dx<4;dx+=2)cv.Over(x+dx,y-h-3,Stone3);}
        }
        // Walls and towers in the material of the age: wooden palisade, mud brick, dressed stone, then castle stone.
        static readonly uint[][] WallMat={new[]{Rgb(84,56,34),Rgb(120,84,50),Rgb(156,114,70),Rgb(186,144,92)},new[]{Rgb(150,108,66),Rgb(186,140,90),Rgb(214,172,116),Rgb(234,198,146)},new[]{Rgb(150,142,128),Rgb(190,182,166),Rgb(220,214,198),Rgb(240,236,222)},new[]{Stone0,Stone1,Stone2,Stone3}};
        static void WallColumn(PixelCanvas cv,int x,int yBase,bool front,int style)
        {
            var m=WallMat[style];
            if(style==0){int h=6+(x%2);for(int k=0;k<h;k++)cv.Over(x,yBase-k,front?(x%2==0?m[2]:m[1]):m[1]);cv.Over(x,yBase-h,m[3]);return;}
            int hh=5;for(int k=0;k<hh;k++)cv.Over(x,yBase-k,front?(k==hh-1?m[3]:(x%4==0?m[1]:m[2])):(k==hh-1?m[2]:m[1]));
            if(x%2==0)cv.Over(x,yBase-hh,front?m[3]:m[2]);
        }
        static void WallTower(PixelCanvas cv,int x,int y,int h,int style)
        {
            if(style==3){Tower(cv,x,y,h,true);return;}
            var m=WallMat[style];
            if(style==0)
            {
                // Wooden watchtower: two posts, a platform and a little thatched roof.
                RectFill(cv,x-3,y-h,x-2,y,m[1]);RectFill(cv,x+2,y-h,x+3,y,m[0]);RectFill(cv,x-4,y-h-2,x+4,y-h,m[2]);
                for(int r=0;r<4;r++){int half=4-r;for(int dx=-half;dx<=half;dx++)cv.Over(x+dx,y-h-3-r,Thatch[dx<0?2:1]);}return;
            }
            RectFill(cv,x-3,y-h,x+3,y,m[2]);RectFill(cv,x-3,y-h,x-2,y,m[3]);RectFill(cv,x+1,y-h,x+3,y,m[1]);
            cv.Over(x,y-h+4,Rgb(50,40,36));RectFill(cv,x-4,y-h-2,x+4,y-h,m[2]);for(int dx=-4;dx<4;dx+=2)cv.Over(x+dx,y-h-3,m[3]);
        }
        // The seat of power: a chief's longhouse, a stepped mud-brick palace, a columned palace, then a stone castle.
        static void Keep(PixelCanvas cv,int cx,int y,int style)
        {
            if(style==0)
            {
                RectFill(cv,cx-10,y-4,cx+10,y,Rgb(140,104,66));RectFill(cv,cx+6,y-4,cx+10,y,Rgb(112,80,50));RectFill(cv,cx-1,y-3,cx+1,y,Rgb(50,32,22));
                for(int r=0;r<8;r++){int half=11-r;for(int dx=-half;dx<=half;dx++)cv.Over(cx+dx,y-4-r,dx<-half/3?Thatch[2]:dx>half/2?Thatch[0]:Thatch[1]);}
                RectFill(cv,cx-1,y-14,cx+1,y-11,Rgb(110,80,40));cv.Over(cx,y-15,Rgb(210,60,50));cv.Over(cx+1,y-15,Rgb(210,60,50));return;
            }
            if(style==1){for(int tier=0;tier<4;tier++){int half=11-tier*3;RectFill(cv,cx-half,y-4*(tier+1),cx+half,y-4*tier,tier%2==0?Rgb(200,152,96):Rgb(226,186,128));RectFill(cv,cx+half-2,y-4*(tier+1),cx+half,y-4*tier,Rgb(170,124,76));}RectFill(cv,cx-1,y-3,cx+2,y,Rgb(70,44,30));return;}
            if(style==2)
            {
                RectFill(cv,cx-11,y-3,cx+11,y,Stone3);RectFill(cv,cx-10,y-4,cx+10,y-3,Stone2);
                for(int k=-9;k<=9;k+=3)RectFill(cv,cx+k,y-12,cx+k+2,y-4,Rgb(240,236,226));
                RectFill(cv,cx-11,y-14,cx+11,y-12,Stone3);Gable(cv,cx,y-15,24,5,new[]{Rgb(170,160,150),Rgb(214,206,196),Rgb(244,240,232)});return;
            }
            RectFill(cv,cx-8,y-14,cx+8,y,Stone2);RectFill(cv,cx+3,y-14,cx+8,y,Stone1);RectFill(cv,cx-8,y-14,cx-6,y,Stone3);
            for(int x=cx-8;x<cx+8;x+=2)cv.Over(x,y-15,Stone2);RectFill(cv,cx-2,y-5,cx+2,y,Rgb(40,34,36));cv.Over(cx-5,y-10,Rgb(40,34,36));cv.Over(cx+5,y-10,Rgb(40,34,36));
            Tower(cv,cx-9,y,20,true);Tower(cv,cx+9,y,20,true);Tower(cv,cx,y-8,14,true);
        }
        static void Temple(PixelCanvas cv,int x,int y,int style)
        {
            if(style==0){for(int k=-1;k<=1;k++){RectFill(cv,x+k*4-1,y-6+Math.Abs(k),x+k*4+1,y,Stone2);cv.Over(x+k*4,y-6+Math.Abs(k),Stone3);}RectFill(cv,x-5,y-7,x+6,y-6,Stone1);return;}
            if(style==1){for(int tier=0;tier<3;tier++){int half=7-tier*2;RectFill(cv,x-half,y-3*(tier+1),x+half,y-3*tier,tier%2==0?Rgb(196,150,96):Rgb(220,180,124));}return;}
            if(style==2){RectFill(cv,x-6,y-1,x+6,y,Stone3);for(int k=-5;k<=5;k+=2)RectFill(cv,x+k,y-6,x+k+1,y-1,Rgb(240,236,226));RectFill(cv,x-6,y-7,x+6,y-6,Stone3);Gable(cv,x,y-8,13,3,new[]{Rgb(170,160,150),Rgb(214,206,196),Rgb(244,240,232)});return;}
            // Church: nave with a red roof and a tall spire.
            RectFill(cv,x-5,y-6,x+3,y,Stone3);RectFill(cv,x+1,y-6,x+3,y,Stone2);Gable(cv,x-1,y-7,10,4,RoofRed);
            Tower(cv,x+5,y,12,true);
        }
        static void Market(PixelCanvas cv,int x,int y)
        {
            for(int k=0;k<2;k++){int sx=x+k*7-3;RectFill(cv,sx-3,y-3,sx+3,y,Rgb(150,110,70));for(int dx=-3;dx<3;dx++)cv.Over(sx+dx,y-4,((dx+3)/2)%2==0?Rgb(214,60,50):Rgb(244,236,220));cv.Over(sx-1,y-2,Rgb(240,200,80));cv.Over(sx+1,y-2,Rgb(120,180,70));}
        }
        static void Granary(PixelCanvas cv,int x,int y,int style)
        {
            if(style<=1){RectFill(cv,x-3,y-7,x+3,y,Rgb(186,150,96));RectFill(cv,x+1,y-7,x+3,y,Rgb(156,120,76));for(int r=0;r<4;r++){int half=3-r;for(int dx=-half;dx<=half;dx++)cv.Over(x+dx,y-7-r,Thatch[dx<0?2:1]);}return;}
            RectFill(cv,x-5,y-6,x+5,y,Rgb(168,56,44));RectFill(cv,x+2,y-6,x+5,y,Rgb(132,42,34));RectFill(cv,x-1,y-4,x+1,y,Rgb(70,44,30));Gable(cv,x,y-7,12,4,new[]{Rgb(80,74,70),Rgb(110,104,98),Rgb(140,134,126)});
        }
        static void Library(PixelCanvas cv,int x,int y)
        {
            RectFill(cv,x-5,y-6,x+5,y,Stone3);RectFill(cv,x+2,y-6,x+5,y,Stone2);for(int k=-4;k<=4;k+=2)cv.Over(x+k,y-3,Rgb(70,90,120));
            Disk(cv,x,y-8,4,3,new[]{Rgb(60,110,110),Rgb(80,140,136),Rgb(100,166,156),Rgb(130,190,176),Rgb(170,214,200)},0);
        }
        static readonly Dictionary<long,PixelCanvas> settlementCache=new Dictionary<long,PixelCanvas>();
        public static PixelCanvas Settlement(int style,int pop,int flags,int variant)
        {
            style=Math.Max(0,Math.Min(3,style));pop=Math.Max(1,Math.Min(16,pop));variant&=7;
            long key=((long)style<<24)|((long)pop<<16)|((long)flags<<4)|(long)variant;PixelCanvas cv;
            if(settlementCache.TryGetValue(key,out cv))return cv;
            cv=new PixelCanvas(64,64);int cx=CityCX,cy=CityCY;
            bool walls=(flags&FlagWalls)!=0,castle=(flags&FlagCastle)!=0;
            var draws=new List<KeyValuePair<double,Action>>();
            // Walls: the back half is drawn first, the front half (with the gate) last.
            const double wrx=28,wry=13;int wy=cy-1;
            if(walls)for(int x=cx-(int)wrx;x<=cx+(int)wrx;x++){double f=1-Math.Pow((x-cx)/wrx,2);if(f<0)continue;int yb=(int)Math.Round(wy-wry*Math.Sqrt(f));WallColumn(cv,x,yb,false,style);}
            if(walls)foreach(int tx in new[]{cx-20,cx+20}){int ty=(int)Math.Round(wy-wry*Math.Sqrt(1-Math.Pow((tx-cx)/wrx,2)));WallTower(cv,tx,ty,9,style);}
            if(castle)
            {
                draws.Add(new KeyValuePair<double,Action>(cy-6,()=>Keep(cv,cx,cy-6,style)));
            }
            // Special buildings at fixed places; houses keep clear of them.
            var reserved=new List<double[]>();
            Action<int,int,int,Action> special=(x,y,r,a)=>{reserved.Add(new double[]{x,y,r});draws.Add(new KeyValuePair<double,Action>(y,a));};
            if(castle)reserved.Add(new double[]{cx,cy-10,12});
            if((flags&FlagTemple)!=0)special(cx-13,cy-3,8,()=>Temple(cv,cx-13,cy-3,style));
            if((flags&FlagGranary)!=0)special(cx+15,cy-4,6,()=>Granary(cv,cx+15,cy-4,style));
            if((flags&FlagLibrary)!=0)special(cx+9,cy+5,6,()=>Library(cv,cx+9,cy+5));
            if((flags&FlagMarket)!=0)special(cx-6,cy+6,7,()=>Market(cv,cx-6,cy+6));
            int houses=Math.Min(18,2+pop);double hrx=8+Math.Min(pop,14)*1.3,hry=walls?8:4+Math.Min(pop,14)*.5;
            int placed=0;
            foreach(var q in Spots(variant*37+pop*3+style,houses*3,hrx,hry,7))
            {
                if(placed>=houses)break;double qx=q[0],qy=q[1]+(cy-AY);bool clear=true;
                foreach(var r in reserved)if(Math.Abs(qx-r[0])<r[2]&&Math.Abs(qy-r[1])<r[2]*.75){clear=false;break;}
                if(!clear)continue;placed++;int hx=(int)qx,hy=(int)qy,hv=placed+variant;
                draws.Add(new KeyValuePair<double,Action>(hy,()=>House(cv,hx,hy,style,hv)));
            }
            draws.Sort((a,b)=>a.Key.CompareTo(b.Key));foreach(var d in draws)d.Value();
            if(walls)
            {
                for(int x=cx-(int)wrx;x<=cx+(int)wrx;x++){double f=1-Math.Pow((x-cx)/wrx,2);if(f<0)continue;int yb=(int)Math.Round(wy+wry*Math.Sqrt(f));if(Math.Abs(x-cx)<=2&&yb>cy)continue;WallColumn(cv,x,yb,true,style);}
                int gy=(int)Math.Round(wy+wry);RectFill(cv,cx-2,gy-4,cx+3,gy+1,Rgb(52,38,30));
                WallTower(cv,cx-5,gy+1,8,style);WallTower(cv,cx+6,gy+1,8,style);
                foreach(int tx in new[]{cx-24,cx+24}){int ty=(int)Math.Round(wy+wry*Math.Sqrt(1-Math.Pow((tx-cx)/wrx,2)));WallTower(cv,tx,ty+1,9,style);}
            }
            Outline(cv,Ink);settlementCache[key]=cv;return cv;
        }
        // ---------- interface icons (24 x 24, gold and enamel on a dark outline, for the dark navy and gold interface) ----------
        public const int IconEmpire=0,IconResearch=1,IconDiplomacy=2,IconCities=3,IconMilitary=4,IconRealms=5,IconVictory=6,IconChronicle=7,IconIdentity=8,
            IconGold=9,IconScience=10,IconAge=11,IconOrder=12,IconTurn=13,IconMenu=14,IconCrown=15,IconFood=16,IconShields=17,IconExplore=18,IconSkip=19,
            IconFortify=20,IconFound=21,IconMore=22,IconZoomIn=23,IconZoomOut=24,IconLayers=25,IconSentry=26,IconRoad=27,IconTrade=28,IconHelp=29,IconNext=30,
            IconMoodGood=31,IconMoodNeutral=32,IconMoodBad=33,IconMove=34,IconFaith=35,IconAxe=36,IconCivics=37;
        static readonly uint[] HudGold=Ramp(90,64,24,150,112,44,206,164,76,240,206,120,255,240,190),HudBlue=Ramp(20,50,100,40,90,160,70,130,210,120,180,240,190,225,255),
            HudSilver=Ramp(70,76,90,120,128,142,170,178,190,210,216,226,245,248,252),HudGreen=Ramp(20,70,30,40,110,40,70,150,60,120,190,90,180,230,150),
            HudRed=Ramp(90,20,20,150,40,30,200,70,50,235,120,90,250,180,150),HudWood=Ramp(60,36,20,92,58,32,128,86,48,164,118,70,196,152,100);
        static readonly Dictionary<int,PixelCanvas> iconCacheHud=new Dictionary<int,PixelCanvas>();
        static void Line(PixelCanvas cv,double x0,double y0,double x1,double y1,double w,uint[] ramp)
        {
            int n=(int)Math.Ceiling(Math.Max(Math.Abs(x1-x0),Math.Abs(y1-y0))*2)+1;
            for(int i=0;i<=n;i++){double t=i/(double)n,x=x0+(x1-x0)*t,y=y0+(y1-y0)*t;for(int dy=-(int)w;dy<=(int)w;dy++)for(int dx=-(int)w;dx<=(int)w;dx++)if(dx*dx+dy*dy<=w*w+.5)cv.Over((int)Math.Round(x+dx),(int)Math.Round(y+dy),RampPick(ramp,.75-(dx+dy)*.12));}
        }
        static void Shield(PixelCanvas cv,uint[] face,uint[] emblem)
        {
            Poly(cv,new[]{P(4,3),P(20,3),P(20,11),P(12,21),P(4,11)},(X,Y)=>RampPick(face,.85-(X-4)/22.0-(Y-3)/60.0));
            RectFill(cv,11,5,13,17,RampPick(emblem,.7));RectFill(cv,7,8,17,10,RampPick(emblem,.7));
        }
        public static PixelCanvas HudIcon(int k)
        {
            PixelCanvas cv;if(iconCacheHud.TryGetValue(k,out cv))return cv;cv=new PixelCanvas(24,24);
            switch(k)
            {
                case IconEmpire:Shield(cv,HudGold,HudBlue);break;
                case IconFortify:Shield(cv,HudSilver,HudBlue);break;
                case IconResearch:RectFill(cv,10,3,14,10,HudSilver[3]);RectFill(cv,9,2,15,3,HudSilver[4]);Poly(cv,new[]{P(5,21),P(19,21),P(14,10),P(10,10)},(X,Y)=>Y>14?RampPick(HudBlue,.85-(X-5)/20.0):RampPick(HudSilver,.8-(X-5)/24.0));break;
                case IconDiplomacy:Disk(cv,11,14,7,4,HudSilver,.25);Disk(cv,18,10,3,3,HudSilver,.25);Poly(cv,new[]{P(6,13),P(12,3),P(15,13)},(X,Y)=>RampPick(HudSilver,.95-(Y-3)/30.0));cv.Over(21,10,HudGold[3]);cv.Over(22,10,HudGold[2]);cv.Over(19,9,Rgb(20,24,30));Line(cv,4,16,2,19,.6,HudSilver);break;
                case IconCities:Poly(cv,new[]{P(2,9),P(12,2),P(22,9)},(X,Y)=>RampPick(HudGold,.9-(X-2)/26.0));RectFill(cv,3,19,21,22,HudGold[2]);foreach(int cx in new[]{5,10,15})RectFill(cv,cx,10,cx+3,19,cx<12?HudSilver[3]:HudSilver[2]);break;
                case IconMilitary:Line(cv,5,4,18,17,1,HudSilver);Line(cv,19,4,6,17,1,HudSilver);Line(cv,15,19,20,14,1,HudGold);Line(cv,4,14,9,19,1,HudGold);RectFill(cv,18,18,21,21,HudWood[2]);RectFill(cv,3,18,6,21,HudWood[2]);break;
                case IconRealms:Poly(cv,new[]{P(12,1),P(14.5,9.5),P(23,12),P(14.5,14.5),P(12,23),P(9.5,14.5),P(1,12),P(9.5,9.5)},(X,Y)=>RampPick(HudGold,(X<12)==(Y<12)?.85:.45));Disk(cv,12,12,2.5,2.5,HudBlue,.2);break;
                case IconVictory:Poly(cv,new[]{P(5,3),P(19,3),P(17,11),P(7,11)},(X,Y)=>RampPick(HudGold,.9-(X-5)/18.0));RectFill(cv,11,11,13,16,HudGold[2]);RectFill(cv,7,16,17,19,HudGold[1]);Line(cv,4,4,2,8,.6,HudGold);Line(cv,20,4,22,8,.6,HudGold);break;
                case IconCivics:foreach(var bar in new[]{new[]{4,13},new[]{9,8},new[]{14,11},new[]{19,4}})RectFill(cv,bar[0],bar[1],bar[0]+4,21,HudGold[2]);foreach(var bar in new[]{new[]{4,13},new[]{9,8},new[]{14,11},new[]{19,4}})RectFill(cv,bar[0],bar[1],bar[0]+4,bar[1]+2,HudGold[4]);RectFill(cv,2,21,23,23,HudSilver[3]);break;
                case IconChronicle:RectFill(cv,4,4,20,20,HudRed[1]);RectFill(cv,6,5,19,18,Rgb(236,226,198));for(int y=8;y<17;y+=3)RectFill(cv,8,y,17,y+1,Rgb(150,140,120));RectFill(cv,4,4,6,20,HudRed[0]);break;
                case IconIdentity:case IconFound:RectFill(cv,5,2,7,22,HudWood[2]);Poly(cv,new[]{P(7,3),P(20,3),P(17,8),P(20,13),P(7,13)},(X,Y)=>RampPick(k==IconFound?HudGreen:HudRed,.85-(X-7)/20.0));break;
                case IconGold:case IconTrade:Disk(cv,12,12,8,8,HudGold,.1);Disk(cv,12,12,5,5,HudGold,-.1);RectFill(cv,11,9,13,15,HudGold[4]);break;
                case IconScience:Poly(cv,new[]{P(2,6),P(11,8),P(11,20),P(2,18)},(X,Y)=>RampPick(HudBlue,.95-(11-X)/20.0));Poly(cv,new[]{P(13,8),P(22,6),P(22,18),P(13,20)},(X,Y)=>RampPick(HudBlue,.7-(X-13)/30.0));RectFill(cv,11,8,13,20,HudBlue[0]);break;
                case IconAge:Disk(cv,12,12,5,5,HudGold,.2);for(int a=0;a<8;a++){double t=a*Math.PI/4;Line(cv,12+Math.Cos(t)*7,12+Math.Sin(t)*7,12+Math.Cos(t)*10,12+Math.Sin(t)*10,.6,HudGold);}break;
                case IconOrder:Disk(cv,12,12,9,9,HudGreen,.1);cv.Set(9,9,Rgb(20,30,20));cv.Set(15,9,Rgb(20,30,20));cv.Set(9,10,Rgb(20,30,20));cv.Set(15,10,Rgb(20,30,20));for(int x=8;x<=16;x++)cv.Set(x,15+(x==8||x==16?-1:0),Rgb(20,30,20));break;
                case IconTurn:RectFill(cv,5,2,19,4,HudWood[2]);RectFill(cv,5,20,19,22,HudWood[2]);Poly(cv,new[]{P(7,4),P(17,4),P(12,12)},(X,Y)=>Y>8?HudGold[3]:HudSilver[3]);Poly(cv,new[]{P(12,12),P(17,20),P(7,20)},(X,Y)=>Y>15?HudGold[3]:HudSilver[3]);break;
                case IconMenu:foreach(int y in new[]{6,11,16})RectFill(cv,4,y,20,y+3,Rgb(236,226,198));break;
                case IconCrown:Poly(cv,new[]{P(3,18),P(3,7),P(8,12),P(12,4),P(16,12),P(21,7),P(21,18)},(X,Y)=>RampPick(HudGold,.9-(X-3)/24.0));RectFill(cv,3,17,22,20,HudGold[1]);cv.Over(12,13,HudRed[3]);break;
                case IconFood:Poly(cv,new[]{P(12,2),P(20,10),P(13,21),P(5,12)},(X,Y)=>RampPick(HudGreen,.9-(X-5)/20.0));Line(cv,7,18,17,6,.4,Ramp(20,60,20,30,80,30,40,100,40,60,120,50,80,140,60));break;
                case IconShields:Line(cv,5,20,15,8,1,HudWood);RectFill(cv,12,3,21,9,HudSilver[2]);RectFill(cv,12,3,21,5,HudSilver[4]);break;
                case IconExplore:for(int a=0;a<64;a++){double t=a*Math.PI/32;cv.Over((int)Math.Round(10+Math.Cos(t)*6),(int)Math.Round(10+Math.Sin(t)*6),HudSilver[3]);cv.Over((int)Math.Round(10+Math.Cos(t)*5),(int)Math.Round(10+Math.Sin(t)*5),HudSilver[2]);}Disk(cv,10,10,4,4,HudBlue,.5);Line(cv,15,15,21,21,1.2,HudWood);break;
                case IconSkip:case IconNext:Poly(cv,new[]{P(3,5),P(11,12),P(3,19)},(X,Y)=>HudGold[3]);Poly(cv,new[]{P(12,5),P(20,12),P(12,19)},(X,Y)=>HudGold[2]);break;
                case IconMore:foreach(int x in new[]{5,12,19})Disk(cv,x,12,2.2,2.2,HudSilver,.2);break;
                case IconZoomIn:RectFill(cv,10,4,14,20,Rgb(236,226,198));RectFill(cv,4,10,20,14,Rgb(236,226,198));break;
                case IconZoomOut:RectFill(cv,4,10,20,14,Rgb(236,226,198));break;
                case IconLayers:for(int i=0;i<3;i++){int y0=14-i*5;Poly(cv,new[]{P(12,y0-5),P(21,y0),P(12,y0+5),P(3,y0)},(X,Y)=>RampPick(i==0?HudSilver:i==1?HudBlue:HudGold,.8-(X-3)/30.0));}break;
                case IconSentry:Disk(cv,12,12,9,5,HudSilver,.3);Disk(cv,12,12,3.5,3.5,HudBlue,0);cv.Set(12,12,Rgb(10,14,20));cv.Set(11,11,Rgb(255,255,255));break;
                case IconRoad:Poly(cv,new[]{P(9,2),P(15,2),P(21,22),P(3,22)},(X,Y)=>RampPick(HudWood,.6+(Y)/60.0));for(int y=4;y<21;y+=5)RectFill(cv,11,y,13,y+2,Rgb(236,226,198));break;
                case IconMoodGood:case IconMoodNeutral:case IconMoodBad:{var face=k==IconMoodGood?HudGreen:k==IconMoodNeutral?HudGold:HudRed;Disk(cv,12,12,9,9,face,.1);uint ink=Rgb(20,24,20);cv.Set(9,9,ink);cv.Set(9,10,ink);cv.Set(15,9,ink);cv.Set(15,10,ink);for(int x=8;x<=16;x++){int y=k==IconMoodGood?(x==8||x==16?14:15):k==IconMoodBad?(x==8||x==16?16:15):15;cv.Set(x,y,ink);}break;}
                case IconMove:Poly(cv,new[]{P(3,9),P(13,9),P(13,4),P(21,12),P(13,20),P(13,15),P(3,15)},(X,Y)=>RampPick(HudSilver,.95-(Y-4)/20.0));break;
                case IconFaith:Poly(cv,new[]{P(12,2),P(17,9),P(16,14),P(12,16),P(8,14),P(7,9)},(X,Y)=>RampPick(HudRed,.95-(Y-2)/16.0));Poly(cv,new[]{P(12,7),P(14,11),P(12,14),P(10,11)},(X,Y)=>RampPick(HudGold,.95));Poly(cv,new[]{P(5,16),P(19,16),P(16,21),P(8,21)},(X,Y)=>RampPick(HudGold,.85-(X-5)/20.0));break;
                case IconAxe:Line(cv,6,20,16,6,1,HudWood);Poly(cv,new[]{P(13,3),P(21,6),P(19,13),P(15,9)},(X,Y)=>RampPick(HudSilver,.95-(X-13)/12.0));break;
                case IconHelp:Disk(cv,12,12,9,9,HudBlue,.1);RectFill(cv,10,6,15,8,Rgb(240,236,226));RectFill(cv,13,8,15,12,Rgb(240,236,226));RectFill(cv,11,11,14,14,Rgb(240,236,226));RectFill(cv,11,16,14,19,Rgb(240,236,226));break;
            }
            Outline(cv,Rgb(12,16,24));iconCacheHud[k]=cv;return cv;
        }
        // ---------- fog of war as cloud banks (owner's mockup) ----------
        // A billowing cloud puff, 96 x 64, lit from the top left; puffs drawn over every unexplored tile overlap into banks.
        static readonly uint[] CloudRamp=Ramp(150,160,182,190,198,214,220,226,238,240,244,250,255,255,255);
        public static readonly uint FogBase=Rgb(222,228,238);
        static readonly Dictionary<int,PixelCanvas> puffCache=new Dictionary<int,PixelCanvas>();
        public static PixelCanvas CloudPuff(int variant)
        {
            variant&=3;PixelCanvas cv;if(puffCache.TryGetValue(variant,out cv))return cv;cv=new PixelCanvas(96,64);int s=variant*17+5;
            for(int k=0;k<9;k++)
            {
                double a=Hsh(k,s,1)*Math.PI*2,r=Hsh(k,s,2)*22;double cx=48+Math.Cos(a)*r*1.3,cy=34+Math.Sin(a)*r*.55,rx=13+Hsh(k,s,3)*12,ry=rx*.62;
                Disk(cv,cx,cy,rx,ry,CloudRamp,.18);
            }
            Disk(cv,48,30,24,15,CloudRamp,.3);
            puffCache[variant]=cv;return cv;
        }
        // ---------- vessels and ports ----------
        // kind 0 Boat: a small wooden boat with one sail; 1 Galley: a long hull with oars and a striped square sail;
        // 2 War Galley: a darker hull with a bronze ram, shields along the side and a red sail. Waterline near the bottom.
        static readonly uint[] HullWood={Rgb(70,44,26),Rgb(102,66,38),Rgb(136,92,52),Rgb(170,122,72)};
        public static PixelCanvas ShipSprite(int kind)
        {
            var cv=new PixelCanvas(64,64);int wl=56;int len=kind==0?16:26,depth=kind==0?5:7;int cx=32;
            // Wake and water line.
            for(int x=cx-len-4;x<=cx+len+4;x++){if((x+wl)%3!=0)cv.Over(x,wl+1,Rgb(214,238,250,200));if(x%4==0)cv.Over(x,wl+2,Rgb(160,214,240,160));}
            // Hull: curved bottom, raised bow (right) and stern (left).
            for(int x=cx-len;x<=cx+len;x++)
            {
                double u=(x-cx)/(double)len;int top=wl-depth-(int)Math.Round(Math.Pow(Math.Abs(u),3)*(kind==0?3:5));int bottom=wl-(int)Math.Round(Math.Pow(Math.Abs(u),2)*(depth-1));
                for(int y=top;y<=bottom;y++){int k=y==top?3:(y-top)<=1?2:y>=bottom-1?0:1;cv.Over(x,y,(kind==2&&k>0)?Shade(HullWood[k],.8):HullWood[k]);}
                if(kind>0&&(x-cx)%3==0&&Math.Abs(u)<.8)cv.Over(x,top+2,Rgb(52,34,20));
            }
            if(kind==2){for(int k=0;k<4;k++)cv.Over(cx+len+1+k,wl-2,Rgb(196,150,70));for(int x=cx-len+4;x<cx+len-3;x+=4){cv.Over(x,wl-depth-1,Rgb(200,200,210));cv.Over(x+1,wl-depth-1,Rgb(200,60,50));}}
            if(kind>0)for(int x=cx-len+3;x<cx+len-2;x+=3){cv.Over(x,wl+1,Rgb(120,86,50));cv.Over(x-1,wl+2,Rgb(120,86,50));}
            // Mast and sail.
            int mastTop=kind==0?wl-28:wl-40;RectFill(cv,cx-1,mastTop,cx+1,wl-depth,Rgb(84,56,32));
            int sw=kind==0?8:15,sh=kind==0?14:20,sy=mastTop+3;
            for(int y=sy;y<sy+sh;y++)for(int x=cx-sw;x<=cx+sw;x++)
            {
                double bulge=Math.Sin((y-sy)/(double)sh*Math.PI)*2;if(Math.Abs(x-cx)>sw-1+bulge*.5)continue;
                uint c=kind==2?Rgb(196,52,44):((kind==1&&((x-cx+sw)/5)%2==1)?Rgb(52,88,170):Rgb(240,232,212));
                if(x>cx+sw/2)c=Shade(c,.82);cv.Over(x+(int)bulge/2,y,c);
            }
            RectFill(cv,cx-sw,sy-1,cx+sw+1,sy,Rgb(84,56,32));cv.Over(cx,mastTop-1,Rgb(214,60,50));cv.Over(cx+1,mastTop-1,Rgb(214,60,50));cv.Over(cx+2,mastTop,Rgb(214,60,50));
            Outline(cv,Ink);return cv;
        }
        // A port on the coast: a timber jetty with a crane, a warehouse and stacked goods.
        static PixelCanvas portSprite;
        public static PixelCanvas PortSprite()
        {
            if(portSprite!=null)return portSprite;var cv=new PixelCanvas(SW,SH);
            RectFill(cv,AX-16,AY+4,AX+18,AY+7,Rgb(150,108,64));for(int x=AX-16;x<AX+18;x+=3)cv.Over(x,AY+5,Rgb(110,76,44));
            for(int x=AX-14;x<AX+18;x+=6)RectFill(cv,x,AY+7,x+1,AY+10,Rgb(84,56,32));
            RectFill(cv,AX-12,AY-4,AX+2,AY+4,Rgb(214,190,150));RectFill(cv,AX-2,AY-4,AX+2,AY+4,Rgb(180,156,118));RectFill(cv,AX-7,AY,AX-4,AY+4,Rgb(70,44,30));
            Gable(cv,AX-5,AY-5,16,5,RoofRed);
            RectFill(cv,AX+10,AY-14,AX+12,AY+4,Rgb(96,64,36));RectFill(cv,AX+10,AY-14,AX+20,AY-12,Rgb(96,64,36));RectFill(cv,AX+18,AY-12,AX+19,AY-6,Rgb(60,60,60));RectFill(cv,AX+16,AY-6,AX+21,AY-3,Rgb(150,110,60));
            RectFill(cv,AX+4,AY,AX+8,AY+4,Rgb(150,110,60));RectFill(cv,AX+5,AY-3,AX+8,AY,Rgb(176,132,76));
            Outline(cv,Ink);portSprite=cv;return cv;
        }
        // Outlying farmsteads on land next to a growing city: two or three houses and a tree.
        static readonly Dictionary<int,PixelCanvas> hamletCache=new Dictionary<int,PixelCanvas>();
        public static PixelCanvas Hamlet(int style,int variant)
        {
            style=Math.Max(0,Math.Min(3,style));variant&=7;int key=style*8+variant;PixelCanvas cv;
            if(hamletCache.TryGetValue(key,out cv))return cv;
            cv=new PixelCanvas(SW,SH);var spots=Spots(variant*13+style*5+2,2+variant%2,16,7,9);int i=0;
            foreach(var q in spots){int hx=(int)q[0],hy=(int)q[1];if(i==spots.Count-1&&variant%3!=0)Broadleaf(cv,hx,hy,4,Tree0);else House(cv,hx,hy,style,variant+i);i++;}
            Outline(cv,Ink);hamletCache[key]=cv;return cv;
        }
        // Hills (owner request, 31 Oct 2026: hills must look like hills): two or three grassy mounds rising from the tile, lit
        // from the north-west with a pale crest, olive shadow on the far side, a few tufts and the usual dark outline.
        static readonly int[][] HillMounds={new[]{21,45,15,10,40,49,17,12},new[]{30,46,21,14,48,52,10,6},new[]{17,49,12,8,33,44,15,10,47,51,13,8}};
        static PixelCanvas HillSprite(int variant)
        {
            var cv=new PixelCanvas(SW,SH);var m=HillMounds[variant%HillMounds.Length];
            for(int k=0;k<m.Length;k+=4)
            {
                double cx=m[k],by=m[k+1],rw=m[k+2],rh=m[k+3];
                for(int y=(int)(by-rh);y<=by+1;y++)for(int x=(int)(cx-rw);x<=cx+rw;x++)
                {
                    double nx=(x-cx)/rw,ny=(y-by)/rh;if(nx*nx+ny*ny>1||ny>.12)continue;
                    double lit=.62-.38*nx-.42*ny-.18*(1-Math.Sqrt(Math.Max(0,1-nx*nx-ny*ny)));
                    uint c=RampPick(Grass,lit+(Hsh(x,y,707)-.5)*.1);
                    if(lit<.42)c=MixC(c,Rgb(84,96,52),Math.Min(.4,(.42-lit)*1.6));
                    if(Hsh(x,y,709)>.96&&ny<-.2)c=lit>.6?Grass[4]:Grass[1];
                    cv.Set(x,y,c);
                }
            }
            Outline(cv,Ink);return cv;
        }
        // Priest (owner request, 31 Oct 2026): a hooded figure in a long robe with a staff and a small flame, outlined like the
        // other unit sprites; drawn because no painted picture exists yet (slot Visuals/unit-15).
        public static PixelCanvas PriestSprite()
        {
            var cv=new PixelCanvas(64,64);uint[] robe=Ramp(70,28,40,110,40,56,150,58,72,186,86,92,214,128,120),gold=HudGold;
            Poly(cv,new[]{P(24,22),P(40,22),P(46,56),P(18,56)},(X,Y)=>RampPick(robe,.85-(X-18)/34.0-(Y-22)/120.0));
            Poly(cv,new[]{P(30,22),P(34,22),P(36,56),P(28,56)},(X,Y)=>RampPick(gold,.7));
            for(int y=10;y<=24;y++)for(int x=24;x<=40;x++){double dx=(x-32)/8.0,dy=(y-17)/7.5;if(dx*dx+dy*dy<=1)cv.Set(x,y,RampPick(robe,.75-dx*.25-dy*.2));}
            for(int y=14;y<=21;y++)for(int x=28;x<=35;x++){double dx=(x-31.5)/4.2,dy=(y-17.5)/4.2;if(dx*dx+dy*dy<=1)cv.Set(x,y,Rgb(214,170,130));}
            Line(cv,47,14,47,58,1,HudWood);
            for(int y=6;y<=13;y++)for(int x=44;x<=50;x++){double dx=(x-47)/3.4,dy=(y-10)/4.0;if(dx*dx+dy*dy<=1)cv.Set(x,y,y<9?Rgb(255,236,150):Rgb(245,150,60));}
            Outline(cv,Ink);return cv;
        }
        // Placeholder leader portraits for the real civilisations until painted ones exist (Resources/Leaders/leader-17..28):
        // a dark bust against a sky in the civilisation's colours, rim-lit in gold, wearing headgear of its culture.
        // k: 0 China, 1 Egypt, 2 Rome, 3 Greece, 4 Aztec, 5 Inca, 6 Maya, 7 Ethiopia, 8 Arabia, 9 Persia, 10 India, 11 Babylon.
        public static PixelCanvas LeaderPlaceholder(int k)
        {
            int W=150,H=200;var cv=new PixelCanvas(W,H);
            uint[][] skies={Ramp(60,16,20,120,30,30,170,60,40,214,120,60,240,190,110),Ramp(40,30,70,90,60,120,170,110,90,230,170,90,250,220,150),Ramp(50,20,30,110,30,40,160,60,60,200,120,90,236,200,160),
             Ramp(20,40,80,40,80,140,80,130,190,140,180,220,210,230,245),Ramp(30,60,50,40,110,90,70,160,120,210,170,70,245,220,120),Ramp(60,40,30,120,80,40,180,130,60,220,180,90,245,225,150),
             Ramp(20,60,40,30,100,60,60,140,90,140,180,110,210,220,170),Ramp(30,60,30,60,110,50,200,170,50,220,60,40,245,200,120),Ramp(20,50,40,40,90,70,170,150,90,230,200,120,250,235,190),
             Ramp(40,20,70,80,40,120,140,80,150,210,150,90,245,215,150),Ramp(70,30,20,150,60,30,220,120,40,240,170,80,250,220,160),Ramp(30,40,80,60,70,140,120,110,170,210,170,110,245,220,160)};
            var sky=skies[k%skies.Length];uint skin=Rgb(26,22,30),rim=Rgb(236,196,110);
            for(int y=0;y<H;y++)for(int x=0;x<W;x++){double v=.95-y/(double)H*.75+(VNoise(x/18.0,y/14.0,900+k)-.5)*.18;cv.Set(x,y,RampPick(sky,v));}
            Func<int,int,bool> body=(x,y)=>{double hx=(x-75)/27.0,hy=(y-92)/33.0;if(hx*hx+hy*hy<=1)return true;if(y>118&&y<132&&Math.Abs(x-75)<12)return true;double sx=(x-75)/(55.0+(y-150)*.55),sy=(y-178)/48.0;return y>=130&&sx*sx+sy*sy<=1;};
            Func<int,int,bool> hat=(x,y)=>{int dx=x-75;switch(k){
             case 0:return y>=48&&y<62&&Math.Abs(dx)<32||y>=40&&y<48&&Math.Abs(dx)<14;
             case 1:return y>=52&&y<84&&Math.Abs(dx)<30+(y-52)/2||y>=84&&y<128&&Math.Abs(dx)>=24&&Math.Abs(dx)<36;
             case 2:return y>=60&&y<70&&Math.Abs(dx)<30&&(x+y)%5<3;
             case 3:return y>=38&&y<76&&Math.Abs(dx)<29||y>=22&&y<40&&Math.Abs(dx)<5+(40-y)/3&&Math.Abs(dx)<12;
             case 4:return y>=16&&y<66&&Math.Abs(dx)<20+(66-y)&&(y>=56||Math.Abs(dx)%9<5);
             case 5:return y>=58&&y<68&&Math.Abs(dx)<30||y>=40&&y<58&&Math.Abs(dx)<4;
             case 6:return y>=20&&y<66&&Math.Abs(dx-(66-y)/3)<18;
             case 7:return y>=40&&y<64&&Math.Abs(dx)<24+(y-40)/4||y>=30&&y<40&&Math.Abs(dx)<6;
             case 8:return y>=46&&y<74&&Math.Abs(dx)<31||y>=74&&y<140&&Math.Abs(dx)>=26&&Math.Abs(dx)<34;
             case 9:return y>=24&&y<72&&Math.Abs(dx)<20+(y-24)/6;
             case 10:return y>=44&&y<74&&Math.Abs(dx)<31+(y-44)/8||y>=36&&y<46&&Math.Abs(dx-8)<5;
             default:return y>=30&&y<72&&Math.Abs(dx)<22;}};
            for(int y=0;y<H;y++)for(int x=0;x<W;x++)if(body(x,y)||hat(x,y))cv.Set(x,y,hat(x,y)?Rgb(52,40,30):skin);
            for(int y=1;y<H;y++)for(int x=1;x<W;x++){bool inside=body(x,y)||hat(x,y);if(inside&&!(body(x-1,y-1)||hat(x-1,y-1)))cv.Set(x,y,rim);}
            for(int x=0;x<W;x++){cv.Set(x,0,rim);cv.Set(x,H-1,rim);}for(int y=0;y<H;y++){cv.Set(0,y,rim);cv.Set(W-1,y,rim);}
            return cv;
        }
        // Ancient gateway (owner request, 31 Oct 2026): two weathered stone pillars and a lintel framing a swirling portal whose
        // colour tells the world beyond: 0 gold (home), 1 fae green, 2 ash grey, 3 infernal red, 4 plague yellow-green, 5 sea blue.
        static readonly Dictionary<int,PixelCanvas> gateCache=new Dictionary<int,PixelCanvas>();
        public const int SealedGate=6; // a stone door barred with iron and a gold lock, while the gates are locked
        public static PixelCanvas GatewaySprite(int kind)
        {
            PixelCanvas cv;if(gateCache.TryGetValue(kind,out cv))return cv;cv=new PixelCanvas(64,64);
            uint[][] glows={Ramp(120,80,20,180,130,40,230,180,70,250,215,120,255,245,200),Ramp(20,80,60,40,140,100,80,200,150,150,240,200,220,255,240),Ramp(50,50,55,90,90,95,140,140,145,190,190,195,235,235,240),
             Ramp(80,10,10,150,30,20,220,70,30,250,140,50,255,220,120),Ramp(60,70,20,110,130,30,160,180,40,200,215,90,235,240,170),Ramp(10,40,90,20,80,150,50,130,210,120,190,240,210,240,255)};
            var glow=glows[Math.Max(0,Math.Min(5,kind))];uint[] stone=Ramp(60,58,56,95,92,88,130,126,120,165,160,152,200,196,186);
            for(int y=14;y<=46;y++)for(int x=22;x<=42;x++){double dx=(x-32)/9.5,dy=(y-31)/15.0,d=dx*dx+dy*dy;if(d>1)continue;double a=Math.Atan2(dy,dx),swirl=.5+.5*Math.Sin(a*3+Math.Sqrt(d)*9);cv.Set(x,y,RampPick(glow,.25+.55*swirl*(1-d*.5)+.2*(1-d)));}
            if(kind==SealedGate){RectFill(cv,22,13,42,47,RampPick(stone,.22));for(int y=19;y<47;y+=9)RectFill(cv,22,y,42,y+1,stone[0]);uint[] gold=Ramp(120,80,20,180,130,40,230,180,70,250,215,120,255,245,200);RectFill(cv,29,26,35,33,RampPick(gold,.7));RectFill(cv,31,28,33,31,stone[0]);}
            RectFill(cv,16,12,21,48,RampPick(stone,.7));RectFill(cv,43,12,48,48,RampPick(stone,.45));RectFill(cv,13,7,51,12,RampPick(stone,.8));
            for(int y=13;y<48;y+=5){cv.Set(16,y,stone[0]);cv.Set(43,y,stone[0]);}for(int x=14;x<51;x+=6)cv.Set(x,9,stone[1]);
            RectFill(cv,12,46,52,49,RampPick(stone,.35));
            Outline(cv,Ink);gateCache[kind]=cv;return cv;
        }
        static readonly Dictionary<int,PixelCanvas> spriteCache=new Dictionary<int,PixelCanvas>();
        // Returns null for terrain with no raised scenery.
        public static PixelCanvas Sprite(int t,int variant)
        {
            int key=t*10+variant;PixelCanvas cv;if(spriteCache.TryGetValue(key,out cv))return cv;
            switch(t)
            {
                case 1:case 13:case 11:case 19:cv=ForestSprite(t,variant);break;
                case 0:cv=GroveSprite(variant);break;
                case 2:cv=HillSprite(variant);break; // grassy mounds over the shaded relief in the ground (Compose)
                case 5:cv=MountainSprite(variant);break;
                case 17:cv=null;break; // volcanoes are relief in the ground (Compose)
                case 15:cv=GlacierSprite(variant);break;
                case 18:cv=RocksSprite(variant);break;
                case 9:cv=BogSprite(variant);break;
                case 16:cv=AcaciaSprite(variant);break;
                case 3:cv=null;break; // open desert, no cacti (owner request)
                case 10:cv=DeadTreeSprite(variant);break;
                case 20:cv=TuftSprite(variant);break;
                default:cv=null;break;
            }
            spriteCache[key]=cv;return cv;
        }

        // ---------- tile composition: organic, level terrain (64 x 40) ----------
        // Owner request 29 Oct 2026: terrain must blend far more naturally and there must be no step between land and sea.
        // Technique (noise-driven transition zones, as used for tile-map terrain transitions): every pixel looks up the terrain
        // at its own position pushed sideways by smooth world-space noise ("domain warping"), so borders between biomes and
        // coastlines meander across tile edges instead of following the grid. Textures are sampled in world coordinates, so a
        // grassland flows seamlessly from one tile into the next. Near a border the two terrains dither into each other; on
        // shores land gets a wet sand (or rock) lip and the water shallows and moving foam, all on one level.
        public static int Height(int t){return 0;}
        const int Margin=8;const double WarpBroad=13,WarpFine=4;
        static int[] distanceOffsets;static double[] distanceLengths;
        static void BuildOffsets(){if(distanceOffsets!=null)return;var list=new List<int[]>();for(int dy=-6;dy<=6;dy++)for(int dx=-6;dx<=6;dx++){if(dx==0&&dy==0)continue;double d=Math.Sqrt(dx*dx+dy*dy);if(d<=6.2)list.Add(new[]{dx,dy});}list.Sort((a,b)=>(a[0]*a[0]+a[1]*a[1]).CompareTo(b[0]*b[0]+b[1]*b[1]));var steps=new int[list.Count*2];var lengths=new double[list.Count];for(int i=0;i<list.Count;i++){steps[i*2]=list[i][0];steps[i*2+1]=list[i][1];lengths[i]=Math.Sqrt(list[i][0]*list[i][0]+list[i][1]*list[i][1]);}distanceLengths=lengths;distanceOffsets=steps;/* last: another painter may be looking (RealmGame.OldGround) */}
        // The terrain seen at world pixel (gx,gy): its position warped by two octaves of noise, then looked up in the 3 x 3 block.
        static int WarpedTerrain(int[] n9,int wx,int wy,int lx,int ly)
        {
            double gx=wx*TW+lx,gy=wy*TH+ly;
            double ox=(VNoise(gx/26.0,gy/26.0,101)-.5)*2*WarpBroad+(VNoise(gx/7.0,gy/7.0,103)-.5)*2*WarpFine;
            double oy=(VNoise(gx/26.0,gy/26.0,107)-.5)*2*WarpBroad+(VNoise(gx/7.0,gy/7.0,109)-.5)*2*WarpFine;
            double sx=lx+ox,sy=ly+oy;int tx=sx<0?-1:sx>=TW?1:0,ty=sy<0?-1:sy>=TH?1:0;
            int t=n9[(ty+1)*3+tx+1];return t<0?n9[4]:t;
        }
        // Hills (owner request, 31 Oct 2026: look like hills): rounded grassy mounds. Dome centres sit on a jittered world-space
        // grid, each an ellipse squashed for the 3/4 view with a smooth (smoothstep) profile; the tallest dome at a pixel wins.
        static double HillDomes(int gx,int gy)
        {
            // Soft overlapping rises (gaussian bumps summed, then eased), so neighbouring hills run into each other in long
            // rolling slopes instead of meeting in creases.
            double sum=0;int ci0=(int)Math.Floor(gx/44.0),cj0=(int)Math.Floor(gy/38.0);
            for(int j=-1;j<=2;j++)for(int i=-1;i<=2;i++)
            {
                int ci=ci0+i,cj=cj0+j;double px=(ci+.1+.8*Hsh(ci,cj,611))*44,py=(cj+.1+.8*Hsh(ci,cj,613))*38,rx=17+9*Hsh(ci,cj,617),ry=rx*(.7+.25*Hsh(ci,cj,621));
                double dx=(gx-px)/rx,dy=(gy-py)/ry;sum+=(.65+.35*Hsh(ci,cj,619))*Math.Exp(-(dx*dx+dy*dy)*1.6);
            }
            return 1-Math.Exp(-sum*1.4);
        }
        static double HillHeight(int gx,int gy){return .78*VNoise(gx/16.0,gy/11.5,301)+.22*VNoise(gx/6.5,gy/4.8,303);}
        public static bool VolcanoPainted;/* set by RealmGame once the volcano pictures are found (LookSample.cs) */
        static bool Relief(int t){return t==2||t==5||t==17;}
        // Mountains and volcanoes are relief in the ground like hills (owner request): no separate sprite sits on the tile.
        // Height comes from ridged noise (1 - |2n - 1|, the usual way to get sharp crests and valleys) over a massif centred on
        // each mountain tile, fading in from the range's edge; it is hill-shaded from the north-west and coloured by height:
        // brown-grey foothills, grey rock, then snow on the crests, blue-grey where the snow lies in shadow.
        static double Ridged(double x,double y,int s){return 1-Math.Abs(2*VNoise(x,y,s)-1);}
        static double Massif(int[] n9,int wx,int wy,int gx,int gy,int terrain,double rx,double ry)
        {
            double best=0;
            for(int k=0;k<9;k++){if(n9[k]!=terrain)continue;double cx,cy;CentreOf(k,wx,wy,out cx,out cy);
                double dx=(gx-cx)/rx,dy=(gy-cy)/ry,d=Math.Sqrt(dx*dx+dy*dy);best=Math.Max(best,1-d);}
            return Math.Max(0,best);
        }
        static double MountainHeight(int[] n9,int wx,int wy,int gx,int gy,double fade)
        {
            // Ridges are sampled on rotated axes so the value-noise grid never lines up with the map rows.
            double u=gx*.8+gy*.9,v=-gx*.6+gy*1.2;double r1=Ridged(u/24.0,v/18.0,401),r2=Ridged(u/8.0,v/6.5,403);
            return fade*fade*(3-2*fade)*(.55*Math.Pow(Massif(n9,wx,wy,gx,gy,5,32,32),1.3)+.35*r1*r1+.1*r2);
        }
        static readonly uint[] Foothill=Ramp(58,52,44,86,76,62,112,100,80,140,126,100,168,154,124);
        static readonly uint[] Snow={Rgb(118,136,168),Rgb(150,170,200),Rgb(196,212,232),Rgb(232,240,248),Rgb(252,253,255)};
        static uint MountainPixel(int[] n9,int wx,int wy,int gx,int gy,double edge)
        {
            double fade=Math.Min(1,(edge>98?9:edge)/9.0);
            double h=MountainHeight(n9,wx,wy,gx,gy,fade);
            double hl=MountainHeight(n9,wx,wy,gx-1,gy,fade),hr=MountainHeight(n9,wx,wy,gx+1,gy,fade),hu=MountainHeight(n9,wx,wy,gx,gy-1,fade),hd=MountainHeight(n9,wx,wy,gx,gy+1,fade);
            double light=.5+((hr-hl)+(hd-hu)*1.3)*5.2+(Bay(gx,gy)-.5)*.12;
            // Snow line wanders with noise so the caps follow the crests rather than a contour.
            // The raised peaks (MountainSprite) carry the snow; the ground beneath stays rock and foothill.
            double snowLine=.92+(VNoise(gx/9.0,gy/7.0,409)-.5)*.1;
            if(h>snowLine)return RampPick(Snow,light+.15);
            if(h>snowLine-.03&&Bay(gx,gy)<.5)return RampPick(Snow,light);
            double rock=Math.Min(1,Math.Max(0,(h-.22)/.25));
            uint c=MixC(RampPick(Foothill,light),RampPick(Rock,light),rock);
            if(rock>.5&&Hsh(gx,gy>>1,411)>.93)c=Shade(c,.8);
            return c;
        }
        // Volcanoes: a stratovolcano cone with concave flanks, a summit crater holding glowing lava, radial gullies cut down
        // the slopes, and one or two lava streams, on dark basalt.
        static uint VolcanoPixel(int[] n9,int wx,int wy,int gx,int gy,double edge)
        {
            double fade=Math.Min(1,(edge>98?7:edge)/5.0);
            double cx=0,cy=0,best=9;
            for(int k=0;k<9;k++){if(n9[k]!=17)continue;double x0,y0;CentreOf(k,wx,wy,out x0,out y0);y0+=3;double dx=(gx-x0)/24.0,dy=(gy-y0)/18.0,d0=Math.Sqrt(dx*dx+dy*dy);if(d0<best){best=d0;cx=x0;cy=y0;}}
            Func<int,int,double> height=(x,y)=>{double dx=(x-cx)/24.0,dy=(y-cy)/18.0,d=Math.Sqrt(dx*dx+dy*dy);double cone=Math.Pow(Math.Max(0,1-d),1.6);
                double a=Math.Atan2(dy,dx),gully=.5+.5*Math.Sin(a*13+VNoise(x/8.0,y/8.0,421)*4);
                double crater=d<.17?(.17-d)*2.2:0;return fade*(cone-crater-(d>.2?.05*gully*cone:0))+(1-fade)*.05*VNoise(x/5.0,y/5.0,423);};
            double h=height(gx,gy),light=.48+((height(gx+1,gy)-height(gx-1,gy))*1.2+(height(gx,gy+1)-height(gx,gy-1))*.35)*6+(Bay(gx,gy)-.5)*.12;
            double ddx=(gx-cx)/24.0,ddy=(gy-cy)/18.0,dist=Math.Sqrt(ddx*ddx+ddy*ddy),ang=Math.Atan2(ddy,ddx);
            if(fade>.6&&dist<.13)return Hsh(gx>>1,gy>>1,425)>.35?Rgb(244,118,38):Rgb(255,196,80);
            if(fade>.6&&dist<.17)return Rgb(40,30,32);
            // Lava streams: thin channels down two set bearings, glowing near the top and cooling to dark red lower down.
            int seed=(wx*31+wy*17)&7;
            foreach(double bearing in new[]{1.2+seed*.3,2.6+seed*.2})
            {double off=ang-bearing-.25*Math.Sin(dist*9);off=Math.Atan2(Math.Sin(off),Math.Cos(off));
             if(fade>.6&&dist>.15&&dist<.85&&Math.Abs(off)*dist*24<1.1)return dist<.45?Rgb(236,104,34):dist<.65?Rgb(176,62,30):Rgb(110,44,32);}
            // The south flank faces the viewer in this three-quarter view; beyond the foot of the cone it casts a shadow to the south-east.
            if(ddy>0&&dist<1)light+=.12*(1-dist);
            if(dist>1&&dist<1.25&&ddx+ddy>.9)light-=.18;
            return RampPick(VolcanoRock,Math.Max(.22,light+(h<.08?.1:0)));
        }
        static uint Ground(int t,int gx,int gy,int frame){return BasePixel(t,gx,gy,0,IsWater(t)?frame:0);}        // How near a pixel is to edge dir: 1 on that edge, 0 at the centre, negative towards the opposite edge.
        static double EdgeE(int dir,int px,int py)
        {
            double u=(px+.5-TW/2.0)/(TW/2.0),v=(py+.5-TH/2.0)/(TH/2.0);
            switch(dir){case 0:return -v;case 1:return u;case 2:return v;default:return -u;}
        }
        static readonly int[] MidX={TW/2,TW-1,TW/2,0},MidY={0,TH/2,TH-1,TH/2};
        static PixelCanvas RiverOverlay(int mask,int variant,int frame=0)
        {
            var cv=new PixelCanvas(TW,TH);uint wet=Rgb(40,110,160);
            var ends=new List<int>();for(int k=0;k<4;k++)if((mask&(1<<k))!=0)ends.Add(k);
            if(ends.Count==0)ends.Add(-1);
            bool tree=RiverTree(mask,4);
            flowAlong=null;if(tree)FlowStart(TW,TH);
            if(tree){var ex=new double[4];var ey=new double[4];for(int k=0;k<4;k++){ex[k]=MidX[k]+.5;ey[k]=MidY[k]+.5;}RiverChannel(cv,TW/2.0,TH/2.0,ex,ey,mask,variant,1,wet);ends.Clear();ends.Add(0);ends.Add(1);}
            else foreach(int k in ends)
            {
                int ex=k<0?TW/2:MidX[k],ey=k<0?TH/2:MidY[k];bool vertical=k==0||k==2;
                // Each arm bends in a gentle S between the centre and the tile edge; both ends stay fixed so rivers join up.
                double bend=(3.5+variant*1.5)*(k%2==0?1:-1);
                for(int s=0;s<=48;s++)
                {
                    double t=s/48.0,x=TW/2+(ex-TW/2)*t,y=TH/2+(ey-TH/2)*t,wob=Math.Sin(t*Math.PI)*bend*Math.Cos(t*Math.PI*.9);
                    double bx=x+(vertical?wob:0),by=y+(vertical?0:wob*.8);double r=2.4+.8*Math.Sin(t*Math.PI);
                    for(int dy=-4;dy<=4;dy++)for(int dx=-4;dx<=4;dx++)if(dx*dx+dy*dy<=r*r)cv.Set((int)Math.Round(bx)+dx,(int)Math.Round(by)+dy,wet);
                }
            }
            if(ends.Count==1)for(int dy=-4;dy<=4;dy++)for(int dx=-5;dx<=5;dx++)if(dx*dx/25.0+dy*dy/16.0<=1)cv.Set(TW/2+dx,TH/2+dy,wet);
            var o=new PixelCanvas(TW,TH);
            for(int y=0;y<TH;y++)for(int x=0;x<TW;x++)
            {
                if((cv.Get(x,y)>>24)==0)continue;
                int nb=0;if((cv.Get(x+1,y)>>24)==0&&x<TW-1)nb++;if((cv.Get(x-1,y)>>24)==0&&x>0)nb++;if((cv.Get(x,y+1)>>24)==0&&y<TH-1)nb++;if((cv.Get(x,y-1)>>24)==0&&y>0)nb++;
                if(nb>0)o.Set(x,y,Rgb(24,70,110));
                else o.Set(x,y,FlowTint(Hsh(x,y,5)>.9?Rgb(86,164,200):((x+y)%7!=0?Rgb(52,128,176):Rgb(64,140,184)),y*TW+x,frame));
            }
            return o;
        }
        // ---------- river junctions (owner report, 11 Nov 2026: "how rivers merge should be more realistic") ----------
        // Every arm of a river tile used to run to the tile's centre, so three channels met at a point at equal angles, like a road
        // junction. Rivers do not join like that (Horton 1945 and later work on junction angles; Leopold and Maddock 1953 on
        // channel width):
        //  - water flows one way, so a tile has one outflow and its channels only ever join going downstream, never part;
        //  - the larger stream carries straight on as the trunk, in one smooth bend from where it enters to where it leaves;
        //  - a tributary swings round to enter the trunk at an acute angle, pointing downstream, part-way along it;
        //  - a channel's width grows with the water it carries (about the square root of the flow), so headwaters are thin, the
        //    river is wider below every junction, and a spring begins as a trickle.
        // The mask carries what is needed beside the arms: the outflow side (bits 6-8, side + 1; 0 when not known, which keeps the
        // old drawing) and a width class of 0 to 3 for each arm (two bits each from bit 9), the same on both tiles of a shared edge.
        public const int RiverDownShift=6,RiverWidthShift=9;
        internal static readonly double[] RiverRadius={1.45,2.0,2.6,3.2};
        public static int RiverWidthClass(int flow){return flow<3?0:flow<7?1:flow<15?2:3;}
        static bool RiverTree(int mask,int dirs){int down=((mask>>RiverDownShift)&7)-1;return down>=0&&down<dirs&&(mask&(1<<down))!=0;}
        static void RiverChannel(PixelCanvas cv,double cx,double cy,double[] ex,double[] ey,int mask,int variant,double squash,uint wet)
        {
            int dirs=ex.Length,down=((mask>>RiverDownShift)&7)-1;var ups=new List<int>();
            for(int k=0;k<dirs;k++)if(k!=down&&(mask&(1<<k))!=0)ups.Add(k);
            Func<int,double> rad=k=>RiverRadius[(mask>>(RiverWidthShift+2*k))&3];
            ups.Sort((a,b)=>{int c=rad(b).CompareTo(rad(a));return c!=0?c:a.CompareTo(b);});
            Action<double,double,double,double> dot=(x,y,r,a)=>{int reach=(int)Math.Ceiling(r)+1;for(int dy=-reach;dy<=reach;dy++)for(int dx=-reach;dx<=reach;dx++){double dd=dx*dx+dy*dy*squash*squash;if(dd>r*r)continue;int qx=(int)Math.Round(x)+dx,qy=(int)Math.Round(y)+dy;cv.Set(qx,qy,wet);
                if(flowAlong!=null&&qx>=0&&qy>=0&&qx<cv.w&&qy<cv.h&&dd<flowCore[qy*cv.w+qx]){flowCore[qy*cv.w+qx]=dd;flowAlong[qy*cv.w+qx]=a;}}};
            // The trunk: from the largest inflow (or a spring just short of the centre) to the outflow, leaving both edges square on.
            double ox=ex[down],oy=ey[down],odx=cx-ox,ody=cy-oy,ol=Math.Sqrt(odx*odx+ody*ody);odx/=ol;ody/=ol;
            double sx0,sy0,c1x,c1y,r0,r3=rad(down);
            if(ups.Count==0){sx0=cx+odx*5;sy0=cy+ody*5;c1x=sx0;c1y=sy0;r0=.75;}
            else{int m=ups[0];sx0=ex[m];sy0=ey[m];c1x=sx0+(cx-sx0)*.55;c1y=sy0+(cy-sy0)*.55;r0=rad(m);}
            double c2x=ox+odx*ol*.55,c2y=oy+ody*ol*.55;
            const int N=64;var tx=new double[N+1];var ty=new double[N+1];var bx=new double[N+1];var by=new double[N+1];
            for(int i=0;i<=N;i++){double t=i/(double)N,a=(1-t)*(1-t)*(1-t),b=3*t*(1-t)*(1-t),c=3*t*t*(1-t),d=t*t*t;bx[i]=a*sx0+b*c1x+c*c2x+d*ox;by[i]=a*sy0+b*c1y+c*c2y+d*oy;}
            // A gentle S-shaped meander: sideways most in the two quarters, nothing at the ends, so tiles still join.
            double bump=(1.6+variant*.9)*(((down+variant)&1)==0?1:-1);
            for(int i=0;i<=N;i++){double t=i/(double)N,gx=bx[Math.Min(N,i+1)]-bx[Math.Max(0,i-1)],gy=by[Math.Min(N,i+1)]-by[Math.Max(0,i-1)],gl=Math.Sqrt(gx*gx+gy*gy),w=Math.Sin(t*Math.PI);w=w*w*Math.Sin(t*Math.PI*2)*bump;
                tx[i]=bx[i]+(gl>0?-gy/gl*w:0);ty[i]=by[i]+(gl>0?gx/gl*w/squash:0);}
            for(int i=0;i<=N;i++){double t=i/(double)N,f=Math.Max(0,Math.Min(1,(t-.25)/.5));dot(tx[i],ty[i],r0+(r3-r0)*Smooth(f),i*.8);}
            // Tributaries join the trunk past its middle, bending round to meet it at an acute angle, pointing downstream.
            for(int n=1;n<ups.Count;n++)
            {
                int k=ups[n],ji=(int)(N*Math.Min(.8,.5+.13*n));double jx=tx[ji],jy=ty[ji],ux=tx[ji-3]-tx[ji+3],uy=ty[ji-3]-ty[ji+3],ul=Math.Sqrt(ux*ux+uy*uy);if(ul<=0)continue;ux/=ul;uy/=ul;
                double qx=ex[k],qy=ey[k],vx=qx-jx,vy=qy-jy,dist=Math.Sqrt(vx*vx+vy*vy),ang=(ux*vy-uy*vx>=0?1:-1)*.7,rx=ux*Math.Cos(ang)-uy*Math.Sin(ang),ry=ux*Math.Sin(ang)+uy*Math.Cos(ang);
                double ix=cx-qx,iy=cy-qy,il=Math.Sqrt(ix*ix+iy*iy),a1x=qx+ix/il*dist*.4,a1y=qy+iy/il*dist*.4,a2x=jx+rx*dist*.42,a2y=jy+ry*dist*.42,r=rad(k);
                for(int i=0;i<=N;i++){double t=i/(double)N,a=(1-t)*(1-t)*(1-t),b=3*t*(1-t)*(1-t),c=3*t*t*(1-t),d=t*t*t;dot(a*qx+b*a1x+c*a2x+d*jx,a*qy+b*a1y+c*a2y+d*jy,r,i*.6+200*n);}
            }
        }
        // Running water (owner request, 11 Nov 2026: "animate the rivers in their direction of flow"). While a channel is drawn
        // each pixel notes how far down the channel it lies and how near its middle; the colouring then lays short bright
        // dashes along the middle and fainter ones to the side, two pixels further downstream each frame. Six pixels apart
        // and three frames, so the movement repeats without a jump. Only rivers whose outflow is known move.
        // One pair to a thread: the sand's painter asks for a river's shape on a worker thread while the map draws another (a test run of 24 Dec 2026 failed there).
        [ThreadStatic]static double[] flowAlong;[ThreadStatic]static double[] flowCore;
        static void FlowStart(int w,int h){flowAlong=new double[w*h];flowCore=new double[w*h];for(int i=0;i<flowAlong.Length;i++){flowAlong[i]=-1;flowCore[i]=1e9;}}
        static uint FlowTint(uint c,int idx,int frame)
        {
            if(flowAlong==null||flowAlong[idx]<0)return c;double at=flowAlong[idx]-frame*2.0,ph=((at%6)+6)%6,core=Math.Sqrt(flowCore[idx]);
            if(core<.85&&ph<2.2)return ph<1.1?Rgb(178,226,246):Rgb(122,192,228);
            if(core>=1.25&&core<2.2&&ph>=3&&ph<4.7&&((int)Math.Floor(at/6)&1)==0)return Rgb(100,176,214);
            return c;
        }
        static readonly Dictionary<int,PixelCanvas> riverCache=new Dictionary<int,PixelCanvas>();
        static PixelCanvas River(int mask,int variant,int frame=0){if(!RiverTree(mask,4))frame=0;int key=(mask*10+variant)*4+frame;PixelCanvas cv;if(!riverCache.TryGetValue(key,out cv)){cv=RiverOverlay(mask,variant,frame);flowAlong=null;riverCache[key]=cv;}return cv;}

        // One pixel of ground at field position (fx,fy), world pixel (gx,gy): the shared work of both layouts.
        static uint GroundPixel(int[] field,int W,int fx,int fy,int gx,int gy,int frame,int[] n9,int wx,int wy)
        {
                int t=field[fy*W+fx];bool water=IsWater(t);
                // Nearest pixel of the other class (land or water) and nearest pixel of another land group.
                double shore=99,border=99,hillEdge=Relief(t)?99:0;int other=-1;
                // The new look blends every kind of land into its neighbour (see LookBlend): the nearest pixel of any other land.
                bool look=NewLook.On&&hexCompose&&!water,seek=look&&lookBlend;double mixAt=seek?99:0;int mixWith=-1;
                for(int k=0;k<distanceLengths.Length&&(shore>98||border>98||hillEdge>98||mixAt>98);k++)
                {
                    int n=field[(fy+distanceOffsets[k*2+1])*W+fx+distanceOffsets[k*2]];double d=distanceLengths[k];
                    if(shore>98&&IsWater(n)!=water)shore=d;
                    if(border>98&&!water&&!IsWater(n)&&RampGroup[n]!=RampGroup[t]){border=d;other=n;}
                    if(hillEdge>98&&n!=t)hillEdge=d;
                    if(mixAt>98&&n!=t&&!IsWater(n)){mixAt=d;mixWith=n;}
                    if(d>4.5&&!water&&!seek&&shore>98&&border>98&&hillEdge<98)break;
                }
                uint c=look?(t==18&&shore>98&&(!seek||mixAt>98)?LandGround.Mean(LandGround.Crag):LookBase(t,gx,gy,frame))/* away from its edges the rock is covered by its painted picture */:Ground(t,gx,gy,frame);
                // Hills: shaded relief (hillshading, light from the north-west), fading in from the hills' edge so they rise
                // out of the surrounding grassland instead of sitting on it. Crests catch the light and hollows sit in shade.
                // Lit from the north-west: faces turned that way are bright, the far side falls into olive shadow, crests catch the
                // light and each mound has a dark foot on its southern side, so the hills read as raised ground.
                // With the new look the hills are raised land of their own (HillRelief.cs), so the ground under them is plain.
                if(t==2&&look){}
                else if(t==2){double m=Math.Min(1,(hillEdge>98?6:hillEdge)/4.5);double hc=HillDomes(gx,gy)*m,nw=HillDomes(gx-1,gy-1)*m,se=HillDomes(gx+1,gy+1)*m,up=HillDomes(gx,gy-2)*m;
                    double shade=1+(se-nw)*4.6+(hc-.45)*.16;
                    c=MixC(c,Rgb(118,130,64),.22*m);if(hc>.8)c=MixC(c,Grass[4],.25);
                    if(shade<1)c=MixC(c,Rgb(84,96,52),Math.Min(.3,(1-shade)*.9));c=Shade(c,Math.Max(.72,Math.Min(1.3,shade)));}
                else if(t==5)c=MountainPixel(n9,wx,wy,gx,gy,hillEdge);
                else if(t==17&&!(look&&VolcanoPainted))c=VolcanoPixel(n9,wx,wy,gx,gy,hillEdge);/* with its painted picture the ground is plain rock (22 Dec 2026); in the Depths too since 29 Dec) */
                if(!water)
                {
                    // Dithered blend into the neighbouring biome, strongest at the border.
                    if(look){if(mixWith>=0){c=HighTone(c,t);lookShare=LookBlend(t,mixWith,mixAt,gx,gy);if(lookShare>0)c=MixC(c,HighTone(LookBase(mixWith,gx,gy,frame),mixWith),lookShare);}else{c=HighTone(c,t);lookShare=0;}}
                    else if(other>=0&&border<=3.6&&Bay(gx,gy)<(3.9-border)/4.6)c=Ground(other,gx,gy,frame);
                    // Shore lip: wet sand (or rock on rocky, mountain and volcanic ground), level with the water.
                    // Coasts as in the gallery maps: mostly grey rock cliffs (a visible face where the sea lies to the south, a
                    // rocky rim elsewhere), sandy beaches in places and along deserts and savanna, ice at the poles.
                    if(shore<=6.2)
                    {
                        // Only the rocky coastline stands above the water as a cliff (owner request, 10 Nov 2026: "other than the rocky
                        // cliff tiles there should absolutely not be a step up from the sea to land"). Every other shore meets the sea
                        // at its own level: sand on dry and sandy coasts, shingle or mud elsewhere, ice at the poles, and a low rim of
                        // loose rock under mountains and volcanoes, each fading into the land with no dark line or face.
                        bool ice=t==14||t==15,cliff=t==18;
                        if(ice){if(shore<=3.2)c=MixC(c,Ice[4],shore<=1.5?.7:shore<=2.3?.42:.18);}
                        else if(t==5||t==17){if(shore<=2.6)c=MixC(c,RampPick(Rock,.62+(Hsh(gx,gy,515)-.5)*.3),shore<=1.5?.6:.3);}
                        else if(!cliff)
                        {
                            double kind=VNoise(gx/22.0,gy/16.0,511);uint lip=t==3||t==16||t==20||kind>.5?Sand[3]:kind>.3?MixC(Sand[2],Rgb(148,150,136),.6):MixC(Sand[1],Rgb(96,104,70),.55);
                            double reach=3.4+1.6*VNoise(gx/9.0,gy/9.0,517);
                            if(shore<=reach)c=MixC(c,lip,shore<=1.5?.72:shore<=2.4?.48:.24*(1-(shore-2.4)/(reach-2.3)));
                        }
                        else
                        {
                            int below=0;for(int k=1;k<=6&&below==0;k++)if(IsWater(field[(fy+k)*W+fx]))below=k;
                            if(below>0)
                            {
                                if(look)c=LandGround.CliffTone(gx,gy,below);else{
                                double streak=(Hsh(gx,gy>>2,513)-.5)*.25+(gx%3==0?-.08:0);
                                c=below>=5?RampPick(Rock,below==6?.92:.8):RampPick(Rock,.6-(4-below)*.12+streak);if(below==1)c=Shade(c,.7);}
                            }
                            else if(shore<=2.3)c=look?LandGround.CliffTone(gx,gy,shore<=1.5?3:5):MixC(c,RampPick(Rock,.55+(Hsh(gx,gy,515)-.5)*.4),shore<=1.5?.75:.4);
                        }
                    }
                }
                else if(shore<=6.2)
                {
                    // Foam at the water's edge, moving with the frame; then a band of lighter shallows.
                    if(shore<=2.3&&Hsh((gx+frame)>>1,gy>>1,frame+7)>.22)c=shore<=1.5?Rgb(242,249,252):Rgb(192,229,242);
                    else c=MixC(c,Rgb(84,204,226),.55*(1-(shore-2)/4.2));
                }
                // The new look's grade of the land (LookLand), blended across a border as the ground itself is.
                if(look)c=lookShare>0?MixC(Skinned(LookLand(c,t,gx,gy),t,gx,gy),Skinned(LookLand(c,mixWith,gx,gy),mixWith,gx,gy),lookShare):Skinned(LookLand(c,t,gx,gy),t,gx,gy);
                return c;
        }
        // ---------- fluid biomes (owner, 13 Dec 2026: "create fluid and blended environments/biomes") ----------
        // Two kinds of land used to meet along a wandering line with a few pixels of dither, and only where their colour families
        // differed; the new look's own tints then switched hard on that line. Now every kind of land fades into its neighbour over
        // about a dozen pixels (a fifth of a tile): each side takes a share of the other's ground that is a half on the border
        // and falls away from it, pushed back and forth by slow noise so tongues of one land reach into the other, with a little
        // ordered dither so the fade keeps the map's pixel grain. The share is worked out the same way from both sides (the sign
        // of the noise follows which of the two kinds has the lower number), so the two tiles' pictures agree where they meet.
        // lookBlend: whether this tile's block of nine holds more than one kind of land (set by ComposeHex; otherwise no search).
        // One set to a thread: the ground is painted on worker threads (RealmGame.IsoGround, 30 Dec 2026).
        [ThreadStatic]static bool lookBlend;[ThreadStatic]static double lookShare;
        // The climate of the tile being painted, for its hills and mountains (1 dry, 2 cold; RealmGame.LookClimate): the ground of
        // a sandstone hill is sand and of a snowy hill snow, where it used to be a green patch in the desert or on the tundra.
        // Each hill and mountain of the nine has its own tone, and the tones run into each other from one to the next (HighToneAt):
        // with one tone to a tile, sand under a dry hill ended in a straight cut where a green one began.
        [ThreadStatic]static int[] lookTones;[ThreadStatic]static bool lookToned;[ThreadStatic]static double[] lookDryShare;[ThreadStatic]static double lookDryPart,lookColdPart;
        static void HighToneAt(double px,double py)
        {
            lookDryPart=lookColdPart=0;if(!lookToned)return;double sum=0;for(int k=0;k<4;k++)lookDryShare[k]=0;
            for(int k=0;k<9;k++){if(lookTones[k]<0)continue;int dx=k%3-1,dy=k/3-1;double x=px-dx*HW-dy*HW/2.0,y=(py-dy*HR)*1.6,w=Math.Exp(-(x*x+y*y)/420);sum+=w;if((lookTones[k]&3)==1){lookDryPart+=w;lookDryShare[(lookTones[k]>>2)&3]+=w;}else if((lookTones[k]&3)==2)lookColdPart+=w;}
            if(sum<=1e-12){lookDryPart=lookColdPart=0;return;}lookDryPart/=sum;lookColdPart/=sum;for(int k=0;k<4;k++)lookDryShare[k]/=sum;
        }
        // The ground of dry hills, by the country round them: sand, savanna, dry steppe, wasteland (they used to be sand everywhere,
        // so red hills stood on yellow patches in the savanna).
        public static readonly uint[] DryCover={Rgb(214,186,124),Rgb(162,150,74),Rgb(170,166,92),Rgb(128,110,88)};
        static uint HighTone(uint c,int t)
        {
            if(t!=2&&t!=5||lookDryPart<.01&&lookColdPart<.01)return c;uint plain=c;
            if(t==5)return MixC(c,Rgb(170,122,86),.5*lookDryPart);
            double done=0;uint mix=0;for(int k=0;k<4;k++)if(lookDryShare[k]>0){done+=lookDryShare[k];mix=mix==0?DryCover[k]:MixC(mix,DryCover[k],lookDryShare[k]/done);}
            if(lookColdPart>0){done+=lookColdPart;mix=mix==0?Rgb(228,234,240):MixC(mix,Rgb(228,234,240),lookColdPart/done);}
            return MixC(plain,mix,.72*lookDryPart+.76*lookColdPart);
        }
        static double LookBlend(int t,int other,double at,int gx,int gy)
        {
            double nz=(VNoise(gx/13.0,gy/9.0,941)-.5)*.62+(VNoise(gx/4.5,gy/3.5,943)-.5)*.2;
            double share=.5-(at-.5)/12.0-(t<other?nz:-nz)+(Bay(gx,gy)-.5)*.1;
            return share<=.03?0:share>=1?1:share;
        }
        // The new look's grade of one land pixel (moved here from LookGrade so that it can be blended across borders): slow light
        // and dark patches, warm in the light and cool in the shade; shade under woodland; quiet rock under the mountain pictures.
        static uint LookLand(uint c,int t,int gx,int gy)
        {
            if(t<0||IsWater(t))return c;
            double n=.62*VNoise(gx/88.0,gy/62.0,921)+.38*VNoise(gx/30.0,gy/21.0,923);
            if(t==5)return Shade(MixC(c,Rgb(108,102,96),.5*(1-lookDryPart)),.9+.16*n);
            if(t==2){double toned=Math.Min(1,lookDryPart+lookColdPart);if(toned>.99)return Shade(c,.92+.16*n);if(toned>.01)return MixC(LookGreen(c,t,n),Shade(c,.92+.16*n),toned);}
            return LookGreen(c,t,n);
        }
        static uint LookGreen(uint c,int t,double n)
        {
            if(t==3||t==10||t==14||t==15||t==17||t==18)return c;
            if(t==1||t==13||t==11)c=MixC(Shade(c,.76),Rgb(18,50,36),.22);
            else if(t==19)c=MixC(Shade(c,.84),Rgb(16,58,50),.2);// mangrove: the floor of a wood, but wet
            c=Shade(c,.9+.2*n);
            if(n>.5)c=MixC(c,Rgb(228,216,92),(n-.5)*.28);else c=MixC(c,Rgb(22,86,78),(.5-n)*.26);
            // Quiet grass (ChatGPT's review of the first pictures): the lime highlights and pale flower specks are drawn
            // towards a warm meadow green, so that trees and towns stand out from the ground.
            // Owner's play report, 13 Dec 2026 (grassland and savanna did not match the new trees and towns): grassland
            // is drawn further towards the meadow green, and savanna has its own dry gold and olive instead of sharing it.
            if(t==0||t==2){int r=R(c),g=G(c),bl=B(c);uint calm=MixC(Rgb(74,124,52),Rgb(120,156,64),n);bool speck=Math.Min(r,Math.Min(g,bl))>150||g>200;c=MixC(c,calm,t==0?(speck?.9:.74):speck?.82:.52);}
            // Dry steppe likewise (owner, 13 Dec 2026, night: grassland and dry steppe "too pixelated"): most of the way to a smooth
            // tone of its own, so single pixels no longer stand out and the ground reads as painted.
            else if(t==20){uint calm=MixC(Steppe[1],Steppe[Steppe.Length-2],n);c=MixC(c,calm,.7);}
            else if(t==16){int r=R(c),g=G(c),bl=B(c);uint calm=MixC(Rgb(122,124,56),Rgb(178,162,78),n);bool speck=Math.Min(r,Math.Min(g,bl))>150||g>200;c=MixC(c,calm,speck?.8:.5);}
            return c;
        }
        // The fields' own tone, for what is left of a farm picture's lawn (square maps only; on hexagons the fields are the farm, FarmFields.cs).
        public static readonly uint FarmlandTone=Rgb(150,152,70);
        // Hex layout: the world pixel of each tile follows its place on screen and the warped point looks up the nearest centre
        // among the tile and its six neighbours, so borders and coasts meander across the six edges.
        [ThreadStatic]static bool hexCompose;
        // World pixel of the centre of entry k of the 3 x 3 block.
        static void CentreOf(int k,int wx,int wy,out double cx,out double cy)
        {
            int di=k%3-1,dj=k/3-1;
            if(hexCompose){cx=(wx+(wy&1)*.5+di+dj*.5)*HW;cy=(wy+dj)*HR;return;}
            cx=(wx+di)*TW+TW/2.0;cy=(wy+dj)*TH+TH/2.0;
        }
        static int WarpedHexTerrain(int[] n9,double gx,double gy,double lx,double ly)
        {
            double ox=(VNoise(gx/26.0,gy/26.0,101)-.5)*2*WarpBroad+(VNoise(gx/7.0,gy/7.0,103)-.5)*2*WarpFine;
            double oy=(VNoise(gx/26.0,gy/26.0,107)-.5)*2*WarpBroad+(VNoise(gx/7.0,gy/7.0,109)-.5)*2*WarpFine;
            double sx=lx+ox,sy=(ly+oy*.65)*HexYScale,best=sx*sx+sy*sy;int t=n9[4];
            for(int k=0;k<6;k++){double ex=sx-2*HexEdgeX[k],ey=sy-2*HexEdgeY[k]*HexYScale,d=ex*ex+ey*ey;if(d<best){best=d;t=n9[(World.HexDj[k]+1)*3+World.HexDi[k]+1];}}
            return t<0?n9[4]:t;
        }
        // ---------- the new look's ground (owner request, 13 Dec 2026: after the owner's target picture; the game's look from version 0.29) ----------
        // A grade over the finished ground, by world pixel so it runs across tiles without a seam: slow light and dark patches on
        // the land, warm in the light and cool in the shade; shade under woodland, so gaps between the crowns read as forest floor;
        // quiet rock under the new mountain pictures; and at sea a darker, richer deep with a wide turquoise shallow and a second,
        // fainter line of surf. The shallow is measured from the warped coastline itself over a wider field than the shore lip uses
        // (ChatGPT's review: measured from tile centres it would have drawn rings that give the grid away). The moving foam is kept.
        const int LookMargin=26;
        static void LookGrade(PixelCanvas cv,int[] n9,int wx,int wy,int ox,int oy,int frame)
        {
            bool anyWater=false,anyLand=false;foreach(int n in n9){if(n<0)continue;if(IsWater(n))anyWater=true;else anyLand=true;}
            int W=HW+2*LookMargin,H=HH+2*LookMargin;float[] far=null;
            if(anyWater&&anyLand)
            {
                far=new float[W*H];
                for(int y=0;y<H;y++)for(int x=0;x<W;x++)far[y*W+x]=IsWater(WarpedHexTerrain(n9,ox+x-LookMargin,oy+y-LookMargin,x-LookMargin-HW/2.0,y-LookMargin-HH/2.0))?999:0;
                for(int y=0;y<H;y++)for(int x=0;x<W;x++){int p=y*W+x;float d=far[p];if(x>0)d=Math.Min(d,far[p-1]+1);if(y>0){d=Math.Min(d,far[p-W]+1);if(x>0)d=Math.Min(d,far[p-W-1]+1.41f);if(x<W-1)d=Math.Min(d,far[p-W+1]+1.41f);}far[p]=d;}
                for(int y=H-1;y>=0;y--)for(int x=W-1;x>=0;x--){int p=y*W+x;float d=far[p];if(x<W-1)d=Math.Min(d,far[p+1]+1);if(y<H-1){d=Math.Min(d,far[p+W]+1);if(x<W-1)d=Math.Min(d,far[p+W+1]+1.41f);if(x>0)d=Math.Min(d,far[p+W-1]+1.41f);}far[p]=d;}
            }
            uint foamA=Rgb(242,249,252),foamB=Rgb(192,229,242);
            bool same=true;foreach(int n in n9)if(n!=n9[4])same=false;// one kind of land all round: no need to look each pixel up
            for(int y=0;y<HH;y++)for(int x=0;x<HW;x++)
            {
                uint c=cv.Get(x,y);if((c>>24)==0)continue;int gx=ox+x,gy=oy+y;
                int t=same?n9[4]:WarpedHexTerrain(n9,gx,gy,x-HW/2.0,y-HH/2.0);
                double n=.62*VNoise(gx/88.0,gy/62.0,921)+.38*VNoise(gx/30.0,gy/21.0,923);
                if(IsWater(t))
                {
                    if(c==foamA||c==foamB)continue;
                    double d=far==null?99:far[(y+LookMargin)*W+x+LookMargin];
                    if(t==4){double deep=Math.Min(1,Math.Max(0,(d-8)/15.0));c=MixC(c,Rgb(20,58,150),.52*deep);c=Shade(c,1-deep*(.2-.26*(n-.5)));}
                    if(d<24){double k=1-d/24.0;c=MixC(c,Rgb(64,206,214),.6*k*Math.Sqrt(k));}
                    double line=10.5+3*VNoise(gx/13.0,gy/11.0,937)+((frame+2)%3)*.9;
                    if(Skin!=0)c=Skinned(c,t,gx,gy);
                    if(d<18&&Math.Abs(d-line)<.62&&Hsh(gx>>1,gy>>1,939+frame)>.42)c=MixC(c,Rgb(236,248,252),.46);
                }
                else continue;// the land is graded pixel by pixel in GroundPixel (LookLand), blended across its borders
                cv.Set(x,y,c);
            }
        }
        public static PixelCanvas ComposeHex(int[] n9,int wx,int wy,int frame,int riverMask,int[] tones=null)
        {
            if(lookTones==null){lookTones=new int[9];lookDryShare=new double[4];}lookToned=false;for(int k=0;k<9;k++){lookTones[k]=tones==null?-1:tones[k];if(lookTones[k]>0)lookToned=true;}lookDryPart=lookColdPart=0;
            lookBlend=false;for(int k=0;k<9;k++){int n=n9[k];if(n>=0&&n!=n9[4]&&!IsWater(n))lookBlend=true;}
            BuildOffsets();int W=HW+2*Margin,H=HH+2*Margin;var field=new int[W*H];int ox=(wx*2+(wy&1))*HW/2-HW/2,oy=wy*HR-HH/2;
            for(int y=0;y<H;y++)for(int x=0;x<W;x++)field[y*W+x]=WarpedHexTerrain(n9,ox+x-Margin,oy+y-Margin,x-Margin-HW/2.0,y-Margin-HH/2.0);
            var cv=new PixelCanvas(HW,HH);hexCompose=true;
            try{for(int y=0;y<HH;y++)for(int x=0;x<HW;x++)if(InHex(x+.5-HW/2.0,y+.5-HH/2.0,HW,.6)){if(lookToned)HighToneAt(x+.5-HW/2.0,y+.5-HH/2.0);cv.Set(x,y,GroundPixel(field,W,x+Margin,y+Margin,ox+x,oy+y,frame,n9,wx,wy));}}
            finally{hexCompose=false;}
            if(NewLook.On)LookGrade(cv,n9,wx,wy,ox,oy,frame);
            if(n9[4]==7)
            {
                var ov=HexRiver(riverMask,(wx*7+wy*3)%3,frame);
                for(int y=0;y<HH;y++)for(int x=0;x<HW;x++){uint c=ov.Get(x,y);if((c>>24)!=0&&(cv.Get(x,y)>>24)!=0&&(Skin==2||!IsWater(field[(y+Margin)*W+x+Margin]))/* it ends at the shore; the mouth goes on (SeaGround.MouthAt) */)cv.Set(x,y,Skin!=0?Skinned(c,6,0,0):c);}
                // Where an arm reaches the sea or a lake, the river opens into it. On the painted sea the mouth is the sea's own
                // (SeaGround.MouthAt, 24 Dec 2026): this enlarged one showed beside it as blocks. The Depths keep it.
                if(Skin==2)for(int k=0;k<6;k++)if((riverMask&(1<<k))!=0){int n=n9[(World.HexDj[k]+1)*3+World.HexDi[k]+1];if(n>=0&&n!=7&&IsWater(n))RiverMouth(cv,field,W,HW,HH,HW/2.0+HexEdgeX[k],HH/2.0+HexEdgeY[k],HexEdgeX[k],HexEdgeY[k],ox,oy);}
            }
            // A sea or lake tile: riverMask marks the sides a river flows in from, and the same mouth is painted from this side.
            else if(Skin==2&&IsWater(n9[4])&&riverMask!=0)for(int k=0;k<6;k++)if((riverMask&(1<<k))!=0)RiverMouth(cv,field,W,HW,HH,HW/2.0+HexEdgeX[k],HH/2.0+HexEdgeY[k],-HexEdgeX[k],-HexEdgeY[k],ox,oy);
            return cv;
        }
        // ---------- river mouths ----------
        // Where a river meets standing water (owner request, 10 Nov 2026). The old river stopped at the tile edge behind an unbroken
        // rock or sand shore. Drawn after how real mouths form (mouth-bar and river-jet studies, e.g. Edmonds and Slingerland 2007;
        // "Mouth bar", Wikipedia):
        //  - the channel widens downstream into a funnel (an estuary) and cuts through the shore, with no bank across it;
        //  - the river's jet spreads and slows as it leaves the land, so its silt settles in a pale fan of turbid water (the plume);
        //  - the coarsest sediment drops first, in a crescent sand bar a little way out, with the flow splitting round it;
        //  - quiet water beside the channel collects sand and mud, so the banks at a mouth are low flats, not cliffs.
        // (mx,my) is the middle of the shared tile edge on this canvas and (dx,dy) points out to sea. Everything is measured from that
        // point in world pixels, so the river tile and the water tile paint the same mouth and meet without a seam.
        static readonly uint Silt=Rgb(118,168,160),Fresh=Rgb(52,128,176);
        static void RiverMouth(PixelCanvas cv,int[] field,int W,int cw,int ch,double mx,double my,double dx,double dy,int ox,int oy)
        {
            double len=Math.Sqrt(dx*dx+dy*dy);if(len<=0)return;dx/=len;dy/=len;double px=-dy,py=dx;
            const double Up=17,Out=9,Plume=26;int seed=(int)Math.Round(ox+mx)*31+(int)Math.Round(oy+my)*17;double barSide=(Hsh(seed,7,521)-.5)*4,lean=(Hsh(seed,9,529)-.5)*.5;
            // The coast wanders, so the shore is rarely on the tile edge itself. The mouth is set where the land really ends along the
            // river's line, looked for within eight pixels either side of the edge: the strip both tiles can see, so both agree.
            double shore=-8;for(int a=8;a>=-8;a--){int sx=(int)Math.Floor(mx+dx*a),sy=(int)Math.Floor(my+dy*a);if(sx<-Margin||sy<-Margin||sx>=cw+Margin||sy>=ch+Margin)continue;int f=field[(sy+Margin)*W+sx+Margin];if(!IsWater(f)||f==7){shore=a;break;}}
            mx+=dx*shore;my+=dy*shore;
            for(int y=0;y<ch;y++)for(int x=0;x<cw;x++)
            {
                uint was=cv.Get(x,y);if((was>>24)==0)continue;
                double rx=x+.5-mx,ry=y+.5-my,along=rx*dx+ry*dy,across=rx*px+ry*py;if(along<-Up||along>Plume)continue;
                int gx=ox+x,gy=oy+y;int under=field[(y+Margin)*W+x+Margin];bool sea=IsWater(under)&&under!=7;
                // The outflow drifts a little to one side as it leaves the shore, as a current along the coast would carry it.
                across-=Math.Max(0,along)*lean;double side=Math.Abs(across);
                // The funnel: as wide as the river upstream, about twice that at the shore, its banks uneven.
                double flare=Math.Max(0,Math.Min(1.25,(along+Up)/(Up+Out)));double half=2.3+7.5*Math.Pow(flare,1.9)+(VNoise(gx/5.0,gy/5.0,523)-.5)*(1.2+3.2*flare)+Math.Sin(along*.45+seed%7)*.9*flare;
                if(!sea)
                {
                    if(along<=Out&&side<=half)
                    {
                        // Land inside the funnel becomes water: river blue upstream, taking the sea's colour toward the shore.
                        double t=Math.Max(0,Math.Min(1,(along+Up)/(Up+Out)));uint c=MixC(Fresh,Ground(4,gx,gy,0),t*.7);
                        if(Hsh(gx,gy,5)>.9)c=MixC(c,Rgb(150,214,232),.45);cv.Set(x,y,MixC(c,Silt,.12+t*.2));
                    }
                    // Low flats of sand and mud beside the channel, in place of the rock rim.
                    else if(along>=-7&&along<=Out&&side<=half+3.4)cv.Set(x,y,MixC(was,MixC(Sand[3],Rgb(150,140,104),VNoise(gx/3.0,gy/3.0,531)),side<=half+1.7?.7:.35));
                    continue;
                }
                if(along<-2)continue;
                // The mouth bar: a low crescent of sand where the jet drops its load, its horns pointing back to the shore, awash at its edge.
                // Shoals: the coarsest sediment drops where the jet slows, in a loose arc of small sandbanks just off the mouth,
                // awash at their edges and split by the channels between them, never one neat bar.
                {double bx=along-(Out-1)+across*across*.035,by=across-barSide,d=bx*bx/22.0+by*by/70.0;
                 if(d<=1){double bank=VNoise(gx/3.4,gy/2.6,525)-.52-d*.16;if(bank>.1){cv.Set(x,y,MixC(Sand[3],Sand[2],Hsh(gx,gy,533)));continue;}if(bank>.03){cv.Set(x,y,MixC(was,Rgb(206,226,214),.55));continue;}}}
                // The plume: turbid water spreading in a fan, strongest in the middle near the mouth, thinning into streaks and patches.
                double fan=6+Math.Max(0,along)*.85;if(side>=fan)continue;
                double strength=(1-Math.Max(0,along)/Plume)*(1-side/fan);
                strength*=.45+.9*VNoise(gx/9.0,gy/7.0,527)+.35*(VNoise(gx/3.0,gy/3.0,535)-.5);
                if(strength>.05)cv.Set(x,y,MixC(was,Silt,Math.Min(.55,strength*.85)*(Bay(gx,gy)<strength*3?1:.6)));
            }
        }
        // ---------- building beside a river ----------
        // Owner request, 10 Nov 2026: what people build on a river tile works with and around the river, like a patchwork quilt,
        // and nothing is put on the water. Both helpers work on the finished tile picture (hexagon or diamond).
        static bool OnTile(bool hex,int x,int y,double inset){if(hex)return InHex(x+.5-HW/2.0,y+.5-HH/2.0,HW,-inset);return Math.Abs(x+.5-DW/2.0)/(DW/2.0)+Math.Abs(y+.5-DH/2.0)/(DH/2.0)<=1-inset/(DH/2.0);}
        // How far each pixel of the tile is from the river, in pixels (up to 9).
        static double[] RiverDistance(PixelCanvas river)
        {
            int w=river.w,h=river.h;var d=new double[w*h];
            // From the water outwards: only the river's own pixels reach out, so land far from it costs nothing (30 Dec 2026).
            for(int i=0;i<d.Length;i++)d[i]=81;for(int y=0;y<h;y++)for(int x=0;x<w;x++)if((river.p[y*w+x]>>24)!=0){if(x>0&&x<w-1&&y>0&&y<h-1&&(river.p[y*w+x-1]>>24)!=0&&(river.p[y*w+x+1]>>24)!=0&&(river.p[(y-1)*w+x]>>24)!=0&&(river.p[(y+1)*w+x]>>24)!=0){d[y*w+x]=0;continue;}/* its own middle is never the nearest */
                for(int dy=-8;dy<=8;dy++)for(int dx=-8;dx<=8;dx++){int qx=x+dx,qy=y+dy;if(qx<0||qy<0||qx>=w||qy>=h)continue;double q=dx*dx+dy*dy*1.6;int at=qy*w+qx;if(q<d[at])d[at]=q;}}
            for(int i=0;i<d.Length;i++)d[i]=Math.Sqrt(d[i]);return d;
        }
        // The banks of a river tile for anything that must keep to them (RiverTown.cs): for each pixel of the tile's picture how
        // far it is from the water (0 on it, at most 9), and whether it lies on the tile.
        static readonly Dictionary<long,double[]> riverBanks=new Dictionary<long,double[]>();
        public static double[] RiverBanks(bool hex,int mask,int variant,out int w,out int h)
        {
            long key=(hex?1L:0)|(long)variant<<1|(long)mask<<4;var river=RiverShape(hex,mask,variant);w=river.w;h=river.h;double[] d;
            if(!riverBanks.TryGetValue(key,out d)){if(riverBanks.Count>400)riverBanks.Clear();d=RiverDistance(river);for(int y=0;y<h;y++)for(int x=0;x<w;x++){if((river.Get(x,y)>>24)!=0)d[y*w+x]=0;else if(!OnTile(hex,x,y,4))d[y*w+x]=-1;}riverBanks[key]=d;}
            return d;
        }
        static readonly System.Collections.Concurrent.ConcurrentDictionary<long,double[]> drySpots=new System.Collections.Concurrent.ConcurrentDictionary<long,double[]>();
        // The driest place on a river tile: the point farthest from the water and from the tile's edge. fx, fy are its place across
        // and down the tile picture (0..1) and room is how many pixels of dry ground lie around it.
        public static void DrySpot(bool hex,int mask,int variant,out double fx,out double fy,out double room)
        {
            long key=(hex?1L:0)|(long)variant<<1|(long)mask<<4;double[] hit;
            if(!drySpots.TryGetValue(key,out hit))
            {
                var river=RiverShape(hex,mask,variant);var dist=RiverDistance(river);int w=river.w,h=river.h;double best=-1;int bx=w/2,by=h/2;
                for(int y=0;y<h;y++)for(int x=0;x<w;x++)
                {
                    if(!OnTile(hex,x,y,0))continue;
                    // Room to the edge: how far the point can be pushed inward before it leaves the tile.
                    double edge=0;while(edge<12&&OnTile(hex,x,y,edge+1))edge++;
                    double r=Math.Min(dist[y*w+x],edge*.8)-Math.Abs(y-h*.55)*.05;if(r>best){best=r;bx=x;by=y;}
                }
                hit=new[]{(bx+.5)/w,(by+.5)/h,Math.Max(0,best)};drySpots[key]=hit;
            }
            fx=hit[0];fy=hit[1];room=hit[2];
        }
        // The best ground on the other side of the water from the dry spot, for a town that stands on both banks (owner request,
        // 11 Nov 2026). room is 0 when the tile has no second bank worth building on.
        static readonly Dictionary<long,double[]> farBanks=new Dictionary<long,double[]>();
        public static void FarBank(bool hex,int mask,int variant,out double fx,out double fy,out double room)
        {
            long key=(hex?1L:0)|(long)variant<<1|(long)mask<<4;double[] hit;
            if(!farBanks.TryGetValue(key,out hit))
            {
                double ax,ay,ar;DrySpot(hex,mask,variant,out ax,out ay,out ar);var river=RiverShape(hex,mask,variant);var dist=RiverDistance(river);int w=river.w,h=river.h;double best=0;int bx=w/2,by=h/2;int sx=(int)(ax*w),sy=(int)(ay*h);
                for(int y=0;y<h;y++)for(int x=0;x<w;x++)
                {
                    if(!OnTile(hex,x,y,0))continue;bool crosses=false;for(int i=1;i<16&&!crosses;i++){int qx=sx+(x-sx)*i/16,qy=sy+(y-sy)*i/16;if((river.Get(qx,qy)>>24)!=0)crosses=true;}if(!crosses)continue;
                    double edge=0;while(edge<12&&OnTile(hex,x,y,edge+1))edge++;double r=Math.Min(dist[y*w+x],edge*.8);if(r>best){best=r;bx=x;by=y;}
                }
                hit=new[]{(bx+.5)/w,(by+.5)/h,best};farBanks[key]=hit;
            }
            fx=hit[0];fy=hit[1];room=hit[2];
        }
        // Fields on a river tile: a quilt of small plots, each with its own crop and its furrows running its own way, parted by
        // hedge lines, on both banks. The plots stop short of the water behind a strip of bank, thin out raggedly toward it and
        // toward the tile's edge, and a small barn stands on the driest ground.
        public static PixelCanvas FarmQuilt(bool hex,int mask,int variant,int seed)
        {
            var river=RiverShape(hex,mask,variant);var dist=RiverDistance(river);int w=river.w,h=river.h;var cv=new PixelCanvas(w,h);
            double fx,fy,room;DrySpot(hex,mask,variant,out fx,out fy,out room);int barnX=(int)(fx*w),barnY=(int)(fy*h)+2;bool barn=room>=6.5;
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                if(!OnTile(hex,x,y,2.5))continue;double near=dist[y*w+x];
                double ragged=Hsh(x+seed*13,y,551);if(near<=3.0||near<=4.4&&ragged>.45)continue;      // the water, its bank, a ragged margin
                if(!OnTile(hex,x,y,4.5)&&ragged>.55)continue;                                           // a ragged outer edge
                if(barn&&Math.Abs(x-barnX)<=6&&y-barnY<=3&&barnY-y<=7)continue;                         // the yard round the barn
                // Plots: a skewed, gently warped grid, so no two tiles share one pattern and no line runs straight for long.
                double wx=x+(VNoise(x/9.0+seed,y/9.0,553)-.5)*5,wy=y*1.55+(VNoise(x/9.0,y/9.0+seed,555)-.5)*5;
                double u=(wx+wy*.45)/11.0+seed*.37,v=(wy-wx*.3)/9.0+seed*.61;int cu=(int)Math.Floor(u),cvv=(int)Math.Floor(v);double pu=u-cu,pv=v-cvv;
                if(pu<.1||pv<.13){cv.Set(x,y,Hsh(x,y,557)>.35?Rgb(58,98,44):Rgb(44,78,36));continue;}   // hedge between plots
                int plot=(int)(Hsh(cu*7+seed,cvv*13+seed,559)*1000);int crop=plot%5;bool across=(plot/5)%2==0;int row=across?(x+y*2+plot)%3:((x*2-y+plot)%3+3)%3;uint c;
                switch(crop)
                {
                    case 0:c=row==0?Rgb(196,150,52):Hsh(x,y,561)>.8?Rgb(250,220,110):Rgb(228,188,70);break;      // ripe wheat
                    case 1:c=row==0?Rgb(56,100,40):Hsh(x,y,563)>.85?Rgb(132,180,68):Rgb(98,152,54);break;        // green crop in rows
                    case 2:c=row==0?Rgb(96,66,40):Rgb(128,92,56);break;                                          // ploughed earth
                    case 3:c=row==0?Rgb(170,150,84):Rgb(206,186,112);break;                                      // stubble and hay
                    default:c=row==0?Rgb(72,118,58):Rgb(116,164,82);break;                                       // pasture
                }
                cv.Set(x,y,c);
            }
            if(barn)
            {
                // A thatched barn with a dark doorway, seven pixels wide, on the driest spot.
                uint wall=Rgb(168,128,84),shade=Rgb(120,86,56),roof=Rgb(196,160,84),roofDark=Rgb(150,112,56),line=Rgb(40,30,24);
                for(int dy=-6;dy<=2;dy++)for(int dx=-4;dx<=4;dx++)
                {
                    int x=barnX+dx,y=barnY+dy;if(x<0||y<0||x>=w||y>=h||dist[y*w+x]<=2.5)continue;uint c=0;
                    if(dy>=-1){if(Math.Abs(dx)<=3)c=dx>=2?shade:wall;if(Math.Abs(dx)==4||dy==2&&Math.Abs(dx)<=3)c=Math.Abs(dx)==4&&dy==2?0:line;if(dy>=0&&dy<=1&&dx==0)c=line;}
                    else{int half=4-(-1-dy)+1;if(half<0)continue;if(Math.Abs(dx)<=half)c=Math.Abs(dx)==half||dy==-6?line:(dx+dy)%2==0?roof:roofDark;}
                    if(c!=0)cv.Set(x,y,c);
                }
            }
            return cv;
        }
        // The painted field picture laid on a river tile just as on any other (86% of the tile's width, in the middle) and cut back from
        // the water with a ragged, slightly darker bank. At twice the tile's pixels, so the painting keeps its detail.
        public const double FieldShare=.86;
        public static PixelCanvas RiverField(bool hex,int mask,int variant,uint[] field,int fw,int fh)
        {
            var river=RiverShape(hex,mask,variant);var dist=RiverDistance(river);int w=river.w,h=river.h;var cv=new PixelCanvas(w*2,h*2);
            double dw=cv.w*FieldShare,dh=dw*fh/Math.Max(1,fw),left=(cv.w-dw)/2,top=(cv.h-dh)/2;
            for(int y=0;y<cv.h;y++)for(int x=0;x<cv.w;x++)
            {
                int sx=(int)Math.Floor((x+.5-left)/dw*fw),sy=(int)Math.Floor((y+.5-top)/dh*fh);if(sx<0||sy<0||sx>=fw||sy>=fh)continue;
                uint c=field[sy*fw+sx];if((c>>24)<8)continue;double near=dist[(y/2)*w+x/2],edge=2.0+Hsh(x,y,571)*.9;if(near<=edge)continue;
                if(near<=edge+.9)c=c&0xFF000000u|(uint)((c>>16&255)*.72)<<16|(uint)((c>>8&255)*.74)<<8|(uint)((c&255)*.72);
                cv.Set(x,y,c);
            }
            return cv;
        }
        // The shape of a river on a finished tile picture, for things drawn over the tile that must leave the water clear.
        public static PixelCanvas RiverShape(bool hex,int mask,int variant)
        {
            if(hex)return HexRiver(mask,variant);
            var cv=new PixelCanvas(CW,CH);var ov=River(mask,variant);for(int y=0;y<TH;y++)for(int x=0;x<TW;x++){uint c=ov.Get(x,y);if((c>>24)!=0)cv.Set(x,y,c);}
            return ToDiamond(cv);
        }
        // Shared between threads: the grass and sand painters ask for a river's shape on worker threads while the map draws. A plain
        // Dictionary here was damaged when two of them added a shape at once, and then failed for good (found 26 Dec 2026 photographing the
        // gateways). A finished shape is never changed. Any other cache a worker thread comes to use needs the same care.
        static readonly System.Collections.Concurrent.ConcurrentDictionary<int,PixelCanvas> hexRivers=new System.Collections.Concurrent.ConcurrentDictionary<int,PixelCanvas>();
        // A river's arms run from the centre to the edges in the mask, bending gently and fixed at both ends so that they join.
        static PixelCanvas HexRiver(int mask,int variant,int frame=0)
        {
            if(!RiverTree(mask,6))frame=0;int key=(mask*10+variant)*4+frame;PixelCanvas o;if(hexRivers.TryGetValue(key,out o))return o;flowAlong=null;if(RiverTree(mask,6))FlowStart(HW,HH);
            var cv=new PixelCanvas(HW,HH);uint wet=Rgb(40,110,160);bool any=false;
            if(RiverTree(mask,6))
            {
                var ex=new double[6];var ey=new double[6];for(int k=0;k<6;k++){ex[k]=HW/2.0+HexEdgeX[k];ey[k]=HH/2.0+HexEdgeY[k];}
                RiverChannel(cv,HW/2.0,HH/2.0,ex,ey,mask,variant,1.22,wet);any=true;
            }
            else for(int k=0;k<6;k++)
            {
                if((mask&(1<<k))==0)continue;any=true;double bend=(3.0+variant)*(k%2==0?1:-1),len=Math.Sqrt(HexEdgeX[k]*HexEdgeX[k]+HexEdgeY[k]*HexEdgeY[k]),px=-HexEdgeY[k]/len,py=HexEdgeX[k]/len;
                for(int s=0;s<=48;s++)
                {
                    double t=s/48.0,wob=Math.Sin(t*Math.PI)*bend*Math.Cos(t*Math.PI*.9),bx=HW/2.0+HexEdgeX[k]*t+px*wob,by=HH/2.0+HexEdgeY[k]*t+py*wob*.7,r=2.2+.7*Math.Sin(t*Math.PI);
                    for(int dy=-3;dy<=3;dy++)for(int dx=-4;dx<=4;dx++)if(dx*dx+dy*dy*1.5<=r*r)cv.Set((int)Math.Round(bx)+dx,(int)Math.Round(by)+dy,wet);
                }
            }
            if(!any)for(int dy=-3;dy<=3;dy++)for(int dx=-5;dx<=5;dx++)if(dx*dx/25.0+dy*dy/9.0<=1)cv.Set(HW/2+dx,HH/2+dy,wet);
            o=new PixelCanvas(HW,HH);
            for(int y=0;y<HH;y++)for(int x=0;x<HW;x++)
            {
                if((cv.Get(x,y)>>24)==0)continue;
                bool rim=(cv.Get(x+1,y)>>24)==0||(cv.Get(x-1,y)>>24)==0||(cv.Get(x,y+1)>>24)==0||(cv.Get(x,y-1)>>24)==0;
                o.Set(x,y,rim?Rgb(24,70,110):FlowTint(Hsh(x,y,5)>.9?Rgb(86,164,200):((x+y)%7!=0?Rgb(52,128,176):Rgb(64,140,184)),y*HW+x,frame));
            }
            flowAlong=null;return hexRivers.GetOrAdd(key,o);
        }
        // n9: the known terrain of the 3 x 3 block centred on this tile (row by row, -1 = unknown); (wx,wy) the tile's map position.
        public static PixelCanvas Compose(int[] n9,int wx,int wy,int frame,int riverMask)
        {
            BuildOffsets();int W=TW+2*Margin,H=TH+2*Margin;var field=new int[W*H];
            for(int y=0;y<H;y++)for(int x=0;x<W;x++)field[y*W+x]=WarpedTerrain(n9,wx,wy,x-Margin,y-Margin);
            var cv=new PixelCanvas(CW,CH);
            for(int y=0;y<TH;y++)for(int x=0;x<TW;x++)
            {
                cv.Set(x,y,GroundPixel(field,W,x+Margin,y+Margin,wx*TW+x,wy*TH+y,frame,n9,wx,wy));
            }
            if(n9[4]==7)
            {
                var ov=River(riverMask,(wx*7+wy*3)%3,frame);
                for(int y=0;y<TH;y++)for(int x=0;x<TW;x++){uint c=ov.Get(x,y);if((c>>24)!=0)cv.Set(x,y,c);}
                for(int k=0;k<4;k++)if((riverMask&(1<<k))!=0){int n=n9[(SquareDj[k]+1)*3+SquareDi[k]+1];if(n>=0&&n!=7&&IsWater(n))RiverMouth(cv,field,W,TW,TH,EdgeMidX[k],EdgeMidY[k],SquareDi[k],SquareDj[k],wx*TW,wy*TH);}
            }
            else if(IsWater(n9[4])&&riverMask!=0)for(int k=0;k<4;k++)if((riverMask&(1<<k))!=0)RiverMouth(cv,field,W,TW,TH,EdgeMidX[k],EdgeMidY[k],-SquareDi[k],-SquareDj[k],wx*TW,wy*TH);
            return cv;
        }
        static readonly int[] SquareDi={0,1,0,-1},SquareDj={-1,0,1,0},EdgeMidX={TW/2,TW,TW/2,0},EdgeMidY={0,TH/2,TH,TH/2};
        // A tileable 128 x 128 sheet of soft cloud shadow (black, alpha only) that the renderer drifts slowly across the map.
        static PixelCanvas clouds;
        public static PixelCanvas CloudShadows()
        {
            if(clouds!=null)return clouds;clouds=new PixelCanvas(128,128);
            for(int y=0;y<128;y++)for(int x=0;x<128;x++)
            {
                // Periodic noise: sample on a torus so the sheet repeats without a seam.
                double a=x/128.0*Math.PI*2,b=y/128.0*Math.PI*2;
                double v=.6*VNoise(3+Math.Cos(a)*2.2,3+Math.Sin(a)*2.2+Math.Cos(b)*2.2,201)+.4*VNoise(9+Math.Sin(b)*4.4,9+Math.Cos(a)*4.4,203);
                int alpha=v>.55?(int)Math.Min(42,(v-.55)*260):0;
                clouds.Set(x,y,Rgb(10,20,30,alpha));
            }
            return clouds;
        }
        // ---------- small overlays: farm fields, roads, border edges, selection, fog, unit bases ----------
        public static PixelCanvas Farm(int variant)
        {
            // Fenced plots as in the gallery maps: mostly golden wheat with ripple rows, one green crop plot in rows,
            // a brown wooden fence with posts around each plot.
            var cv=new PixelCanvas(TW,TH);int split=TW/2-4+variant*4;
            for(int y=0;y<TH;y++)for(int x=0;x<TW;x++)
            {
                if(x<5||x>TW-6||y<5||y>TH-6)continue;
                bool fence=x==5||x==TW-6||y==5||y==TH-6||(x==split&&y>5&&y<TH-6);
                if(fence){cv.Set(x,y,(x+y)%4==0?Rgb(70,48,28):Rgb(132,96,56));continue;}
                bool wheat=variant==1?x>split:x<split;uint c;
                if(wheat){double r=Math.Sin(x*.9+y*.35)+(Hsh(x,y,61)-.5)*.8;c=r>.6?Rgb(250,216,96):r<-.7?Rgb(186,138,44):Rgb(226,184,64);}
                else{c=(y%3==0)?Rgb(58,104,40):Rgb(96,150,52);if(y%3!=0&&Hsh(x,y,63)>.85)c=Rgb(130,178,66);}
                cv.Set(x,y,c);
            }
            return cv;
        }
        // mask bits: 0 NW(-1,-1) 1 N(0,-1) 2 NE(1,-1) 3 E(1,0) 4 SE(1,1) 5 S(0,1) 6 SW(-1,1) 7 W(-1,0)
        static readonly int[] RoadX={0,TW/2,TW-1,TW-1,TW-1,TW/2,0,0},RoadY={0,0,0,TH/2,TH-1,TH-1,TH-1,TH/2};
        static readonly Dictionary<int,PixelCanvas> roadCache=new Dictionary<int,PixelCanvas>();
        public static PixelCanvas Road(int mask,int era=0,int look=0)
        {
            int key=mask|era<<8|look<<12;PixelCanvas cv;if(roadCache.TryGetValue(key,out cv))return cv;
            var ex=new double[8];var ey=new double[8];for(int k=0;k<8;k++){ex[k]=RoadX[k]+.5;ey[k]=RoadY[k]+.5;}
            cv=PaintRoad(TW,TH,TW/2.0,TH/2.0,ex,ey,mask,era,1,look);roadCache[key]=cv;return cv;
        }
        static double Unit01(double v){return v<0?0:v>1?1:v;}
        // ---------- smooth borders and unit rings (owner report, 18 Dec 2026: "too blocky") ----------
        // The hexagon's corners, clockwise from the north-east; edge k (E, SE, SW, W, NW, NE) runs from corner k to corner k+1.
        static readonly double[] HexCornerX={32,32,0,-32,-32,0},HexCornerY={-10,10,20,10,-10,-20};
        public const int BorderFine=4;
        static double SegmentDistance(double x,double y,double ax,double ay,double bx,double by){double vx=bx-ax,vy=by-ay,t=Unit01(((x-ax)*vx+(y-ay)*vy)/(vx*vx+vy*vy)),dx=x-ax-vx*t,dy=y-ay-vy*t;return Math.Sqrt(dx*dx+dy*dy);}
        // A tile's whole border in one picture: mask has a bit for each edge that is a frontier. Painted at four times the tile's size
        // from the distance to the nearest frontier edge, so the line keeps one width round every corner and meets the next tile's
        // line exactly: a fine bright line just inside the edge, a soft dark rim to hold it against any ground, and a glow fading
        // inwards. White, tinted with the owner's colour when drawn. select: the gold outline of a chosen tile. bold: for a map
        // zoomed far out, where the fine line would be thinner than a screen pixel: twice as wide and further in. Not kept here:
        // the caller keeps the texture.
        public static PixelCanvas HexBorder(int mask,bool select=false,bool bold=false)
        {
            int f=BorderFine;var cv=new PixelCanvas(HW*f,HH*f);if(select)mask=63;
            double mid=bold?2.6:select?1.5:1.25,half=bold?1.5:select?.85:.8,reach=bold?10:7.5;
            for(int py=0;py<HH*f;py++)for(int px=0;px<HW*f;px++)
            {
                double x=(px+.5)/f-HW/2.0,y=(py+.5)/f-HH/2.0;if(!select&&!InHex(x,y,HW,.3))continue;
                double d=99;for(int k=0;k<6&&!select;k++)if((mask>>k&1)!=0)d=Math.Min(d,SegmentDistance(x,y,HexCornerX[k],HexCornerY[k],HexCornerX[(k+1)%6],HexCornerY[(k+1)%6]));
                // A chosen tile is ringed by a soft oval inside it, not by the tile's six sides (owner, 23 Dec 2026: no outlines of the grid).
                if(select){double ea=HW/2.0-1.5,eb=HH/2.0*.86,r=Math.Sqrt(x*x/(ea*ea)+y*y/(eb*eb));d=r<=0?99:(1-r)*Math.Sqrt(x*x+y*y)/r;if(d<0)continue;}
                if(d>reach)continue;
                double line=Unit01((half+.3-Math.Abs(d-mid))/.6),rim=select?0:Unit01((mid+half+.75-d)/.9)*.42,g=Unit01((reach-d)/(reach-1.5)),glow=g*g*(select?.5:.45);
                double rest=rim+glow*(1-rim),white=rest>0?glow*(1-rim)/rest:1,a=line+(1-line)*rest;if(a<.004)continue;
                double lum=(line+(1-line)*rest*(white+(1-white)*.14))/a;
                cv.Set(px,py,select?Rgb((int)(255*lum),(int)(222*lum),(int)(120*lum),(int)(a*255+.5)):Rgb((int)(255*lum),(int)(255*lum),(int)(255*lum),(int)(a*255+.5)));
            }
            return cv;
        }
        static readonly Dictionary<int,PixelCanvas> misc=new Dictionary<int,PixelCanvas>();
        // kind 0..3 = border edge N,E,S,W (white, tinted at draw time); 4 = selection outline; 5 = unexplored; 6 = dim overlay;
        // 7 = unit base ring (white, tinted with the owner's colour); 8 = unit ground shadow. 7 and 8 are 32 x 12 at BorderFine times the size.
        public static PixelCanvas Misc(int kind)
        {
            PixelCanvas cv;if(misc.TryGetValue(kind,out cv))return cv;
            if(kind==7||kind==8)
            {
                // Painted at four times the size with soft edges (owner report, 18 Dec 2026: the ring was a thick band of square
                // pixels): a fine line a little inside the rim, a soft dark rim round it, a faint disc of the owner's colour within.
                int f=BorderFine;cv=new PixelCanvas(32*f,12*f);
                for(int y=0;y<12*f;y++)for(int x=0;x<32*f;x++)
                {
                    double u=((x+.5)/f-16)/16.0,v=((y+.5)/f-6)/6.0,rho=Math.Sqrt(u*u+v*v);if(rho>=1)continue;
                    double grad=rho>1e-6?Math.Sqrt(u*u/256+v*v/36)/rho:1/6.0,inward=(1-rho)/grad;// pixels in from the rim
                    if(kind==8){cv.Set(x,y,Rgb(10,16,20,(int)(120*(1-rho*rho*.6)*Unit01(inward/1.6))));continue;}
                    double d=Math.Abs(inward-1.5),line=Unit01((.85-d)/.6),rim=Unit01((1.5-d)/.8)*.4,disc=inward>1.5?.07+.2*rho*rho*rho:0;
                    double rest=rim+disc*(1-rim),white=rest>0?disc*(1-rim)/rest:1,a=line+(1-line)*rest;if(a<.004)continue;
                    int lum=(int)(255*(line+(1-line)*rest*(white+(1-white)*.14))/a);cv.Set(x,y,Rgb(lum,lum,lum,(int)(a*255+.5)));
                }
                misc[kind]=cv;return cv;
            }
            cv=new PixelCanvas(TW,TH);
            for(int y=0;y<TH;y++)for(int x=0;x<TW;x++)
            {
                // Borders glow like the gallery maps: a bright core that wanders gently along the edge (fixed at the corners
                // so neighbouring edges meet) and a soft halo fading inwards. White here; tinted with the owner's colour when drawn.
                if(kind<4)
                {
                    double along=kind%2==0?(x+.5)/TW:(y+.5)/TH,wob=.035*Math.Sin(along*Math.PI)*Math.Sin(along*Math.PI*3+kind);
                    double e=EdgeE(kind,x,y)+wob,core=1-e;
                    // Owner request: firmer borders. A wider bright core, a dark rim on its inner side, then the soft halo.
                    if(core<.17)cv.Set(x,y,Rgb(255,255,255));
                    else if(core<.21)cv.Set(x,y,Rgb(30,30,30,250));
                    else if(core<.40)cv.Set(x,y,Rgb(255,255,255,(int)(160*(1-(core-.21)/.19))));
                }
                else if(kind==4)
                {
                    double u=Math.Abs(x+.5-TW/2.0)/(TW/2.0),v=Math.Abs(y+.5-TH/2.0)/(TH/2.0);
                    if(Math.Max(u,v)>.92&&(u>.7&&v>.55||u>.97||v>.95))cv.Set(x,y,Rgb(255,222,120));
                }
                else if(kind==5)cv.Set(x,y,FogBase);
                else if(kind==9)cv.Set(x,y,Rgb(255,255,255));
                else cv.Set(x,y,Rgb(4,8,20,110));
            }
            misc[kind]=cv;return cv;
        }

        // ---------- sea resource icons (20 x 20, lit from the top left, outlined) ----------
        static readonly uint[] FishBlue=Ramp(28,64,110,44,96,150,70,130,186,110,170,214,170,214,240);
        static readonly uint[] Steel=Ramp(40,52,70,62,78,100,90,108,132,124,142,166,170,186,206);
        static readonly uint[] Slate=Ramp(30,38,52,46,58,76,66,80,100,90,104,126,124,138,158);
        static readonly uint[] PearlWhite=Ramp(150,150,170,190,190,206,220,220,232,238,238,246,255,255,255);
        static readonly uint[] ShellBrown=Ramp(90,64,44,126,94,62,160,124,84,192,158,110,222,192,146);
        static readonly uint[] CrabRed=Ramp(104,24,20,150,40,30,192,62,40,224,96,58,246,140,96);
        static readonly uint[] KelpGreen=Ramp(24,60,30,38,90,40,58,120,50,88,150,60,130,180,80);
        static readonly uint[] OysterGrey=Ramp(80,76,72,112,106,98,146,138,126,176,168,154,208,200,186);
        static readonly uint[] SealGrey=Ramp(52,54,60,80,82,90,110,112,120,144,146,152,184,186,190);
        static readonly uint[] SpongeOrange=Ramp(120,62,20,170,92,30,212,128,44,236,166,70,250,204,120);
        static readonly Dictionary<int,PixelCanvas> iconCache=new Dictionary<int,PixelCanvas>();
        public static PixelCanvas ResourceIcon(int r)
        {
            PixelCanvas cv;if(iconCache.TryGetValue(r,out cv))return cv;cv=new PixelCanvas(20,20);
            switch(r)
            {
                case 6: // fish
                    Poly(cv,new[]{P(2,6),P(6,10),P(2,14)},(x,y)=>FishBlue[1]);Disk(cv,11,10,6,3.4,FishBlue,0);cv.Set(14,9,Rgb(20,24,30));break;
                case 7: // whale tail rising from the sea
                    for(int x=1;x<19;x++)cv.Set(x,16,Rgb(120,190,230));Disk(cv,6,6,4.2,2.2,Slate,0);Disk(cv,14,6,4.2,2.2,Slate,0);RectFill(cv,9,7,12,16,Slate[2]);RectFill(cv,9,7,10,16,Slate[3]);break;
                case 8: // pearl in an open shell
                    Disk(cv,10,13,7,3.5,ShellBrown,0);Disk(cv,10,9,3.4,3.4,PearlWhite,.1);cv.Set(9,7,Rgb(255,255,255));break;
                case 9: // crab
                    for(int k=0;k<3;k++){cv.Set(4+k,13+k,CrabRed[1]);cv.Set(15-k,13+k,CrabRed[1]);}
                    Disk(cv,4,6,2.4,2.2,CrabRed,0);Disk(cv,16,6,2.4,2.2,CrabRed,0);Disk(cv,10,11,5.2,3.6,CrabRed,0);cv.Set(8,9,Rgb(20,24,30));cv.Set(12,9,Rgb(20,24,30));break;
                case 10: // kelp fronds
                    for(int s=0;s<3;s++)for(int y=2;y<19;y++){int x=(int)(5+s*5+Math.Sin(y*.55+s)*1.6);cv.Set(x,y,KelpGreen[2+s%2]);cv.Set(x+1,y,KelpGreen[1]);}
                    cv.Set(3,4,Rgb(200,230,250));cv.Set(16,6,Rgb(200,230,250));break;
                case 11: // oyster
                    Disk(cv,10,11,7.5,4.6,OysterGrey,0);for(int x=4;x<17;x+=3)for(int y=8;y<15;y++)if((cv.Get(x,y)>>24)!=0)cv.Set(x,y,OysterGrey[1]);break;
                case 12: // seal head
                    Disk(cv,10,10,5.6,5,SealGrey,0);cv.Set(8,8,Rgb(16,18,22));cv.Set(12,8,Rgb(16,18,22));cv.Set(10,11,Rgb(30,30,36));
                    for(int k=0;k<3;k++){cv.Set(6-k,12,SealGrey[4]);cv.Set(14+k,12,SealGrey[4]);}break;
                case 13: // tuna with yellow fins
                    Poly(cv,new[]{P(1,5),P(5,10),P(1,15)},(x,y)=>Steel[1]);Disk(cv,11,10,7,3.2,Steel,0);
                    Poly(cv,new[]{P(10,7),P(13,4),P(14,7)},(x,y)=>Rgb(240,200,60));Poly(cv,new[]{P(10,13),P(13,16),P(14,13)},(x,y)=>Rgb(240,200,60));cv.Set(15,9,Rgb(20,24,30));break;
                case 14: // sponge
                    Disk(cv,10,11,6.5,5.6,SpongeOrange,0);foreach(var h in new[]{new[]{8,8},new[]{12,10},new[]{9,13},new[]{13,14}}){cv.Set(h[0],h[1],SpongeOrange[0]);cv.Set(h[0]+1,h[1],SpongeOrange[0]);}break;
                case 15: // offshore oil rig and drop
                    for(int y=3;y<17;y++){int half=(y-3)/3;cv.Set(9-half,y,Rgb(60,62,70));cv.Set(10+half,y,Rgb(60,62,70));if(y%4==0)for(int x=9-half;x<=10+half;x++)cv.Set(x,y,Rgb(90,92,100));}
                    for(int x=2;x<18;x++)cv.Set(x,17,Rgb(120,190,230));Disk(cv,15,12,2,2.4,Ramp(10,10,14,20,20,26,34,34,40,52,52,60,90,90,100),0);break;
                default:iconCache[r]=null;return null;
            }
            Outline(cv,Rgb(20,24,30));iconCache[r]=cv;return cv;
        }
        // ---------- unit sprites ----------
        // The supplied 128 x 128 unit pictures are never changed on disk. As the game loads, a copy is reduced to a crisp
        // 64 x 64 sprite (area-averaged, hard alpha), given a rim light on edges facing the top-left light, shade on edges
        // facing away, and a dark outline, so units read as solid 16-bit figures. src is top-down 0xAARRGGBB.
        public static PixelCanvas UnitSprite(uint[] src,int sw,int sh,int Out=64,int[] stand=null)// stand: how far every frame of a clip is set down (NewUnits.cs); int.MinValue asks for it
        {
            int Fit=Out*58/64;
            var cv=new PixelCanvas(Out,Out);
            double scale=Math.Max(sw,sh)/(double)Fit;int fw=(int)Math.Round(sw/scale),fh=(int)Math.Round(sh/scale);
            int ox=(Out-fw)/2,oy=Out-Out/32-fh;
            for(int dy=0;dy<fh;dy++)for(int dx=0;dx<fw;dx++)
            {
                double x0=dx*scale,x1=x0+scale,y0=dy*scale,y1=y0+scale,a=0,r=0,g=0,b=0,area=0;
                for(int sy=(int)y0;sy<Math.Min(sh,(int)Math.Ceiling(y1));sy++)for(int sx=(int)x0;sx<Math.Min(sw,(int)Math.Ceiling(x1));sx++)
                {
                    double w=(Math.Min(x1,sx+1)-Math.Max(x0,sx))*(Math.Min(y1,sy+1)-Math.Max(y0,sy));if(w<=0)continue;
                    uint c=src[sy*sw+sx];double al=(c>>24)/255.0*w;
                    a+=al;r+=R(c)*al;g+=G(c)*al;b+=B(c)*al;area+=w;
                }
                if(area<=0||a/area<.42)continue;
                Func<double,int> contrast=v=>Clamp255(128+(v/a-128)*1.08);
                cv.Set(ox+dx,oy+dy,Rgb(contrast(r),contrast(g),contrast(b)));
            }
            var solid=(uint[])cv.p.Clone();
            Func<int,int,bool> open=(x,y)=>x<0||y<0||x>=Out||y>=Out||(solid[y*Out+x]>>24)==0;
            for(int y=0;y<Out;y++)for(int x=0;x<Out;x++)
            {
                uint c=solid[y*Out+x];if((c>>24)==0)continue;
                bool lit=open(x-1,y)||open(x,y-1)||open(x-1,y-1),dark=open(x+1,y)||open(x,y+1)||open(x+1,y+1);
                if(lit&&!dark)cv.Set(x,y,MixC(c,Rgb(255,248,230),.3));
                else if(dark&&!lit)cv.Set(x,y,Shade(c,.7));
            }
            FigureOutline.Thin(cv.p,Out,Out);// no black ring round it any more, and the painted one worn thin (owner, 29 Dec 2026; FigureOutline.cs)
            return StandOnFootRow(cv,stand);
        }
        // Art often has clear space or a stray speck under the figure, which left units floating above their tile. Move the picture
        // so the lowest solid row (feet, wheels or hooves) is always on row 62, the row DrawUnitArt stands on the tile (owner request).
        public const int FootRowTarget=62;
        public static int FootRow(PixelCanvas cv)
        {
            for(int y=cv.h-1;y>=0;y--){int solid=0;for(int x=0;x<cv.w;x++)if((cv.Get(x,y)>>24)!=0)solid++;if(solid>=cv.w*6/64)return y;}
            return FootRowTarget*cv.h/64;
        }
        static PixelCanvas StandOnFootRow(PixelCanvas cv,int[] stand=null)
        {
            int foot=FootRow(cv),shift=FootRowTarget*cv.h/64-foot;if(stand!=null){if(stand[0]==int.MinValue)stand[0]=shift;shift=stand[0];foot=cv.h-1;}
            var moved=new PixelCanvas(cv.w,cv.h);
            for(int y=0;y<=foot;y++)for(int x=0;x<cv.w;x++){int to=y+shift;if(to>=0&&to<cv.h&&(cv.Get(x,y)>>24)!=0)moved.Set(x,to,cv.Get(x,y));}
            return moved;
        }
        // Doubles a picture, keeping its edges clean (Scale2x), for sharper art on large screens (owner request, 6 Nov 2026).
        public static PixelCanvas Scale2x(PixelCanvas s)
        {
            var d=new PixelCanvas(s.w*2,s.h*2);int w=s.w,h=s.h;var p=s.p;
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                uint e=p[y*w+x],a=y>0?p[(y-1)*w+x]:e,b=x<w-1?p[y*w+x+1]:e,c=x>0?p[y*w+x-1]:e,f=y<h-1?p[(y+1)*w+x]:e;
                bool on=c!=b&&a!=f;int at=y*2*d.w+x*2;
                d.p[at]=on&&c==a?a:e;d.p[at+1]=on&&a==b?b:e;d.p[at+d.w]=on&&c==f?c:e;d.p[at+d.w+1]=on&&f==b?b:e;
            }
            return d;
        }
        // Clear pixels take the colour of a solid neighbour, so smooth scaling leaves no dark fringe round a sprite.
        public static PixelCanvas Bleed(PixelCanvas s)
        {
            var d=new PixelCanvas(s.w,s.h);Array.Copy(s.p,d.p,s.p.Length);int[] ox={1,-1,0,0},oy={0,0,1,-1};
            for(int y=0;y<s.h;y++)for(int x=0;x<s.w;x++){if((s.p[y*s.w+x]>>24)!=0)continue;for(int k=0;k<4;k++){uint n=s.Get(x+ox[k],y+oy[k]);if((n>>24)!=0){d.p[y*s.w+x]=n&0xFFFFFFu;break;}}}
            return d;
        }
        // The guard picture for a 128 x 128 unit: the figure braced at full detail, the shield and weapon doubled over it.
        public static PixelCanvas GuardSpriteHD(uint[] src,int sw,int sh,int type)
        {
            var from=new PixelCanvas(sw,sh);Array.Copy(src,from.p,Math.Min(src.Length,from.p.Length));int foot=FootRow(from),target=FootRowTarget*2;
            var cv=new PixelCanvas(sw,sh);bool mounted=World.Mounted(type)||World.IsSiege(type);double squash=mounted?.95:.86;
            for(int y=0;y<sh;y++){int back=foot-(int)Math.Round((target-y)/squash);if(back<0||back>=sh)continue;for(int x=0;x<sw;x++){var c=from.Get(x,back);if((c>>24)!=0)cv.Set(x,y,c);}}
            var over=Scale2x(GuardSprite(new uint[64*64],64,64,type));FigureOutline.Thin(over.p,over.w,over.h);for(int i=0;i<over.p.Length&&i<cv.p.Length;i++)if((over.p[i]>>24)!=0)cv.p[i]=over.p[i];
            return cv;
        }
        // The soft black bank over unexplored land, and a faint grey wisp that drifts through it (owner request, 6 Nov 2026).
        public static PixelCanvas MistBank()
        {
            var cv=new PixelCanvas(64,44);
            for(int y=0;y<44;y++)for(int x=0;x<64;x++){double u=(x+.5-32)/32,v=(y+.5-22)/22,d=Math.Sqrt(u*u+v*v),n=VNoise(x*.13,y*.17,311)*.35,a=Math.Max(0,Math.Min(1,(1.05-d-n*.5)*2.6));cv.Set(x,y,Rgb(2,2,4,(int)(a*a*(3-2*a)*255)));}
            return cv;
        }
        public static PixelCanvas MistWisp()
        {
            var cv=new PixelCanvas(64,30);
            for(int y=0;y<30;y++)for(int x=0;x<64;x++){double u=(x+.5-32)/32,v=(y+.5-15)/15,d=1-Math.Min(1,u*u+v*v),n=VNoise(x*.09,y*.22,317),a=Math.Max(0,n-.45)*d;cv.Set(x,y,Rgb(54,54,62,(int)Math.Min(46,a*170)));}
            return cv;
        }
        // A unit standing guard: lower and braced behind a raised shield, with its weapon held upright (owner request, 6 Nov 2026).
        // Riflemen crouch behind sandbags and a Catapult behind stakes. src is the finished unit picture, top row first.
        public static PixelCanvas GuardSprite(uint[] src,int sw,int sh,int type)
        {
            var from=new PixelCanvas(sw,sh);Array.Copy(src,from.p,Math.Min(src.Length,from.p.Length));int foot=FootRow(from);
            var cv=new PixelCanvas(64,64);bool mounted=World.Mounted(type)||World.IsSiege(type);double squash=mounted?.95:.86;
            for(int y=0;y<64;y++){int back=foot-(int)Math.Round((FootRowTarget-y)/squash);if(back<0||back>=sh)continue;for(int x=0;x<Math.Min(64,sw);x++){var c=from.Get(x,back);if((c>>24)!=0)cv.Set(x,y,c);}}
            uint dark=Rgb(26,20,16),wood=Rgb(120,84,48),woodLit=Rgb(160,118,70),steel=Rgb(150,160,174),steelLit=Rgb(214,222,232),bronze=Rgb(176,130,58),bronzeLit=Rgb(232,196,110);
            Action<int,int,int,int,uint> box=(x0,y0,x1,y1,col)=>{for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)cv.Set(x,y,col);};
            if(type==6){// Rifleman: rows of sandbags in front, rifle resting on top.
                for(int row=0;row<3;row++){int y0=FootRowTarget-5-row*6,shift=row%2*5;for(int x=8+shift+row*3;x<54-row*3;x+=10){box(x,y0,x+10,y0+6,dark);box(x+1,y0+1,x+9,y0+5,Rgb(170,150,108));box(x+1,y0+1,x+9,y0+2,Rgb(204,186,144));}}
                box(14,FootRowTarget-20,52,FootRowTarget-19,dark);box(15,FootRowTarget-20,51,FootRowTarget-20,Rgb(74,56,40));return Finish(cv);}
            if(World.IsSiege(type)){// Catapult: a row of sharpened stakes.
                for(int x=6;x<58;x+=7){int tip=FootRowTarget-22-(x*7%5);box(x-1,tip+2,x+5,FootRowTarget,dark);box(x,tip+3,x+4,FootRowTarget-1,wood);box(x,tip+3,x+1,FootRowTarget-1,woodLit);box(x+1,tip,x+3,tip+2,dark);}
                box(4,FootRowTarget-9,59,FootRowTarget-7,dark);box(4,FootRowTarget-8,59,FootRowTarget-8,woodLit);return Finish(cv);}
            if(type==4||type==World.CrossbowmanUnit){// Archer: a tall wooden pavise planted in front.
                int l=30,r=50,t=FootRowTarget-38;box(l-1,t-1,r+1,FootRowTarget,dark);box(l,t,r,FootRowTarget-1,wood);for(int x=l+4;x<r;x+=5)box(x,t,x,FootRowTarget-1,dark);box(l,t,r,t+2,woodLit);box(l+7,t+12,r-7,t+25,bronze);box(l+8,t+13,r-8,t+15,bronzeLit);return Finish(cv);}
            // Spear, lance, club or staff held upright, then a round shield over the body. (The smaller shield with no spear of
            // 11 Nov 2026 was taken back out at the owner's request the same day.)
            Action<int,int,int,uint,uint> pole=(x,top,bottom,shaft,tip)=>{box(x-1,top+6,x+1,bottom,dark);box(x,top+6,x,bottom,shaft);for(int k=0;k<6;k++){int half=k<5?k/2:1;box(x-half,top+k,x+half,top+k,tip);}};
            bool heavy=type==5;uint face=heavy?steel:type==7?bronze:wood,rim=heavy?steelLit:type==7?bronzeLit:woodLit;
            double cx=mounted?36:37,cy=mounted?FootRowTarget-30:FootRowTarget-22,rx=type==3?10:14,ry=type==3?11:mounted?15:18;
            pole((int)cx+(int)rx+1,FootRowTarget-(mounted?56:50),FootRowTarget-(mounted?10:0),Rgb(116,84,50),steelLit);
            for(int y=0;y<64;y++)for(int x=0;x<64;x++){double u=(x+.5-cx)/rx,v=(y+.5-cy)/ry,d=u*u+v*v;if(d>1)continue;cv.Set(x,y,d>.84?dark:d>.62?rim:d<.07?rim:(u+v<-.35?MixC(face,Rgb(255,248,230),.28):u+v>.6?Shade(face,.72):face));}
            return Finish(cv);
        }
        // A repeating 16 x 16 pattern for progress bars, one per age (owner request, 6 Nov 2026): flint scratches, a Greek key,
        // heraldic chevrons, riveted iron, racing stripes and a shimmering lattice.
        public static PixelCanvas EraHatch(int era)
        {
            var cv=new PixelCanvas(16,16);
            string[] key={"########","#......#","#.####.#","#.#..#.#","#.#.##.#","#.#....#","#.######","#......."};
            for(int y=0;y<16;y++)for(int x=0;x<16;x++)
            {
                uint c;
                switch(era)
                {
                    case 0:c=(x+y)%8<2?Rgb(206,160,96):(x*3+y*5)%16==0?Rgb(92,64,36):Rgb(150,108,60);break;
                    case 1:c=key[y%8][x%8]=='#'?Rgb(244,226,176):Rgb(176,92,52);break;
                    case 2:{int d=y%8;c=(x+Math.Abs(d-4))%8<3?Rgb(234,190,84):Rgb(150,34,40);break;}
                    case 3:c=y%8==0||(x+(y/8)*4)%8==0?Rgb(58,62,70):x%8==3&&y%8==4?Rgb(214,134,70):Rgb(112,118,128);break;
                    case 4:c=((x-y)%8+8)%8<3?Rgb(226,238,248):Rgb(40,104,170);break;
                    default:c=(x+y)%8==0||((x-y)%8+8)%8==0?Rgb(120,240,240):Rgb(92,44,160);break;
                }
                cv.Set(x,y,c);
            }
            return cv;
        }
        static PixelCanvas Finish(PixelCanvas cv){Outline(cv,Rgb(20,18,24));return cv;}
    }
    // The owner's target look (owner request, 13 Dec 2026). It began as a sample behind "-newLook"; the same day the owner had the two
    // merged, keeping the new appearance ("merge the two but keep the new appearence, create a v.0.29"), so from version 0.29 it is
    // the game's look and there is no switch. No Unity types, so the harness can read it.
    public static class NewLook{public const bool On=true;}
}