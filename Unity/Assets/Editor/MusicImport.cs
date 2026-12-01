using UnityEditor;
using UnityEngine;

namespace ParadigmRealm {
// Import settings for music in Resources/Audio (owner's theme, 1 Dec 2026): streamed from disk and Vorbis-compressed in builds,
// so a 48 MB recording neither stalls the start nor bloats the build. The source file itself is kept unchanged.
public class MusicImport : AssetPostprocessor {
 void OnPreprocessAudio(){
  if(!assetPath.Replace('\\','/').Contains("/Resources/Audio/"))return;
  var a=(AudioImporter)assetImporter;
  var s=a.defaultSampleSettings;s.loadType=AudioClipLoadType.Streaming;s.compressionFormat=AudioCompressionFormat.Vorbis;s.quality=.7f;s.preloadAudioData=false;
  a.defaultSampleSettings=s;a.forceToMono=false;a.loadInBackground=true;
 }
}
}
