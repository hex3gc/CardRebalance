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

namespace CardRebalance.Patches;

/// <summary>
///     Ver.1
/// </summary>
internal static class NecrobinderCardPatch
{
    // SOUL STORM - Make the damage scale better
    [HarmonyPatch]
    internal static class NecrobinderCardPatch_SoulStorm_CanonicalVars
    {
        [HarmonyPatch(typeof(SoulStorm), "CanonicalVars", MethodType.Getter)]
        internal static bool Prefix(SoulStorm __instance, ref IEnumerable<DynamicVar> __result)
        {
            if (!CardRebalanceConfig.SoulStormEnabled) { return true; }

            __result = new List<DynamicVar>
            {
                new CalculationBaseVar(CardRebalanceConfig.SoulStormDamage),
                new ExtraDamageVar(CardRebalanceConfig.SoulStormDamageSoul),
                new CalculatedDamageVar(ValueProp.Move).WithMultiplier((CardModel card, Creature? _) => card.Owner.PlayerCombatState?.ExhaustPile.Cards.Count((CardModel c) => c is Soul) ?? 0)
            };
            return false;
        }
    }
    [HarmonyPatch]
    internal static class NecrobinderCardPatch_SoulStorm_OnUpgrade
    {
        [HarmonyPatch(typeof(SoulStorm), "OnUpgrade")]
        internal static bool Prefix(SoulStorm __instance)
        {
            if (!CardRebalanceConfig.SoulStormEnabled) { return true; }
            
            __instance.DynamicVars.ExtraDamage.UpgradeValueBy(CardRebalanceConfig.SoulStormDamageSoulUpgrade);
            return false;
        }
    }
}