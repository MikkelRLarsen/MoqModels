using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest.TestModels
{
	public class Customer
	{
		public int Id { get; private set; }
		public string Name { get; private set; }
		private bool _isActive;

		public bool IsActive => _isActive;

		// 🔹 Public constructor — normalt til brug i runtime
		public Customer(int id, string name)
		{
			Id = id;
			Name = name;
			_isActive = true;
		}

		// 🔹 Private constructor — utilgængelig fra normal kode
		private Customer()
		{
		}

		public void Deactivate() => _isActive = false;
	}

}
