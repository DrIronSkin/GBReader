using Avalonia.Controls;
using Avalonia.Interactivity;
using GBReaderTrolioA.Avalonia.contols;
using GBReaderTrolioA.Presenters.viewsInterfaces;
using System;

namespace GBReaderTrolioA.Avalonia.Views
{
    public partial class StatsView : UserControl, IStatsView
    {
        public StatsView()
        {
            InitializeComponent();
        }


        public void SetValues( string title, string isbn, string page, string firstDate, string lastDate)
        {
            var StatsControl = new StatsControl();
            StatsControl.SetValue(title, isbn, page, firstDate, lastDate);
            Statistiques.Children.Add(StatsControl);
        }

        public void NbBooks(int num)
        {
            bookCount.Text = $"Nombre de livre en cours de lecture : {num} ";
        }

        public event EventHandler GoBack;
        private void GoBack_Click(object sender, RoutedEventArgs args)
        {
            GoBack?.Invoke(this, EventArgs.Empty);
        }
    }
}
