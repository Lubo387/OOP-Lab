using System;
using System.Collections.Generic;
using System.Linq;
using ClinicApp.Models;

namespace ClinicApp.Managers
{
    public class AppointmentFilter
    {
        private Func<Appointment, bool>? _combined;

        public AppointmentFilter Add(Func<Appointment, bool> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            if (_combined == null)
            {
                _combined = predicate;
                return this;
            }

            Func<Appointment, bool> previous = _combined;
            _combined = appointment =>
                previous(appointment) && predicate(appointment);

            return this;
        }

        public AppointmentFilter And(Func<Appointment, bool> predicate)
        {
            return Add(predicate);
        }

        public AppointmentFilter Or(Func<Appointment, bool> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            if (_combined == null)
            {
                _combined = predicate;
                return this;
            }

            Func<Appointment, bool> previous = _combined;
            _combined = appointment =>
                previous(appointment) || predicate(appointment);

            return this;
        }

        public AppointmentFilter Negate()
        {
            if (_combined == null)
            {
                _combined = appointment => false;
                return this;
            }

            Func<Appointment, bool> previous = _combined;
            _combined = appointment => !previous(appointment);

            return this;
        }

        public IEnumerable<Appointment> Apply(
            IEnumerable<Appointment> source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            return _combined == null
                ? source
                : source.Where(_combined);
        }

        public void Reset()
        {
            _combined = null;
        }
    }
}
