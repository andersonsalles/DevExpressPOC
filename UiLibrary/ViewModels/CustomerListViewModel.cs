using System.Collections.ObjectModel;

namespace UiLibrary.ViewModels
{
    public sealed class Customer
    {
        public string Name { get; init; } = string.Empty;
        public int Age { get; init; }
    }

    public sealed class CustomerListViewModel
    {
        public ObservableCollection<Customer> Customers { get; } = new()
        {
            new Customer { Name = "Alice", Age = 29 },
            new Customer { Name = "Bruno", Age = 34 },
            new Customer { Name = "Carla", Age = 41 },
        };
    }
}
