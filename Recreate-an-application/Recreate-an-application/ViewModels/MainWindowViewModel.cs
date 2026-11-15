using System.ComponentModel;

namespace Recreate_an_application.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private string firstName = string.Empty;
        private string lastName = string.Empty;
        private DateOnly birthdayDate = new DateOnly();
        private short heightCm;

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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public void SaveButton_Command()
        {
            
        }

        public void LoadButton_Command()
        {

        }
    }
}
