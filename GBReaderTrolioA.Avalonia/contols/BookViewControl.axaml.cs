using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace GBReaderTrolioA.Avalonia.contols
{
    public partial class BookViewControl : UserControl
    {
       
        public BookViewControl()
        {
            InitializeComponent();
           
        }

        public void SetValue(string author, string title, string isbn) {
                this.author.Text = author;
                this.title.Text = title;    
                this.isbn.Text = isbn; 
        }


        public event EventHandler<string> ChangeBook;

        private void ChangeBook_Click(object sender, RoutedEventArgs args)
        {
            ChangeBook?.Invoke(this, isbn.Text);
        }

    }
}
