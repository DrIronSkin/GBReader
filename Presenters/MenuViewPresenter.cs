using GBReaderTrolioA.Domains;
using GBReaderTrolioA.Infrastructure;
using GBReaderTrolioA.Presenters.Switcher;
using GBReaderTrolioA.Presenters.viewsInterfaces;
using GBReaderTrolioA.Repository;


namespace GBReaderTrolioA.Presenters
{
    public  class MenuViewPresenter
    {

        private readonly IMenuView _view;
        private readonly IViewSwitcher _switcher;
        private readonly IRepository _repository;
        private CurrentRead _current;
        private SaveSession _session;
    

        public MenuViewPresenter(IMenuView view, IViewSwitcher switcher, CurrentRead current, IRepository repository , SaveSession session)
        {
            _view = view;
          _current= current;
            _repository = repository;
            _switcher = switcher;
            _session = session;
            _session.CreateFiles();
            _view.searchBook += GoToPageView;
            _view.statsView += GoToStatsView;
            SetBookValue();
            _view.GetBookEvent += GetBookInfo;
            _view.GetSearchBook += SearchBook;
            _session.Read();

        }


        /**
         * Permet de passer a la vue PageView , de charger toutes les pages du livres sélectionner et 
         * de mettre a jour la page "courante" 
         */
        private void GoToPageView(object? sender, string e)
        {
             _repository.AllPages(e);
            _current.Modify = _repository.GetPages()[_session.isBookStarted(e)];
            if(_current.Modify.AllChoice.Count == 0)
            {
				_session.RemoveBook(_current.Isbn);
				_current.ReadPages.Clear();
				_current.Modify = _repository.GetPages()[_session.isBookStarted(e)];
			}
            _current.DateDebut = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            _current.LastDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            if (_current.ReadPages.Count <= 0)
            {
                _current.ReadPages.Add(1);
            }
            _switcher.changeView("PageView");
            
        }


        private void SetBookValue()
        {
            _repository.AllBook();
            if (_repository.GetList().Count > 0)
            {
                foreach (Book book in _repository.GetList())
                {
                    _view.SetValues(book.Author, book.Title, book.Isbn);
                }
            }else
            {
                _view.setMessage("Aucun livre pour l'instant");
            }

        }


        private void GetBookInfo(object? sender, string e)
        {
            foreach (Book book in _repository.GetList())
            {
                if(book.Isbn == e)
                {
                    _view.SetAllInfos(book.Author, book.Title, book.Isbn, book.Summary);
                    _current.Titre = book.Title;
                    _current.Isbn = e;
               }
            }
        }


        private void SearchBook(object? sender, string e)
        {
            var results = _repository.GetList().Where(x => x.Title.Contains(e) || x.Isbn == e);
            
            if(results.Any())
            {
                foreach (var result in results)
                {
                    _view.SetValues(result.Author, result.Title, result.Isbn);
                    _view.setMessage("");
                }
            }
            else
            {
                _view.setMessage("Aucun livre trouvé");
            }

            
        }


        private void GoToStatsView(object? sender, EventArgs args)
        {
            _switcher.changeView("StatsView");
        }
    }
}
