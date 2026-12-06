using System;

namespace Nut.Tests
{
    [TestFixture]
    public class ThaiNumerals
    {
        [TestCase(0L, "ศูนย์")]
        [TestCase(1L, "หนึ่ง")]
        [TestCase(-10L, "ลบสิบ")]
        [TestCase(21L, "ยี่สิบเอ็ด")]
        [TestCase(101L, "หนึ่งร้อยเอ็ด")]
        [TestCase(1000000L, "หนึ่งล้าน")]
        [TestCase(1000001L, "หนึ่งล้านเอ็ด")]
        [TestCase(21000000L, "ยี่สิบเอ็ดล้าน")]
        [TestCase(501741222L, "ห้าร้อยเอ็ดล้านเจ็ดแสนสี่หมื่นหนึ่งพันสองร้อยยี่สิบสอง")]
        public void WritesIntegers(long number, string expected)
        {
            Assert.That(number.ToText(Language.Thai), Is.EqualTo(expected));
            Assert.That(number.ToText("TH-th"), Is.EqualTo(expected));
        }

        [Test]
        public void WritesBahtAndSatang()
        {
            Assert.That(1234m.ToText("THB", Culture.Thai), Is.EqualTo("หนึ่งพันสองร้อยสามสิบสี่บาทถ้วน"));
            Assert.That(21.25m.ToText(Currency.THB, Culture.Thai), Is.EqualTo("ยี่สิบเอ็ดบาทยี่สิบห้าสตางค์"));
            Assert.That(0.01m.ToText(Currency.THB, Culture.Thai), Is.EqualTo("หนึ่งสตางค์"));
            Assert.That((-0.5m).ToText(Currency.THB, Culture.Thai), Is.EqualTo("ลบห้าสิบสตางค์"));
            Assert.That((-0.001m).ToText(Currency.THB, Culture.Thai), Is.EqualTo("ศูนย์บาทถ้วน"));
            Assert.That(1.995m.ToText(Currency.THB, Culture.Thai), Is.EqualTo("สองบาทถ้วน"));

            var options = new Options
            {
                MainUnitNotConvertedToText = true,
                SubUnitTruncated = true,
                SubUnitFormat = SubUnitFormat.Digits
            };
            Assert.That(1.059m.ToText(Currency.THB, Culture.Thai, options), Is.EqualTo("1บาท05สตางค์"));
        }

        [Test]
        public void AppliesLimitsAndRejectsUnsupportedFormats()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => long.MinValue.ToText(Language.Thai));
            Assert.Throws<ArgumentOutOfRangeException>(() => 999999999999.995m.ToText(Currency.THB, Language.Thai));
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.USD, Language.Thai));
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.THB, Language.English));
            var options = new Options { SubUnitFormat = SubUnitFormat.Fraction };
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.THB, Language.Thai, options));
        }
    }
}
