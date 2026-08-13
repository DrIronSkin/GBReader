using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace GBReaderTrolioA.Avalonia.contols
{
    public partial class ChoiceButtonControl : UserControl
    {
        public ChoiceButtonControl()
        {
            InitializeComponent();
        }

        public void SetChoice(string choice, int pageNumb)
        {
            choiceText.Text  = choice;
            pageNumber.Text = pageNumb.ToString();
            
        }

        public event EventHandler<string> ChoiceChanged;

        private void OnChoice_Click(object sender, RoutedEventArgs e)
        {
            ChoiceChanged?.Invoke(this, pageNumber.Text);
        }

    }
}
