using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanClinicAppointmentSystem.Model
{
    internal class Appointment
    {
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public DateTime Date { get; set; }
        public Appointment(Patient patient, Doctor doctor, DateTime date)
        {
            Patient = patient;
            Doctor = doctor;
            Date = date;
        }
        public override string ToString()
        {
            return $"Patient: {Patient.FullName} | Doctor: {Doctor.DrName} | Date: {Date.ToString("dd/MM/yyyy")} | Specialty: {Doctor.Specialty}";
        }

    }
}
