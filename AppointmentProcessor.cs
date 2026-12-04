using System;
using System.Collections.Generic;
using ClinicApp.Models;

namespace ClinicApp.Managers
{
    public class AppointmentProcessor
    {
        private readonly List<Action<Appointment>> _actions =
            new List<Action<Appointment>>();

        public AppointmentProcessor Run(Action<Appointment> action)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            _actions.Add(action);
            return this;
        }

        public AppointmentProcessor RunIf(
            Func<Appointment, bool> predicate,
            Action<Appointment> action)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            if (action == null)
                throw new ArgumentNullException(nameof(action));

            _actions.Add(appointment =>
            {
                if (predicate(appointment))
                    action(appointment);
            });

            return this;
        }

        public AppointmentProcessor Combine(
            Action<Appointment> first,
            Action<Appointment> second)
        {
            if (first == null)
                throw new ArgumentNullException(nameof(first));

            if (second == null)
                throw new ArgumentNullException(nameof(second));

            _actions.Add(appointment =>
            {
                first(appointment);
                second(appointment);
            });

            return this;
        }

        public void Execute(IEnumerable<Appointment> appointments)
        {
            if (appointments == null)
                throw new ArgumentNullException(nameof(appointments));

            foreach (Appointment appointment in appointments)
            {
                foreach (Action<Appointment> action in _actions)
                    action(appointment);
            }
        }

        public void Clear()
        {
            _actions.Clear();
        }
    }
}
