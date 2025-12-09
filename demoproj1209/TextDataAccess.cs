using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using demoproj1209.Model;

namespace demoproj1209
{
    public class TextDataAccess : IDataAccess
    {
        public async Task<List<Person>> Load(string path)
        {
            List<Person> people = new List<Person>();
            using (StreamReader reader = new StreamReader(path))
            {
                try
                {
                    while (!reader.EndOfStream)
                    {
                        string line = await reader.ReadLineAsync();
                        string[] splitted = line.Split(';');
                        Person person = new Person(splitted[0], int.Parse(splitted[1]), splitted[2], splitted[3]);
                        people.Add(person);
                    }
                }
                catch (Exception ex)
                {

                }
            }
            return people;
        }
        public async Task Save(string path, List<Person> people)
        {
            using(StreamWriter writer = new StreamWriter(path))
            {
                try
                {
                    foreach (Person person in people)
                    {
                        await writer.WriteLineAsync(person.ToString());
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }
    }
}
