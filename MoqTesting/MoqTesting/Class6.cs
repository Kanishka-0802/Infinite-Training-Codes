using NUnit.Framework;
using Moq;

namespace MoqTesting
{
    public interface INotifier
    {
        void Notify(string message);
    }

    public class NotifierTests
    {
        [Test]
        public void test7()
        {
           
            var mockNotifier = new Mock<INotifier>();
            string capturedMessage = null;

        
            mockNotifier.Setup(n => n.Notify(It.IsAny<string>()))
                        .Callback<string>(msg => capturedMessage = msg);

         
            mockNotifier.Object.Notify("Hello Everyone!!!");

        
            Assert.That(capturedMessage, Is.EqualTo("Hello Everyone!!!"));
        }
    }
}
