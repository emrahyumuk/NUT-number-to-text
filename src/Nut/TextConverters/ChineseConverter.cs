using System;
using System.Globalization;
using System.Text;

namespace Nut.TextConverters
{
    public class ChineseConverter : BaseConverter
    {
        public static readonly ChineseConverter Instance = new ChineseConverter();
        public static readonly ChineseConverter TraditionalInstance =
            new ChineseConverter(Culture.ChineseTraditional, "負", "萬", "億", "零壹貳參肆伍陸柒捌玖");

        private const string Digits = "零一二三四五六七八九";
        private const string PlaceUnits = " 十百千";
        private readonly string[] _groupUnits;
        private readonly string _financialDigits;

        public ChineseConverter() : this(Culture.ChineseCN, "负", "万", "亿", "零壹贰叁肆伍陆柒捌玖")
        {
        }

        private ChineseConverter(string cultureName, string negativeSign, string tenThousand, string hundredMillion, string financialDigits)
        {
            CultureName = cultureName;
            _financialDigits = financialDigits;
            NegativeSign = negativeSign;
            _groupUnits = new[] { "", tenThousand, hundredMillion };
        }

        public override string CultureName { get; }
        protected override string NegativeSign { get; }

        public override string ToText(long num, GenderGroup genderGroup = GenderGroup.None)
        {
            NumberLimitControl(num);
            return FormatNumber(num, financial: false);
        }

        private string FormatNumber(long num, bool financial)
        {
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
                AppendGroup(text, group, financial ? _financialDigits : Digits,
                    financial ? " 拾佰仟" : PlaceUnits, omitLeadingOne: !financial && !hasGroup);
                text.Append(_groupUnits[groupIndex]);
                hasGroup = true;
                skippedGroup = false;
            }

            return text.ToString();
        }

        private static void AppendGroup(StringBuilder text, int group, string digits, string placeUnits, bool omitLeadingOne)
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
                    text.Append(digits[digit]);
                if (place > 0) text.Append(placeUnits[place]);

                hasDigit = true;
                skippedPlace = false;
            }
        }

        public override string ToText(decimal num, string currency, Options options)
        {
            var currencyCode = currency?.ToLowerInvariant();
            string prefix;
            switch (currencyCode)
            {
                case Currency.CNY:
                    prefix = CultureName == Culture.ChineseTraditional ? "人民幣" : "人民币";
                    break;
                case Currency.TWD:
                    prefix = "新臺幣";
                    break;
                case Currency.HKD:
                    prefix = "港幣";
                    break;
                default:
                    return base.ToText(num, currency, options);
            }

            NumberLimitControl(num);
            var amount = Math.Abs(num);
            if (currencyCode == Currency.TWD)
            {
                amount = options.SubUnitTruncated
                    ? Math.Truncate(amount)
                    : Math.Round(amount, 0, MidpointRounding.AwayFromZero);
                NumberLimitControl(amount);
            }
            else
            {
                amount = RoundCurrencyAmount(amount, options);
            }
            if (options.SubUnitFormat == SubUnitFormat.Fraction)
                throw new NotSupportedException($"SubUnitFormat.Fraction is not defined for {CultureName}.");

            var yuan = (long)amount;
            var hundredths = (int)((amount - yuan) * 100);
            var text = new StringBuilder();
            if (options.IncludeChineseCurrencyPrefix) text.Append(prefix);
            if (num < 0 && amount != 0) text.Append(NegativeSign);

            text.Append(options.MainUnitNotConvertedToText
                ? yuan.ToString(CultureInfo.InvariantCulture)
                : FormatNumber(yuan, financial: true));
            text.Append('元');

            if (hundredths == 0)
                text.Append('整');
            else if (options.SubUnitFormat == SubUnitFormat.Digits)
                text.Append(hundredths.ToString("00", CultureInfo.InvariantCulture)).Append('分');
            else
            {
                var tenths = hundredths / 10;
                var remainder = hundredths % 10;
                // RMB forms allow a zero before 角 when the yuan amount ends in zero.
                if (yuan > 0 && (tenths == 0 || (currencyCode == Currency.CNY && yuan % 10 == 0)))
                    text.Append(_financialDigits[0]);
                if (tenths > 0)
                    text.Append(_financialDigits[tenths]).Append('角');
                if (remainder > 0) text.Append(_financialDigits[remainder]).Append('分');
            }

            return text.ToString();
        }
    }
}
