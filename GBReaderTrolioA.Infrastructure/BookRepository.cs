using GBReaderTrolioA.Domains;
using GBReaderTrolioA.Infrastructure.ado.net;
using GBReaderTrolioA.Repository;
using Microsoft.CSharp.RuntimeBinder;

namespace GBReaderTrolioA.Infrastructure
{
    public class BookRepository : IRepository
    {

        private readonly SqlProjectStorageFactory connection = new("server = 192.168.128.13; uid=in21b10869;pwd=0869;database=in21b10869");

        private IDictionary<Book, int> _books;
        private IList<Page> _pages;

        public void AllBook()
        {
            try {
                using var connect = connection.newStorage();
                _books = new Dictionary<Book,int>(connect.LoadBook());
            } catch (Exception e)
            {
                throw new RuntimeBinderException(e.Message);
            }

        }


        public void AllPages(string isbn)
        {
            foreach (Book book in _books.Keys)
            {
                if (book.Isbn == isbn)
                {
                    try
                    {
                        using var connect = connection.newPages();
                        _pages = new List<Page>(connect.LoadPage(_books[book]));
                    }
                    catch (Exception e)
                    {
                        throw new RuntimeBinderException(e.Message);
                    }
                }
            }
        }

        public IList<Book> GetList() => new List<Book>(_books.Keys);

        public IList<Page> GetPages() => _pages;

    }
}
