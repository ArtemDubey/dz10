//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
//var all_products = new Dictionary<string, double>
//{
//    ["apple"] = 50,
//    ["banana"] = 30,
//    ["orange"] = 20
//};
//List<string> product = ["apple", "banana", "orange"];
//double suma = 0;
//foreach (var item in product)
//{
//    suma += all_products[item];
//}
//Console.WriteLine($"Total price: {suma}");



















var queue = new Queue<string>();
var history = new Stack<string>();
queue.Enqueue("Оля");
queue.Enqueue("Ігор");
queue.Enqueue("Марія");
queue.Enqueue("Тарас");
while (true)
{
    Console.WriteLine("Меню банкіра");
    Console.WriteLine("1. Взяти клієнта");
    Console.WriteLine("2. Повернути клієнта назад у чергу");
    Console.WriteLine("3. Скасувати останню операцію");
    Console.WriteLine("4. Показати чергу");
    Console.WriteLine("5. Вихід");
    Console.Write("Ваш вибір: ");
    string vubir = Console.ReadLine();
    switch (vubir)
    {
        case "1":
            if (queue.Count > 0)
            {
                string client = queue.Dequeue();
                history.Push(client);
                Console.WriteLine($"Обслуговується клієнт: {client}");
            }
            else
            {
                Console.WriteLine("Черга порожня");
            }
            break;

        case "2":
            if (history.Count > 0)
            {
                string client = history.Pop();
                queue.Enqueue(client);
                Console.WriteLine($"Клієнт {client} повернутий у кінець черги");
            }
            else
            {
                Console.WriteLine("У вас зараз немає клієнта");
            }
            break;

        case "3":
            if (history.Count > 0)
            {
                string canceled = history.Pop();
                Console.WriteLine($"Операцію скасовано");
            }
            else
            {
                Console.WriteLine("У вас немає операцій яку можна скасувати");
            }
            break;

        case "4":
            Console.WriteLine("Поточна черга:");
            foreach (var client in queue)
            {
                Console.WriteLine($"-{client}");
            }
            break;

        case "5":
            Console.WriteLine("Завершення роботи");
            return;

        default:
            Console.WriteLine("Невірний вибір");
            break;
    }
}