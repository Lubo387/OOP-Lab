using System.Collections.Generic;
using System.Linq;
using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Extensions
{
    public static class DoctorExtensions
    {
        public static IEnumerable<Doctor> BySpeciality(
            this IEnumerable<Doctor> source,
            Speciality speciality)
        {
            return source.Where(doctor => doctor.Speciality == speciality);
        }

        public static IEnumerable<Doctor> Available(
            this IEnumerable<Doctor> source)
        {
            return source.Where(doctor => doctor.IsAvailableNow);
        }

        public static IEnumerable<Doctor> WithAppointments(
            this IEnumerable<Doctor> source,
            IEnumerable<Appointment> appointments)
        {
            Appointment[] allAppointments = appointments.ToArray();

            return source.Where(doctor =>
                allAppointments.Any(appointment =>
                    appointment.DoctorId == doctor.Id));
        }
    }
}
