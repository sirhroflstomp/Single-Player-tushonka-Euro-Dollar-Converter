using System.Reflection;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;

namespace SptCurrencyConverter.Patches
{
    // adds ruble line under traderss
    public class TradingPricePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TradingItemView), nameof(TradingItemView.SetPrice));
        }

        [PatchPostfix]
        public static void Postfix(TradingItemView __instance, object price)
        {
            var label = __instance._price;
            if (label == null)
                return;

            Reset(label);

            var value = CurrencyConverter.Unwrap(price);
            if (value == null)
                return;

            var amount = System.Convert.ToInt32(CurrencyConverter.Member(value, "Amount"));
            var currencyId = CurrencyConverter.IdText(CurrencyConverter.Member(value, "CurrencyId"));
            if (!CurrencyConverter.TryGetRubBracket(amount, currencyId, out var bracket))
                return;

            label.text = $"{label.text}\n<size=80%><color=#FFFFFFFF>({bracket})</color></size>";
            label.overflowMode = TextOverflowModes.Overflow;

            var rect = label.rectTransform;
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, label.fontSize * 2.1f + 8f);
        }

        private static void Reset(TextMeshProUGUI label)
        {
            label.overflowMode = TextOverflowModes.Truncate;
            var rect = label.rectTransform;
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, label.fontSize + 6f);
        }
    }
}
