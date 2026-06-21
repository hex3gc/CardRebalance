using BaseLib.Config;

namespace CardRebalance.Config
{
    [HoverTipsByDefault]
    internal class CardRebalanceConfig : SimpleModConfig
    {
        // CARDS - IRONCLAD
        [ConfigSection("IroncladCardsSection")]
            public static bool SwordBoomerangEnabled { get; set; } = true;
            public static bool SwordBoomerangRemove { get; set; } = false;
            [ConfigSlider(1, 24, 1)]
            public static int SwordBoomerangDamage { get; set; } = 3;
            [ConfigSlider(1, 24, 1)]
            public static int SwordBoomerangRepeats { get; set; } = 4;
            [ConfigSlider(1, 24, 1)]
            public static int SwordBoomerangRepeatsUpgrade { get; set; } = 1;

        // CARDS - NECROBINDER
        [ConfigSection("NecrobinderCardsSection")]
            public static bool SoulStormEnabled { get; set; } = true;
            [ConfigSlider(1, 24, 1)]
            public static int SoulStormDamage { get; set; } = 8;
            [ConfigSlider(1, 24, 1)]
            public static int SoulStormDamageSoul { get; set; } = 4;
            [ConfigSlider(1, 24, 1)]
            public static int SoulStormDamageSoulUpgrade { get; set; } = 2;

        // CARDS - DEFECT
        [ConfigSection("DefectCardsSection")]
            public static bool HyperbeamEnabled { get; set; } = true;
            public static bool HyperbeamVoids { get; set; } = true;
            [ConfigSlider(1, 9, 1)]
            public static int HyperbeamVoidAmount { get; set; } = 3;
            public static bool VoltaicEnabled { get; set; } = true;
            [ConfigSlider(1, 3, 1)]
            public static int VoltaicEnergy { get; set; } = 2;

        // CARDS - ANCIENT
        [ConfigSection("AncientCardsSection")]
            public static bool BrightestFlameEnabled { get; set; } = true;
            [ConfigSlider(1, 5, 1, Format = "{0} Max HP")]
            public static int BrightestFlameMaxHp { get; set; } = 2;
            public static bool GrimoireEnabled { get; set; } = true;
            [ConfigSlider(0, 5, 1)]
            public static int GrimoireEnergy { get; set; } = 3;
    }
}
