// See https://aka.ms/new-console-template for more information
using System;

class Document
{
    public string Title { get; set; }
    public Document(string title)
    {
        Title = title;
    }
    public override string ToString()
    {
        return $"Документ: {Title}";
    }
}

class Order
{
    public string Name { get; set; }
    public Order(string name)
    {
        Name = name;
    }
    public override string ToString()
    {
        return $"Замовлення: {Name}";
    }
}

class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public Book(int id, string title)
    {
        Id = id;
        Title = title;
    }
    public override string ToString()
    {
        return $"Книга ID={Id}, Назва={Title}";
    }
}

class Program
{
    static void Main()
    {
        Stack<Document> documents = new Stack<Document>();
        documents.Push(new Document("Звіт"));
        documents.Push(new Document("Контракт"));
        documents.Push(new Document("Інструкція"));
        Console.WriteLine(documents.Peek());
        Console.WriteLine("Видалено: " + documents.Pop());
        Console.WriteLine("Верхній: " + documents.Peek());

        Console.WriteLine();

        Queue<Order> orders = new Queue<Order>();
        orders.Enqueue(new Order("Кава"));
        orders.Enqueue(new Order("Піца"));
        orders.Enqueue(new Order("Салат"));
        Console.WriteLine(orders.Peek());
        Console.WriteLine("Оброблено: " + orders.Dequeue());
        Console.WriteLine("Наступне: " + orders.Peek());

        Console.WriteLine();

        Dictionary<int, Book> books = new Dictionary<int, Book>();
        books.Add(1, new Book(1, "Музика"));
        books.Add(2, new Book(2, "1984"));
        books.Add(3, new Book(3, "Фінанси"));
        Console.WriteLine(books[2]);
        books.Remove(1);
        Console.WriteLine(books[3]);
    }
}

