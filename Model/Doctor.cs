using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanClinicAppointmentSystem.Model
{
    public class Doctor
    {
        public string DrName { get; set; }
        public Specialty Specialty { get; set; }
        public string PhoneNumber { get; set; }
        public Doctor(string name, Specialty specialty, string phoneNumber)
        {
            DrName = name;
            Specialty = specialty;
            PhoneNumber = phoneNumber;
        }
        public override string ToString()
        {
            return $"{DrName} | Specialty: {Specialty} | Phone: {PhoneNumber}";
        }
    }
}

