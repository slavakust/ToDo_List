using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ToDo_List
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            taskTextBox.Clear();
            if (taskDatePicker != null)
            {
                taskDatePicker.SelectedDate = DateTime.Today;
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string task = taskTextBox.Text;
            DateTime? selectedDate = taskDatePicker.SelectedDate;
            if (string.IsNullOrWhiteSpace(task))
                {
                MessageBox.Show("Введите описание задачи!");
                    taskTextBox.Focus();
                    return;
                }
            {
                string taskWithDate = $"{task} (до {selectedDate:dd.MM.yyyy})";
                taskListBox.Items.Add(taskWithDate);
                taskTextBox.Clear();
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (taskListBox.SelectedIndex != -1)
            {
                string selectedTask = taskListBox.SelectedItem.ToString();
                if (!string.IsNullOrEmpty(selectedTask))
                {
                    taskListBox.Items.Remove(selectedTask);
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления!");
            }
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (taskListBox.SelectedIndex != -1)
            {
                int selectedIndex = taskListBox.SelectedIndex;
                string task = taskListBox.SelectedItem.ToString();
                taskListBox.Items.RemoveAt(selectedIndex);
                taskListBox.Items.Insert(selectedIndex, "✓ " + task);
                var listBoxItem = taskListBox.ItemContainerGenerator.ContainerFromIndex(selectedIndex) as ListBoxItem;
                
            }
            else
            {
                MessageBox.Show("Выберите задачу!");
            }
        }
    }
}
