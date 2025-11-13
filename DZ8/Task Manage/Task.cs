using System;
using System.Threading.Tasks;
using Tumakov8;
namespace DZ8.Task_Manage
{
    internal class Task
    {
        public string Description {  get; set; }
        public DateTime CompletionDates {  get; set; }
        public Person Initiator {  get; set; }
        public Person Executor {  get; set; }
        public TaskStat Status {  get; set; }
        public Report TaskReport {  get; set; }
        public Task(string description, DateTime completionDates, Person initiator)
        {
            Description = description;
            CompletionDates = completionDates;
            Initiator = initiator;
            Status = TaskStat.Назначена;
        }
        public void TakeInWork(Person person)
        {
            Executor = person;
            Status = TaskStat.ВРаботе;
            Console.WriteLine($"{person.Name} взял задачу '{Description}' в работу.");
        }
        public void Delegate(Person newExecutor)
        {
            Executor = newExecutor;
            Status = TaskStat.Назначена;
            Console.WriteLine($"Задача '{Description}' передана {newExecutor.Name}.");
        }
        public void AssignExecutor(Person executor)
        {
            Executor = executor;
            Console.WriteLine($"Задача '{Description}' назначена {executor.Name}");
        }
        public void Complete(string reportText)
        {
            Status = TaskStat.НаПроверке;
            TaskReport = new Report(reportText, Executor);
            Console.WriteLine($"Задача '{Description}' выполнена и отправлена на проверку.");
        }
        public void ApproveReport()
        {
            Status = TaskStat.Выполнена;
            Console.WriteLine($"Отчет по задаче '{Description}' утвержден.");
        }
    }
}
