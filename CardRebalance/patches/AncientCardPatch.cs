using System.Collections.ObjectModel;
using System.Reflection.Emit;
using HarmonyLib;
using CardRebalance.Config;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using System.Runtime.InteropServices;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using BaseLib.Utils.Patching;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace CardRebalance.Patches;

/// <summary>
///     Ver.1
/// </summary>
internal static class AncientCardPatch
{
    // BRIGHTEST FLAME - Increase Max HP loss to make the downside feel more real
    [HarmonyPatch]
    internal static class AncientCardPatch_BrightestFlame_CanonicalVars
    {
        [HarmonyPatch(typeof(BrightestFlame), "CanonicalVars", MethodType.Getter)]
        internal static bool Prefix(BrightestFlame __instance, ref IEnumerable<DynamicVar> __result)
        {
            if (!CardRebalanceConfig.BrightestFlameEnabled) { return true; }

            __result = new List<DynamicVar>
            {
                new MaxHpVar(CardRebalanceConfig.BrightestFlameMaxHp),
                new EnergyVar(2),
                new CardsVar(2)
            };
            return false;
        }
    }

    // FORBIDDEN GRIMOIRE - Change energy cost
    [HarmonyPatch]
    internal static class AncientCardPatch_CardModel_CanonicalEnergyCost
    {
        [HarmonyPatch(typeof(CardModel), "CanonicalEnergyCost", MethodType.Getter)]
        internal static bool Prefix(CardModel __instance, ref int __result)
        {
            if (!CardRebalanceConfig.GrimoireEnabled) { return true; }
            if (__instance is not ForbiddenGrimoire) { return true; }

            __result = CardRebalanceConfig.GrimoireEnergy;
            return false;
        }
    }
}