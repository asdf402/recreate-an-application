using Recreate_an_application.Models;

namespace Recreate_an_application.Repository
{
    public class PersonRepository
    {
        public PersonRepository()
        {
            Persons = new List<Person>();
        }

        public List<Person> Persons { get; private set; }

        public void AddNewPerson(
            string firstName,
            string lastName,
            DateOnly birthdayDate,
            short heightCm)
        {
            this.Persons.Add(new Person(
                firstName,
                lastName,
                birthdayDate,
                heightCm));
        }

        public void UpdatePerson(
            Person person,
            string updatedFirstName,
            string updatedLastName,
            DateOnly updatedBirthdayDate,
            short updatedHeightCm)
        {
            person.FirstName = updatedFirstName;
            person.LastName = updatedLastName;
            person.BirthdayDate = updatedBirthdayDate;
            person.HeightCm = updatedHeightCm;
        }

        public void RemovePerson(Person person)
        {
            this.Persons.Remove(person);
        }
    }
}
