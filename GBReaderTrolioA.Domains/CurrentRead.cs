using System.ComponentModel;

namespace GBReaderTrolioA.Domains
{
    public  class CurrentRead : INotifyPropertyChanged
    {

        private Page _currentPage;

        private string _isbn = "";

        private string _titre = "";

        private string _dateDebut = "";

        private string _lastDate = "";

		private List<int> _readPages = new List<int>();

		public CurrentRead(Page page) { 
            _currentPage = page;
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        public Page Modify
        {
            get => _currentPage;
            set { _currentPage = value;
                NotifyPropertyChanged(nameof(Modify));
            }
        }

        public string Isbn
        {
            get => _isbn; set { _isbn = value;}
        }

        public string DateDebut
        {
            get => _dateDebut; set { _dateDebut = value; }
        }

        public string LastDate
        {
            get => _lastDate; set { _lastDate = value; }
        }

        public string Titre
        {
            get => _titre; set { _titre = value; }
        }

		public List<int> ReadPages => _readPages;


		private void NotifyPropertyChanged(string propertyName)
        {
            NotifyPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        private void NotifyPropertyChanged(PropertyChangedEventArgs e)
        {
            if (PropertyChanged != null) { PropertyChanged(this, e); }
        }


    }
}
