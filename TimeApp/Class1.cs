using System;

namespace TimeApp
{
    public class Time
    {

        private int h;
        private int m;
        private int s;


        public int Hours
        {
            get
            {
                return h;
            }
            set
            {
                if (value < 0 || value > 23)
                {
                    throw new Exception("Ошибка: часы должны быть от 0 до 23");
                }
                else
                {
                    h = value;
                }
            }
        }

        public int Minutes
        {
            get
            {
                return m;
            }
            set
            {
                if (value < 0 || value > 59)
                {
                    throw new Exception("Ошибка: минуты должны быть от 0 до 59");
                }
                else
                {
                    m = value;
                }
            }
        }


        public int Seconds
        {
            get
            {
                return s;
            }
            set
            {
                if (value < 0 || value > 59)
                {
                    throw new Exception("Ошибка: секунды должны быть от 0 до 59");
                }
                else
                {
                    s = value;
                }
            }
        }


        public Time(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }


        public void AddTime(int addH, int addM, int addS)
        {
            int totalSec = (Hours * 3600) + (Minutes * 60) + Seconds;

            totalSec = totalSec + (addH * 3600) + (addM * 60) + addS;

            while (totalSec < 0)
            {
                totalSec = totalSec + 86400;
            }

            Hours = (totalSec / 3600) % 24;
            Minutes = (totalSec / 60) % 60;
            Seconds = totalSec % 60;
        }

        public void AddMinutes(int addM)
        {
            AddTime(0, addM, 0);
        }

        public void AddSeconds(int addS)
        {
            AddTime(0, 0, addS);
        }

        public static Time operator +(Time t1, Time t2)
        {
            Time result = new Time(t1.Hours, t1.Minutes, t1.Seconds);
            result.AddTime(t2.Hours, t2.Minutes, t2.Seconds);

            return result;
        }

        public static Time operator -(Time t1, Time t2)
        {
            Time result = new Time(t1.Hours, t1.Minutes, t1.Seconds);
            result.AddTime(-t2.Hours, -t2.Minutes, -t2.Seconds);

            return result;
        }

        public int ToSeconds()
        {
            int result = (Hours * 3600) + (Minutes * 60) + Seconds;
            return result;
        }


        public static bool operator ==(Time t1, Time t2)
        {
            if (t1.ToSeconds() == t2.ToSeconds())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool operator !=(Time t1, Time t2)
        {
            if (t1.ToSeconds() != t2.ToSeconds())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool operator >(Time t1, Time t2)
        {
            if (t1.ToSeconds() > t2.ToSeconds())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool operator <(Time t1, Time t2)
        {
            if (t1.ToSeconds() < t2.ToSeconds())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}