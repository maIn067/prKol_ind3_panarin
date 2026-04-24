using System.Collections;

namespace prKol_ind3_v4_panarin
{
    public partial class Form1 : Form
    {
        private ArrayList _arrays;
        public Form1()
        {
            InitializeComponent();
            _arrays = new ArrayList();
            UpdateComboBox();
            rtbOutput.ReadOnly = true;
            cmbArrays.Items.Add("Создать пустой");
            cmbArrays.Items.Add("Создать с нулями");
            cmbArrays.Items.Add("Создать случайный");
            cmbArrays.SelectedIndex = 0;
            
            btnCreate.Click += btnCreate_Click;
            btnGet.Click += btnGet_Click;
            btnSet.Click += btnSet_Click;
            btnAdd.Click += btnAdd_Click;
            btnSubtract.Click += btnSubtract_Click;
            btnMultiply.Click += btnMultiply_Click;
            btnResize.Click += btnResize_Click;
            btnDelete.Click += btnDelete_Click;
            btnShow.Click += btnShow_Click;
            btnExit.Click += btnExit_Click;
        }
        private void UpdateComboBox()
        {
            cmbArrays.Items.Clear();
            for (int i = 0; i < _arrays.Count; i++)
            {
                IntArray arr = (IntArray)_arrays[i];
                cmbArrays.Items.Add($"Массив {i}: {arr}");
            }
            if (cmbArrays.Items.Count > 0)
            {
                cmbArrays.SelectedIndex = 0;
            }
        }
        private IntArray GetSelectedArray()
        {
            if (cmbArrays.SelectedIndex < 0 || cmbArrays.SelectedIndex >= _arrays.Count)
            {
                rtbOutput.AppendText("Не выбран массив\n");
                return null;
            }
            return (IntArray)_arrays[cmbArrays.SelectedIndex];
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            int size;
            if (int.TryParse(txtInput1.Text, out size) == false || size <= 0)
            {
                rtbOutput.AppendText("Введите корректный размер\n");
                return;
            }
            int type;
            if (int.TryParse(txtInput2.Text, out type) == false || type < 0 || type > 2)
            {
                rtbOutput.AppendText("Тип: 0-пустой, 1-нули, 2-случайные\n");
                return;
            }
            IntArray arr;
            if (type == 0)
            {
                arr = new IntArray();
            }
            else if (type == 1)
            {
                arr = new IntArray(size);
            }
            else
            {
                Random rnd = new Random();
                arr = new IntArray(size, 0, 100);
            }
            _arrays.Add(arr);
            rtbOutput.AppendText($"Создан массив {_arrays.Count - 1}: {arr}\n");
            UpdateComboBox();
        }
        private void btnGet_Click(object sender, EventArgs e)
        {
            IntArray arr = GetSelectedArray();
            if (arr == null) return;
            int index;
            if (int.TryParse(txtInput1.Text, out index) == false)
            {
                rtbOutput.AppendText("Введите корректный индекс\n");
                return;
            }

            int value = arr.GetElement(index);
            rtbOutput.AppendText($"arr[{index}] = {value}\n");
        }
        private void btnSet_Click(object sender, EventArgs e)
        {
            IntArray arr = GetSelectedArray();
            if (arr == null) return;
            int index, value;
            if (int.TryParse(txtInput1.Text, out index) == false)
            {
                rtbOutput.AppendText("Введите корректный индекс\n");
                return;
            }
            if (int.TryParse(txtInput2.Text, out value) == false)
            {
                rtbOutput.AppendText("Введите корректное значение\n");
                return;
            }
            arr.SetElement(index, value);
            rtbOutput.AppendText($"Установлено arr[{index}] = {value}\n");
            UpdateComboBox();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (_arrays.Count < 2)
            {
                rtbOutput.AppendText("Нужно минимум 2 массива\n");
                return;
            }
            IntArray arr1 = (IntArray)_arrays[0];
            IntArray arr2 = (IntArray)_arrays[1];
            if (arr1.GetSize() != arr2.GetSize())
            {
                rtbOutput.AppendText("Массивы разного размера\n");
                return;
            }
            IntArray result = arr1.Add(arr2);
            _arrays.Add(result);
            rtbOutput.AppendText($"Результат сложения: {result}\n");
            UpdateComboBox();
        }
        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (_arrays.Count < 2)
            {
                rtbOutput.AppendText("Нужно минимум 2 массива\n");
                return;
            }
            IntArray arr1 = (IntArray)_arrays[0];
            IntArray arr2 = (IntArray)_arrays[1];
            if (arr1.GetSize() != arr2.GetSize())
            {
                rtbOutput.AppendText("Массивы разного размера\n");
                return;
            }
            IntArray result = arr1.Subtract(arr2);
            _arrays.Add(result);
            rtbOutput.AppendText($"Результат вычитания: {result}\n");
            UpdateComboBox();
        }
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            IntArray arr = GetSelectedArray();
            if (arr == null) return;
            int multiplier;
            if (int.TryParse(txtInput1.Text, out multiplier) == false)
            {
                rtbOutput.AppendText("Введите корректный множитель\n");
                return;
            }
            IntArray result = arr.MultiplyByNumber(multiplier);
            _arrays.Add(result);
            rtbOutput.AppendText($"Результат умножения: {result}\n");
            UpdateComboBox();
        }
        private void btnResize_Click(object sender, EventArgs e)
        {
            IntArray arr = GetSelectedArray();
            if (arr == null) return;

            int newSize;
            if (int.TryParse(txtInput1.Text, out newSize) == false || newSize <= 0)
            {
                rtbOutput.AppendText("Введите корректный размер\n");
                return;
            }
            arr.Resize(newSize);
            rtbOutput.AppendText($"Размер изменён: {arr}\n");
            UpdateComboBox();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cmbArrays.SelectedIndex < 0)
            {
                rtbOutput.AppendText("Не выбран массив\n");
                return;
            }
            _arrays.RemoveAt(cmbArrays.SelectedIndex);
            rtbOutput.AppendText("Массив удалён.\n");
            UpdateComboBox();
        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            rtbOutput.AppendText("\nВсе массивы\n");
            for (int i = 0; i < _arrays.Count; i++)
            {
                IntArray arr = (IntArray)_arrays[i];
                rtbOutput.AppendText($"Массив {i}: {arr}\n");
            }
            rtbOutput.AppendText("---------------\n");
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
