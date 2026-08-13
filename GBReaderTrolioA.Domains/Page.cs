
namespace GBReaderTrolioA.Domains
{
    public class Page
    {
        private  string _text;

        private readonly int _pageNumb;

        private readonly  IList<Choice> _allChoice = new List<Choice>();



        public Page(string text, int pageNumb, IList<Choice> allChoice)
        {
            _text = text;
            _pageNumb = pageNumb;
            _allChoice = allChoice;

        }


        public string TextPage { 
            get => _text;
            set => _text = value;
        }

        public int PageNumb => _pageNumb;

        public IList<Choice> AllChoice => _allChoice;

        public void AddChoice(Choice choice)
        {
            _allChoice.Add(choice);
        }


    }
}
