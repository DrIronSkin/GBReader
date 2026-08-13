
namespace GBReaderTrolioA.Presenters.viewsInterfaces
{
    public interface IPageView
    {
        event EventHandler goBack;

        event EventHandler previousPage;

        event EventHandler restart;

		event EventHandler<string> GetPageNumber;
        void SetChoices(string choice, int pageNumb);
        void SetPageText(string pageText, int number);

        void ClearChoices();

		void HideRestartButton();
		void ShowRestartButton();
	}
}
