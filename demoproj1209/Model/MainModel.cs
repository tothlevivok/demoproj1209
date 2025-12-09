using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demoproj1209.Model
{
    public  class MainModel
    {
        private IDataAccess _dataAccess;
        public event EventHandler<PersonEventArgs> PersonCreated;
        public List<Person> people = new List<Person>();
        public MainModel(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public void GeneratePerson(int num)
        {
            for (int i = 0; i < num; i++)
            {
                string name = "jani" + i.ToString();
                int age = i;
                string gen = i % 2 == 0 ? "férfi" : "nő";
                string gender = gen;
                string emailEnd = i % 2 == 0 ? "com" : "hu";
                string email = "jani" + i + "@jani." + emailEnd;
                Person person = new Person(name, age, gender, email);
                people.Add(person);
                PersonCreated?.Invoke(this, new PersonEventArgs(person));
            }
        }

        public async Task<List<Person>> Load(string path)
        {
            List<Person> newPeople = await _dataAccess.Load("C:\\Users\\toth.levente\\source\\repos\\demoproj1209\\demoproj1209\\bin\\Debug\\net8.0\\asd.txt");
            foreach (Person person in newPeople)
            {
                people.Add(person);
            }
            return people;
        }

        public async Task Save(string path)
        {
            await _dataAccess.Save("C:\\Users\\toth.levente\\source\\repos\\demoproj1209\\demoproj1209\\bin\\Debug\\net8.0\\asd.txt", people);
        }
    }
}
