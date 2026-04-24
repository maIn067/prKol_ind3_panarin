using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind3_v1_panarin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Почтовые адреса организаций: ");
            ArrayList addresses = new ArrayList();
            while (true)
            {
                Console.WriteLine("\nВыберете действие: ");
                Console.WriteLine("1 - Создать новый пустой адрес");
                Console.WriteLine("2 - Создать новый адрес с данными");
                Console.WriteLine("3 - Изменить часть адреса");
                Console.WriteLine("4 - Показать все адреса");
                Console.WriteLine("5 - Удалить адрес");
                Console.WriteLine("6 - Фильтр по стране (LINQ)");
                Console.WriteLine("7 - Группировка по странам (LINQ)");
                Console.WriteLine("8 - Кол-во заполненных полей каждого адреса (LINQ)");
                Console.WriteLine("0 - Выход");
                Console.WriteLine("Введите ваш выбор: ");
                string choice = Console.ReadLine();
                Console.WriteLine();
                switch (choice)
                {
                    case "1":
                        PostalAddress emptyAddr = new PostalAddress();
                        addresses.Add(emptyAddr);
                        Console.WriteLine($"Адрес добавлен в список. Всего адресов: {addresses.Count}");
                        break;
                    case "2":
                        Console.WriteLine("Введите страну: ");
                        string country = Console.ReadLine();
                        Console.WriteLine("Введите город: ");
                        string city = Console.ReadLine();
                        Console.WriteLine("Введите улицу: ");
                        string street = Console.ReadLine();
                        Console.WriteLine("Введите дом: ");
                        string building = Console.ReadLine();
                        Console.WriteLine("Введите квартиру: ");
                        string apartment = Console.ReadLine();
                        PostalAddress newAddr = new PostalAddress(country, city, street, building, apartment);
                        addresses.Add(newAddr);
                        Console.WriteLine($"Адрес добавлен в список. Всего адресов: {addresses.Count}");
                        break;
                    case "3":
                        if (addresses.Count == 0)
                        {
                            Console.WriteLine("Список адресов пуст!");
                            break;
                        }
                        Console.WriteLine("Какой адрес редактировать?");
                        for (int i = 0; i < addresses.Count; i++)
                        {
                            PostalAddress a = (PostalAddress)addresses[i];
                            Console.WriteLine($"{i + 1} - {a.GetFullAddress()}");
                        }
                        Console.Write("Номер: ");
                        int editIndex = Convert.ToInt32(Console.ReadLine()) - 1;
                        if (editIndex < 0 || editIndex >= addresses.Count)
                        {
                            Console.WriteLine("Неверный номер");
                            break;
                        }

                        PostalAddress editAddr = (PostalAddress)addresses[editIndex];

                        Console.WriteLine("Что изменить?");
                        Console.WriteLine("1 - Страна");
                        Console.WriteLine("2 - Город");
                        Console.WriteLine("3 - Улица");
                        Console.WriteLine("4 - Дом");
                        Console.WriteLine("5 - Квартира");
                        Console.Write("Выбор: ");
                        string partChoice = Console.ReadLine();

                        Console.Write("Введите новое значение: ");
                        string newValue = Console.ReadLine();

                        switch (partChoice)
                        {
                            case "1":
                                editAddr.SetCountry(newValue);
                                break;
                            case "2":
                                editAddr.SetCity(newValue);
                                break;
                            case "3":
                                editAddr.SetStreet(newValue);
                                break;
                            case "4":
                                editAddr.SetBuilding(newValue);
                                break;
                            case "5":
                                editAddr.SetApartment(newValue);
                                break;
                            default:
                                Console.WriteLine("Неверный выбор");
                                break;
                        }
                        break;
                    case "4":
                        if (addresses.Count == 0)
                        {
                            Console.WriteLine("Список адресов пуст");
                            break;
                        }
                        for (int i = 0; i < addresses.Count; i++)
                        {
                            PostalAddress a = (PostalAddress)addresses[i];
                            Console.WriteLine($"\nАдрес {i + 1}");
                            a.PrintInfo();
                        }
                        break;
                    case "5":
                        if (addresses.Count == 0)
                        {
                            Console.WriteLine("Список адресов пуст");
                            break;
                        }
                        Console.WriteLine("Какой адрес удалить?");
                        for (int i = 0; i < addresses.Count; i++)
                        {
                            PostalAddress a = (PostalAddress)addresses[i];
                            Console.WriteLine($"{i + 1} - {a.GetFullAddress()}");
                        }
                        Console.Write("Номер: ");
                        int delIndex = Convert.ToInt32(Console.ReadLine()) - 1;
                        if (delIndex < 0 || delIndex >= addresses.Count)
                        {
                            Console.WriteLine("Неверный номер");
                            break;
                        }
                        PostalAddress delAddr = (PostalAddress)addresses[delIndex];
                        delAddr.Dispose();
                        addresses.RemoveAt(delIndex);
                        Console.WriteLine($"Адрес удалён. Всего адресов: {addresses.Count}");
                        break;
                    case "6":
                        if (addresses.Count == 0)
                        {
                            Console.WriteLine("Список адресов пуст");
                            break;
                        }
                        Console.Write("Введите страну для поиска: ");
                        string searchCountry = Console.ReadLine();
                        var filtered = addresses.Cast<PostalAddress>()
                            .Where(a => a.GetCountry().ToLower() == searchCountry.ToLower());
                        Console.WriteLine($"\nАдреса в стране \"{searchCountry}\":");
                        int foundCount = 0;
                        foreach (PostalAddress a in filtered)
                        {
                            Console.WriteLine($"  {a.GetFullAddress()}");
                            foundCount++;
                        }
                        if (foundCount == 0)
                        {
                            Console.WriteLine("Ничего не найдено");
                        }
                        break;
                    case "7":
                        if (addresses.Count == 0)
                        {
                            Console.WriteLine("Список адресов пуст");
                            break;
                        }
                        Console.WriteLine("\nГруппировка адресов по странам:");
                        var groups = addresses.Cast<PostalAddress>()
                            .GroupBy(a => a.GetCountry());
                        foreach (var group in groups)
                        {
                            Console.WriteLine($"\n{group.Key}: {group.Count()} шт.");
                            foreach (PostalAddress a in group)
                            {
                                Console.WriteLine($"  {a.GetFullAddress()}");
                            }
                        }
                        break;
                    case "8":
                        if (addresses.Count == 0)
                        {
                            Console.WriteLine("Список адресов пуст");
                            break;
                        }
                        Console.WriteLine("\nКоличество заполненных полей у каждого адреса:");
                        var counts = addresses.Cast<PostalAddress>()
                            .Select(a => new
                            {
                                Address = a.GetFullAddress(),
                                FilledCount = a.GetFullAddress().Split(new string[] { "------" }, StringSplitOptions.None).Length - 1
                            });
                        foreach (var item in counts)
                        {
                            int filled = 5 - item.FilledCount;
                            Console.WriteLine($"{item.Address} заполнено {filled} из 5 полей");
                        }
                        break;
                    case "0":
                        Console.WriteLine("Уничтожение всех адресов");
                        foreach (PostalAddress a in addresses)
                        {
                            a.Dispose();
                        }
                        addresses.Clear();
                        Console.WriteLine("Готово");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }

        }
    }
}    


