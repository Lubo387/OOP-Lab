using System;
using ClinicApp.Managers;
using ClinicApp.Models;
using ClinicApp.Utils;

namespace ClinicApp
{
    public class Clinic
    {
        public string Name { get; set; }
        public PatientManager Patients { get; }
        public DoctorManager Doctors { get; }
        public AppointmentManager Appointments { get; }
        public MedicalRecordManager MedicalRecords { get; }
        public BillingManager Billing { get; }
        public WaitingQueue<Patient> WaitingRoom { get; }
        public AnalyticsManager Analytics { get; }
        public ReportManager Reports { get; }
        public ReportManager Reports { get; }
        public TreatmentPlanManager TreatmentPlans { get; }
        public ClinicLogger Logger { get; }
        public ClinicExporter Exporter { get; }
        public SessionManager Session { get; }
        public PatientPassportWriter Passport { get; }
        public SessionEventTracker Tracker { get; }

        public Clinic(string name)
        {
            Name = name;
            Patients = new PatientManager();
            Doctors = new DoctorManager();
            Appointments = new AppointmentManager(Patients, Doctors);
            MedicalRecords = new MedicalRecordManager();
            Billing = new BillingManager(Appointments);
            WaitingRoom = new WaitingQueue<Patient>();
            Analytics = new AnalyticsManager(Appointments, Doctors, Patients);
            Reports = new ReportManager(Appointments, Doctors, Patients);
            Reports = new ReportManager(Appointments, Doctors, Patients);
            TreatmentPlans = new TreatmentPlanManager();
            Logger = new ClinicLogger();
            Exporter = new ClinicExporter(this);
            Session = new SessionManager();
            Passport = new PatientPassportWriter(this);
            Tracker = new SessionEventTracker(this);
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            Appointments.AppointmentBooked += Logger.OnAppointmentBooked;
            Appointments.AppointmentCancelled += Logger.OnAppointmentCancelled;
            Appointments.AppointmentCompleted += Logger.OnAppointmentCompleted;
            Appointments.UrgentAppointmentBooked += Logger.OnUrgentAppointmentBooked;
            Patients.PatientAdded += Logger.OnPatientAdded;
            Billing.PaymentReceived += Logger.OnPaymentReceived;
            TreatmentPlans.PlanCompleted += Logger.OnPlanCompleted;

            Patients.PatientAdded += Passport.OnPatientAdded;
            Appointments.AppointmentCompleted += Passport.OnAppointmentCompleted;
            TreatmentPlans.PlanCompleted += Passport.OnPlanCompleted;

            Patients.PatientAdded += Tracker.OnPatientAdded;
            Appointments.AppointmentBooked += Tracker.OnAppointmentBooked;
            Appointments.UrgentAppointmentBooked += Tracker.OnUrgentAppointmentBooked;
            Appointments.AppointmentCancelled += Tracker.OnAppointmentCancelled;
            Appointments.AppointmentCompleted += Tracker.OnAppointmentCompleted;
            Billing.PaymentReceived += Tracker.OnPaymentReceived;
            TreatmentPlans.PlanCompleted += Tracker.OnPlanCompleted;
        }

        public void DisplaySchedule(DateTime date)
        {
            Console.WriteLine(
                "=== Розклад на " + date.ToString("dd.MM.yyyy") + " ===");

            Appointments.DisplayList(Appointments.GetByDate(date));
        }

        public void GenerateReport()
        {
            int upcomingCount = Appointments.GetUpcoming().Length;

            Console.WriteLine("+==============================================+");
            Console.WriteLine("|  Звіт — " + Name);
            Console.WriteLine("+==============================================|");
            Console.WriteLine("|  Пацієнтів:          " + Patients.Count);
            Console.WriteLine("|  Лікарів:            " + Doctors.Count);
            Console.WriteLine("|  Майбутніх записів:  " + upcomingCount);
            Console.WriteLine("+==============================================|");
            Console.WriteLine("|  Навантаження лікарів (майбутні записи):");

            Doctor[] allDoctors = Doctors.GetAll();
            Appointment[] upcoming = Appointments.GetUpcoming();

            for (int i = 0; i < allDoctors.Length; i++)
            {
                int loadCount = 0;

                for (int j = 0; j < upcoming.Length; j++)
                {
                    if (upcoming[j].DoctorId == allDoctors[i].Id)
                        loadCount++;
                }

                Console.WriteLine(
                    "|    " +
                    allDoctors[i].FullName +
                    " (" +
                    ClinicFormatter.FormatSpeciality(allDoctors[i].Speciality) +
                    "): " +
                    loadCount +
                    " записів");
            }

            Console.WriteLine("+==============================================+");
        }
    }
}
