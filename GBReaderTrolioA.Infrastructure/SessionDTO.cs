
namespace GBReaderTrolioA.Infrastructure
{
    public class SessionDTO
    {
      
      private readonly string _titre;  

      private readonly string _isbn;

      private int _page;

      private readonly string _dateDebut;

      private  string _lastRead;

	  private List<int> _readPages;



		public SessionDTO(string titre, string isbn, int page, string dateDebut, string lastRead, List<int> readPages)
        {
            _titre = titre;
            _isbn = isbn;
            _page = page;
            _dateDebut = dateDebut;
            _lastRead = lastRead;
            _readPages = readPages;
        }


        public string Isbn => _isbn;
                    

        public int Page
        {
            get { return _page; }
            set { _page = value; }
        }

        public string DateDebut => _dateDebut;

        public string Titre => _titre;

        public string LastRead
        {
            get => _lastRead; set { _lastRead = value; }
        }

		public List<int> ReadPages => _readPages;
	} 
}