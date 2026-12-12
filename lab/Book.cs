public class Book {
    public string Title { get; private set; }
    public string Author { get; private set; }
    public int Pages { get; private set; }
    public bool IsTaken { get; private set; }

    public Book(string title, string author, int pages) {
        if (string.IsNullOrWhiteSpace(title)) {
            Title = "Без названия";
        } else {
            Title = title.Trim();
        }

        if (string.IsNullOrWhiteSpace(author)) {
            Author = "Неизвестен";
        } else {
            Author = author.Trim();
        }

        if (pages < 1) {
            Pages = 1;
        } else {
            Pages = pages;
        }

        IsTaken = false;
    }

    public void TakeBook() {
        IsTaken = true;
    }

    public void ReturnBook() {
        IsTaken = false;
    }

    public string GetInfo() {
        string status = IsTaken ? "На руках" : "В библиотеке";
        return $"Книга: «{Title}» ({Author})\nСтраниц: {Pages}\nСтатус: {status}";
    }
}