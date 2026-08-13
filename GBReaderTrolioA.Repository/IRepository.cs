using GBReaderTrolioA.Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBReaderTrolioA.Repository
{
    public interface IRepository
    {

        void AllBook();

        void AllPages(string isbn);

        IList<Book> GetList();

        IList<Page> GetPages();
    }
}
