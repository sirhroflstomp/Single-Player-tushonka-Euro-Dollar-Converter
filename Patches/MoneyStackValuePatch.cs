using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;

namespace SptCurrencyConverter.Patches
{
    public class MoneyStackValuePatch : ModulePatch
    {
        private const string LineSize = "70%";

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GridItemView), nameof(GridItemView.SetCountValue));
        }

        [PatchPostfix]
        public static void Postfix(GridItemView __instance)
        {
            // A plain "is Money" check doesn't work across the IL2CPP boundary.
            var money = __instance.Item?.TryCast<Money>();
            if (money == null)
                return;

            var label = __instance.ItemValue;
            if (label == null)
                return;

            if (!CurrencyConverter.TryGetRubBracket(money.StackObjectsCount, CurrencyConverter.IdText(money.TemplateId), out var bracket))
                return;

            __instance.UpdateItemValue($"{__instance.CurrentItemValue}\n<size={LineSize}><color=#FFFFFFFF>({bracket})</color></size>");

            label.overflowMode = TextOverflowModes.Overflow;
            var rect = label.rectTransform;
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, label.fontSize * 2.1f + 6f);
        }
    }
}
