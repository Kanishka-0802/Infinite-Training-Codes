using NUnit.Framework;
using Moq;

namespace MoqTesting
{
    public interface ILogger
    {
        void Log(string message);
    }

    public class Processor
    {
        private readonly ILogger logger;
        public Processor(ILogger logger)
        {
            this.logger = logger;
        }

        public void Process()
        {
            logger.Log("Start");
            logger.Log("Processing");
            logger.Log("End");
        }
    }

    public class ProcessorTests
    {
        [Test]
        public void test5()
        {
          
            var mockLogger = new Mock<ILogger>();
            var processor = new Processor(mockLogger.Object);

        
            processor.Process();

          
            mockLogger.Verify(l => l.Log(It.IsAny<string>()), Times.Exactly(3));
        }
    }
}
