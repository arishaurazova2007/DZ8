using System;
namespace DZ8.Task_Manage
{
    internal class Report
    {
        public string Text { get; set; }
        public DateTime Date { get; set; }
        public Person Executor { get; set; }
        public Report(string text, Person executor)
        {
            Text = text;
            Date = DateTime.Now;
            Executor = executor;
        }
    }
}
