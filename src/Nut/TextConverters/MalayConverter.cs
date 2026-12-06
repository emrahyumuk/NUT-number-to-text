using Nut.Models;

namespace Nut.TextConverters
{
    public sealed class MalayConverter : BaseConverter
    {
        public static readonly MalayConverter Instance = new MalayConverter();

        private static readonly string[] SmallNumbers =
        {
            "kosong", "satu", "dua", "tiga", "empat", "lima",
            "enam", "tujuh", "lapan", "sembilan", "sepuluh", "sebelas"
        };

        private static readonly CurrencyModel Ringgit = new CurrencyModel
        {
            Currency = Currency.MYR,
            Names = new[] { "ringgit", "ringgit" },
            SubUnitCurrency = new BaseCurrencyModel { Names = new[] { "sen", "sen" } }
        };

        public override string CultureName => Culture.Malay;
        protected override string NegativeSign => "negatif";

        public override string ToText(long num, GenderGroup genderGroup = GenderGroup.None)
        {
            NumberLimitControl(num);
            return num < 0 ? NegativeSign + " " + FormatNumber(-num) : FormatNumber(num);
        }

        private static string FormatNumber(long number)
        {
            if (number < SmallNumbers.Length) return SmallNumbers[number];
            if (number < 20) return SmallNumbers[number - 10] + " belas";
            if (number < 100) return FormatScale(number, 10, "puluh");
            if (number < 1000) return FormatScale(number, 100, "ratus", "seratus");
            if (number < 1000000) return FormatScale(number, 1000, "ribu", "seribu");
            if (number < 1000000000) return FormatScale(number, 1000000, "juta", "sejuta");
            return FormatScale(number, 1000000000, "bilion");
        }

        private static string FormatScale(long number, long scale, string unit, string oneUnit = null)
        {
            var count = number / scale;
            var remainder = number % scale;
            var text = count == 1 && oneUnit != null ? oneUnit : FormatNumber(count) + " " + unit;
            return remainder == 0 ? text : text + " " + FormatNumber(remainder);
        }

        protected override CurrencyModel GetCurrencyModel(string currency)
        {
            return currency == Currency.MYR ? Ringgit : null;
        }

        protected override string GetUnitSeparator(CurrencyModel currency)
        {
            return " dan ";
        }
    }
}
