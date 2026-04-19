using System;

namespace PrivateClinic.Models
{
    public class Patient
    {
        private string _login;
        private string _passwordHash;
        private string _phoneNumber;
        private DateTime _dateOfBirth;

        public string Login { get => _login; set => _login = value; }
        public string PasswordHash { get => _passwordHash; set => _passwordHash = value; }
        public string PhoneNumber { get => _phoneNumber; set => _phoneNumber = value; }
        public DateTime DateOfBirth { get => _dateOfBirth; set => _dateOfBirth = value; }

        public Patient(string login, string passwordHash, string phoneNumber, DateTime dateOfBirth)
        {
            _login = login;
            _passwordHash = passwordHash;
            _phoneNumber = phoneNumber;
            _dateOfBirth = dateOfBirth;
        }

        public bool Authorization() => true;
        public void ViewListOfDoctors() { }
        public void Appointment(Doctor doctor, DateTime time) { }
        public string ViewMedicalHistory() => "Історія порожня";
    }
}