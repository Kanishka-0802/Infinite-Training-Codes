using NUnit.Framework;
using Moq;

namespace MoqTesting
{
    public interface IConfig
    {
        string Environment { get; set; }
    }

    public class AppService
    {
        private readonly IConfig _config;

        public AppService(IConfig config)
        {
            _config = config;
        }

        public string Run()
        {
            if (_config.Environment == "Production")
            {
                return "Running in Production";
            }
            return "Running in Non-Production";
        }
    }

    public class AppServiceTests
    {
        [Test]
        public void test6()
        {
          
            var mockConfig = new Mock<IConfig>();
            mockConfig.SetupProperty(c => c.Environment, "Production");

            var service = new AppService(mockConfig.Object);

            var result = service.Run();

            Assert.That(result, Is.EqualTo("Running in Production"));

            mockConfig.VerifyGet(c => c.Environment, Times.AtLeastOnce);
        }
    }
}
