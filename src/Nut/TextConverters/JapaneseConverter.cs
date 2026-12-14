using System;
using System.Globalization;
using System.Text;

namespace Nut.TextConverters
{
    public sealed class JapaneseConverter : BaseConverter
    {
        public static readonly JapaneseConverter Instance = new JapaneseConverter();

        private const string Digits = "〇一二三四五六七八九";
        private const string FinancialDigits = "零壱弐参四五六七八九";
        private const string PlaceUnits = " 十百千";
        private const string FinancialPlaceUnits = " 拾百千";
        private static readonly string[] GroupUnits = { "", "万", "億" };

        public override string CultureName => Culture.Japanese;
        protected override string NegativeSign => "マイナス";

        public override string ToText(long num, GenderGroup genderGroup = GenderGroup.None)
        {
            NumberLimitControl(num);
            return FormatNumber(num, financial: false);
        }

        private string FormatNumber(long num, bool financial)
        {
            var digits = financial ? FinancialDigits : Digits;
            var placeUnits = financial ? FinancialPlaceUnits : PlaceUnits;
            if (num == 0) return digits[0].ToString();

            var text = new StringBuilder();
            if (num < 0) text.Append(NegativeSign);
            num = Math.Abs(num);

            var divisor = 100000000L;
            for (var groupIndex = GroupUnits.Length - 1; groupIndex >= 0; groupIndex--, divisor /= 10000)
            {
                var group = (int)(num / divisor);
                num %= divisor;
                if (group == 0) continue;

                var placeDivisor = 1000;
                for (var place = 3; place >= 0; place--, placeDivisor /= 10)
                {
                    var digit = group / placeDivisor;
                    group %= placeDivisor;
                    if (digit == 0) continue;

                    if (financial || digit != 1 || place == 0 || (place == 3 && groupIndex > 0))
                        text.Append(digits[digit]);
                    if (place > 0) text.Append(placeUnits[place]);
                }

                text.Append(financial && groupIndex == 1 ? "萬" : GroupUnits[groupIndex]);
            }

            return text.ToString();
        }

        public override string ToText(decimal num, string currency, Options options)
        {
            if (!string.Equals(currency, Currency.JPY, StringComparison.OrdinalIgnoreCase))
                return base.ToText(num, currency, options);

            NumberLimitControl(num);
            if (options.SubUnitFormat == SubUnitFormat.Fraction)
                throw new NotSupportedException($"SubUnitFormat.Fraction is not defined for {CultureName}.");

            var amount = Math.Truncate(num);
            if (!options.SubUnitTruncated && amount != num)
                throw new ArgumentException("JPY amounts must be whole yen. Enable SubUnitTruncated to discard the fractional part.", nameof(num));

            var yen = (long)amount;
            var magnitude = Math.Abs(yen);
            var text = options.MainUnitNotConvertedToText
                ? magnitude.ToString(CultureInfo.InvariantCulture)
                : FormatNumber(magnitude, financial: true);
            return (yen < 0 ? NegativeSign : "") + "金" + text + "円";
        }
    }
}
