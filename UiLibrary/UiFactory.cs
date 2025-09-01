using CoreContracts;
using System.Windows;
using UiLibrary.Views;

namespace UiLibrary
{
    public static class UiFactory
    {
        public static ICustomerListView CreateCustomerList() => new CustomerListViewAdapter();

        private sealed class CustomerListViewAdapter : ICustomerListView
        {
            private readonly CustomerListView _view = new();
            public UIElement GetControl() => _view;
        }
    }
}
