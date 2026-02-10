using NUnit.Framework;
using Moq;

namespace MoqTesting
{
    public interface IDiscountService
    {
        decimal ApplyDiscount(decimal amount);
    }

    public class DiscountServiceTests
    {
        [Test]
        public void test9()
        {
        
            var mockDiscountService = new Mock<IDiscountService>();

            mockDiscountService
                .Setup(s => s.ApplyDiscount(It.IsAny<decimal>()))
                .Returns((decimal amt) => amt * 0.9m);

            var result = mockDiscountService.Object.ApplyDiscount(100);

          
            Assert.That(result, Is.EqualTo(90m));
        }
    }
}
