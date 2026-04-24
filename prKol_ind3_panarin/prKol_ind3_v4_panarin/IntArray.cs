using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind3_v4_panarin
{
    public class IntArray
    {
        private ArrayList _data;

        public IntArray()
        {
            _data = new ArrayList();
        }

        public IntArray(int size)
        {
            _data = new ArrayList();
            for (int i = 0; i < size; i++)
            {
                _data.Add(0);
            }
        }

        public IntArray(int size, int min, int max)
        {
            Random rnd = new Random();
            _data = new ArrayList();
            for (int i = 0; i < size; i++)
            {
                int value = rnd.Next(min, max + 1);
                _data.Add(value);
            }
        }

        public int GetSize()
        {
            return _data.Count;
        }

        public int GetElement(int index)
        {
            if (index < 0 || index >= _data.Count)
            {
                throw new IndexOutOfRangeException($"Индекс {index} вне границ массива (0 - {_data.Count - 1})");
            }
            return (int)_data[index];
        }

        public void SetElement(int index, int value)
        {
            if (index < 0 || index >= _data.Count)
            {
                throw new IndexOutOfRangeException($"Индекс {index} вне границ массива (0 - {_data.Count - 1})");
            }
            _data[index] = value;
        }

        public IntArray Add(IntArray other)
        {
            if (this._data.Count != other._data.Count)
            {
                throw new ArgumentException("Массивы разного размера");
            }

            IntArray result = new IntArray(this._data.Count);
            for (int i = 0; i < _data.Count; i++)
            {
                int sum = (int)this._data[i] + (int)other._data[i];
                result._data[i] = sum;
            }
            return result;
        }

        public IntArray Subtract(IntArray other)
        {
            if (this._data.Count != other._data.Count)
            {
                throw new ArgumentException("Массивы разного размера");
            }

            IntArray result = new IntArray(this._data.Count);
            for (int i = 0; i < _data.Count; i++)
            {
                int diff = (int)this._data[i] - (int)other._data[i];
                result._data[i] = diff;
            }
            return result;
        }

        public IntArray MultiplyByNumber(int number)
        {
            IntArray result = new IntArray(this._data.Count);
            for (int i = 0; i < _data.Count; i++)
            {
                result._data[i] = (int)this._data[i] * number;
            }
            return result;
        }

        public void Resize(int newSize)
        {
            while (_data.Count > newSize)
            {
                _data.RemoveAt(_data.Count - 1);
            }
            while (_data.Count < newSize)
            {
                _data.Add(0);
            }
        }

        public override string ToString()
        {
            string result = "[";
            for (int i = 0; i < _data.Count; i++)
            {
                result += _data[i].ToString();
                if (i < _data.Count - 1)
                {
                    result += ", ";
                }
            }
            result += "]";
            return result;
        }
    }
}
