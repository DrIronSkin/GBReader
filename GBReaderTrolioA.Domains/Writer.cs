using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBReaderTrolioA.Domains
{
    public class Writer
    {

        private readonly string _firstName;

        private readonly string _lastName;

        public Writer(string firstName, string lastName)
        {
                _firstName = firstName;
                _lastName = lastName;
        }


        public string WriterFullName => (_firstName + " " + _lastName).ToUpper();
        

    }
}
