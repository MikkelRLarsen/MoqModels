using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MoqModels;
using UnitTest.TestModels;

namespace UnitTest
{
	public class CustomerServiceTest
	{
		[Fact]
		public void Add_AddsCustomerSuccessfully()
		{
			// Arrange — skab et customer objekt hurtigt vha. Impression
			var customer = Impression.Of<Customer>()
				.With("Id", 1)
				.With("Name", "Alice")
				.With("_isActive", true)
				.Create();

			var service = new CustomerService();

			// Act
			service.Add(customer);

			// Assert
			var retrieved = service.GetByName("Alice");
			Assert.NotNull(retrieved);
			Assert.Equal(1, retrieved.Id);
		}

		[Fact]
		public void AnyActive_ReturnsFalse_WhenAllCustomersDeactivated()
		{
			// Arrange
			var activeCustomer = Impression.Of<Customer>()
				.With("Name", "Bob")
				.With("_isActive", true)
				.Create();

			var service = new CustomerService();
			service.Add(activeCustomer);

			// Act
			activeCustomer.Deactivate();

			// Assert
			Assert.False(service.AnyActive());
		}

		[Fact]
		public void Multiple_Customers_With_Random_Data()
		{
			// Arrange
			var service = new CustomerService();
			int expectedCustomerAmount = 5;

			for (int i = 0; i < expectedCustomerAmount; i++)
			{
				var customer = Impression.Of<Customer>()
					.Randomize()
					.Create();
				service.Add(customer);
			}

			// Act
			List<Customer> customers = service.GetAll();

			// Assert
			Assert.Equal(expectedCustomerAmount, customers.Count);
		}
	}

}
