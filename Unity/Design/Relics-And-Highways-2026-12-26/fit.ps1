param($src,$dst,$look,$ground,$sheet)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Drawing;using System.Drawing.Imaging;
public static class Fit{
 static double Cl(double v){return v<0?0:v>1?1:v;}
 // grey: how far the colour goes to the warm grey of the ruins already in the game; water: soften the rim of blue pixels; rim: pixels over which the lowest edge thins.
 public static string Run(string a,string b,double grey,double light,double water,double rim){
  var im=new Bitmap(a);int w=im.Width,h=im.Height;var A=new double[w*h];var C=new Color[w*h];int x0=w,x1=0,y0=h,y1=0;
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){var c=im.GetPixel(x,y);C[y*w+x]=c;A[y*w+x]=c.A/255.0;if(c.A>40){x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);}}
  // distance of each pixel from outside
  int R=(int)Math.Ceiling(Math.Max(water,rim))+1;var o=new Bitmap(x1-x0+1,y1-y0+1,PixelFormat.Format32bppArgb);
  for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){int i=y*w+x;var c=C[i];double r=c.R,g=c.G,bl=c.B,al=A[i];if(al<=0)continue;
   double l=.30*r+.55*g+.15*bl;bool blue=bl>r+18&&g>r+8;if(!(water==0&&blue)){double gr=grey;r=r*(1-gr)+(l*1.03)*gr;g=g*(1-gr)+(l*1.0)*gr;bl=bl*(1-gr)+(l*.93)*gr;}
   r*=light;g*=light;bl*=light;
   double use=blue?water:0;double yy=(y-y0)/(double)(y1-y0);if(rim>0&&yy>.55)use=Math.Max(use,rim*Cl((yy-.55)/.2));
   if(use>0){double best=use+1;for(int dy=-R;dy<=R;dy++)for(int dx=-R;dx<=R;dx++){int qx=x+dx,qy=y+dy;bool outside=qx<0||qy<0||qx>=w||qy>=h||A[qy*w+qx]<.5;if(outside){double d=Math.Sqrt(dx*dx+dy*dy*1.6);if(d<best)best=d;}}al*=Cl((best-.3)/use);}
   o.SetPixel(x-x0,y-y0,Color.FromArgb((int)(al*255),(int)Math.Min(255,r),(int)Math.Min(255,g),(int)Math.Min(255,bl)));}
  o.Save(b,ImageFormat.Png);return b+" "+o.Width+"x"+o.Height;}
}
'@
[Fit]::Run("$src\last-garden.png","$dst\oldworld-7.png",.12,.97,0,3)
[Fit]::Run("$src\sunken-metropolis.png","$dst\oldworld-8.png",.22,.94,16,0)
[Fit]::Run("$src\great-excavation.png","$dst\oldworld-9.png",.62,.92,0,7)
[Fit]::Run("$src\glasslands.png","$dst\oldworld-10.png",.34,.92,0,0)
$m=[Drawing.Bitmap]::FromFile($ground);$o=New-Object Drawing.Bitmap 1500,620;$g=[Drawing.Graphics]::FromImage($o);$g.InterpolationMode='HighQualityBicubic';$g.DrawImage($m,(New-Object Drawing.Rectangle 0,0,1500,620),(New-Object Drawing.Rectangle 700,330,250,103),'Pixel');$g.FillRectangle((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(38,130,170))),370,0,360,300)
$i=0;foreach($k in 7,8,9,10,1,2,3,5){$f=if($k -ge 7){"$dst\oldworld-$k.png"}else{"$look\oldworld-$k.png"};$b=[Drawing.Image]::FromFile($f);$w=300;$g.DrawImage($b,20+($i%4)*370,20+[Math]::Floor($i/4)*300,$w,[int]($w*$b.Height/$b.Width));$i++}
$o.Save($sheet)
