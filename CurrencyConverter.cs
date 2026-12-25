using System;
using System.Globalization;
using System.Reflection;

namespace SptCurrencyConverter
{
    internal static class CurrencyConverter
    {
        public static bool TryGetRubBracket(int amount, string currencyId, out string bracket)
        {
            bracket = null;

            if (Plugin.Enabled == null || !Plugin.Enabled.Value || amount <= 0)
                return false;

            if (currencyId != TraderRates.DollarId && currencyId != TraderRates.EuroId)
                return false;

            var rate = GetRate(currencyId == TraderRates.EuroId);
            if (rate <= 0)
                return false;

            var rub = Math.Round(amount * (decimal)rate, 0, MidpointRounding.AwayFromZero);
            bracket = "\u20BD" + rub.ToString("N0", CultureInfo.InvariantCulture);
            return true;
        }

        private static float GetRate(bool euro)
        {
            if (Plugin.ConversionSource.Value == RateSource.LiveTraderRates)
            {
                var live = euro ? TraderRates.GetEur() : TraderRates.GetUsd();
                if (live > 0)
                    return live;
            }

            return euro ? Plugin.FallbackEur.Value : Plugin.FallbackUsd.Value;
        }

        // IL2CPP wraps fields as properties and nullables as objects with HasValue/Value.
        // These helpers accept either shape.
        public static object Unwrap(object value)
        {
            if (value != null && Member(value, "HasValue") is bool hasValue)
                return hasValue ? Member(value, "Value") : null;

            return value;
        }

        public static string IdText(object id) => Unwrap(id)?.ToString();

        public static object Member(object target, string name)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var type = target.GetType();
            var property = type.GetProperty(name, flags);
            if (property != null)
                return property.GetValue(target);

            return type.GetField(name, flags)?.GetValue(target);
        }
    }
}
