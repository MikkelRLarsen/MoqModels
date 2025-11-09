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
	public class ImpressionBuilderTests
	{
		[Fact]
		public void With_Sets_Property_And_Field_Correctly()
		{
			var customer = Impression.Of<Customer>()
				.With("Id", 10)
				.With("Name", "Anders")
				.With("_isActive", true)
				.Create();

			Assert.Equal(10, customer.Id);
			Assert.Equal("Anders", customer.Name);

			// For private field
			var isActiveField = typeof(Customer).GetField("_isActive", BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.True((bool)isActiveField.GetValue(customer)!);
		}

		[Fact]
		public void WithDefaults_Sets_Default_Values()
		{
			var customer = Impression.Of<Customer>()
				.WithDefaults()
				.Create();

			Assert.Equal(0, customer.Id);           // int default
			Assert.Null(customer.Name);             // string default
			var isActiveField = typeof(Customer).GetField("_isActive", BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.False((bool)isActiveField.GetValue(customer)!); // bool default
		}

		[Fact]
		public void Randomize_Sets_Values_For_Unset_Members()
		{
			var customer = Impression.Of<Customer>()
				.With("Id", 5) // Id is already set
				.Randomize()
				.Create();

			// Id should stay as 5
			Assert.Equal(5, customer.Id);

			// Name and _isActive should now have random values
			Assert.NotNull(customer.Name);
			var isActiveField = typeof(Customer).GetField("_isActive", BindingFlags.Instance | BindingFlags.NonPublic);
			var active = (bool)isActiveField.GetValue(customer)!;
			Assert.IsType<bool>(active);
		}

		[Fact]
		public void With_Invalid_Name_Throws_Exception()
		{
			var ex = Assert.Throws<ArgumentException>(() =>
			{
				var customer = Impression.Of<Customer>()
					.With("InvalidProp", 10)
					.Create();
			});

			Assert.Contains("No MemberInfo with that name", ex.Message);
		}

		[Fact]
		public void With_Wrong_Type_Throws_Exception()
		{
			var ex = Assert.Throws<ArgumentException>(() =>
			{
				var customer = Impression.Of<Customer>()
					.With("Id", "NotAnInt")
					.Create();
			});

			Assert.Contains("was tried to be assigned", ex.Message);
		}
	}

}
