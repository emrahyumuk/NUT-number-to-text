using System;

namespace Nut.Tests
{
    [TestFixture]
    public class JapaneseNumerals
    {
        [TestCase(0L, "〇")]
        [TestCase(-10L, "マイナス十")]
        [TestCase(101L, "百一")]
        [TestCase(1111L, "千百十一")]
        [TestCase(10000L, "一万")]
        [TestCase(10000000L, "一千万")]
        [TestCase(100000000000L, "一千億")]
        [TestCase(100010001L, "一億一万一")]
        [TestCase(999999999999L, "九千九百九十九億九千九百九十九万九千九百九十九")]
        public void WritesIntegers(long number, string expected)
        {
            Assert.That(number.ToText(Language.Japanese), Is.EqualTo(expected));
            Assert.That(number.ToText("JA-jp"), Is.EqualTo(expected));
        }

        [Test]
        public void WritesWholeYen()
        {
            Assert.That(123m.ToText("JPY", Culture.Japanese), Is.EqualTo("金壱百弐拾参円"));
            Assert.That(1000000m.ToText(Currency.JPY, Culture.Japanese), Is.EqualTo("金壱百萬円"));
            Assert.That(0m.ToText(Currency.JPY, Culture.Japanese), Is.EqualTo("金零円"));
            Assert.That((-2m).ToText(Currency.JPY, Language.Japanese), Is.EqualTo("マイナス金弐円"));

            var options = new Options { SubUnitTruncated = true };
            Assert.That(123.50m.ToText(Currency.JPY, Culture.Japanese, options), Is.EqualTo("金壱百弐拾参円"));
            Assert.That((-0.49m).ToText(Currency.JPY, Language.Japanese, options), Is.EqualTo("金零円"));

            options.MainUnitNotConvertedToText = true;
            Assert.That((-1.99m).ToText(Currency.JPY, Culture.Japanese, options), Is.EqualTo("マイナス金1円"));
        }

        [Test]
        public void RejectsFractionalYenByDefault()
        {
            Assert.Throws<ArgumentException>(() => 0.01m.ToText(Currency.JPY, Culture.Japanese));
            Assert.Throws<ArgumentException>(() => 123.50m.ToText(Currency.JPY, Culture.Japanese));
            Assert.Throws<ArgumentException>(() => (-1.5m).ToText(Currency.JPY, Language.Japanese));
        }

        [Test]
        public void AppliesLimitsAndRejectsUnsupportedFormats()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => long.MinValue.ToText(Language.Japanese));
            Assert.Throws<ArgumentOutOfRangeException>(() => 1000000000000m.ToText(Currency.JPY, Language.Japanese));
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.USD, Language.Japanese));
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.JPY, Language.English));
            var options = new Options { SubUnitFormat = SubUnitFormat.Fraction };
            Assert.Throws<NotSupportedException>(() => 1m.ToText(Currency.JPY, Language.Japanese, options));
        }
    }
}
