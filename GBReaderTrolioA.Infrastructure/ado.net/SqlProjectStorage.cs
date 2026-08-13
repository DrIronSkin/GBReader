using GBReaderTrolioA.Domains;
using System.Data;


namespace GBReaderTrolioA.Infrastructure.ado.net
{
    public class SqlProjectStorage : IDisposable
    {
        private readonly IDbConnection _con;

        public SqlProjectStorage(IDbConnection con)
        {
            this._con = con;
        }

        public IDictionary<Book, int> LoadBook()
        {
            
            IDictionary<Book, int> books = new Dictionary<Book, int>();
            
                string selectQuery = @"SELECT id, author, title, isbn, summary FROM BOOK WHERE isPublished = true ORDER BY id ";
                using var selectCmd = _con.CreateCommand();
                selectCmd.CommandText = selectQuery;
                using IDataReader reader = selectCmd.ExecuteReader();

                while (reader.Read())
                {
                    string[] authorName = ((string)reader["author"]).Split(" ");
                    Isbn isbn = new((string)reader["isbn"]);
                    Book book = new(new Writer(authorName[0], authorName[1]), (string)reader["title"],
                    isbn, (string)reader["summary"], new List<Page>());

                books.Add(book, (int)reader["id"] );
                }
               
            return books;
        }


        public void Dispose()
        {
            _con.Dispose();
        }
    }

    public class NotFoundException : Exception
    {
    }
}
