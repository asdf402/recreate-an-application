namespace Recreate_an_application.Models
{
    public class Person
    {
        public Person(
            string firstName,
            string lastName,
            DateOnly birthdayDate,
            short heightCm)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.BirthdayDate = birthdayDate;
            this.HeightCm = heightCm;
        }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateOnly BirthdayDate { get; set; }

        public short HeightCm { get; set; }
    }
}
