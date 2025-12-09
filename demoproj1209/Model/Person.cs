using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace demoproj1209.Model
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }

        public RelayCommand RemoveCommand { get; set; }
        public RelayCommand DescriptionCommand { get; set; }
        public RelayCommand BackCommand { get; set; }

        public Person(string name, int age, string gender, string email)
        {
            Name = name;
            Age = age;
            Gender = gender;
            Email = email;
        }

        public override string ToString()
            {
                return $"{Name};{Age};{Gender};{Email}";
            }
        }
}
