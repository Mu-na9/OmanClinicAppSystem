using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanClinicAppointmentSystem.Model
{
    public interface OCAservice

    {
            void RegisterPatient();
            void AddDoctor();
            void SearchDoctorBySpecialty();
            void BookAppointment();
            void ViewPatientAppointments();
            void ViewAllAppointments();
 

    }
}
