using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demoproj1209.Model
{
    public class PersonEventArgs : EventArgs
    {
        public Person Person { get; private set; }
        public PersonEventArgs(Person person)
        {
            Person = person;
        }
    }
}
