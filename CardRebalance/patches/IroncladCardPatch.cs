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
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace CardRebalance.Patches;

/// <summary>
///     Ver.1
/// </summary>
internal static class IroncladCardPatch
{
    // SWORD BOOMERANG - Remove it from the card pool, or optionally buff its repeats to 4(5)
    [HarmonyPatch]
    internal static class IroncladCardPatch_IroncladCardPool_GenerateAllRelics
    {
        [HarmonyPatch(typeof(IroncladCardPool), "GenerateAllCards")]
        internal static IEnumerable<CardModel> Postfix(IEnumerable<CardModel> __result)
        {
            if (!CardRebalanceConfig.SwordBoomerangEnabled) { return __result; }
            if (!CardRebalanceConfig.SwordBoomerangRemove) { return __result; }

            return __result.Where(r => r != ModelDb.Card<SwordBoomerang>());
        }
    }
    [HarmonyPatch]
    internal static class IroncladCardPatch_SwordBoomerang_CanonicalVars
    {
        [HarmonyPatch(typeof(SwordBoomerang), "CanonicalVars", MethodType.Getter)]
        internal static bool Prefix(SwordBoomerang __instance, ref IEnumerable<DynamicVar> __result)
        {
            if (!CardRebalanceConfig.SwordBoomerangEnabled) { return true; }

            __result = new List<DynamicVar>
            {
                new DamageVar(CardRebalanceConfig.SwordBoomerangDamage, ValueProp.Move),
                new RepeatVar(CardRebalanceConfig.SwordBoomerangRepeats)
            };
            return false;
        }
    }
    [HarmonyPatch]
    internal static class IroncladCardPatch_SwordBoomerang_OnUpgrade
    {
        [HarmonyPatch(typeof(SwordBoomerang), "OnUpgrade")]
        internal static bool Prefix(SwordBoomerang __instance)
        {
            if (!CardRebalanceConfig.SwordBoomerangEnabled) { return true; }

            __instance.DynamicVars.Repeat.UpgradeValueBy(CardRebalanceConfig.SwordBoomerangRepeatsUpgrade);
            return false;
        }
    }
}