using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBReaderTrolioA.Domains
{
    public class Isbn
    {
        private readonly int[] _isbnNumber;

        public Isbn()
        {
            _isbnNumber = new int[] { 2, 2, 0, 0, 8, 6, 9, 0, 0, 0 };
        }

        public Isbn(string strIsbn) : this()
        {
            StringToIsbn(strIsbn);
        }

        public int[] GetIsbn()
        {
            return _isbnNumber;
        }



        public string IsbnToString()
        {
            string str = "";
            str += _isbnNumber[0];
            str += getMatricule();
            str += _isbnNumber[7];
            str += _isbnNumber[8];
            str += getLast();
            return str;
        }



        public string getMatricule()
        {
            StringBuilder str = new("-");
            for (int i = 1; i < _isbnNumber.Length - 3; i++)
            {
                str.Append(_isbnNumber[i]);
            }
            str.Append("-");
            return str.ToString();
        }


        public string getLast()
        {
            if (_isbnNumber[9] == 10)
            {
                return "-X";
            }
            return "-" + _isbnNumber[9];
        }


        public void StringToIsbn(string str)
        {
            str = str.Replace("-", "");
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == 'X')
                {
                    _isbnNumber[i] = 10;
                }
                else
                {
                    _isbnNumber[i] = (int)char.GetNumericValue(str, i);
                }
            }
        }

    }
}
