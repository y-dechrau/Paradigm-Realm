using System;
using System.Linq;
using UnityEngine;

namespace ParadigmRealm
{
    // Owner request 1 Dec 2026: the owner's theme "Paradigm Reborn" (Resources/Audio/paradigm-reborn) plays on the opening screen
    // and every screen after it until the game opens on the world map: main menu, New Game pages, saved games. It loops, fades in,
    // and fades out over two seconds once the map shows; going back to the main menu brings it in again. Settings > Menu music
    // turns it off (kept in PlayerPrefs). Development runs (-...Shot, -...Probe) stay silent. The clip streams from disk, so the
    // 4.6-minute track costs no load time (import settings in Editor/MusicImport.cs).
    public partial class RealmGame
    {
        AudioSource menuMusic; bool menuMusicTried; static bool? menuMusicPref;
        static readonly bool musicSilent=Environment.GetCommandLineArgs().Any(a=>a.EndsWith("Shot")||a.EndsWith("Probe")||a=="-spriteCompare"||a=="-resourceGallery"||a=="-batchmode");
        const float MenuMusicVolume=.7f,MenuMusicFade=2f;

        bool MenuMusicOn{get{if(!menuMusicPref.HasValue){try{menuMusicPref=PlayerPrefs.GetInt("RealmMenuMusic",1)!=0;}catch{menuMusicPref=true;}}return menuMusicPref.Value;}
            set{if(menuMusicPref==value)return;menuMusicPref=value;try{PlayerPrefs.SetInt("RealmMenuMusic",value?1:0);PlayerPrefs.Save();}catch{}}}

        // True while one of the screens before the world map is showing.
        bool OnMenuScreens=>mainMenu||nameSetup||loadScreen||world==null;

        void MenuMusicStep()
        {
            if(musicSilent)return;
            bool want=MenuMusicOn&&OnMenuScreens;
            if(menuMusic==null){if(!want||menuMusicTried)return;menuMusicTried=true;
                var clip=Resources.Load<AudioClip>("Audio/paradigm-reborn");if(clip==null)return;
                if(FindAnyObjectByType<AudioListener>()==null)gameObject.AddComponent<AudioListener>();
                menuMusic=gameObject.AddComponent<AudioSource>();menuMusic.clip=clip;menuMusic.loop=true;menuMusic.playOnAwake=false;menuMusic.spatialBlend=0;menuMusic.volume=0;}
            float step=Time.unscaledDeltaTime*MenuMusicVolume/MenuMusicFade;
            if(want){if(!menuMusic.isPlaying){menuMusic.volume=0;menuMusic.Play();}menuMusic.volume=Mathf.Min(MenuMusicVolume,menuMusic.volume+step);}
            else if(menuMusic.isPlaying){menuMusic.volume=Mathf.Max(0,menuMusic.volume-step);if(menuMusic.volume<=0)menuMusic.Stop();}
        }
    }
}
