using System;
using System.Collections.Generic;
using System.Linq;
using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Extensions
{
    public static class PatientExtensions
    {
        public static IEnumerable<Patient> Adults(
            this IEnumerable<Patient> source)
        {
            return source.Where(patient => patient.Age >= 18);
        }

        public static IEnumerable<Patient> ByBloodType(
            this IEnumerable<Patient> source,
            BloodType bloodType)
        {
            return source.Where(patient => patient.BloodType == bloodType);
        }

        public static IEnumerable<Patient> WithAppointments(
            this IEnumerable<Patient> source,
            IEnumerable<Appointment> appointments)
        {
            Appointment[] allAppointments = appointments.ToArray();

            return source.Where(patient =>
                allAppointments.Any(appointment =>
                    appointment.PatientId == patient.Id));
        }
    }
}
