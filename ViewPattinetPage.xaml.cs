using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Linq;
using TLMS.Classes;
using Button = System.Windows.Controls.Button;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MessageBox = System.Windows.MessageBox;

namespace HMS.SaveData.Patient
{
    
    public partial class ViewPattinetPage : Page
    {
        int ID;
        MainClass main = new MainClass();
        string name = "";
        string fathername = "";
        string amount = "";
        string check = "0";
        ClassDatePicker datePicker = new ClassDatePicker();
        private PersianCalendar persian = new PersianCalendar();
        public ViewPattinetPage()
        {
            InitializeComponent();
            btnAdd.Focus();
        }
        public async void loadPatientData()
        {
            // string currentDate = persian.GetYear(DateTime.Now).ToString() + "-" + persian.GetMonth(DateTime.Now).ToString("00") + "-" + persian.GetDayOfMonth(DateTime.Now).ToString("00");
            string startDate = $"{txtSYear.Text}-{txtSMonth.Text}-{txtSDay.Text}";
            string endDate = $"{txtEYear.Text}-{txtEMonth.Text}-{txtEDay.Text}";
            string query = $@"Select * from PatientIncomeView where RegisterDate Between '{startDate}' and '{endDate}' ORDER BY PatientID DESC";
            if (check == "1")
            {
                query = @"Select * from PatientIncomeView ORDER BY PatientID DESC";
            }
            if (MainClass.received == "1")
            {
                if (check == "1")
                {
                    query = @"Select * from PatientIncomeView";
                    query += " Where States ='" + MainClass.received + "' ORDER BY PatientID DESC";

                }
                else
                {
                    query = $@"Select * from PatientIncomeView where RegisterDate Between '{startDate}' and '{endDate}'";
                    query += " And States ='" + MainClass.received + "' ORDER BY PatientID DESC";

                }
            }
            await main.LoadDataAsync(J_DataGrid, query);
           await CalculateSumsAsync();

        }
        private void Page_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
                if (e.Key == Key.O)
                {
                    e.Handled = true;
                    AddPatientForm addPatientForm = new AddPatientForm(this);
                    addPatientForm.ShowDialog();
                }
            }
        }
        public void GetIDFromDataRowView(DataRowView rowView)
        {
            try
            {
                if (rowView.Row.Table.Columns.Contains("PatientID"))
                {
                    ID = rowView["PatientID"] != DBNull.Value ? Convert.ToInt32(rowView["PatientID"]) : 0;
                }
            }
            catch (Exception)
            {
                ID = 0;
            }
        }
        public void GetIDFromDataGrid(object sender)
        {
            try
            {
                if (sender is Button button && button.DataContext is DataRowView rowView)
                {
                    if (rowView.Row.Table.Columns.Contains("PatientID"))
                    {
                        ID = rowView["PatientID"] != DBNull.Value ? Convert.ToInt32(rowView["PatientID"]) : 0;
                        name = rowView["Name"] != DBNull.Value ? rowView["Name"].ToString() : "";
                        fathername = rowView["FatherName"] != DBNull.Value ? rowView["FatherName"].ToString() : "";
                        amount = rowView["TotalIncome"] != DBNull.Value ? rowView["TotalIncome"].ToString() : "";

                    }

                }
            }
            catch (Exception)
            {
                ID = 0;
            }
        }
        private async Task CalculateSumsAsync()
        {
            await Task.Run(() =>
            {
                if (J_DataGrid.ItemsSource is DataView dataView)
                {
                    decimal totalReceive = 0;
                    HashSet<object> uniqueIds = new HashSet<object>();

                    foreach (DataRowView row in dataView)
                    {
                        if (row["TotalIncome"] != null && row["TotalIncome"] != DBNull.Value)
                        {
                            totalReceive += Convert.ToDecimal(row["TotalIncome"]);
                        }

                        if (row["ColumnNumber"] != null && row["ColumnNumber"] != DBNull.Value)
                        {
                            uniqueIds.Add(row["ColumnNumber"]);
                        }
                    }

                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        txtAmount.Text = totalReceive.ToString("N0");
                        txtTotal.Text = uniqueIds.Count.ToString("N0");
                    });
                }
            });
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            datePicker.CurrentDate(txtSYear, txtSMonth, txtSDay);
            datePicker.CurrentDate(txtEYear, txtEMonth, txtEDay);
            loadPatientData();
        }
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (J_DataGrid.ItemsSource is DataView dataViewM)
            {
                string searchText = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(searchText))
                {
                    dataViewM.RowFilter = $"PName LIKE '%{searchText}%'";
                }
                else
                {
                    dataViewM.RowFilter = string.Empty;
                }
            }
        }
        private void EditPatient()
        {
            if (MainClass.uPatient == "0")
            {
                MessageBox.Show("برای ویرایش مریض، دسترسی لازم را ندارید", "بروز رسانی", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            AddPatientForm addPatientForm = new AddPatientForm(this);
            addPatientForm.PID = ID;
            addPatientForm.saveOrUpdate = "u";
            addPatientForm.ShowDialog();
        }
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            GetIDFromDataGrid(sender);
            EditPatient();
        }

        private void DeletePatient(int NID)
        {
            using (SqlConnection connection = new SqlConnection(main.connectionValue))
            {
                connection.Open();
                var result = MessageBox.Show("آیا مطمئن هستید که می‌خواهید حذف کنید؟", "تأیید حذف", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {

                    string deleteIncomeQuery = "DELETE FROM Income WHERE PatientID = @ID";
                    using (SqlCommand deleteIncomeCommand = new SqlCommand(deleteIncomeQuery, connection))
                    {
                        deleteIncomeCommand.Parameters.AddWithValue("@ID", NID);
                        deleteIncomeCommand.ExecuteNonQuery();
                    }

                    string deletePatientQuery = "DELETE FROM Patients WHERE PatientID = @ID";

                    using (SqlCommand deletePatientCommand = new SqlCommand(deletePatientQuery, connection))
                    {
                        deletePatientCommand.Parameters.AddWithValue("@ID", NID);
                        deletePatientCommand.ExecuteNonQuery();
                        Flushbar.ShowTemporaryMessage(this, "به موفقیت حذف شد", 2000);
                        main.LogFunc("مریض به اسم: " + name + "  نام پدر: " + fathername+ " مبلغ دریافت: " + amount+ " از سیستم حذف کرد", "0");

                    }
                }
            }
        }
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MainClass.dPatient == "0")
            {
                MessageBox.Show("برای حذف مریض، دسترسی لازم را ندارید", "حذف", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            GetIDFromDataGrid(sender);
            DeletePatient(ID);
            loadPatientData();

        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddPatientForm addPatientForm = new AddPatientForm(this);
            addPatientForm.ShowDialog();
        }

        private void J_DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                var dataGrid = sender as DataGrid;
                if (dataGrid?.SelectedItem == null) return;

                if (dataGrid.SelectedItem is DataRowView rowView)
                {
                    GetIDFromDataRowView(rowView);
                    EditPatient();
                }
              
            }
            catch (Exception)
            {
                ID = 0;
            }
        }

        private void checkBoxPatient_Checked(object sender, RoutedEventArgs e)
        {
            check = "1";
            loadPatientData();
        }

        private void checkBoxPatient_Unchecked(object sender, RoutedEventArgs e)
        {
            check = "0";
            loadPatientData();
        }
        public static bool IsTextAllowed(string text)
        {
            return int.TryParse(text, out _);
        }
        private void txtSDay_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void txtSMonth_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void txtSYear_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void txtEDay_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void txtEMonth_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void txtEYear_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void txtSDay_LostFocus(object sender, RoutedEventArgs e)
        {
            datePicker.ValidateDay(txtSMonth, txtSDay);
        }

        private void txtSMonth_LostFocus(object sender, RoutedEventArgs e)
        {
            datePicker.ValidateMonth(txtSMonth);
        }

        private void txtSYear_LostFocus(object sender, RoutedEventArgs e)
        {
            datePicker.ValidateYear(txtSYear);
        }

        private void txtEDay_LostFocus(object sender, RoutedEventArgs e)
        {
            datePicker.ValidateDay(txtEMonth, txtEDay);
        }

        private void txtEMonth_LostFocus(object sender, RoutedEventArgs e)
        {
            datePicker.ValidateMonth(txtEMonth);
        }

        private void txtEYear_LostFocus(object sender, RoutedEventArgs e)
        {
            datePicker.ValidateYear(txtEYear);
        }
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            loadPatientData();
        }
    }
}
