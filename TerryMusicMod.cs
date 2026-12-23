using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using static Terraria.Main;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace knishfargomusic
{
	public class knishfargomusic : Mod
	{
		internal static knishfargomusic Instance;
		public override void Load()
		{
			Instance = this;
		}
		public override void Unload()
		{
			Instance = null;
		}

		public Dictionary<int, Tuple<string, string>> moddedMusicDict = new Dictionary<int, Tuple<string, string>>();
        private bool isFullyLoaded = false;

        public bool overrideFtw => MusicConfig.Instance.MutantFtwTheme;

        void TryMapMusic(int musicId, string newMusicIdPath, string newMusicName)
        {
            if (musicId == 0)
                return;
            moddedMusicDict.Add(musicId, new Tuple<string, string>(newMusicIdPath, newMusicName));
        }

        // literally the worst bit of code ever written for a tmod
        public void overrideMutantTheme_GodIWantToDie()
        {
            if (!isFullyLoaded) return;

            if (!overrideFtw && ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod))
            {
                moddedMusicDict[MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Storia")] = new Tuple<string, string>(
                    "TheChaplain2",
                    "Limbus Company OST - The Chaplain Phase 2"
                );
                moddedMusicDict[MusicLoader.GetMusicSlot(musicMod, "Assets/Music/StoriaShort")] = new Tuple<string, string>(
                    "TheChaplain2",
                    "Limbus Company OST - The Chaplain Phase 2"
                );
                moddedMusicDict[MusicLoader.GetMusicSlot(musicMod, "Assets/Music/rePrologue")] = new Tuple<string, string>(
                    "TheChaplain1",
                    "Limbus Company OST - The Chaplain Phase 1"
                );
            }
            else if (overrideFtw && ModLoader.TryGetMod("FargowiltasMusic", out Mod musicModA))
            {
                moddedMusicDict[MusicLoader.GetMusicSlot(musicModA, "Assets/Music/Storia")] = new Tuple<string, string>(
                    "LostRequiem",
                    "Ludicin - Lost Requiem"
                );
                moddedMusicDict[MusicLoader.GetMusicSlot(musicModA, "Assets/Music/StoriaShort")] = new Tuple<string, string>(
                    "LostRequiem",
                    "Ludicin - Lost Requiem"
                );
                moddedMusicDict[MusicLoader.GetMusicSlot(musicModA, "Assets/Music/rePrologue")] = new Tuple<string, string>(
                    "LostRequiem",
                    "Ludicin - Lost Requiem"
                );
            }
        }

        public override void PostSetupContent()
        {
            if (MusicConfig.Instance.OverrideModdedMusicBoxes && ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod))
            {
                isFullyLoaded = true;
                overrideMutantTheme_GodIWantToDie();

                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Baron"),
                    "AtoBossTheme",
                    "Arknights OST - Ato Boss Theme"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Baron2"),
                    "AtoBossTheme",
                    "Arknights OST - Ato Boss Theme"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Champions"),
                    "YuzurihaTheme",
                    "UNI2 OST - Aruku Sugata Ha Yuri No Hana (Yuzuriha Theme)"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Laevateinn_P1"),
                    "Buffet1",
                    "Limbus Company OST - Buffet Phase 1"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Laevateinn_P2"),
                    "Buffet23",
                    "Limbus Company OST - Buffet Phase 2 + 3"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Lifelight"),
                    "EltnumTheme",
                    "UNI2 OST - Blood Drain -Again- (Eltnum Theme)"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/PlatinumStar"),
                    "Kaguya",
                    "BlackY - Kaguya"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/SteelRed"),
                    "TheChaplain1",
                    "Limbus Company OST - The Chaplain Phase 1"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Strawberry_Sparkly_Sunrise"),
                    "CutieMewMewMagic",
                    "DELTARUNE - Cutie Mew Mew Magic"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/TrojanSquirrel"),
                    "Shinobi",
                    "BlackY - Shinobi"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/WillChampion"),
                    "YuzurihaTheme",
                    "UNI2 OST - Aruku Sugata Ha Yuri No Hana (Yuzuriha Theme)"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/CursedCoffin"),
                    "Labyrinthox",
                    "Paradigm: Reboot - LABYRINTHOX"
                );
                // stubs
                // TODO: find where they are used in the Mod
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Gigachad"),
                    "Labyrinthox",
                    "stub"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Stigma"),
                    "Labyrinthox",
                    "stub"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Nein"),
                    "Labyrinthox",
                    "stub"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/LexusCyanixs"),
                    "Labyrinthox",
                    "stub"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/TomMorello"),
                    "Labyrinthox",
                    "stub"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/SquirrelWorkshop"),
                    "Labyrinthox",
                    "stub"
                );
                /*TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Storia"),
                    "LostRequiem",
                    "Ludicin - Lost Requiem"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/StoriaShort"),
                    "LostRequiem",
                    "Ludicin - Lost Requiem"
                );
                TryMapMusic(
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/rePrologue"),
                    "LostRequiem",
                    "Ludicin - Lost Requiem"
                );*/
            }
        }
	}
}
