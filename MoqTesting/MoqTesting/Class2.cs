using NUnit.Framework;
using Moq;

namespace MoqTesting
{

    public class Customer
    {
        public string Name { get; set; }
    }

    
    public interface ICustomerRepository
    {
        Customer GetCustomerById(int id);
    }


    public class CustomerService
    {
        private readonly ICustomerRepository repo;

        public CustomerService(ICustomerRepository repo)
        {
            repo = repo;
        }

        public string GetCustomerName(int id)
        {
            var customer = repo.GetCustomerById(id);
            return customer?.Name ?? "Unknown";
        }
    }


    public class CustomerServiceTests
    {
        [Test]
        public void test2()
        {
 
            var mockRepo = new Mock<ICustomerRepository>();
            mockRepo.Setup(r => r.GetCustomerById(1))
                    .Returns(new Customer { Name = "John" });

            var service = new CustomerService(mockRepo.Object);

          
            var result = service.GetCustomerName(1);

         
            Assert.That(result, Is.EqualTo("John"));
        }
        //[Test]
        //public void test3()
        //{
        //    var mockRepo = new Mock<ICustomerRepository>();
        //    mockRepo.Setup(r => r.GetCustomerById(-1))
        //            .Throws(new ArgumentException("Invalid customer id"));

        //    var service = new CustomerService(mockRepo.Object);

          
        //    Assert.Throws<ArgumentException>(() => service.GetCustomerName(-1));

          
        //    var result = service.GetCustomerName(-1);
        //    Assert.That(result, Is.EqualTo("Invalid Id"));
        //}

    }
}
