using Avalonia.Controls;
using Avalonia.Interactivity;
using GBReaderTrolioA.Avalonia.contols;
using GBReaderTrolioA.Presenters.viewsInterfaces;
using System;

namespace GBReaderTrolioA.Avalonia.Views
{
    public partial class PageView : UserControl, IPageView {


		public PageView()
        {
            InitializeComponent();
            restartButton.IsVisible = false;
			
		}



        public void SetPageText(string pageText, int number)
        {
            resume.Text = pageText;
            pageNb.Text = $"Page n° {number}";
        }


        public void SetChoices(string choice, int pageNumb)
        {
            var ChoiceButtonControl = new ChoiceButtonControl();
            ChoiceButtonControl.ChoiceChanged += GetPage;
            ChoiceButtonControl.SetChoice(choice, pageNumb);
            allChoice.Children.Add(ChoiceButtonControl);
        }


        private void goBack_Click(object sender, RoutedEventArgs args)
        {
            goBack?.Invoke(this, EventArgs.Empty);
            allChoice.Children.Clear();
        }

        public event EventHandler goBack;

        public event EventHandler previousPage;

        private void goToPreviousPage_Click(object sender, RoutedEventArgs args)
        {
            previousPage?.Invoke(this, EventArgs.Empty);
            
        }


		public void ClearChoices()
        {
            allChoice.Children.Clear();
        }

		private void restartButton_Click(object sender, RoutedEventArgs e)
		{
			restart?.Invoke(this, EventArgs.Empty);
		}

		public event EventHandler restart;


		public event EventHandler<string> GetPageNumber;

        private void GetPage(object sender, string number)
        {
            GetPageNumber?.Invoke(this, number);
        }

		public void HideRestartButton()
		{
			restartButton.IsVisible = false;
		}

		public void ShowRestartButton()
		{
			restartButton.IsVisible = true;
		}


	}
}
