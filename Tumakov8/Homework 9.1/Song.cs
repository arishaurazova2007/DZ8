using System;
namespace Tumakov8.Homework_9._1
{
    internal class Song
    {
        string name;// название песни
        string author;// автор песни
        Song prev;// ссылка на предыдущую песню

        // конструктор: название, автор. prev = null
        public Song(string name, string author)
        {
            this.name = name;
            this.author = author;
            this.prev = null;
        }

        // конструктор: название, автор, предыдущая песня
        public Song(string name, string author, Song prev)
        {
            this.name = name;
            this.author = author;
            this.prev = prev;
        }

        // пустой конструктор(чтобы не было ошибки при Song mySong = new Song();)
        //в классе не было конструктора без параметров, а C# не создает его автоматически, если добавить другие конструкторы с параметрами
        public Song()
        {
            this.name = "Неизвестная песня";
            this.author = "Неизвестный автор";
            this.prev = null;
        }

        // метод для заполнения поля name
        public void SetName(string name)
        {
            this.name = name;
        }

        // метод для заполнения поля author
        public void SetAuthor(string author)
        {
            this.author = author;
        }

        // метод для заполнения поля prev
        public void SetPrev(Song prev)
        {
            this.prev = prev;
        }

        // метод для печати названия песни и ее исполнителя
        public string Title()
        {
            return $"{name} — {author}";
        }

        // метод, который сравнивает между собой два объекта-песни
        public override bool Equals(object d)
        {
            if (d == null || !(d is Song)) return false;//если передан null или объект не типа Song, то false
            Song other = (Song)d;//явное преведение
            return this.name == other.name && this.author == other.author;
        }

        public override int GetHashCode()
        {
            return (name + author).GetHashCode();
        }
    }
}