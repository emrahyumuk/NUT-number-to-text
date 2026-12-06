using System;
using System.Globalization;
using System.Text;

namespace Nut.TextConverters
{
    public sealed class JapaneseConverter : BaseConverter
    {
        public static readonly JapaneseConverter Instance = new JapaneseConverter();

        private const string Digits = "〇一二三四五六七八九";
        private const string PlaceUnits = " 十百千";
        private static readonly string[] GroupUnits = { "", "万", "億" };

        public override string CultureName => Culture.Japanese;
        protected override string NegativeSign => "マイナス";

        public override string ToText(long num, GenderGroup genderGroup = GenderGroup.None)
        {
            NumberLimitControl(num);
            if (num == 0) return Digits[0].ToString();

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

                    if (digit != 1 || place == 0) text.Append(Digits[digit]);
                    if (place > 0) text.Append(PlaceUnits[place]);
                }

                text.Append(GroupUnits[groupIndex]);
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

            var amount = options.SubUnitTruncated
                ? Math.Truncate(num)
                : Math.Round(num, 0, MidpointRounding.AwayFromZero);
            NumberLimitControl(amount);

            var yen = (long)amount;
            var text = options.MainUnitNotConvertedToText
                ? (yen < 0 ? NegativeSign : "") + Math.Abs(yen).ToString(CultureInfo.InvariantCulture)
                : ToText(yen);
            return text + "円";
        }
    }
}
