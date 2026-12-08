
using Konsoll_ToDo;

AddTask newTask = new AddTask();
Menu menu = new Menu();
List<string> toDo = new List<string>();
int count = 0;

toDo.Add("test");
count += 1;

Console.WriteLine("Din to-do liste:");
if (toDo.Count == 0)
{
    Console.WriteLine("Listen din er tom.");
}
else
{
    foreach (string item in toDo)
    {
        Console.WriteLine($"  {count}. {item}");
    }
    menu.Show();
    var choice = Console.ReadLine();
    if (choice == "1") newTask.Add();
}
