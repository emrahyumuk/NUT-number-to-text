using System;
using System.Globalization;
using System.Text;

namespace Nut.TextConverters
{
    public sealed class ThaiConverter : BaseConverter
    {
        public static readonly ThaiConverter Instance = new ThaiConverter();

        private static readonly string[] Digits =
            { "ศูนย์", "หนึ่ง", "สอง", "สาม", "สี่", "ห้า", "หก", "เจ็ด", "แปด", "เก้า" };
        private static readonly string[] PlaceUnits =
            { "", "สิบ", "ร้อย", "พัน", "หมื่น", "แสน" };

        public override string CultureName => Culture.Thai;
        protected override string NegativeSign => "ลบ";

        public override string ToText(long num, GenderGroup genderGroup = GenderGroup.None)
        {
            NumberLimitControl(num);
            if (num == 0) return Digits[0];

            var text = new StringBuilder();
            if (num < 0) text.Append(NegativeSign);
            num = Math.Abs(num);

            const int million = 1000000;
            var millions = (int)(num / million);
            if (millions > 0)
            {
                AppendGroup(text, millions, hasHigherGroup: false);
                text.Append("ล้าน");
            }

            AppendGroup(text, (int)(num % million), hasHigherGroup: millions > 0);
            return text.ToString();
        }

        private static void AppendGroup(StringBuilder text, int number, bool hasHigherGroup)
        {
            var useFinalEt = hasHigherGroup || number >= 10;
            var divisor = 100000;
            for (var place = 5; place >= 0; place--, divisor /= 10)
            {
                var digit = number / divisor;
                number %= divisor;
                if (digit == 0) continue;

                if (place == 0 && digit == 1 && useFinalEt)
                    text.Append("เอ็ด");
                else if (place == 1 && digit == 2)
                    text.Append("ยี่");
                else if (place != 1 || digit != 1)
                    text.Append(Digits[digit]);

                text.Append(PlaceUnits[place]);
            }
        }

        public override string ToText(decimal num, string currency, Options options)
        {
            if (!string.Equals(currency, Currency.THB, StringComparison.OrdinalIgnoreCase))
                return base.ToText(num, currency, options);

            NumberLimitControl(num);
            if (options.SubUnitFormat == SubUnitFormat.Fraction)
                throw new NotSupportedException($"SubUnitFormat.Fraction is not defined for {CultureName}.");

            var amount = RoundCurrencyAmount(Math.Abs(num), options);
            var baht = (long)amount;
            var satang = (int)((amount - baht) * 100);
            var text = new StringBuilder();
            if (num < 0 && amount != 0) text.Append(NegativeSign);

            if (baht != 0 || satang == 0 || options.MainUnitNotConvertedToText)
            {
                text.Append(options.MainUnitNotConvertedToText
                    ? baht.ToString(CultureInfo.InvariantCulture)
                    : ToText(baht));
                text.Append("บาท");
            }

            if (satang == 0)
                text.Append("ถ้วน");
            else
            {
                text.Append(options.SubUnitFormat == SubUnitFormat.Digits
                    ? satang.ToString("00", CultureInfo.InvariantCulture)
                    : ToText(satang));
                text.Append("สตางค์");
            }

            return text.ToString();
        }
    }
}
