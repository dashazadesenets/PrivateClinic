using System;

namespace PrivateClinic.Models
{
    public class Admin : Patient
    {
        private int _accessLevel;

        public int AccessLevel
        {
            get => _accessLevel;
            set => _accessLevel = value;
        }

        public Admin(string login, string passwordHash, string phoneNumber, DateTime dateOfBirth, int accessLevel)
            : base(login, passwordHash, phoneNumber, dateOfBirth)
        {
            _accessLevel = accessLevel;
        }

        public void ViewClinicSchedule() { }
        public void AddDoctor(Doctor d) { }
        public void DeleteUser(int id) { }
    }
}