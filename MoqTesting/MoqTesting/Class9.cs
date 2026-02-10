using NUnit.Framework;
using Moq;

namespace MoqTesting
{
    public interface IService
    {
        void DoWork();
        void DoOtherWork();
    }

    public class Worker
    {
        private readonly IService service;

        public Worker(IService service)
        {
            this.service = service;
        }

        public void Run()
        {
            service.DoWork();     
            service.DoOtherWork(); 
        }
    }

    public class WorkerTests
    {
        [Test]
        public void Run_Fails_WhenUnexpectedMethodIsCalled()
        {
      
            var mockService = new Mock<IService>(MockBehavior.Strict);

     
            mockService.Setup(s => s.DoWork());

            var worker = new Worker(mockService.Object);

            Assert.Throws<MockException>(() => worker.Run());
        }
    }
}
