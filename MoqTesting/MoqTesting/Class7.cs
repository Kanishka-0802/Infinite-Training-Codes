using NUnit.Framework;
using Moq;
using System.Collections.Generic;

namespace MoqTesting
{
    public interface IDataReader
    {
        string ReadLine();
    }

    public class ReaderService
    {
        private readonly IDataReader reader;

        public ReaderService(IDataReader reader)
        {
            this.reader = reader;
        }

        public List<string> ReadThreeLines()
        {
            var lines = new List<string>
            {
                reader.ReadLine(),
                reader.ReadLine(),
                reader.ReadLine()
            };
            return lines;
        }
    }

    public class ReaderServiceTests
    {
        [Test]
        public void test8()
        {
        
            var mockReader = new Mock<IDataReader>();
            mockReader.SetupSequence(r => r.ReadLine())
                      .Returns("First")
                      .Returns("Second")
                      .Returns("Third");

            var service = new ReaderService(mockReader.Object);

       
            var result = service.ReadThreeLines();

            Assert.That(result[0], Is.EqualTo("First"));
            Assert.That(result[1], Is.EqualTo("Second"));
            Assert.That(result[2], Is.EqualTo("Third"));
        }
    }
}
