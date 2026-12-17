using ConsoleOfTask1;
using ConsoleOfTask2;
using ConsoleOfTask3;

using ConsoleMenuLib;

using System.Text;

ConsoleMenu.LabNumber = 6;
ConsoleMenu.SymbolFiller = '+';
ConsoleMenu.LabTasks = new List<StringBuilder>
{
    new StringBuilder("Создать однородную коллекцию List<T>"),
    new StringBuilder("Создать разнородную коллекцию List<T> по теме \"человек\""),
    new StringBuilder("Ввод-вывод хэш-таблицы по теме \"человек\"")
};
ConsoleMenu.Init();

while (true)
{
    Console.Clear();
    ConsoleMenu.WriteMenu();

    string? choosedTaskNumber = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(choosedTaskNumber))
        continue;

    switch (choosedTaskNumber)
    {
        case "1":
            Task1.Run();
            break;
        case "2":
            Task2.Run();
            break;
        case "3":
            Task3.Run();
            break;
    }
}