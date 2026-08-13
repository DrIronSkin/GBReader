using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GBReaderTrolioA.Avalonia.Views;
using GBReaderTrolioA.Domains;
using GBReaderTrolioA.Infrastructure;
using GBReaderTrolioA.Presenters;
using System;
using System.Collections.Generic;

namespace GBReaderTrolioA.Avalonia
{
    public partial class App : Application
    {
        private MainWindow _mainWindow;
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                _mainWindow = new MainWindow();
                desktop.MainWindow = _mainWindow;
               try
                {
                    CreateViews();
                }
                catch (Exception e)
              {
                  NoDb();
              }
            }

            base.OnFrameworkInitializationCompleted();
        }


        private void CreateViews()
        {

      
            CurrentRead current = new CurrentRead(new Page("text", 0, new List<Choice>()));
            BookRepository repositories = new();
            SaveSession session = new();

            var menuView = new MenuView();
            var menuViewPresenter = new MenuViewPresenter(menuView, _mainWindow, current, repositories,session);

            var pageView = new PageView();
            var pageViewPresenter = new PageViewPresenter(pageView, _mainWindow, current, repositories,session);

            var statsView = new StatsView();
            var statsViewPresenter = new StatsViewPresenter(statsView, _mainWindow, session); 

            _mainWindow.addPage("MenuView", menuView);
            _mainWindow.addPage("PageView", pageView);
            _mainWindow.addPage("StatsView", statsView);


        }

        private void NoDb()
        {
            var noConnection = new NoConnection();

            _mainWindow.addPage("No", noConnection);
        }
    }
}
