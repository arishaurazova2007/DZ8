using System;
using DZ8.Task_Manage;
namespace DZ8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создаем участников проекта
            Person customer = new Person("Катя (заказчик)");
            Person teamLead = new Person("Инга (тимлид)");
            Person executor = new Person("Соня (исполнитель)");

            // Создаем проект
            Project project = new Project("Создание сайта", DateTime.Now.AddDays(30), customer, teamLead);
            // Создаем одну задачу
            Task task = new Task("Разработка главной страницы", DateTime.Now.AddDays(7), teamLead);
            // Добавляем задачу в проект
            project.AddTask(task);
            // Назначаем исполнителя
            task.AssignExecutor(executor);
            // Начинаем проект
            project.StartProject();
            // Исполнитель берет задачу в работу
            task.TakeInWork(executor);
            // Исполнитель выполняет задачу
            task.Complete("Главная страница сайта готова.");
            // Тимлид проверяет и утверждает отчет
            task.ApproveReport();
            // Проверяем завершение проекта
            project.CheckCompletion();
        }
    }
}
