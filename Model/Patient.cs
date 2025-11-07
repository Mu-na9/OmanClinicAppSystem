using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanClinicAppointmentSystem.Model
{
        public class Patient
        {
            public string FullName { get; set; }
            public string PatientID { get; set; }
            public string PhoneNumber { get; set; }
            public Patient(string name, string PatientID , string phoneNumber)
            {
             
                FullName = FullName;
                PatientID = PatientID;
                PhoneNumber = phoneNumber;
            }
            public override string ToString()
            {
                return $"{FullName} (ID: {PatientID}, Phone: {PhoneNumber})";
            }
        }

    }