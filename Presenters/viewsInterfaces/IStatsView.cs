using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBReaderTrolioA.Presenters.viewsInterfaces
{
    public interface IStatsView
    {

        void SetValues(string title, string isbn, string page, string firstDate, string lastDate);

        event EventHandler GoBack;

        void NbBooks(int num);
    }
}
