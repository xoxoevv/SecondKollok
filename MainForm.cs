using System;
using System.Linq;
using System.Windows.Forms;
using Kollokvium.Models;

namespace Kollokvium
{
    public partial class MainForm : Form
    {
        private Schedule schedule;
        private string fileName = "schedule.json";

        public MainForm()
        {
            InitializeComponent();

            schedule = new Schedule("Математический факультет");
            schedule.Add(new Lesson("Матанализ", 1, 0, WeekDay.Tuesday, "21"));
            schedule.Add(new Lesson("Алгебра", 2, 2, WeekDay.Tuesday, "21"));

            string[] days = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };

            comboBoxDay.Items.Clear();
            comboBoxDay.Items.AddRange(days);
            comboBoxDay.SelectedIndex = 0;

            ShowAll();
        }
        private WeekDay GetSelectedDay()
        {
            switch (comboBoxDay.SelectedIndex)
            {
                case 0: return WeekDay.Monday;
                case 1: return WeekDay.Tuesday;
                case 2: return WeekDay.Wednesday;
                case 3: return WeekDay.Thursday;
                case 4: return WeekDay.Friday;
                case 5: return WeekDay.Saturday;
                default: return WeekDay.Monday;
            }
        }

        private string GetDayName(WeekDay day)
        {
            switch (day)
            {
                case WeekDay.Monday: return "Понедельник";
                case WeekDay.Tuesday: return "Вторник";
                case WeekDay.Wednesday: return "Среда";
                case WeekDay.Thursday: return "Четверг";
                case WeekDay.Friday: return "Пятница";
                case WeekDay.Saturday: return "Суббота";
                default: return "";
            }
        }

        private void ShowAll()
        {
            dataGridViewLessons.DataSource = null;
            dataGridViewLessons.DataSource = schedule.Lessons.Select(l => new
            {
                Предмет = l.Label,
                Номер = l.Number,
                День = GetDayName(l.WeekDay),
                Неделя = l.GetWeekName(),
                Группа = l.GroupNumber
            }).ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLabel.Text))
            {
                MessageBox.Show("Введите название предмета!");
                return;
            }

            int number;
            if (!int.TryParse(textBoxNumber.Text, out number))
            {
                MessageBox.Show("Номер пары должен быть числом!");
                return;
            }

            int week;
            if (!int.TryParse(textBoxWeek.Text, out week) || week < 0 || week > 2)
            {
                MessageBox.Show("Неделя должна быть 0, 1 или 2!");
                return;
            }

            WeekDay day = GetSelectedDay();

            schedule.Add(new Lesson(textBoxLabel.Text, number, week, day, textBoxGroup.Text));
            ShowAll();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            schedule.Save(fileName);
            MessageBox.Show("Расписание сохранено в " + fileName);
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            schedule = Schedule.Load(fileName);
            ShowAll();
            MessageBox.Show("Расписание загружено");
        }

        private void buttonQuery1_Click(object sender, EventArgs e)
        {
            WeekDay day = GetSelectedDay();

            var result = from l in schedule.Lessons
                         where l.WeekDay == day
                         select new
                         {
                             Предмет = l.Label,
                             Номер = l.Number,
                             День = GetDayName(l.WeekDay),
                             Неделя = l.GetWeekName(),
                             Группа = l.GroupNumber
                         };

            dataGridViewLessons.DataSource = null;
            dataGridViewLessons.DataSource = result.ToList();
        }

        private void buttonQuery2_Click(object sender, EventArgs e)
        {
            var result = schedule.Lessons
                .OrderBy(l => l.GroupNumber)
                .ThenBy(l => l.WeekDay)
                .Select(l => new
                {
                    Группа = l.GroupNumber,
                    День = GetDayName(l.WeekDay),
                    Предмет = l.Label,
                    Номер = l.Number,
                    Неделя = l.GetWeekName()
                });

            dataGridViewLessons.DataSource = null;
            dataGridViewLessons.DataSource = result.ToList();
        }

        private void buttonQuery3_Click(object sender, EventArgs e)
        {
            var result = schedule.Lessons
                .GroupBy(l => l.Label)
                .Select(g => new
                {
                    Предмет = g.Key,
                    Количество = g.Count(),
                    Группы = string.Join(", ", g.Select(l => l.GroupNumber).Distinct()),
                    Дни = string.Join(", ", g.Select(l => GetDayName(l.WeekDay)).Distinct())
                });

            dataGridViewLessons.DataSource = null;
            dataGridViewLessons.DataSource = result.ToList();
        }
    }
}