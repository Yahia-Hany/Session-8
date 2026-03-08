using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8
{
    internal class Duration
    {
        int hours;
        int minutes;
        int seconds;
        public Duration(int Hours, int Minutes, int Seconds)
        {
            hours = Hours;
            minutes = Minutes;
            seconds = Seconds;

        }
        public Duration(int Seconds) 
        {
            hours = Seconds / 3600;
            Seconds %= 3600;
            minutes = Seconds / 60;
            seconds = Seconds % 60;
        }
        public override string ToString()
        {
            return $"Duration: {hours} hours, {minutes} minutes, {seconds} seconds";
        }

        public override bool Equals(object obj)
        {
            Duration other = obj as Duration;
            if (this.hours ==other.hours && this.minutes == other.minutes && this.seconds == other.seconds )
                return true;
            return false;
        }
        public override int GetHashCode() 
        {
            return hours.GetHashCode() ^ minutes.GetHashCode() ^ seconds.GetHashCode();
        }
        public static Duration operator +(Duration d1, Duration d2)
        {
            int totalSeconds = d1.seconds + d2.seconds;
            int totalMinutes = d1.minutes + d2.minutes;
            int totalHours = d1.hours + d2.hours;
            
            if (totalSeconds >= 60)
            {
                totalMinutes += totalSeconds / 60;
                totalSeconds %= 60;
            }
            
            if (totalMinutes >= 60)
            {
                totalHours += totalMinutes / 60;
                totalMinutes %= 60;
            }
            
            return new Duration(totalHours, totalMinutes, totalSeconds);
        }
        public static Duration operator +(Duration d1, int seconds)
        {
            int totalSeconds = d1.seconds + seconds;
            int totalMinutes = d1.minutes;
            int totalHours = d1.hours;
            if (totalSeconds >= 60)
            {
                totalMinutes += totalSeconds / 60;
                totalSeconds %= 60;
            }
            if (totalMinutes >= 60)
            {
                totalHours += totalMinutes / 60;
                totalMinutes %= 60;
            }
            return new Duration(totalHours, totalMinutes, totalSeconds);
        }
        public static Duration operator +(int seconds, Duration d1)
        {
            int totalSeconds = d1.seconds + seconds;
            int totalMinutes = d1.minutes;
            int totalHours = d1.hours;
            if (totalSeconds >= 60)
            {
                totalMinutes += totalSeconds / 60;
                totalSeconds %= 60;
            }
            if (totalMinutes >= 60)
            {
                totalHours += totalMinutes / 60;
                totalMinutes %= 60;
            }
            return new Duration(totalHours, totalMinutes, totalSeconds);
        }
        public static Duration operator ++(Duration d1)
        {
            int totalSeconds = d1.seconds;
            int totalMinutes = d1.minutes +1;
            int totalHours = d1.hours;
            if (totalMinutes >= 60)
            {
                totalHours += totalMinutes / 60;
                totalMinutes %= 60;
            }
            return new Duration(totalHours, totalMinutes, totalSeconds);
        }
        public static Duration operator --(Duration d1)
        {
            int totalSeconds = d1.seconds;
            int totalMinutes = d1.minutes - 1;
            int totalHours = d1.hours;
            if (totalMinutes < 0)
            {
                totalHours -= 1;
                totalMinutes += 60;
            }
            return new Duration(totalHours, totalMinutes, totalSeconds);
        }

        public static Duration operator -(Duration d1, Duration d2)
        {
            int totalSeconds = d1.seconds - d2.seconds;
            int totalMinutes = d1.minutes - d2.minutes;
            int totalHours = d1.hours - d2.hours;
            if (totalSeconds < 0)
            {
                totalMinutes -= 1;
                totalSeconds += 60;
            }
            if (totalMinutes < 0)
            {
                totalHours -= 1;
                totalMinutes += 60;
            }
            return new Duration(totalHours, totalMinutes, totalSeconds);
        }

        public static bool operator >(Duration d1, Duration d2)
        {
            int totalSeconds1 = d1.hours * 3600 + d1.minutes * 60 + d1.seconds;
            int totalSeconds2 = d2.hours * 3600 + d2.minutes * 60 + d2.seconds;

            return totalSeconds1 > totalSeconds2;
        }

        public static bool operator <(Duration d1, Duration d2)
        {
            int totalSeconds1 = d1.hours * 3600 + d1.minutes * 60 + d1.seconds;
            int totalSeconds2 = d2.hours * 3600 + d2.minutes * 60 + d2.seconds;

            return totalSeconds1 < totalSeconds2;
        }

        public static bool operator >=(Duration d1, Duration d2)
        {
            int totalSeconds1 = d1.hours * 3600 + d1.minutes * 60 + d1.seconds;
            int totalSeconds2 = d2.hours * 3600 + d2.minutes * 60 + d2.seconds;
            return totalSeconds1 >= totalSeconds2;
        }
        public static bool operator <=(Duration d1, Duration d2)
        {
            int totalSeconds1 = d1.hours * 3600 + d1.minutes * 60 + d1.seconds;
            int totalSeconds2 = d2.hours * 3600 + d2.minutes * 60 + d2.seconds;
            return totalSeconds1 <= totalSeconds2;
        }
    }


    }

