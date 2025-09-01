using System;
using System.IO;
using System.Reflection;
using System.Windows;
using CoreContracts;

namespace CoreApp
{
    public partial class MainWindow : Window
    {
        private string _uiFolder = "";

        public MainWindow()
        {
            InitializeComponent();
            SetupAssemblyResolve();
            LoadUiFromPlugin();
        }

        private void SetupAssemblyResolve()
        {
            _uiFolder = Path.Combine(AppContext.BaseDirectory, "ui");

            AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
            {
                var name = new AssemblyName(args.Name).Name + ".dll";
                var probe1 = Path.Combine(AppContext.BaseDirectory, name);
                if (File.Exists(probe1)) return Assembly.LoadFrom(probe1);
                var probe2 = Path.Combine(_uiFolder, name);
                if (File.Exists(probe2)) return Assembly.LoadFrom(probe2);
                return null;
            };
        }

        private void LoadUiFromPlugin()
        {
            try
            {
                var uiDllPath = Path.Combine(_uiFolder, "UiLibrary.dll");
                if (!File.Exists(uiDllPath))
                    uiDllPath = Path.Combine(AppContext.BaseDirectory, "UiLibrary.dll");

                if (!File.Exists(uiDllPath))
                {
                    MessageBox.Show($"UiLibrary.dll not found in:\n{_uiFolder}\n" +
                                    "Copy UiLibrary.dll and the DevExpress runtime DLL's pto this folder.",
                                    "UI não encontrada", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var asm = Assembly.LoadFrom(uiDllPath);
                var factoryType = asm.GetType("UiLibrary.UiFactory", true)!;
                var createMethod = factoryType.GetMethod("CreateCustomerList", BindingFlags.Public | BindingFlags.Static)!;
                var view = (ICustomerListView)createMethod.Invoke(null, null)!;

                var control = view.GetControl();
                ContentHost.Children.Add(control);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fail to load the UI: " + ex, "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
