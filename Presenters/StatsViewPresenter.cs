using GBReaderTrolioA.Infrastructure;
using GBReaderTrolioA.Presenters.Switcher;
using GBReaderTrolioA.Presenters.viewsInterfaces;


namespace GBReaderTrolioA.Presenters
{
    public class StatsViewPresenter
    {
        private readonly IStatsView _view;
        private readonly IViewSwitcher _switcher;
        private SaveSession _session;

        public StatsViewPresenter(IStatsView view, IViewSwitcher switcher, SaveSession session)
        {
            _view = view;
            _switcher = switcher;
            _session = session;
			SetNbBooks();
            SetStats();
            _view.GoBack += GoToMenuView;
        }

        private void SetStats()
        {
            foreach (SessionDTO session in _session.Sessions)
            {
                _view.SetValues(session.Titre, session.Isbn, session.Page.ToString(), session.DateDebut, session.LastRead);
            }
        }


        private void SetNbBooks()
        {
            _view.NbBooks(_session.GetNbBooks());
        }


        private void GoToMenuView(object? sender, EventArgs e)
        {
            _switcher.changeView("MenuView");

        }

    }
}
