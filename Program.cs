using OmanClinicAppointmentSystem.Model;

namespace OmanClinicAppointmentSystem
{
    internal class Program : OCAservice
    {
        
            static List<Patient> patients = new List<Patient>();
            static List<Doctor> doctors = new List<Doctor>();
            static List<Appointment> appointments = new List<Appointment>();

            static void Main()
            {
           
            OCAservice clinic = new Program(); 
           
            while (true)
            {
                DisplayMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();
             
                
                switch(choice) 
              
                {
                     
                    case "1": clinic.RegisterPatient();
                        break;
                       
                    case "2": clinic.AddDoctor();
                        break;
                    
                    case "3": clinic.SearchDoctorBySpecialty();
                        break;
                    
                    case "4": clinic.BookAppointment();
                        break;
                    
                    case "5": clinic.ViewPatientAppointments();
                        break;
                    
                    case "6": clinic.ViewAllAppointments();
                        break;
                    
                    case "7": Console.WriteLine("Thanks! And See You Next appointment."); 
                        return;
                    
                    default: Console.WriteLine(" Invalid choice ");
                        break;
                    }
                     Console.WriteLine(".-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.");
                }
            }

        static void DisplayMenu()
        {
            Console.WriteLine(".-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.");
            Console.WriteLine("\n     Welcome to Oman Clinic \n");
            Console.WriteLine("1. Register Patient\n2. Add Doctor\n3. Search Doctor\n4. Book Appointment\n5. View Patient Appointments\n6. View All\n7. Exit");
            Console.Write("Choice: ");
        }


        static Patient FindPatient(string id) => patients.FirstOrDefault(p => p.PatientID == id);
        static Doctor FindDoctor(string name) => doctors.FirstOrDefault(d => d.DrName == name);

        public void RegisterPatient()
        {
            Console.WriteLine("  Register Patient  ");
            Console.Write("Name: ");
            string name = Console.ReadLine();//.Trim();
            Console.Write("ID: ");
            string id = Console.ReadLine().Trim();
            Console.Write("Phone: ");
            string phone = Console.ReadLine().Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(id) || string.IsNullOrEmpty(phone) || FindPatient(id) != null)
            {
                Console.WriteLine("Invalid or duplicate data.");
                return;
            }
            patients.Add(new Patient(name, id, phone));
            Console.WriteLine("Registered!");
        }

        public void AddDoctor()
        {
            Console.WriteLine("Add Doctor ");
            Console.Write("Name: ");
            string name = Console.ReadLine().Trim();
            Console.Write("Specialty (Pediatrics/Cardiology/Dermatology): ");
            string specialtyInput = Console.ReadLine().Trim();
            Console.Write("Phone: ");
            string phone = Console.ReadLine().Trim();
            Specialty specialty;
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone) || FindDoctor(name) != null || !Enum.TryParse(specialtyInput, true, out specialty))
            {
                Console.WriteLine("Invalid data.");
                return;
            }
            doctors.Add(new Doctor(name, specialty, phone));
            Console.WriteLine("Added!");
        }

        public void SearchDoctorBySpecialty()
        {
            Console.WriteLine("Search Doctor ");
            Console.Write("Specialty: ");
            string specialtyInput = Console.ReadLine().Trim();
            Specialty specialty;
            if (!Enum.TryParse(specialtyInput, true, out specialty))
            {
                Console.WriteLine(" Invalid specialty.");
                return;
            }
            var found = doctors.Where(d => d.Specialty == specialty).ToList();
            if (found.Count == 0)
            {
                Console.WriteLine(" No doctors.");
                return;
            }
            Console.WriteLine(" Found:");
            found.ForEach(d => Console.WriteLine($"- {d.DrName} | Phone: {d.PhoneNumber}"));
        }
        public void BookAppointment()
        {
            Console.WriteLine(" Book Appointment ");
            Console.Write("Patient ID: ");
            string patientID = Console.ReadLine().Trim();
            Console.Write("Doctor Name: ");
            string doctorName = Console.ReadLine().Trim();
            Console.Write("Date (dd/mm/yyyy): ");
            string dateInput = Console.ReadLine().Trim();
            Patient patient = FindPatient(patientID);
            Doctor doctor = FindDoctor(doctorName);
            DateTime date;
            if (patient == null || doctor == null || !DateTime.TryParseExact(dateInput, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out date) ||
                appointments.Any(a => a.Doctor.DrName == doctorName && a.Date.Date == date.Date))
            {
                Console.WriteLine("Invalid or conflict.");
                return;
            }
            appointments.Add(new Appointment(patient, doctor, date));
            Console.WriteLine("Booked!");
        }
        public void ViewPatientAppointments()
        {
            Console.WriteLine("  View Patient Appointments  ");
            Console.Write("Patient ID: ");
            string patientID = Console.ReadLine().Trim();
            Patient patient = FindPatient(patientID);
            if (patient == null)
            {
                Console.WriteLine(" Not found.");
                return;
            }
            var appts = appointments.Where(a => a.Patient.PatientID == patientID).ToList();
            if (appts.Count == 0)
            {
                Console.WriteLine(" No appointments.");
                return;
            }
            Console.WriteLine($" For {patient.FullName}:");
            appts.ForEach(a => Console.WriteLine($"- {a.Date.ToString("dd/MM/yyyy")} | Doctor: {a.Doctor.DrName} | Specialty: {a.Doctor.Specialty}"));
        }

        public void ViewAllAppointments()
        {
            Console.WriteLine("  View All Appointment: ");
            if (appointments.Count == 0)
            {
                Console.WriteLine(" No Appointment ");
                return;
            }
            Console.WriteLine(" All: ");
            for (int i = 0; i < appointments.Count; i++)
               Console.WriteLine($"{i + 1}. {appointments[i]}");
        }




    }

}
