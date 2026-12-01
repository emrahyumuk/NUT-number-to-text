using System;
using System.Globalization;
using System.Text;

namespace Nut.TextConverters
{
    public class ChineseConverter : BaseConverter
    {
        public static readonly ChineseConverter Instance = new ChineseConverter();
        public static readonly ChineseConverter TraditionalInstance =
            new ChineseConverter(Culture.ChineseTraditional, "負", "萬", "億");

        private const string Digits = "零一二三四五六七八九";
        private const string PlaceUnits = " 十百千";
        private readonly string[] _groupUnits;

        public ChineseConverter() : this(Culture.China, "负", "万", "亿")
        {
        }

        private ChineseConverter(string cultureName, string negativeSign, string tenThousand, string hundredMillion)
        {
            CultureName = cultureName;
            NegativeSign = negativeSign;
            _groupUnits = new[] { "", tenThousand, hundredMillion };
        }

        public override string CultureName { get; }
        protected override string NegativeSign { get; }

        public override string ToText(long num, GenderGroup genderGroup = GenderGroup.None)
        {
            NumberLimitControl(num);
            if (num == 0) return "零";

            var text = new StringBuilder();
            if (num < 0)
            {
                text.Append(NegativeSign);
                num = -num;
            }

            var hasGroup = false;
            var skippedGroup = false;
            var divisor = 100000000L;
            for (var groupIndex = _groupUnits.Length - 1; groupIndex >= 0; groupIndex--, divisor /= 10000)
            {
                var group = (int)(num / divisor);
                num %= divisor;
                if (group == 0)
                {
                    skippedGroup = hasGroup;
                    continue;
                }

                if (hasGroup && (skippedGroup || group < 1000)) text.Append(Digits[0]);
                AppendGroup(text, group, omitLeadingOne: !hasGroup);
                text.Append(_groupUnits[groupIndex]);
                hasGroup = true;
                skippedGroup = false;
            }

            return text.ToString();
        }

        private static void AppendGroup(StringBuilder text, int group, bool omitLeadingOne)
        {
            var hasDigit = false;
            var skippedPlace = false;
            var divisor = 1000;
            for (var place = 3; place >= 0; place--, divisor /= 10)
            {
                var digit = group / divisor;
                group %= divisor;
                if (digit == 0)
                {
                    skippedPlace = hasDigit;
                    continue;
                }

                if (skippedPlace) text.Append(Digits[0]);
                if (!(omitLeadingOne && !hasDigit && place == 1 && digit == 1))
                    text.Append(Digits[digit]);
                if (place > 0) text.Append(PlaceUnits[place]);

                hasDigit = true;
                skippedPlace = false;
            }
        }

        public override string ToText(decimal num, string currency, Options options)
        {
            var isHongKongDollar = string.Equals(currency, Currency.HKD, StringComparison.OrdinalIgnoreCase);
            if (!isHongKongDollar &&
                !string.Equals(currency, Currency.CNY, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(currency, Currency.TWD, StringComparison.OrdinalIgnoreCase))
                return base.ToText(num, currency, options);

            NumberLimitControl(num);
            var amount = RoundCurrencyAmount(Math.Abs(num), options);
            if (options.SubUnitFormat == SubUnitFormat.Fraction)
                throw new NotSupportedException($"SubUnitFormat.Fraction is not defined for {CultureName}.");

            var yuan = (long)amount;
            var hundredths = (int)((amount - yuan) * 100);
            var tenthsUnit = isHongKongDollar ? '毫' : '角';
            var hundredthsUnit = isHongKongDollar ? '仙' : '分';
            var text = new StringBuilder();
            if (num < 0 && amount != 0) text.Append(NegativeSign);

            text.Append(options.MainUnitNotConvertedToText
                ? yuan.ToString(CultureInfo.InvariantCulture)
                : ToText(yuan));
            text.Append('元');

            if (!options.SubUnitZeroNotDisplayed || hundredths != 0)
            {
                if (options.SubUnitFormat == SubUnitFormat.Digits)
                    text.Append(hundredths.ToString("00", CultureInfo.InvariantCulture)).Append(hundredthsUnit);
                else if (hundredths == 0)
                    text.Append('整');
                else
                {
                    var tenths = hundredths / 10;
                    var remainder = hundredths % 10;
                    if (tenths > 0)
                        text.Append(Digits[tenths]).Append(tenthsUnit);
                    else if (yuan > 0)
                        text.Append(Digits[0]);
                    if (remainder > 0) text.Append(Digits[remainder]).Append(hundredthsUnit);
                }
            }

            return text.ToString();
        }
    }
}
