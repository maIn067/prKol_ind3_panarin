using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind3_v1_panarin
{
    public class PostalAddress
    {
        private ArrayList _parts;
        private bool _disposed = false;
        public PostalAddress()
        {
            _parts = new ArrayList();
            _parts.Add("");
            _parts.Add("");
            _parts.Add("");
            _parts.Add("");
            _parts.Add("");
            Console.WriteLine($"Создан пустой адрес");
        }
        public string GetFullAddress()
        {
            string country = (string)_parts[0];
            string city = (string)_parts[1];
            string street = (string)_parts[2];
            string building = (string)_parts[3];
            string apartment = (string)_parts[4];
            if (string.IsNullOrEmpty(country))
            {
                country = "------";
            }
            if (string.IsNullOrEmpty(city))
            {
                city = "------";
            }
            if (string.IsNullOrEmpty(street))
            {
                street = "------";
            }
            if (string.IsNullOrEmpty(building))
            {
                building = "------";
            }
            if (string.IsNullOrEmpty(apartment))
            {
                apartment = "------";
            }

            return $"{country}, г. {city}, ул. {street}, д. {building}, кв. {apartment}";
        }
        public PostalAddress(string country, string city, string street, string building, string apartment)
        {
            _parts = new ArrayList();
            _parts.Add(country);
            _parts.Add(city);
            _parts.Add(street);
            _parts.Add(building);
            _parts.Add(apartment);
            Console.WriteLine($"Создан адрес: {GetFullAddress()}");
        }
        public void SetCountry(string value)
        {
            if (CheckValue(value, "Страна"))
            {
                _parts[0] = value;
                Console.WriteLine($"Страна изменена: {value}");
            }
        }
        public void SetCity(string value)
        {
            if (CheckValue(value, "Город"))
            {
                _parts[1] = value;
                Console.WriteLine($"Город изменен: {value}");
            }
        }
        public void SetStreet(string value)
        {
            if (CheckValue(value, "Улица"))
            {
                _parts[2] = value;
                Console.WriteLine($"Улица изменена: {value}");
            }
        }
        public void SetBuilding(string value)
        {
            if (CheckValue(value, "Дом"))
            {
                _parts[3] = value;
                Console.WriteLine($"Дом изменен: {value}");
            }
        }
        public void SetApartment(string value)
        {
            if (CheckValue(value, "Квартира"))
            {
                _parts[4] = value;
                Console.WriteLine($"Квартира изменена: {value}");
            }
        }
        public string GetCountry()
        {
            string value = (string)_parts[0];
            if (string.IsNullOrEmpty(value))
            {
                return "------";
            }
            return value;
        }
        public void PrintInfo()
        {
            Console.WriteLine();
            Console.WriteLine("Информация об адресе");
            Console.WriteLine($"Страна:    {GetSafeString(0)}");
            Console.WriteLine($"Город:     {GetSafeString(1)}");
            Console.WriteLine($"Улица:     {GetSafeString(2)}");
            Console.WriteLine($"Дом:       {GetSafeString(3)}");
            Console.WriteLine($"Квартира:  {GetSafeString(4)}");
            Console.WriteLine($"Полный адрес:    {GetFullAddress()}");
            int filledCount = 0;
            foreach (string part in _parts)
            {
                if (string.IsNullOrEmpty(part) == false)
                {
                    filledCount++;
                }
            }
            Console.WriteLine($"Заполнено полей: {filledCount} из 5");
            Console.WriteLine("-----------------------\n");
        }
        private string GetSafeString(int index)
        {
            string value = (string)_parts[index];
            if (string.IsNullOrEmpty(value))
            {
                return "------";
            }
            return value;
        }
        private bool CheckValue(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine($"Ошибка: {fieldName} не может быть пустым");
                return false;
            }
            if (value.Length > 100)
            {
                Console.WriteLine($"Ошибка: {fieldName} слишком длинное");
                return false;
            }
            return true;
        }
        public void Dispose()
        {
            if (_disposed == false)
            {
                Console.WriteLine($"Уничтожен адрес: {GetFullAddress()}");
                _parts.Clear();
                _parts = null;
                _disposed = true;
            }
        }
    }
}
