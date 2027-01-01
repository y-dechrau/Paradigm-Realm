using UnityEditor;
using UnityEngine;

// Town pictures come in at their true size (owner, 17 Dec 2026: "sharpen up the resolution on the villages/towns/cities"). Unity's
// default squeezed each to the nearest powers of two (a 203 x 160 town became 256 x 128) and made half-size copies of it, so it was
// soft before it was ever drawn. The game makes its own copy for each size it is shown at (SharpArt.cs). The files are unchanged.
public class TownArtImport : AssetPostprocessor
{
    static readonly string[] Towns={"build-","sun-","north-","felt-","east-","open-","walled-","dawn-","classic-","industrial-","modern-"};
    public override uint GetVersion(){return 2;}
    void OnPreprocessTexture()
    {
        string path=assetPath.Replace('\\','/');int at=path.IndexOf("/Resources/Look/");bool town=path.EndsWith("/Visuals/village-camp.png");
        if(at>=0)foreach(string t in Towns)if(path.Substring(at+16).StartsWith(t))town=true;if(!town)return;
        var importer=(TextureImporter)assetImporter;importer.npotScale=TextureImporterNPOTScale.None;importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.wrapMode=TextureWrapMode.Clamp;
    }
}
