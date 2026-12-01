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
                Is.EqualTo("負一萬元零五分"));
        }

        [Test]
        public void WritesNewTaiwanDollars()
        {
            Assert.That(123.ToText(Currency.TWD, Culture.ChineseTW), Is.EqualTo("一百二十三元整"));
            Assert.That((-10000.065m).ToText("TWD", Culture.ChineseTW), Is.EqualTo("負一萬元零七分"));
            Assert.That(1.25m.ToText(Currency.TWD, Language.Chinese), Is.EqualTo("一元二角五分"));
        }

        [TestCase("105.06", "一百零五元零六分")]
        [TestCase("-1.25", "负一元二角五分")]
        [TestCase("0.05", "零元五分")]
        [TestCase("1.20", "一元二角")]
        [TestCase("1.995", "二元整")]
        [TestCase("-0.001", "零元整")]
        public void WritesRenminbi(string amount, string expected)
        {
            var value = decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture);
            Assert.That(value.ToText("CNY", Culture.ChineseCN), Is.EqualTo(expected));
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
            Assert.That(1.001m.ToText(Currency.CNY, Language.Chinese, options), Is.EqualTo("1元"));
            Assert.That(1.ToText(Currency.CNY, Language.Chinese), Is.EqualTo("一元整"));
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
