using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CharacterCreator.Model;
using CharacterCreator.ViewModel;

namespace CharacterCreator
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        CharacterModel model;
        CharacterViewModel viewModel;
        MainWindow mainWindow;
        public App()
        {
            Startup += App_Startup;
        }
        private void App_Startup(object sender, StartupEventArgs e)
        {
            model = new CharacterModel();
            viewModel = new CharacterViewModel(model);
            mainWindow = new MainWindow { DataContext = viewModel };
            mainWindow.Show();
        }
    }
}
