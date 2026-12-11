

namespace sem_1_lab_11_inventory_stacks
{
    public class ItemStack
    {
        public string Item { get; }
        public int Count { get; }
        public ItemStack(string item, int count)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                throw new ArgumentException("Название предмета не может быть пустым");
            }
            if (count <= 0)
            {
                throw new ArgumentException("Количество не может быть отрицательным или нулевым");
            }
            Item = item;
            Count = count;
        }
        public override string ToString()
        {
            return $"{Item} x{Count}";
        }
        public static ItemStack Parse(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                throw new ArgumentException("Пустая строка");
            }
            string[] stackInfo = line.Split('|');
            if (stackInfo.Length != 2)
            {
                throw new FormatException("Неправильный формат строки");
            }
            return new ItemStack(stackInfo[0], int.Parse(stackInfo[1]));
        }
        public static ItemStack operator +(ItemStack a, ItemStack b)
        {
            if (a.Item != b.Item)
            {
                throw new ArgumentException("Стопки разных предметов");
            }
            return new ItemStack(a.Item, a.Count + b.Count);
        }
        public static ItemStack? operator -(ItemStack a, int b)
        {
            if (b < 0)
            {
                throw new ArgumentException("Нельзя вычитать отрицательное число");
            }
            if (b > a.Count)
            {
                throw new ArgumentException("Нельзя вычесть больше чем есть в стопке");
            }
            if (b == a.Count)
            {
                return null;
            }
            return new ItemStack(a.Item, a.Count - b);
        }
        public static ItemStack? operator -(ItemStack a, ItemStack b)
        {
            if (a.Item != b.Item)
            {
                throw new ArgumentException("Стопки разных предметов");
            }
            return a - b.Count;
        }
        public static List<ItemStack> operator /(ItemStack a, int b)
        {
            if (b < 2)
            {
                throw new ArgumentException("Нельзя разделить меньше чем на 2 части");
            }
            if (b > a.Count)
            {
                throw new ArgumentException("Нельзя разделить на большее кол-о частей, чем есть в стопке");
            }
            int baseCount = a.Count / b;
            int remainder = a.Count % b;
            List<ItemStack> result = new();
            result.Add(new ItemStack(a.Item, baseCount + remainder));
            for (int i = 1; i < b; i++)
            {
                result.Add(new ItemStack(a.Item, baseCount));
            }
            return result;
        }
        public static bool operator ==(ItemStack? a, ItemStack? b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }
            if (a is null || b is null)
            {
                return false;
            }
            return a.Item == b.Item && a.Count == b.Count;
        }
        public static bool operator !=(ItemStack? a, ItemStack? b)
        {
            return !(a == b);
        }
        //компилятор просит переопределения 
        public override bool Equals(object? obj)
        {
            return obj is ItemStack other && this == other;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Item, Count);
        }
    }
    internal class Program
    {
        public static void ShowInventory(List<ItemStack> inventory)
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {inventory[i].ToString()}");
            }
        }
        public static List<ItemStack> ChooseTwoStacks(List<ItemStack> inventory, string curCase)
        {
            Console.Write("Введите номер первой стопки -> ");
            string firstStackIndex = Console.ReadLine();
            Console.Write("Введите номер второй стопки -> ");
            string secondStackIndex = Console.ReadLine();
            int parsedFirstIndex = int.Parse(firstStackIndex) - 1;
            int parsedSecondIndex = int.Parse(secondStackIndex) - 1;
            if (curCase == "2")
            {
                if (parsedFirstIndex == parsedSecondIndex)
                {
                    throw new ArgumentException("Нельзя сложить стопку саму с собой");
                }
            }
            ItemStack firtsStack = inventory[parsedFirstIndex];
            ItemStack secondStack = inventory[parsedSecondIndex];
            List<ItemStack> result = new();
            result.Add(firtsStack);
            result.Add(secondStack);
            return result;
        }
        static void Main(string[] args)
        {
            try
            {
                List<ItemStack> inventory = new();
                foreach (var line in File.ReadAllLines("stacks.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }
                    inventory.Add(ItemStack.Parse(line));
                }
                while (true)
                {

                    try
                    {

                        ShowInventory(inventory);
                        Console.WriteLine("Действия с инвентарем:\n1 - Создать новую стопку \n2 - Объединить стопки\n3 - Разделить стопку\n4 - Сравнить стопки\n5 - Вывести информацию о стопке\n6 - Уменьшить количество предметов в стопке\n0 - Выход");
                        string choice = Console.ReadLine();
                        switch (choice)
                        {
                            case "1":
                                Console.Write("Введите тип предмета -> ");
                                string item = Console.ReadLine();
                                Console.Write("Введите количество -> ");
                                string count = Console.ReadLine();
                                inventory.Add(new ItemStack(item, int.Parse(count)));
                                break;
                            case "2":
                                List<ItemStack> stacks = ChooseTwoStacks(inventory, "2");
                                inventory.Add(stacks[0] + stacks[1]);
                                inventory.Remove(stacks[0]);
                                inventory.Remove(stacks[1]);

                                break;
                            case "3":
                                Console.Write("Введите номер стопки -> ");
                                string stackIndex = Console.ReadLine();
                                Console.Write("На сколько частей разделить? -> ");
                                string partCount = Console.ReadLine();
                                ItemStack separatingStack = inventory[int.Parse(stackIndex) - 1];
                                inventory.AddRange(separatingStack / int.Parse(partCount));
                                inventory.Remove(separatingStack);
                                break;
                            case "4":
                                List<ItemStack> stacksForComparison = ChooseTwoStacks(inventory, "4");
                                if (stacksForComparison[0] == stacksForComparison[1])
                                {
                                    Console.WriteLine("Стопки равны");
                                    break;
                                }
                                Console.WriteLine("Стопки различны");
                                break;
                            case "5":
                                Console.Write("Введите номер стопки -> ");
                                string stackForInspectIndex = Console.ReadLine();
                                Console.WriteLine(inventory[int.Parse(stackForInspectIndex) - 1].ToString());
                                break;
                            case "6":
                                Console.Write("Введите номер стопки -> ");
                                string stackForSubstractionIndex = Console.ReadLine();
                                Console.Write("Сколько предметов вычесть? -> ");
                                string amount = Console.ReadLine();
                                ItemStack SubstractionStack = inventory[int.Parse(stackForSubstractionIndex) - 1];
                                ItemStack? updatedStack = SubstractionStack - int.Parse(amount);
                                inventory.Remove(SubstractionStack);
                                if (updatedStack != null)
                                {
                                    inventory.Add(updatedStack);
                                }
                                break;
                            case "0":
                                return;
                        }

                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        Console.WriteLine("Такой стопки нет в инвентаре");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка ввода");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Переполнение переменной");
                    }

                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл стартовых предметов не найден");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
