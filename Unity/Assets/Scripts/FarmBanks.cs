using System;

namespace ParadigmRealm
{
// Farmland keeps to one bank (owner, 1 Jan 2027: "no tile improvement (excluding bridges and dams) should cross a river"). A farm on a
// river tile was laid on both banks with the river through the middle of it. Its fields now lie on the wider bank only, and no field of
// any farm runs on across a river, a neighbour's included. Mines, forts and the rest already stand on the driest part of their tile
// (PixelArt.DrySpot). Drawing only: the tile is farmed and yields as before.
public static partial class PixelArt
{
 public sealed class FieldLand
 {
  public float[] room;  // RW x RH: how far each point is from ground no field can lie on; null where all is good
  public byte[] bank;   // RW x RH: which of the lands between the rivers each point is in, from 1; null where no river is near
  public bool[][] keep; // for each of the seven tiles (the neighbours E, SE, SW, W, NW, NE, then itself): HW x HH, where its own fields may lie; null for a tile without a river
  public byte[] side;   // for the same seven: the number, in bank, of the land its fields keep to
 }
 // masks: the rivers of those seven tiles, 0 where there is none; nx, ny: where they lie in the world. Runs on a painter's thread.
 // A river that reaches no neighbour (a pool in the middle of its tile) has the mask 0 and is handed in as Pool, so that it is not taken for dry land.
 public const int Pool=1<<30;
 public static FieldLand FieldsBy(bool[] shut,int wx,int wy,int[] masks,int[] nx,int[] ny)
 {
  int W=FarmFields.RW,H=FarmFields.RH,M=FarmFields.Room;bool any=false;foreach(int m in masks)any|=m!=0;if(!any)return new FieldLand{room=FieldRoom(shut,wx,wy,0)};
  var wet=new bool[W*H];var wall=new bool[W*H];var land=new FieldLand{keep=new bool[7][],side=new byte[7]};
  for(int k=0;k<7;k++)
  {
   if(masks[k]==0)continue;int ex=k==6?0:SandGround.NearX[k],ey=k==6?0:SandGround.NearY[k];var cut=new bool[HW*HH];var water=new bool[HW*HH];var stream=HexRiver(masks[k]==Pool?0:masks[k],(nx[k]*7+ny[k]*3)%3,0);for(int p=0;p<cut.Length;p++)cut[p]=water[p]=(stream.p[p]>>24)!=0;
   // A river that rises on the tile ends in its middle: its line is carried on to the far side, so that a field does not go round the spring.
   int one=-1,arms=0;for(int a=0;a<6;a++)if((masks[k]>>a&1)!=0){one=a;arms++;}
   if(arms==1)for(int i=0;i<=60;i++){double f=i/60.0;int x=(int)Math.Round(HW/2.0-HexEdgeX[one]*f),y=(int)Math.Round(HH/2.0-HexEdgeY[one]*f);if(x>=0&&y>=0&&x<HW&&y<HH)cut[y*HW+x]=true;if(x>=0&&y+1>=0&&x<HW&&y+1<HH)cut[(y+1)*HW+x]=true;}
   // The wider bank, of those the river leaves inside the tile's own hexagon.
   var part=new byte[HW*HH];var fill=new int[HW*HH];int parts=0,best=0,most=0;
   for(int p=0;p<part.Length;p++)
   {
    if(part[p]!=0||cut[p]||!InHex(p%HW,p/HW)||parts>200)continue;parts++;int n=0,at=0;fill[n++]=p;part[p]=(byte)parts;
    while(at<n){int q=fill[at++],x=q%HW,y=q/HW;for(int d=0;d<4;d++){int u=x+(d==0?1:d==1?-1:0),v=y+(d==2?1:d==3?-1:0);if(u<0||v<0||u>=HW||v>=HH)continue;int r=v*HW+u;if(part[r]!=0||cut[r]||!InHex(u,v))continue;part[r]=(byte)parts;fill[n++]=r;}}
    if(n>most){most=n;best=parts;}
   }
   var keep=new bool[HW*HH];for(int p=0;p<keep.Length;p++)keep[p]=part[p]==best;land.keep[k]=keep;
   for(int y=0;y<HH;y++)for(int x=0;x<HW;x++){if(!cut[y*HW+x])continue;int u=x+ex+M,v=y+ey+M;if(u<0||v<0||u>=W||v>=H)continue;if(water[y*HW+x])wet[v*W+u]=true;for(int b=-1;b<=1;b++)for(int a=-1;a<=1;a++)if(u+a>=0&&v+b>=0&&u+a<W&&v+b<H)wall[(v+b)*W+u+a]=true;/* a pixel wider, so that two tiles' rivers leave no gap where they meet */}
  }
  var bank=new byte[W*H];var line=new int[W*H];int lands=0;
  for(int p=0;p<bank.Length;p++)
  {
   if(bank[p]!=0||wall[p]||lands>250)continue;lands++;int n=0,at=0;line[n++]=p;bank[p]=(byte)lands;
   while(at<n){int q=line[at++],x=q%W,y=q/W;for(int d=0;d<4;d++){int u=x+(d==0?1:d==1?-1:0),v=y+(d==2?1:d==3?-1:0);if(u<0||v<0||u>=W||v>=H)continue;int r=v*W+u;if(bank[r]!=0||wall[r])continue;bank[r]=(byte)lands;line[n++]=r;}}
  }
  // The river itself goes to whichever land is nearest, so that every point has a number.
  var was=new byte[bank.Length];for(int pass=0;pass<12;pass++){Array.Copy(bank,was,bank.Length);bool left=false;for(int y=0;y<H;y++)for(int x=0;x<W;x++){int p=y*W+x;if(was[p]!=0)continue;byte b=x>0?was[p-1]:(byte)0;if(b==0&&x<W-1)b=was[p+1];if(b==0&&y>0)b=was[p-W];if(b==0&&y<H-1)b=was[p+W];bank[p]=b;left|=b==0;}if(!left)break;}
  for(int k=0;k<7;k++)
  {
   if(land.keep[k]==null)continue;int ex=k==6?0:SandGround.NearX[k],ey=k==6?0:SandGround.NearY[k];var votes=new int[256];int top=0;
   for(int y=0;y<HH;y++)for(int x=0;x<HW;x++){if(!land.keep[k][y*HW+x])continue;int u=x+ex+M,v=y+ey+M;if(u<0||v<0||u>=W||v>=H||wall[v*W+u])continue;int b=bank[v*W+u];if(++votes[b]>votes[top])top=b;}land.side[k]=(byte)(votes[top]>0?top:255);
  }
  land.bank=bank;land.room=FieldRoom(shut,wx,wy,0,wet);return land;
 }
 static bool InHex(int x,int y){double u=Math.Abs(x+.5-HW/2.0),v=Math.Abs(y+.5-HH/2.0);return v+u*10/32<=20.5&&u<=32;}
}
}
