using Avalonia.Controls;
using Avalonia.Interactivity;
using GBReaderTrolioA.Avalonia.contols;
using GBReaderTrolioA.Presenters.viewsInterfaces;
using System;


namespace GBReaderTrolioA.Avalonia.Views
{
    public partial class MenuView : UserControl, IMenuView
    {

  
        public MenuView()
        {
            InitializeComponent();
        }

        public event EventHandler<string> searchBook;

        private void Search_Click(object sender, RoutedEventArgs args)
        {
            searchBook.Invoke(this,BookIsbn.Text);
        }


       

      
        public void SetValues(string author, string title, string isbn)
        {
            var BookViewControl = new BookViewControl();
            BookViewControl.ChangeBook += GetBook;
            BookViewControl.SetValue(author, title, isbn);
            allBook.Children.Add(BookViewControl);  
        }

        public void SetAllInfos(string author, string title, string isbn, string summary)
        {
            BookAuthor.Text = $"Auteur : {author}";
            BookTitle.Text = $"Titre :  {title}";
            BookIsbn.Text = isbn;
            BookSummary.Text = $"Résumé : {summary}";
        }




        public event EventHandler<string> GetBookEvent;

        private void GetBook(object sender, string isbn)
        {
            GetBookEvent?.Invoke(this, isbn);
        }



        public event EventHandler<string> GetSearchBook;

        private void SearchBook_Click(object sender, RoutedEventArgs args)
        {
            allBook.Children.Clear();
            GetSearchBook?.Invoke(this, BookSearch.Text);
        }



        public event EventHandler statsView;

        private void Stats_CLick(object sender, RoutedEventArgs args)
        {
            statsView.Invoke(this, RoutedEventArgs.Empty);
        }



        public void setMessage(string message)
        {
            noBook.Text = message;
        }




    }
}