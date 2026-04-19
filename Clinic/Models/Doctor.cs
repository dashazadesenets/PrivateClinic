using PrivateClinic.Models;

namespace PrivateClinic.Models
{
    public class Doctor
    {
        private string _fullName;
        private Specialization _specialization;
        private int _cabinet;

        public string FullName { get => _fullName; set => _fullName = value; }
        public Specialization Specialization { get => _specialization; set => _specialization = value; }
        public int Cabinet { get => _cabinet; set => _cabinet = value; }

        public Doctor(string fullName, Specialization specialization, int cabinet)
        {
            _fullName = fullName;
            _specialization = specialization;
            _cabinet = cabinet;
        }

        public void SetSchedule() { }
    }
}