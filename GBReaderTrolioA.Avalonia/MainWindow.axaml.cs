using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;
using GBReaderTrolioA.Presenters.Switcher;

namespace GBReaderTrolioA.Avalonia
{
    public partial class MainWindow : Window , IViewSwitcher{


        private readonly IDictionary<string, UserControl> _allView = new Dictionary<string, UserControl>();
      
    
        public MainWindow()
        {
            InitializeComponent();
        }


        internal void addPage(string viewName, UserControl view) {
            _allView[viewName] = view;
            if(Content == null)
            {
                Content = view;
            }
        }

        public void changeView(string viewName) {
            Content = _allView[viewName];
        }

    }
}
