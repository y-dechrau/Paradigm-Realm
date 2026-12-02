param([string]$Src,[string]$Out,[int]$Width=256,[int]$Thr=105)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;using System.Drawing;using System.Drawing.Imaging;using System.Collections.Generic;
public static class FarmCut{
 // The model painted the farm on a dark vignette. Background = pixels reachable from the border whose brightest channel is
 // below a threshold (or already transparent). Then only the largest opaque piece is kept, edges softened by one pixel.
 public static string Run(string src,string dst,int width,int thr){
  var b=new Bitmap(src);int W=b.Width,H=b.Height;var px=new int[W*H];
  var bd=b.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);System.Runtime.InteropServices.Marshal.Copy(bd.Scan0,px,0,W*H);b.UnlockBits(bd);b.Dispose();
  Func<int,bool> dark=i=>{int c=px[i];int a=(c>>24)&255,r=(c>>16)&255,g=(c>>8)&255,bl=c&255;return a<40||Math.Max(r,Math.Max(g,bl))<thr;};
  var bg=new bool[W*H];var q=new Queue<int>();
  for(int x=0;x<W;x++){foreach(int y in new[]{0,H-1}){int i=y*W+x;if(!bg[i]&&dark(i)){bg[i]=true;q.Enqueue(i);}}}
  for(int y=0;y<H;y++){foreach(int x in new[]{0,W-1}){int i=y*W+x;if(!bg[i]&&dark(i)){bg[i]=true;q.Enqueue(i);}}}
  while(q.Count>0){int i=q.Dequeue();int x=i%W,y=i/W;int[] n={x>0?i-1:-1,x<W-1?i+1:-1,y>0?i-W:-1,y<H-1?i+W:-1};foreach(int k in n)if(k>=0&&!bg[k]&&dark(k)){bg[k]=true;q.Enqueue(k);}}
  // largest component of the rest
  var lab=new int[W*H];int best=-1,bestN=0,id=0;
  for(int s=0;s<W*H;s++){if(bg[s]||lab[s]!=0)continue;id++;int n=0;q.Enqueue(s);lab[s]=id;while(q.Count>0){int i=q.Dequeue();n++;int x=i%W,y=i/W;int[] nb={x>0?i-1:-1,x<W-1?i+1:-1,y>0?i-W:-1,y<H-1?i+W:-1};foreach(int k in nb)if(k>=0&&!bg[k]&&lab[k]==0){lab[k]=id;q.Enqueue(k);}}if(n>bestN){bestN=n;best=id;}}
  int x0=W,y0=H,x1=-1,y1=-1;for(int i=0;i<W*H;i++){if(lab[i]!=best){px[i]=0;continue;}int x=i%W,y=i/W;if(x<x0)x0=x;if(x>x1)x1=x;if(y<y0)y0=y;if(y>y1)y1=y;px[i]|=unchecked((int)0xFF000000);}
  // drop a one-pixel rim (the glow clings to it)
  var keep=(int[])px.Clone();for(int y=1;y<H-1;y++)for(int x=1;x<W-1;x++){int i=y*W+x;if(px[i]==0)continue;if(px[i-1]==0||px[i+1]==0||px[i-W]==0||px[i+W]==0)keep[i]=0;}
  var full=new Bitmap(W,H,PixelFormat.Format32bppArgb);var fd=full.LockBits(new Rectangle(0,0,W,H),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);System.Runtime.InteropServices.Marshal.Copy(keep,0,fd.Scan0,W*H);full.UnlockBits(fd);
  int cw=x1-x0+1,ch=y1-y0+1;var crop=full.Clone(new Rectangle(x0,y0,cw,ch),PixelFormat.Format32bppArgb);full.Dispose();
  int ow=width,oh=(int)Math.Round((double)ch*width/cw);var o=new Bitmap(ow,oh,PixelFormat.Format32bppArgb);
  using(var g=Graphics.FromImage(o)){g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;g.DrawImage(crop,new Rectangle(0,0,ow,oh));}
  crop.Dispose();
  // harden alpha so the point-filtered map shows no grey halo
  for(int y=0;y<oh;y++)for(int x=0;x<ow;x++){var c=o.GetPixel(x,y);if(c.A<128)o.SetPixel(x,y,Color.Transparent);else if(c.A<255)o.SetPixel(x,y,Color.FromArgb(255,Math.Min(255,c.R*255/c.A),Math.Min(255,c.G*255/c.A),Math.Min(255,c.B*255/c.A)));}
  o.Save(dst,ImageFormat.Png);string info=ow+"x"+oh+" from "+cw+"x"+ch;o.Dispose();return info;}
}
"@
[FarmCut]::Run($Src,$Out,$Width,$Thr)
