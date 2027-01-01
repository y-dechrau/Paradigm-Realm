param($dir)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class Mk{
 static uint[] Read(string f,out int w,out int h){var b=new Bitmap(f);w=b.Width;h=b.Height;var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var q=new int[w*h];Marshal.Copy(d.Scan0,q,0,q.Length);b.UnlockBits(d);b.Dispose();return (uint[])(object)q;}
 static void Save(uint[] p,int w,int h,string f){var b=new Bitmap(w,h,PixelFormat.Format32bppArgb);var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy((int[])(object)p,0,d.Scan0,p.Length);b.UnlockBits(d);b.Save(f,ImageFormat.Png);b.Dispose();}
 static int[] Box(uint[] p,int w,int h){int x0=w,y0=h,x1=-1,y1=-1;for(int y=0;y<h;y++)for(int x=0;x<w;x++)if((p[y*w+x]>>24)>100){x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);}return new[]{x0,y0,x1,y1};}
 static void Clean(uint[] p,int w,int h,int least){var id=new int[w*h];int n=0;var q=new Stack<int>();for(int i=0;i<p.Length;i++){if(id[i]!=0||(p[i]>>24)<=100)continue;n++;var all=new List<int>();q.Push(i);id[i]=n;while(q.Count>0){int k=q.Pop();all.Add(k);int x=k%w,y=k/w;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int u=x+dx,v=y+dy;if(u<0||v<0||u>=w||v>=h)continue;int m=v*w+u;if(id[m]==0&&(p[m]>>24)>100){id[m]=n;q.Push(m);}}}if(all.Count<least)foreach(int k in all)p[k]=0;}for(int i=0;i<p.Length;i++)if((p[i]>>24)<=100)p[i]=0;}
 // one sample of the source, area averaged over the pixel it covers
 static uint At(uint[] s,int w,int h,double u,double v,double d){double a=0,r=0,g=0,b=0;const int N=3;for(int j=0;j<N;j++)for(int i=0;i<N;i++){int x=(int)Math.Floor(u+((i+.5)/N-.5)*d),y=(int)Math.Floor(v+((j+.5)/N-.5)*d);if(x<0||y<0||x>=w||y>=h)continue;uint c=s[y*w+x];double al=(c>>24)/255.0;a+=al;r+=(c>>16&255)*al;g+=(c>>8&255)*al;b+=(c&255)*al;}if(a<N*N*.5)return 0;return 0xff000000|(uint)(r/a)<<16|(uint)(g/a)<<8|(uint)(b/a);}
 // still: name, canvas; gives the canvas with the figure centred and standing at .945 of its height
 public static string Still(string dir,string from,string to,int S){int w,h;var p=Read(dir+"/px-"+from+".png",out w,out h);Clean(p,w,h,40);var b=Box(p,w,h);int ox=(S-(b[2]-b[0]+1))/2-b[0],oy=(int)(S*.945)-1-b[3];var o=new uint[S*S];for(int y=0;y<h;y++)for(int x=0;x<w;x++){int u=x+ox,v=y+oy;if(u>=0&&v>=0&&u<S&&v<S)o[v*S+u]=p[y*w+x];}Save(o,S,S,dir+"/made/"+to+".png");var c=Box(o,S,S);return to+" "+c[0]+","+c[1]+" - "+c[2]+","+c[3];}
 // clip: frames in this order; the source's (left+lx, bottom) of frame 0 goes to the still's (left, bottom-up); big: a canvas a quarter larger
 public static string Clip(string dir,string from,string still,string to,string order,double k,double lx,double up,bool big,int least){int w,h;var p=Read(dir+"/dl/"+from+".png",out w,out h);int F=h,n=w/h;var fr=new List<uint[]>();for(int f=0;f<n;f++){var q=new uint[F*F];for(int y=0;y<F;y++)Buffer.BlockCopy(p,(y*w+f*F)*4,q,y*F*4,F*4);fr.Add(q);}
  if(from=="medic-walk"){var q=fr[2];var whole=fr[6];for(int y=0;y<F;y++)for(int x=0;x<F;x++){int u=x+3;q[y*F+x]=u<F?whole[y*F+u]:0;}}
  if(from=="worker-chop")for(int y=0;y<60;y++)for(int x=0;x<F;x++)if(x<62||x>112&&y<54)fr[3][y*F+x]=0;
  foreach(var q in fr)Clean(q,F,F,least);
  int S,Sh;var sp=Read(dir+"/made/"+still+".png",out S,out Sh);var sb=Box(sp,S,S);int T=big?S*5/4:S;double addx=(T-S)/2.0,addy=T*.945-S*.945;var b=Box(fr[0],F,F);var ids=order.Split(' ');var o=new uint[T*T*ids.Length];string cut="";
  for(int i=0;i<ids.Length;i++){var s=fr[int.Parse(ids[i])];int edge=0;for(int y=0;y<T;y++)for(int x=0;x<T;x++){double u=b[0]+lx+(x+.5-addx-sb[0])/k,v=b[3]+1+(y+.5-addy-(sb[3]+1-up))/k;uint c=Math.Abs(k-1)<.001?At(s,F,F,Math.Floor(u)+.5,Math.Floor(v)+.5,.01):At(s,F,F,u,v,1/k);if(c!=0&&(x==0||y==0||x==T-1||y==T-1))edge++;o[y*T*ids.Length+i*T+x]=c;}if(edge>0)cut+=" edge "+i+":"+edge;}
  Save(o,T*ids.Length,T,dir+"/made/"+to+".png");return to+" canvas "+T+" frame0 "+string.Join(",",b)+cut;}
}
'@
[Mk]::Still($dir,'priest','new-priest',187);[Mk]::Still($dir,'medic','new-medic',179);[Mk]::Still($dir,'warrior','new-warrior',186);[Mk]::Still($dir,'worker','new-worker',177)
$n='0 1 2 3 4 5 6 7'
[Mk]::Clip($dir,'priest-walk','new-priest','new-priest-walk',$n,1,0,0,$false,60)
[Mk]::Clip($dir,'medic-walk','new-medic','new-medic-walk',$n,1,0,0,$false,60)
[Mk]::Clip($dir,'warrior-walk','new-warrior','new-warrior-walk',$n,1,0,0,$false,60)
[Mk]::Clip($dir,'warrior-attack2','new-warrior','new-warrior-attack','0 1 2 3 5 5 6 7',1,0,0,$true,60)
[Mk]::Clip($dir,'warrior-guard','new-warrior','new-warrior-guard',$n,1,0,0,$false,60)
[Mk]::Clip($dir,'worker-walk','new-worker','new-worker-walk',$n,1,0,0,$false,60)
[Mk]::Clip($dir,'worker-dig2','new-worker','new-worker-dig',$n,1,0,0,$true,60)
[Mk]::Clip($dir,'worker-chop','new-worker','new-worker-chop','0 1 2 3 4 5 5 1',.86,11,7,$true,120)
[Mk]::Clip($dir,'worker-mine','new-worker','new-worker-mine','0 1 2 2 4 4 5 6',.86,11.5,7,$true,120)
