using GBReaderTrolioA.Presenters.Switcher;

namespace GBReaderTrolioA.Presenters.viewsInterfaces
{
    public interface IMenuView 
    {

        event EventHandler<string> searchBook;

        event EventHandler<string> GetBookEvent;

        event EventHandler<string> GetSearchBook;

        event EventHandler statsView;
        void SetValues(string author, string title, string isbn);

        void setMessage(string message);
        void SetAllInfos(string author, string title, string isbn, string summary);
    }
}
