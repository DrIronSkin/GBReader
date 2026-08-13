using System;

namespace GBReaderTrolioA.Domains
{
    public class Book
    {
        private readonly string _title;

        private readonly  string _summary;

        private readonly Isbn _isbn;

        private readonly Writer _ecrivain;

        private   IList<Page> _pageList;

        public Book(Writer ecrivain, string title, Isbn isbn, string summary, IList<Page> pageList)
        {
            _title = title;
            _summary = summary;
            _ecrivain = ecrivain;
            _isbn = isbn;
            _pageList = new List<Page>(pageList);
        }


        public string Author => _ecrivain.WriterFullName;

        public string Title => _title;
       

        public string Summary => _summary;
        

        public string Isbn =>  _isbn.IsbnToString(); 


        public IList<Page> PageList => _pageList;
        

        public void AddPage(IList<Page> pageList)
        {
            _pageList = new List<Page>(pageList);
        }




    }
}
