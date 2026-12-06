using System;

namespace Nut.Tests
{
    [TestFixture]
    public class MalayNumerals
    {
        [TestCase(0L, "kosong")]
        [TestCase(-10L, "negatif sepuluh")]
        [TestCase(11L, "sebelas")]
        [TestCase(12L, "dua belas")]
        [TestCase(21L, "dua puluh satu")]
        [TestCase(101L, "seratus satu")]
        [TestCase(1011L, "seribu sebelas")]
        [TestCase(1000001L, "sejuta satu")]
        [TestCase(1000001001L, "satu bilion seribu satu")]
        [TestCase(999999999999L, "sembilan ratus sembilan puluh sembilan bilion sembilan ratus sembilan puluh sembilan juta sembilan ratus sembilan puluh sembilan ribu sembilan ratus sembilan puluh sembilan")]
        public void WritesIntegers(long number, string expected)
        {
            Assert.That(number.ToText(Language.Malay), Is.EqualTo(expected));
            Assert.That(number.ToText("MS-my"), Is.EqualTo(expected));
        }

        [Test]
        public void WritesRinggitAndSen()
        {
            Assert.That(1765.50m.ToText("MYR", Culture.Malay),
                Is.EqualTo("seribu tujuh ratus enam puluh lima ringgit dan lima puluh sen"));
            Assert.That(0.01m.ToText(Currency.MYR, Culture.Malay), Is.EqualTo("kosong ringgit dan satu sen"));
            Assert.That((-1.12m).ToText(Currency.MYR, Culture.Malay), Is.EqualTo("negatif satu ringgit dan dua belas sen"));
            Assert.That(1.995m.ToText(Currency.MYR, Culture.Malay), Is.EqualTo("dua ringgit dan kosong sen"));

            var options = new Options
            {
                SubUnitZeroNotDisplayed = true,
                SubUnitTruncated = true,
                SubUnitFormat = SubUnitFormat.Digits
            };
            Assert.That(1.059m.ToText(Currency.MYR, Culture.Malay, options), Is.EqualTo("satu ringgit dan 05 sen"));
            Assert.That(1.001m.ToText(Currency.MYR, Culture.Malay, options), Is.EqualTo("satu ringgit"));
        }

        [Test]
        public void AppliesLimitsAndRejectsUnsupportedFormats()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => long.MinValue.ToText(Language.Malay));
            Assert.Throws<ArgumentOutOfRangeException>(() => 999999999999.995m.ToText(Currency.MYR, Language.Malay));
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.USD, Language.Malay));
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.MYR, Language.English));
            var options = new Options { SubUnitFormat = SubUnitFormat.Fraction };
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.MYR, Language.Malay, options));
        }
    }
}
