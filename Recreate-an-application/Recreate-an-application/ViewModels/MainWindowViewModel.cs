using Recreate_an_application.Repository;
using System.ComponentModel;
using System.Windows.Input;

namespace Recreate_an_application.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private string firstName = string.Empty;
        private string lastName = string.Empty;
        private DateOnly birthdayDate = new DateOnly();
        private short heightCm;
        private PersonRepository personRepository;

        public string FirstName
        {
            get
            {
                return this.firstName;
            }
            set
            {
                if (this.firstName != value)
                {
                    this.firstName = value;
                    OnPropertyChanged(nameof(this.FirstName));
                }
            }
        }

        public string LastName
        {
            get
            {
                return this.lastName;
            }
            set
            {
                if (this.lastName != value)
                {
                    this.lastName = value;
                    OnPropertyChanged(nameof(this.LastName));
                }
            }
        }

        public DateOnly BirthdayDate
        {
            get
            {
                return this.birthdayDate;
            }
            set
            {
                if (birthdayDate != value)
                {
                    this.birthdayDate = value;
                    OnPropertyChanged(nameof(this.BirthdayDate));
                }
            }
        }

        public short HeightCm
        {
            get
            {
                return this.heightCm;
            }
            set
            {
                if (this.heightCm != value)
                {
                    this.heightCm = value;
                    OnPropertyChanged(nameof(this.HeightCm));
                }
            }
        }

        public ICommand SaveButton_Command3 { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainWindowViewModel(PersonRepository personRepository)
        {
            this.personRepository = personRepository;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public void SaveButton_Command()
        {
            personRepository.AddNewPerson(
                this.firstName,
                this.lastName,
                this.birthdayDate,
                this.heightCm);

            OnPropertyChanged(nameof(SaveButton_Command));
        }

        public void LoadButton_Command()
        {

        }

        public void UpdateButton_Command()
        {
        }

        public void RemoveButton_Command()
        {

        }

        public void SelectFile_Command()
        {

        }
    }
}
