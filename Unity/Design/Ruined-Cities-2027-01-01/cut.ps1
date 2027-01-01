# Cuts the nine ruined cities out of each sheet: whole connected shapes go to the cell that holds their middle, scaled to 244 px
# wide (box filter, colours weighted by their cover), every pixel solid or clear as in the other Look pictures.
param([string]$in,[string]$out)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class CityCut{
 static byte[] Get(Bitmap b){var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var p=new byte[d.Stride*b.Height];Marshal.Copy(d.Scan0,p,0,p.Length);b.UnlockBits(d);return p;}
 public static string Cut(string file,string outDir,string[] names){
  string log="";using(var b=new Bitmap(file)){int W=b.Width,H=b.Height;var p=Get(b);var lab=new int[W*H];var cells=new int[1];var cellOf=new List<int>{-1};int n=0;
   for(int i=0;i<W*H;i++){if(lab[i]!=0||p[i*4+3]<100)continue;n++;var q=new List<int>{i};lab[i]=n;int x0=W,x1=0,y0=H,y1=0;for(int k=0;k<q.Count;k++){int c=q[k],x=c%W,y=c/W;x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);
      for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int a=x+dx,o=y+dy;if(a<0||o<0||a>=W||o>=H)continue;int m=o*W+a;if(lab[m]==0&&p[m*4+3]>=100){lab[m]=n;q.Add(m);}}}
     int cell=Math.Min(2,(x0+x1)/2*3/W)+3*Math.Min(2,(y0+y1)/2*3/H);cellOf.Add(q.Count<400?-1:cell);if(x1-x0>W*0.4||y1-y0>H*0.4)log+="  JOINED shape "+(x1-x0)+"x"+(y1-y0)+"\n";}
   for(int c=0;c<9;c++){int x0=W,x1=-1,y0=H,y1=-1;for(int i=0;i<W*H;i++)if(lab[i]>0&&cellOf[lab[i]]==c){int x=i%W,y=i/W;x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);}
    if(x1<0){log+="  cell "+c+" empty\n";continue;}int w=x1-x0+1,h=y1-y0+1,nw=244,nh=(int)Math.Round(h*244.0/w);if(nh>244){nh=244;nw=(int)Math.Round(w*244.0/h);}
    using(var o=new Bitmap(nw,nh,PixelFormat.Format32bppArgb)){for(int y=0;y<nh;y++)for(int x=0;x<nw;x++){double r=0,g=0,bl=0,al=0,tot=0;double sx0=x0+x*(double)w/nw,sx1=x0+(x+1)*(double)w/nw,sy0=y0+y*(double)h/nh,sy1=y0+(y+1)*(double)h/nh;
       for(int yy=(int)sy0;yy<sy1&&yy<H;yy++)for(int xx=(int)sx0;xx<sx1&&xx<W;xx++){double cov=(Math.Min(sx1,xx+1)-Math.Max(sx0,xx))*(Math.Min(sy1,yy+1)-Math.Max(sy0,yy));int i=yy*W+xx;tot+=cov;if(lab[i]==0||cellOf[lab[i]]!=c)continue;double a=p[i*4+3]/255.0*cov;al+=a;bl+=p[i*4]*a;g+=p[i*4+1]*a;r+=p[i*4+2]*a;}
       if(al>=tot*.5)o.SetPixel(x,y,Color.FromArgb(255,(int)(r/al),(int)(g/al),(int)(bl/al)));}
     o.Save(outDir+"\\"+names[c]+".png",ImageFormat.Png);}
    log+="  "+names[c]+" "+w+"x"+h+" -> "+nw+"x"+nh+"\n";}}
  return log;}
}
'@
$sets=@(@('grass','hills','desert'),@('snow','waste','savanna'),@('forest','jungle','sea'))
for($s=0;$s -lt 3;$s++){$n=@();foreach($g in $sets[$s]){for($k=1;$k -le 3;$k++){$n+="oldcity-$g-$k"}};"sheet $($s+1)";[CityCut]::Cut((Join-Path $in "ruined-cities-$($s+1).png"),$out,$n)}
