using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kollokvium
{
    public class Lesson
    {
        public string Label { get; set; }  // название предмета
        public int Number { get; set; }  // номер пары
        public int WeekNumber { get; set; }  // номер недели  (0 - чет, 1 - нечет)
        public WeekDay WeekDay { get; set; }  // день недели
        public string GroupNumber { get; set; }  // номер группы

        public Lesson() { }

        public Lesson(string label, int number, int weekNumber, WeekDay weekDay, string groupNumber)
        {
            Label = label;
            Number = number;
            WeekNumber = weekNumber;
            WeekDay = weekDay;
            GroupNumber = groupNumber;
        }

        public string GetWeekName()
        {
            if (WeekNumber == 0) return "Каждая";
            if (WeekNumber == 1) return "Первая";
            return "Вторая";
        }
    }
}
