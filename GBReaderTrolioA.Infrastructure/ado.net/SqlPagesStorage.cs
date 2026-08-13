using GBReaderTrolioA.Domains;
using System.Data;



namespace GBReaderTrolioA.Infrastructure.ado.net
{
    public class SqlPagesStorage : IDisposable
    {


        private readonly IDbConnection _con;

        public SqlPagesStorage(IDbConnection con)
        {
            this._con = con;
        }

        public IList<Page> LoadPage(int bookId)
        {
            IList<Page> pages = new List<Page>();
            Page page = new("text", 1, new List<Choice>());

            string selectQuery = @"Select P.pageText , P.pageNumb, C.choiceText, Pa.pageNumb as number
              FROM PAGE P
              LEFT OUTER JOIN CHOICE C on P.pid = C.pid1
              LEFT OUTER JOIN PAGE Pa ON C.pid2 = Pa.pid
              WHERE P.id = @id
              ORDER BY P.pageNumb ";

            using var selectCmd = _con.CreateCommand();
            selectCmd.CommandText = selectQuery;

            var nameParam = selectCmd.CreateParameter();
            nameParam.ParameterName = "@id";
            nameParam.Value = bookId;
            nameParam.DbType = DbType.Int32;
            selectCmd.Parameters.Add(nameParam);


            using var reader = selectCmd.ExecuteReader();

            while (reader.Read())
            {
                if ((int)reader["pageNumb"] == page.PageNumb)
                {
                    if(reader["choiceText"] != DBNull.Value)
                    {
                      page.AddChoice(new Choice((string)reader["choiceText"], (int)reader["number"]));
                    }
                    page.TextPage = (string)reader["pageText"];
                }

                else
                {
                    pages.Add(page);
                    page = new((string)reader["pageText"], (int)reader["pageNumb"], new List<Choice>());
                    if (reader["choiceText"] != DBNull.Value)
                    {
                        page.AddChoice(new Choice((string)reader["choiceText"], (int)reader["number"]));
                    }
                }
            }
            pages.Add(page);
            return pages;
        }


        public void Dispose()
        {
            _con.Dispose();
        }

    }
}
