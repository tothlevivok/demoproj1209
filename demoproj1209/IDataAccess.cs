using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using demoproj1209.Model;

namespace demoproj1209
{
    public interface IDataAccess
    {
        //void
        Task Save(string path, List<Person> people);
        //lista
        Task<List<Person>> Load(string path);
    }
}
