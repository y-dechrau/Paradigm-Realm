param([string]$in,[string]$outPrefix,[int]$join=6,[int]$minArea=300)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class Slicer{
 public static int Run(string file,string prefix,int join,int minArea){
  var src=new Bitmap(file);int w=src.Width,h=src.Height;var bmp=new Bitmap(w,h,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(bmp)){g.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;g.DrawImage(src,new Rectangle(0,0,w,h));}src.Dispose();
  var data=bmp.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var px=new int[w*h];Marshal.Copy(data.Scan0,px,0,px.Length);bmp.UnlockBits(data);
  var solid=new bool[w*h];for(int i=0;i<px.Length;i++)solid[i]=((px[i]>>24)&255)>24;
  // Dilate so loose boulders stay with their piece.
  var fat=new bool[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++){if(!solid[y*w+x])continue;for(int dy=-join;dy<=join;dy++)for(int dx=-join;dx<=join;dx++){int qx=x+dx,qy=y+dy;if(qx>=0&&qy>=0&&qx<w&&qy<h)fat[qy*w+qx]=true;}}
  var label=new int[w*h];int count=0;var boxes=new List<int[]>();var stack=new Stack<int>();
  for(int i=0;i<fat.Length;i++){if(!fat[i]||label[i]!=0)continue;count++;int x0=w,y0=h,x1=0,y1=0,area=0;label[i]=count;stack.Push(i);
   while(stack.Count>0){int p=stack.Pop(),x=p%w,y=p/w;if(solid[p]){area++;if(x<x0)x0=x;if(x>x1)x1=x;if(y<y0)y0=y;if(y>y1)y1=y;}
    for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int qx=x+dx,qy=y+dy;if(qx<0||qy<0||qx>=w||qy>=h)continue;int q=qy*w+qx;if(fat[q]&&label[q]==0){label[q]=count;stack.Push(q);}}}
   boxes.Add(new[]{count,x0,y0,x1,y1,area});}
  boxes.RemoveAll(b=>b[5]<minArea);
  // Reading order: by row band, then left to right.
  int band=h/6;boxes.Sort((a,b)=>{int ra=((a[2]+a[4])/2)/band,rb=((b[2]+b[4])/2)/band;if(Math.Abs((a[2]+a[4])/2-(b[2]+b[4])/2)<band)return (a[1]+a[3]).CompareTo(b[1]+b[3]);return ra.CompareTo(rb);});
  int n=0;foreach(var b in boxes){int bw=b[3]-b[1]+1,bh=b[4]-b[2]+1,pad=2;var outp=new int[(bw+2*pad)*(bh+2*pad)];
   for(int y=0;y<bh;y++)for(int x=0;x<bw;x++){int p=(b[2]+y)*w+b[1]+x;if(label[p]==b[0]&&solid[p])outp[(y+pad)*(bw+2*pad)+x+pad]=px[p];}
   var ob=new Bitmap(bw+2*pad,bh+2*pad,PixelFormat.Format32bppArgb);var od=ob.LockBits(new Rectangle(0,0,ob.Width,ob.Height),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy(outp,0,od.Scan0,outp.Length);ob.UnlockBits(od);
   ob.Save(prefix+n+".png",ImageFormat.Png);Console.WriteLine(prefix+n+".png "+ob.Width+"x"+ob.Height+" area "+b[5]);ob.Dispose();n++;}
  bmp.Dispose();return n;}
 // A contact sheet on a mid-green ground, to judge the cut-outs by eye.
 public static void Sheet(string[] files,string outFile,int cell){
  int cols=Math.Min(files.Length,6),rows=(files.Length+cols-1)/cols;var sheet=new Bitmap(cols*cell,rows*cell,PixelFormat.Format32bppArgb);
  using(var g=Graphics.FromImage(sheet)){g.Clear(Color.FromArgb(255,92,140,62));g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
   for(int i=0;i<files.Length;i++){var b=new Bitmap(files[i]);double k=Math.Min((cell-8.0)/b.Width,(cell-8.0)/b.Height);int dw=(int)(b.Width*k),dh=(int)(b.Height*k);g.DrawImage(b,new Rectangle(i%cols*cell+(cell-dw)/2,i/cols*cell+(cell-dh)/2,dw,dh));b.Dispose();}}
  sheet.Save(outFile,ImageFormat.Png);sheet.Dispose();}
}
'@
if($in){[Slicer]::Run($in,$outPrefix,$join,$minArea)}
