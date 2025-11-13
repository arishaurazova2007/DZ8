using System;
using System.Threading.Tasks;
using Tumakov8;
namespace DZ8.Task_Manage
{
    internal class Project
    {
        public string Description {  get; set; }
        public DateTime CompletionDates {  get; set; }
        public Person Initiator {  get; set; }
        public Person Teamlead {  get; set; }
        public Task ProjectTask {  get; set; }
        public ProjectStat Status {  get; set; }
        public Project(string description, DateTime completionDates, Person initiator, Person teamlead)
        {
            Description = description;
            CompletionDates = completionDates;
            Initiator = initiator;
            Teamlead = teamlead;
            Status = ProjectStat.Проект;
        }
        public void AddTask(Task task)
        {
            if (Status == ProjectStat.Проект)// только если проект ещё не запущен
            {
                ProjectTask = task;
                Console.WriteLine($"К проекту '{Description}' добавлена задача: {task.Description}");
            }
            else
            {
                Console.WriteLine("Невозможно добавить задачу.");
            }
        }
        public void StartProject()
        {
            if (ProjectTask != null)// если есть хотя бы одна задача
            {
                Status = ProjectStat.Исполнение;
                Console.WriteLine($"Проект '{Description}' переведен в статус 'Исполнение'.");
            }
            else
            {
                Console.WriteLine("Нельзя начать проект без задачи!");
            }
        }
        public void CheckCompletion()
        {
            if (ProjectTask != null && ProjectTask.Status == TaskStat.Выполнена)// если есть хотя бы одна задача и если задача выполнена
            {
                Status = ProjectStat.Закрыт;
                Console.WriteLine($"Проект '{Description}' закрыт.");
            }
            else
            {
                Console.WriteLine($"Проект '{Description}' еще не завершен.");
            }
        }
    }
}
