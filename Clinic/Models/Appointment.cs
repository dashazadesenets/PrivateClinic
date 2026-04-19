using PrivateClinic.Models;
using System;

namespace PrivateClinic.Models
{
    public class Appointment
    {
        private DateTime _appointmentTime;
        private Doctor _doctor;
        private Patient _patient;
        private string _diagnosis;

        public DateTime AppointmentTime { get => _appointmentTime; set => _appointmentTime = value; }
        public Doctor Doctor { get => _doctor; set => _doctor = value; }
        public Patient Patient { get => _patient; set => _patient = value; }
        public string Diagnosis { get => _diagnosis; set => _diagnosis = value; }

        public Appointment(DateTime time, Doctor doctor, Patient patient)
        {
            _appointmentTime = time;
            _doctor = doctor;
            _patient = patient;
            _diagnosis = "Очікується...";
        }
    }
}