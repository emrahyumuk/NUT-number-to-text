namespace Nut.Tests
{
    [TestFixture]
    public class ChineseNumerals
    {
        [TestCase(0L, "零")]
        [TestCase(-10L, "负十")]
        [TestCase(19L, "十九")]
        [TestCase(110L, "一百一十")]
        [TestCase(1001L, "一千零一")]
        [TestCase(10010L, "一万零一十")]
        [TestCase(110000L, "十一万")]
        [TestCase(100001000L, "一亿零一千")]
        [TestCase(100010001L, "一亿零一万零一")]
        [TestCase(101001000L, "一亿零一百万一千")]
        [TestCase(999999999999L, "九千九百九十九亿九千九百九十九万九千九百九十九")]
        public void WritesIntegers(long number, string expected)
        {
            Assert.That(number.ToText(Language.Chinese), Is.EqualTo(expected));
        }

        [TestCase("zh")]
        [TestCase("zh-CN")]
        [TestCase("ZH-hans")]
        public void ResolvesLanguageCodes(string code)
        {
            Assert.That(101.ToText(code), Is.EqualTo("一百零一"));
        }

        [TestCase(Culture.ChineseTraditional)]
        [TestCase(Culture.ChineseTW)]
        [TestCase("ZH-hk")]
        [TestCase(Culture.ChineseMO)]
        public void WritesTraditionalChineseIntegers(string code)
        {
            Assert.That((-100010001).ToText(code), Is.EqualTo("負一億零一萬零一"));
        }

        [Test]
        public void WritesTraditionalChineseRenminbi()
        {
            Assert.That((-10000.05m).ToText(Currency.CNY, Culture.ChineseTW),
                Is.EqualTo("負壹萬元零伍分"));
        }

        [Test]
        public void WritesNewTaiwanDollars()
        {
            Assert.That(123.ToText(Currency.TWD, Culture.ChineseTW), Is.EqualTo("壹佰貳拾參元整"));
            Assert.That((-10000.5m).ToText("TWD", Culture.ChineseTW), Is.EqualTo("負壹萬零壹元整"));
            Assert.That(1.499m.ToText(Currency.TWD, Language.Chinese), Is.EqualTo("壹元整"));
            Assert.That(1.5m.ToText(Currency.TWD, Language.Chinese), Is.EqualTo("贰元整"));
            Assert.That((-0.49m).ToText(Currency.TWD, Culture.ChineseTW), Is.EqualTo("零元整"));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                999999999999.5m.ToText(Currency.TWD, Culture.ChineseTW));

            var options = new Options { SubUnitTruncated = true, SubUnitFormat = SubUnitFormat.Digits };
            Assert.That(1.99m.ToText(Currency.TWD, Culture.ChineseTW, options), Is.EqualTo("壹元整"));
        }

        [Test]
        public void WritesHongKongDollars()
        {
            Assert.That(123.45m.ToText(Currency.HKD, Culture.ChineseHK), Is.EqualTo("壹佰貳拾參元肆角伍分"));
            Assert.That((-10000.065m).ToText("HKD", Culture.ChineseHK), Is.EqualTo("負壹萬元零柒分"));
            Assert.That(10000.5m.ToText(Currency.HKD, Language.Chinese), Is.EqualTo("壹万元伍角"));
            Assert.That(1.995m.ToText(Currency.HKD, Culture.ChineseHK), Is.EqualTo("貳元整"));

            var options = new Options { SubUnitFormat = SubUnitFormat.Digits };
            Assert.That(1.05m.ToText(Currency.HKD, Culture.ChineseHK, options), Is.EqualTo("壹元05分"));
        }

        [TestCase("105.06", "壹佰零伍元零陆分")]
        [TestCase("-1.25", "负壹元贰角伍分")]
        [TestCase("0.05", "零元伍分")]
        [TestCase("1.20", "壹元贰角")]
        [TestCase("1.995", "贰元整")]
        [TestCase("10", "壹拾元整")]
        [TestCase("107000.53", "壹拾万柒仟元零伍角叁分")]
        [TestCase("-0.001", "零元整")]
        public void WritesRenminbi(string amount, string expected)
        {
            var value = decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture);
            Assert.That(value.ToText("CNY", Culture.ChineseCN), Is.EqualTo(expected));
        }

        [TestCase(Currency.CNY, Culture.ChineseCN, "人民币壹拾元整")]
        [TestCase(Currency.TWD, Culture.ChineseTW, "新臺幣壹拾元整")]
        [TestCase(Currency.HKD, Culture.ChineseHK, "港幣壹拾元整")]
        public void IncludesCurrencyPrefixOnRequest(string currency, string culture, string expected)
        {
            var options = new Options { IncludeChineseCurrencyPrefix = true };
            Assert.That(10m.ToText(currency, culture, options), Is.EqualTo(expected));
        }

        [Test]
        public void CurrencyOptionsApply()
        {
            var options = new Options
            {
                MainUnitNotConvertedToText = true,
                SubUnitFormat = SubUnitFormat.Digits,
                SubUnitTruncated = true,
                SubUnitZeroNotDisplayed = true
            };

            Assert.That(1.999m.ToText(Currency.CNY, Language.Chinese, options), Is.EqualTo("1元99分"));
            Assert.That(1.001m.ToText(Currency.CNY, Language.Chinese, options), Is.EqualTo("1元整"));
            Assert.That(1.ToText(Currency.CNY, Language.Chinese), Is.EqualTo("壹元整"));
        }

        [Test]
        public void AppliesExistingLimitsAndRejectsUnsupportedFormats()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => long.MinValue.ToText(Language.Chinese));
            Assert.Throws<ArgumentOutOfRangeException>(() => 999999999999.995m.ToText(Currency.CNY, Language.Chinese));
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.USD, Language.Chinese));
            var fraction = new Options { SubUnitFormat = SubUnitFormat.Fraction };
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.CNY, Language.Chinese, fraction));
        }
    }
}
