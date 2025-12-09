using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using demoproj1209.Model;

namespace demoproj1209.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    MainModel Model;
    public string NameInput { get; set; }
    public string AgeInput { get; set; }
    public string GenderInput { get; set; }
    public string EmailInput { get; set; }
    public ObservableCollection<Person> People { get; set; }
    public RelayCommand AddCommand { get; set; }
    public RelayCommand SaveCommand { get; set; }
    public RelayCommand LoadCommand { get; set; }
    public event EventHandler<PersonEventArgs> ChangeView;
    public event EventHandler GoBack;
    public MainViewModel(MainModel model)
    {
        Model = model;
        People = new ObservableCollection<Person>();
        model.PersonCreated += Model_PersonCreated;
        AddCommand = new RelayCommand(AddPerson);
        model.GeneratePerson(10);
        SaveCommand = new RelayCommand(() => { Model.Save("asd"); });
        LoadCommand = new RelayCommand(async () =>
        {
            List<Person> newPeople = await Model.Load("asd");
            foreach (Person person in newPeople)
            {
                person.RemoveCommand = new RelayCommand(() => {
                    People.Remove(person);
                    Model.people.Remove(person);
                });
                person.DescriptionCommand = new RelayCommand(() => {
                    ChangeView?.Invoke(this, new PersonEventArgs(person));
                });
                person.BackCommand = new RelayCommand(() =>
                {
                    GoBack?.Invoke(this, new EventArgs());
                });
                People.Add(person);
            }
        });
    }

    private void Model_PersonCreated(object? sender, PersonEventArgs e)
    {
        Person p = new Person(e.Person.Name, e.Person.Age, e.Person.Gender, e.Person.Email);

        p.RemoveCommand = new RelayCommand(() => {
            People.Remove(p);
        });

        p.DescriptionCommand = new RelayCommand(() => {
            ChangeView?.Invoke(this, new PersonEventArgs(p));
        });
        p.BackCommand = new RelayCommand(() =>
        {
            GoBack?.Invoke(this, new EventArgs());
        });

        People.Add(p);
    }

    private void AddPerson()
    {
        Person p = new Person(NameInput, int.Parse(AgeInput), GenderInput, EmailInput);

        p.RemoveCommand = new RelayCommand(() => {
            People.Remove(p);
        });

        p.DescriptionCommand = new RelayCommand(() => {
            ChangeView?.Invoke(this, new PersonEventArgs(p));
        });
        p.BackCommand = new RelayCommand(() =>
        {
            GoBack?.Invoke(this, new EventArgs());
        });

        People.Add(p);
    }
}
