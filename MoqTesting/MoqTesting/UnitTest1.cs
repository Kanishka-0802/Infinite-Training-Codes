using NUnit.Framework;
using Moq;

namespace MoqTesting
{
    public interface ICalculator
    {
        int Add(int a, int b);
    }

    public class MathService
    {
        private readonly ICalculator cal;
        public MathService(ICalculator cal)
        {
            this.cal = cal;
        }
        public int Addnums(int x, int y)
        {
            return cal.Add(x, y);
        }
    }


    public class MathServiceTests
    {
        [Test]
        public void test1()
        {
            var mockcal = new Mock<ICalculator>();
            mockcal.Setup(c => c.Add(2, 3)).Returns(5);

            var service = new MathService(mockcal.Object);
            var res = service.Addnums(2, 3);

            Assert.That(res, Is.EqualTo(5));
        }

    }
}
