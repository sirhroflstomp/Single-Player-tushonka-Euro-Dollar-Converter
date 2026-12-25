using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SPTushonka.Common.Http;

namespace SptCurrencyConverter
{
    // Asks the SPT server what Peacekeeper charges for a dollar and Skier for a euro.
    internal static class TraderRates
    {
        public const string DollarId = "5696686a4bdc2da3298b456a";
        public const string EuroId = "569668774bdc2da2298b4568";
        private const string RoubleId = "5449016a4bdc2d6f028b456f";
        private const string PeacekeeperId = "5935c25fb3acc3127c3d8cd9";
        private const string SkierId = "58330581ace78e27b8b10cee";

        private static readonly Source Usd = new Source("Peacekeeper", PeacekeeperId, DollarId);
        private static readonly Source Eur = new Source("Skier", SkierId, EuroId);

        public static float GetUsd() => Usd.Get();
        public static float GetEur() => Eur.Get();

        private sealed class Source
        {
            private static readonly TimeSpan RefreshAfter = TimeSpan.FromMinutes(5);
            private static readonly TimeSpan RetryAfter = TimeSpan.FromSeconds(30);

            private readonly string _trader;
            private readonly string _url;
            private readonly string _currencyId;
            private float _rate;
            private DateTime _nextFetch = DateTime.MinValue;
            private int _fetching;

            public Source(string trader, string traderId, string currencyId)
            {
                _trader = trader;
                _url = "/client/trading/api/getTraderAssort/" + traderId;
                _currencyId = currencyId;
            }

            // 0 means "no rate yet". The first lookup waits for the server, later ones refresh in the background.
            public float Get()
            {
                if (DateTime.UtcNow >= _nextFetch && Interlocked.CompareExchange(ref _fetching, 1, 0) == 0)
                {
                    if (_rate > 0)
                        Task.Run(Fetch);
                    else
                        Fetch();
                }

                return _rate;
            }

            private void Fetch()
            {
                var wait = RetryAfter;
                try
                {
                    var rate = Parse(RequestHandler.GetJson(_url), _currencyId);
                    if (rate > 0)
                    {
                        if (rate != _rate)
                            Plugin.Logger.LogInfo($"{_trader} rate: {rate} RUB");

                        _rate = rate;
                        wait = RefreshAfter;
                    }
                    else
                    {
                        Plugin.Logger.LogWarning($"{_trader} has no rouble price for this currency.");
                    }
                }
                catch (Exception e)
                {
                    Plugin.Logger.LogWarning($"Could not read {_trader}'s prices: {e.Message}");
                }
                finally
                {
                    _nextFetch = DateTime.UtcNow + wait;
                    Interlocked.Exchange(ref _fetching, 0);
                }
            }
        }

        // Response: { data: { items: [{_id,_tpl}], barter_scheme: { itemId: [[{count,_tpl}]] } } }
        internal static float Parse(string json, string currencyId)
        {
            using var doc = JsonDocument.Parse(json);
            var data = doc.RootElement.GetProperty("data");
            var schemes = data.GetProperty("barter_scheme");

            foreach (var item in data.GetProperty("items").EnumerateArray())
            {
                if (item.GetProperty("_tpl").GetString() != currencyId)
                    continue;

                if (!schemes.TryGetProperty(item.GetProperty("_id").GetString(), out var options))
                    continue;

                foreach (var option in options.EnumerateArray())
                {
                    // Only a straight rouble purchase counts, not a barter.
                    if (option.GetArrayLength() == 1 && option[0].GetProperty("_tpl").GetString() == RoubleId)
                        return (float)option[0].GetProperty("count").GetDouble();
                }
            }

            return 0f;
        }
    }
}
