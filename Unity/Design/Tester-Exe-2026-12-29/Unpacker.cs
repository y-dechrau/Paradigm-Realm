using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
[assembly: AssemblyTitle("Paradigm Realm 0.29 (test)")]
[assembly: AssemblyProduct("Paradigm Realm")]
[assembly: AssemblyVersion("0.29.0.0")]
// One file for testers: this small program with the tester zip laid behind it. It unpacks the game into a folder and starts it.
// It needs no administrator, writes nothing outside that folder and changes nothing in Windows. Layout of the file:
// this program, the zip, the zip's length (8 bytes), the mark (8 bytes). Written for the C# 5 compiler that every Windows has.
public sealed class Part : Stream {
 readonly Stream s;readonly long from,size;long at;
 public Part(Stream s,long from,long size){this.s=s;this.from=from;this.size=size;}
 public override bool CanRead{get{return true;}}public override bool CanSeek{get{return true;}}public override bool CanWrite{get{return false;}}
 public override long Length{get{return size;}}public override long Position{get{return at;}set{at=value;}}
 public override int Read(byte[] b,int o,int n){n=(int)Math.Min(n,size-at);if(n<=0)return 0;s.Position=from+at;int got=s.Read(b,o,n);at+=got;return got;}
 public override long Seek(long o,SeekOrigin k){at=k==SeekOrigin.Begin?o:k==SeekOrigin.Current?at+o:size+o;return at;}
 public override void Flush(){}public override void SetLength(long n){throw new NotSupportedException();}public override void Write(byte[] b,int o,int n){throw new NotSupportedException();}
}
public static class Pack {
 public const string Mark="PRPACK01",Folder="Paradigm Realm 0.29 (test)",Game="ParadigmRealm.exe";
 public static Part Open(FileStream f){
  if(f.Length<16)throw new InvalidDataException("This file is not complete. Please download it again.");var b=new byte[16];f.Position=f.Length-16;int n=0;while(n<16){int k=f.Read(b,n,16-n);if(k==0)break;n+=k;}
  long size=BitConverter.ToInt64(b,0);if(System.Text.Encoding.ASCII.GetString(b,8,8)!=Mark||size<=0||size>f.Length-16)throw new InvalidDataException("This file is not complete. Please download it again.");
  return new Part(f,f.Length-16-size,size);}
 static string Free(string wanted){string at=wanted;for(int n=2;Directory.Exists(at)||File.Exists(at);n++)at=wanted+" "+n;return at;}
 // Unpacks everything below "parent" and gives the game's own path. "step" is told how much is done, 0 to 1000, and may say stop.
 // A copy already there is never touched: the new one is made beside it under a free name, and only takes that name when it is whole.
 public static string Unpack(string file,string parent,Func<int,bool> step){
  string root=Path.GetFullPath(parent).TrimEnd('\\')+"\\";Directory.CreateDirectory(root);string half=Free(root+Folder+" (unpacking)"),end=null;bool whole=false;
  try{
  using(var f=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read))using(var zip=new ZipArchive(Open(f),ZipArchiveMode.Read)){
   long all=zip.Entries.Sum(e=>e.Length),done=0;/* a network folder has no drive to ask */var drive=root.StartsWith("\\\\")?null:new DriveInfo(Path.GetPathRoot(root));if(drive!=null&&drive.AvailableFreeSpace<all+50000000L)throw new IOException("There is not enough room on drive "+drive.Name+" (about "+(all/1000000+50)+" MB is needed). Please choose another folder.");
   var b=new byte[1<<17];
   foreach(var e in zip.Entries){string name=e.FullName.Replace('/','\\');if(!name.StartsWith(Folder+"\\"))throw new InvalidDataException("This file is damaged.");string to=Path.GetFullPath(half+name.Substring(Folder.Length));if(!to.StartsWith(half+"\\",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("This file is damaged.");if(e.Name=="")continue;
    Directory.CreateDirectory(Path.GetDirectoryName(to));using(var r=e.Open())using(var w=File.Create(to)){int n;while((n=r.Read(b,0,b.Length))>0){w.Write(b,0,n);done+=n;if(!step((int)(done*1000/Math.Max(1,all))))return null;}}}}
  // A virus scanner may still be reading the new files: a few tries.
  for(int n=0;;n++)try{end=Free(root+Folder);Directory.Move(half,end);break;}catch(IOException){if(n>=20)throw;Thread.Sleep(500);}catch(UnauthorizedAccessException){if(n>=20)throw;Thread.Sleep(500);}
  whole=true;return end+"\\"+Game;
  }finally{if(!whole)try{if(Directory.Exists(half))Directory.Delete(half,true);}catch(Exception){}}}
}
public sealed class UnpackForm : Form {
 readonly TextBox path;readonly Button go,pick;readonly ProgressBar bar;readonly Label say;volatile bool stop;bool busy;readonly string file;
 public UnpackForm(string file){
  this.file=file;Text=Pack.Folder;Font=new Font("Segoe UI",10);AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);ClientSize=new Size(560,250);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
  Controls.Add(new Label{Text="Paradigm Realm",Font=new Font("Georgia",20),AutoSize=true,Location=new Point(20,14)});
  Controls.Add(new Label{Text="Test version 0.29. The game will be unpacked here, in a folder of its own.\nIt needs about 600 MB.",Location=new Point(24,60),Size=new Size(512,44)});
  path=new TextBox{Text=Path.GetDirectoryName(file),Location=new Point(24,110),Size=new Size(400,26)};pick=new Button{Text="Change...",Location=new Point(434,108),Size=new Size(102,30)};
  bar=new ProgressBar{Maximum=1000,Location=new Point(24,150),Size=new Size(512,18)};say=new Label{Location=new Point(24,174),Size=new Size(512,24)};go=new Button{Text="Unpack and play",Location=new Point(376,204),Size=new Size(160,34)};
  Controls.AddRange(new Control[]{path,pick,bar,say,go});AcceptButton=go;
  pick.Click+=delegate{using(var d=new FolderBrowserDialog{SelectedPath=path.Text,Description="Where should the game's folder go?"})if(d.ShowDialog(this)==DialogResult.OK)path.Text=d.SelectedPath;};
  go.Click+=delegate{Begin();};FormClosing+=delegate{stop=true;};}
 void Tell(Action what){try{if(!stop&&IsHandleCreated)BeginInvoke(what);}catch(InvalidOperationException){}}
 void Begin(){
  if(busy)return;busy=true;go.Enabled=pick.Enabled=path.Enabled=false;say.Text="Unpacking. This takes a minute or so.";string to=path.Text;int last=-1;
  new Thread(()=>{string game=null,wrong=null;try{game=Pack.Unpack(file,to,k=>{if(k!=last){last=k;Tell(()=>bar.Value=k);}return !stop;});}catch(Exception e){wrong=e.Message;}
   if(stop)return;Tell(()=>{busy=false;if(wrong==null)try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(game){WorkingDirectory=Path.GetDirectoryName(game)});Close();return;}catch(Exception e){wrong="Unpacked, but Windows did not start the game: "+e.Message;}
    go.Enabled=pick.Enabled=path.Enabled=true;say.Text="";MessageBox.Show(this,wrong,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);});}){IsBackground=true}.Start();}
}
public static class Program {
 [STAThread] public static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new UnpackForm(Application.ExecutablePath));}
}
