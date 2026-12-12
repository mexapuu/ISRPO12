Probe.Run();


Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.Heroes.Add(yaroslav);
guild.Heroes.Add(anastasia);
guild.Heroes.Add(artem);
guild.Heroes.Add(alexander);
guild.Heroes.Add(sergey);

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.Heroes.Count}");

if (guild.Heroes.Count > 0) {
    Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
    Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in guild.Heroes) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}


int strongCount = 0;
foreach (Hero hero in guild.Heroes) {
    if (hero.Health >= 120) {
        strongCount += 1;
    }
}
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");


if (guild.Heroes.Count > 0) {
    Hero strongest = guild.Heroes[0];
    foreach (Hero hero in guild.Heroes) {
        if (hero.Health > strongest.Health) {
            strongest = hero;
        }
    }
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}


if (guild.Heroes.Count > 0) {
    int totalHealth = 0;
    foreach (Hero hero in guild.Heroes) {
        totalHealth += hero.Health;
    }
    int averageHealth = totalHealth / guild.Heroes.Count;

    int aboveAverageCount = 0;
    foreach (Hero hero in guild.Heroes) {
        if (hero.Health > averageHealth) {
            aboveAverageCount += 1;
        }
    }
    Console.WriteLine($"Здоровье выше среднего ({averageHealth}): {aboveAverageCount}");
}

Console.WriteLine();


//  Личный проект: Библиотека 
Book book1 = new Book("Мастер и Маргарита", "М. А. Булгаков", 480);
Book book2 = new Book("Преступление и наказание", "Ф. М. Достоевский", 672);
Book book3 = new Book("Капитанская дочка", "А. С. Пушкин", 256);

Library library = new Library("Городская библиотека");
library.Books.Add(book1);
library.Books.Add(book2);
library.Books.Add(book3);

Book book4 = new Book("Война и мир", "Л. Н. Толстой", 1300);
library.Books.Add(book4);

Console.WriteLine($">>> {library.Name}: каталог <<<");
Console.WriteLine($"Всего книг: {library.Books.Count}");

if (library.Books.Count > 0) {
    Console.WriteLine($"Первая книга: {library.Books[0].Title}");
    Console.WriteLine($"Последняя книга: {library.Books[library.Books.Count - 1].Title}");
}


book1.TakeBook();

Console.WriteLine();
foreach (Book book in library.Books) {
    Console.WriteLine(book.GetInfo());
    Console.WriteLine();
}


int bigBooksCount = 0;
foreach (Book book in library.Books) {
    if (book.Pages >= 500) {
        bigBooksCount += 1;
    }
}
Console.WriteLine($"Крупных книг (от 500 страниц): {bigBooksCount}");