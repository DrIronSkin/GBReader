using GBReaderTrolioA.Domains;
using GBReaderTrolioA.Infrastructure;
using GBReaderTrolioA.Presenters.Switcher;
using GBReaderTrolioA.Presenters.viewsInterfaces;
using GBReaderTrolioA.Repository;

namespace GBReaderTrolioA.Presenters
{
    public  class PageViewPresenter
    {
        private readonly IPageView _view;
        private readonly IViewSwitcher _switcher;
        private readonly IRepository _repository;
        private readonly CurrentRead _current;
        private readonly SaveSession _session;

        public PageViewPresenter(IPageView view, IViewSwitcher switcher, CurrentRead current, IRepository repository, SaveSession session)
        {
            _view = view;
            _current= current;
            _switcher = switcher;
            _repository = repository;
            _session = session;
            _view.goBack += GoToMenuView;
            _current.PropertyChanged += SetTextPage;
            _view.GetPageNumber += ChangePage;
            _view.previousPage += Previous;
            _view.restart += Restart;

        }


        /**
         * Cette fonction permet de retourner a la page "MenuView" et d'arreter la lecture d'un livre
         */
        private void GoToMenuView(object? sender, EventArgs e)
        {
            _switcher.changeView("MenuView");
            
        }

        private void Previous(object? sender, EventArgs e)
        {
			if (_current.ReadPages.Count > 1)
			{
				_current.ReadPages.RemoveAt(_current.ReadPages.Count - 1);
				int previousPageNumber = _current.ReadPages[_current.ReadPages.Count - 1];
				changeToPrevious(sender, previousPageNumber);
			}
		}


        private void Restart(object? sender, EventArgs e)
        {
			_current.Modify = _repository.GetPages()[0];
            _current.ReadPages.Clear();
            _current.ReadPages.Add(1);
			_session.Save(new SessionDTO(_current.Titre, _current.Isbn, _current.Modify.PageNumb, _current.DateDebut, _current.LastDate, _current.ReadPages));
		}

        private void changeToPrevious(object? sender, int number) 
        {
			_current.Modify = _repository.GetPages()[number - 1];
			_session.Save(new SessionDTO(_current.Titre, _current.Isbn, _current.Modify.PageNumb, _current.DateDebut, _current.LastDate, _current.ReadPages));
		}


        private void SetTextPage(object sender, EventArgs e)
        {
            _view.ClearChoices();
            _view.SetPageText(_current.Modify.TextPage, _current.Modify.PageNumb);
            IList<Choice> choices = new List<Choice>(_current.Modify.AllChoice);

            if (choices.Count > 0)
            {
                _view.HideRestartButton();
                foreach (var choice in choices)
                {
                    _view.SetChoices($"{choice.ChoiceText} allez à la page n° {choice.ChoiceNumber}", choice.ChoiceNumber);
                }
            } else
            {
                _view.ShowRestartButton();
            }
        }


        private void ChangePage(object sender, string number)
        {
            int num = int.Parse(number) - 1;
            _current.ReadPages.Add(int.Parse(number));
            _current.Modify = _repository.GetPages()[num];
            _session.Save(new SessionDTO(_current.Titre,_current.Isbn, _current.Modify.PageNumb, _current.DateDebut, _current.LastDate, _current.ReadPages));
         
        }
    }
}
