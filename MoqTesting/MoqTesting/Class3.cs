using NUnit.Framework;
using Moq;

namespace MoqTesting
{
    public interface IParser
    {
        bool TryParse(string input, out int number);
    }

    public class ParserTests
    {
        [Test]
        public void test4()
        {
       
            var mockParser = new Mock<IParser>();

           
            int outValue = 123;
            mockParser.Setup(p => p.TryParse("123", out outValue))
                      .Returns(true);

           
            int result;
            bool success = mockParser.Object.TryParse("123", out result);

            Assert.That(success, Is.True);
            Assert.That(result, Is.EqualTo(123));
        }
    }
}
