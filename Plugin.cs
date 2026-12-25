using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SptCurrencyConverter.Patches;
using SPTushonka.Reflection.Patching;

namespace SptCurrencyConverter
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        internal static ManualLogSource Logger;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<RateSource> ConversionSource;
        internal static ConfigEntry<float> FallbackUsd;
        internal static ConfigEntry<float> FallbackEur;

        public override void Load()
        {
            Logger = Log;

            Enabled = Config.Bind("General", "Enabled", true, "Show RUB equivalents next to USD/EUR prices.");

            ConversionSource = Config.Bind("Rates", "Source", RateSource.LiveTraderRates,
                "LiveTraderRates uses what Peacekeeper charges for USD and Skier charges for EUR. ManualFallback uses the fixed rates below.");
            FallbackUsd = Config.Bind("Rates", "FallbackRubPerUsd", 136f, "Used if Peacekeeper's price can't be read.");
            FallbackEur = Config.Bind("Rates", "FallbackRubPerEur", 158f, "Used if Skier's price can't be read.");

            // Turn one off (and restart) if it causes trouble after a game update.
            var trading = Config.Bind("Patches", "TraderGrid", true, "RUB line in trader screens. Needs a restart.");
            var flea = Config.Bind("Patches", "FleaMarket", true, "RUB value on flea offers. Needs a restart.");
            var stacks = Config.Bind("Patches", "CashStacks", true, "RUB value on cash stacks. Needs a restart.");

            if (trading.Value) TryEnable(new TradingPricePatch());
            if (flea.Value) TryEnable(new OfferItemPricePatch());
            if (stacks.Value) TryEnable(new MoneyStackValuePatch());

            Logger.LogInfo($"{PluginInfo.NAME} v{PluginInfo.VERSION} loaded.");
        }

        private static void TryEnable(ModulePatch patch)
        {
            try
            {
                patch.Enable();
            }
            catch (Exception e)
            {
                Logger.LogError($"Failed to enable {patch.GetType().Name}: {e}");
            }
        }
    }

    internal enum RateSource
    {
        LiveTraderRates,
        ManualFallback
    }

    internal static class PluginInfo
    {
        public const string GUID = "com.sirhroflstomp.eurodollarcurrencyconverter";
        public const string NAME = "sirhroflstomp-EuroDollarCurrencyConverter";
        public const string VERSION = "2.0.0";
    }
}
