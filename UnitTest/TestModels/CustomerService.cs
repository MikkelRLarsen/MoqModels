using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest.TestModels
{
	public class CustomerService
	{
		private readonly List<Customer> _customers = new();

		public void Add(Customer customer) => _customers.Add(customer);

		public Customer? GetByName(string name) =>
			_customers.FirstOrDefault(c => c.Name == name);

		public bool AnyActive() => _customers.Any(c => c.IsActive);

		public List<Customer> GetAll() => _customers;
	}
}
