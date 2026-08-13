
namespace GBReaderTrolioA.Domains
{
    public class Choice
    {
        private readonly string _choiceText;
        private readonly int _choiceNumber;


        public Choice(string choiceText, int choiceNumber)
        {
            _choiceText = choiceText;
            _choiceNumber = choiceNumber;
        }


        public string ChoiceText => _choiceText;

        public int ChoiceNumber => _choiceNumber;
    }
}
