using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SptCurrencyConverter.Patches
{
    // both go through OfferItemPrice.Show.
    public class OfferItemPricePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(OfferItemPrice), nameof(OfferItemPrice.Show));
        }

        [PatchPostfix]
        public static void Postfix(OfferItemPrice __instance, Offer offer)
        {
            if (offer == null || offer.NotAvailable || !offer.OnlyMoney)
                return;

            if (offer.Requirements == null || offer.Requirements.Length == 0)
                return;

            var req = offer.Requirements[0];
            var currencyId = CurrencyConverter.IdText(req.TemplateId);
            if (!CurrencyConverter.TryGetRubBracket(req.IntCount, currencyId, out var bracket))
                return;

            var label = __instance._priceLabel;
            if (label == null || !label.gameObject.activeSelf)
                return;

            var euro = currencyId == TraderRates.EuroId;
            var symbol = euro ? "\u20AC" : "$";
            var hex = euro ? "6FA8FFFF" : "7BD97BFF";

            label.text = $"{label.text}<color=#{hex}>{symbol}</color> ({bracket})";

            var icon = __instance._priceIcon;
            if (icon != null)
                icon.gameObject.SetActive(false);
        }
    }
}
