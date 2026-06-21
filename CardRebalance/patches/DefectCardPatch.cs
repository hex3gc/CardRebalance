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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;

namespace CardRebalance.Patches;

/// <summary>
///     Ver.1
/// </summary>
internal static class DefectCardPatch
{
    // HYPERBEAM - Change the downside to add voids instead of reducing focus
    [HarmonyPatch]
    internal static class DefectCardPatch_Hyperbeam_CanonicalVars
    {
        [HarmonyPatch(typeof(Hyperbeam), "CanonicalVars", MethodType.Getter)]
        internal static bool Prefix(Hyperbeam __instance, ref IEnumerable<DynamicVar> __result)
        {
            if (!CardRebalanceConfig.HyperbeamEnabled) { return true; }

            __result = new List<DynamicVar>
            {
                new DamageVar(28m, ValueProp.Move),
                new PowerVar<FocusPower>(CardRebalanceConfig.HyperbeamVoidAmount)
            };
            return false;
        }
    }
    [HarmonyPatch]
    internal static class DefectCardPatch_Hyperbeam_ExtraHoverTips
    {
        [HarmonyPatch(typeof(Hyperbeam), "ExtraHoverTips", MethodType.Getter)]
        internal static bool Prefix(Hyperbeam __instance, ref IEnumerable<IHoverTip> __result)
        {
            if (!CardRebalanceConfig.HyperbeamEnabled) { return true; }
            if (!CardRebalanceConfig.HyperbeamVoids) { return true; }

            __result = new List<IHoverTip>();
            return false;
        }
    }
    [HarmonyPatch]
    internal static class DefectCardPatch_Hyperbeam_OnPlay
    {
        [HarmonyPatch(typeof(Hyperbeam), "OnPlay")]
        internal static bool Prefix(Hyperbeam __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            __result = OnPlay(__instance, choiceContext, cardPlay);
            return false;
        }
        public static async Task OnPlay(Hyperbeam __instance, PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await DamageCmd.Attack(__instance.DynamicVars.Damage.BaseValue).FromCard(__instance).TargetingAllOpponents(__instance.CombatState)
                .WithAttackerAnim("Cast", 0.5f)
                .BeforeDamage(async delegate
                {
                    List<Creature> enemies = __instance.CombatState.Enemies.Where((Creature e) => e.IsAlive).ToList();
                    NHyperbeamVfx nHyperbeamVfx = NHyperbeamVfx.Create(__instance.Owner.Creature, enemies.Last());
                    if (nHyperbeamVfx != null)
                    {
                        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nHyperbeamVfx);
                        await Cmd.Wait(0.5f);
                    }
                    foreach (Creature item in enemies)
                    {
                        NHyperbeamImpactVfx nHyperbeamImpactVfx = NHyperbeamImpactVfx.Create(__instance.Owner.Creature, item);
                        if (nHyperbeamImpactVfx != null)
                        {
                            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nHyperbeamImpactVfx);
                        }
                    }
                })
                .Execute(choiceContext);
            await CardPileCmd.AddToCombatAndPreview<MegaCrit.Sts2.Core.Models.Cards.Void>(new List<Creature> { __instance.Owner.Creature }, PileType.Discard, (int)__instance.DynamicVars["FocusPower"].BaseValue, __instance.Owner, CardPilePosition.Random);
        }
    }

    // VOLATIC - Revert the energy change because the hype is over
    [HarmonyPatch]
    internal static class DefectCardPatch_CardModel_CanonicalEnergyCost
    {
        [HarmonyPatch(typeof(CardModel), "CanonicalEnergyCost", MethodType.Getter)]
        internal static bool Prefix(CardModel __instance, ref int __result)
        {
            if (!CardRebalanceConfig.VoltaicEnabled) { return true; }
            if (__instance is not Voltaic) { return true; }

            __result = CardRebalanceConfig.VoltaicEnergy;
            return false;
        }
    }
}