using HMS.SaveData.Doctor;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MessageBox = System.Windows.MessageBox;

namespace HMS.SaveData.Patient
{
   
    public partial class AddPatientForm : Window
    {
        ClassDatePicker myDatePicker = new ClassDatePicker();
        MainClass main = new MainClass();
        public string saveOrUpdate = "s";
        public int PID;
        private string doctorID = "";
        string check = "0";
        private string registerDate;
        ViewPattinetPage pattinetPage;
        DataTable sectionsTable;
        private MainWindow mainWindow;
        public string openFormed = "v";

        public AddPatientForm(ViewPattinetPage viewPattinet)
        {
            InitializeComponent();
            this.pattinetPage = viewPattinet;
        }

        public AddPatientForm(MainWindow mainWindow)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
        }

        private void J_DataGrid_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowedGrid(e.Text);
        }
        private static bool IsTextAllowedGrid(string text)
        {
            Regex regex = new Regex("[^0-9.]+");
            return !regex.IsMatch(text);
        }

        private void LoadPatientData()
        {
            try
            {
                string query = "SELECT * FROM Patients WHERE PatientID = @ID";

                Dictionary<Action<string>, string> resultActions = new Dictionary<Action<string>, string>
                {
                    { value => txtName.Text = value, "PName" },
                    { value => txtFatherName.Text = value, "FatherName" },
                    { value => txtAge.Text = value, "Age" },
                    { value => txtAgeType.Text = value, "AgeType" },
                    { value => txtGender.Text = value, "Gender" },
                    { value => txtPhon.Text = value, "Phone" },
                    { value => registerDate = value, "RegisterDate" },
                    { value => doctorID= value, "DoctorID" },
                    { value => check= value, "States" },
                };

                main.LoadDataToTextField(query, PID, resultActions);
                txtDoctor.SelectedValue = Convert.ToInt32(doctorID);
                checkBoxCalculate.IsChecked = (check == "1");
            }
            catch (Exception)
            {
            }
           
        }

   
        private void GenderData()
        {
            try
            {
                txtGender.Items.Add("مرد");
                txtGender.Items.Add("زن");
                txtGender.Items.Add("آقا");
                txtGender.Items.Add("خانم");
                txtGender.Items.Add("مذکر");
                txtGender.Items.Add("مؤنث");
                txtAgeType.Items.Add("ساله");
                txtAgeType.Items.Add("ماهه");
                txtAgeType.Items.Add("روزه");
              
            }
            catch (Exception) { }

        }
        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            main.HandleKeyPress(e, txtFatherName, null);
        }

        private void txtFatherName_KeyDown(object sender, KeyEventArgs e)
        {
            main.HandleKeyPress(e, txtAge, null);

        }

        private void txtAge_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Down)
            {
                e.Handled = true;
                txtAgeType.Focus();
            }
        }

        private void txtAgeType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Down)
            {
                e.Handled = true;
                txtGender.Focus();
            }
        }

        private void txtGender_KeyDown(object sender, KeyEventArgs e)
        {
            main.HandleKeyPress(e, null, btnFind);
        }

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            SearchDoctorForm searchDoctorForm = new SearchDoctorForm(this);
            searchDoctorForm.form = "R";
            searchDoctorForm.ShowDialog();
        }

        private void txtDoctor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (txtDoctor.SelectedValue != null)
            {
                doctorID = txtDoctor.SelectedValue.ToString();
            }
            else
            {
                doctorID = string.Empty;
            }
        }

        private void txtPhon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Down)
            {
                e.Handled = true;
                btnSave.Focus();
            }
        }

        private void txtDoctor_KeyDown(object sender, KeyEventArgs e)
        {
            main.HandleKeyPress(e, txtPhon, null);
        }

        private void txtPhon_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Up)
            {
                e.Handled = true;
                txtDoctor.Focus();
            }
        }

        private void txtDoctor_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Up)
            {
                e.Handled = true;
                txtGender.Focus();
            }
        }

        private void txtAge_KeyUp(object sender, KeyEventArgs e)
        {
            main.HandleKeyUP(e, txtAge);

        }

        private void txtFatherName_KeyUp(object sender, KeyEventArgs e)
        {
            main.HandleKeyUP(e, txtName);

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
        private void checkBoxCalculate_Checked(object sender, RoutedEventArgs e)
        {
            check = "1";
        }

        private void checkBoxCalculate_Unchecked(object sender, RoutedEventArgs e)
        {
            check = "0";

        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
             
                if (e.Key == Key.S)
                {
                    e.Handled = true;
                    SaveData();
                    ClearFields();

                }
                if (e.Key == Key.P)
                {
                    e.Handled = true;
                    SaveData();
                    PrintData();
                    ClearFields();

                }
            }
        }
        private void ClearTextField()
        {
            txtName.Clear();
            txtFatherName.Clear();
            txtAge.Clear();
            txtAgeType.SelectedIndex = -1;
            txtGender.SelectedIndex = -1;
            txtPhon.Clear();
            txtAmount.Text = "0";
            PID = main.GetMaxPatientID();
            myDatePicker.CurrentDate(txtSYear, txtSMonth, txtSDay);
            txtDoctor.SelectedIndex = -1;

        }
        private void SavePatient()
        {
            try
            {
                string date = $"{txtSYear.Text}-{txtSMonth.Text}-{txtSDay.Text}";
                string DN = (MainClass.dn == "0") ? "روز" : "شب";
                string query;

                if (saveOrUpdate == "s")
                {
                    query = "INSERT INTO Patients (PatientID, PName, FatherName, Age, AgeType, Gender, RegisterDate, Phone, DoctorID,States,DN) " +
                            "VALUES (@PID, @PName, @FatherName, @Age, @AgeType, @Gender, @RegisterDate, @Phone, @DoctorID,@States,@DN)";
                    main.LogFunc("مریض به اسم: " + txtName.Text + "  نام پدر: " + txtFatherName.Text + " مبلغ: " + txtAmount.Text + " به سیستم اضافه کرد", check);
                }
                else
                {
                    query = "UPDATE Patients SET PName = @PName, FatherName = @FatherName, Age = @Age, AgeType = @AgeType, " +
                            "Gender = @Gender, RegisterDate = @RegisterDate, Phone = @Phone, DoctorID = @DoctorID,States=@States " +
                            "WHERE PatientID = @PID";
                    main.LogFunc("مریض به اسم: " + txtName.Text + "  نام پدر: " + txtFatherName.Text + " مبلغ دریافت: " + txtAmount.Text + " به روز رسانی کرد", check);
                }

                var parameters = new Dictionary<string, object>
            {
                { "@PID", PID },
                { "@PName", txtName.Text.Trim() },
                { "@FatherName", txtFatherName.Text.Trim() },
                { "@Age", txtAge.Text.Trim() },
                { "@AgeType", txtAgeType.Text.Trim() },
                { "@Gender", txtGender.Text.Trim() },
                { "@RegisterDate", date },
                { "@Phone", txtPhon.Text.Trim() },
                { "@DoctorID", doctorID },
                { "@States", check },
                { "@DN", DN }
            };

                main.SaveOrUpdateRecord(query, parameters, saveOrUpdate);
            }
            catch (Exception) { }
        
        }
        private void SaveGridData()
        {
            try
            {
                string date = $"{txtSYear.Text}-{txtSMonth.Text}-{txtSDay.Text}";

                using (SqlConnection connection = new SqlConnection(main.connectionValue))
                {
                    connection.Open();

                    if (J_DataGrid.ItemsSource != null)
                    {
                        foreach (DataRowView rowView in J_DataGrid.ItemsSource)
                        {
                            int sectionId = Convert.ToInt32(rowView["SectionID"]);
                            object amountObj = rowView["Income"];

                            decimal amount = 0;
                            if (amountObj != DBNull.Value && amountObj != null)
                            {
                                amount = Convert.ToDecimal(amountObj);
                            }

                            string checkQuery = "SELECT COUNT(*) FROM Income WHERE PatientID = @PatientID AND SectionID = @SectionID";

                            using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                            {
                                checkCommand.Parameters.AddWithValue("@PatientID", PID);
                                checkCommand.Parameters.AddWithValue("@SectionID", sectionId);

                                int exists = (int)checkCommand.ExecuteScalar();
                                string query;

                                if (exists > 0)
                                {
                                    query = "UPDATE Income SET Amount = @Amount, DoctorID = @DoctorID, PaymentDate = @PaymentDate WHERE PatientID = @PatientID AND SectionID = @SectionID";
                                }
                                else
                                {
                                    if (amount > 0)
                                    {
                                        query = "INSERT INTO Income (PatientID, SectionID, DoctorID, Amount, PaymentDate) VALUES (@PatientID, @SectionID, @DoctorID, @Amount, @PaymentDate)";
                                    }
                                    else
                                    {
                                        continue; 
                                    }
                                }

                                using (SqlCommand command = new SqlCommand(query, connection))
                                {
                                    command.Parameters.AddWithValue("@PatientID", PID);
                                    command.Parameters.AddWithValue("@SectionID", sectionId);
                                    command.Parameters.AddWithValue("@DoctorID", doctorID);
                                    command.Parameters.AddWithValue("@Amount", amount);
                                    command.Parameters.AddWithValue("@PaymentDate", date);
                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void SaveData()
        {
            SumMoney();
            if (!main.ValidateInputFields(txtName, txtDoctor))
            {
                MessageBox.Show("لطفاً تمامی فیلدها را پر کنید", "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else if (txtAmount.Text == "0")
            {
                MessageBox.Show("لطفاً مبلغ یکی از بخش های مربوطه وارد کنید", "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                txtName.Focus();
                SumMoney();
                check = (MainClass.received == "1") ? "1" : check;
                SavePatient();
                SaveGridData();
                if (openFormed == "v")
                {
                    pattinetPage?.loadPatientData();
                }
                saveOrUpdate = "u";
            }
        }
        private async Task LoadSectionsAsync()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(main.connectionValue))
                {
                    await connection.OpenAsync();
                    string query = "SELECT SectionID, SectionName FROM SectionS";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        sectionsTable = new DataTable();
                        await Task.Run(() => adapter.Fill(sectionsTable));

                        sectionsTable.Columns.Add("Income", typeof(int));

                        foreach (DataRow row in sectionsTable.Rows)
                        {
                            row["Income"] = 0;
                        }

                        await J_DataGrid.Dispatcher.InvokeAsync(() =>
                        {
                            J_DataGrid.ItemsSource = sectionsTable.DefaultView;
                        });
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private async Task LoadIncomeDataAsync(int patientID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(main.connectionValue))
                {
                    await connection.OpenAsync();

                    string query = @"
                    SELECT i.SectionID, i.Amount, s.SectionName 
                    FROM Income i 
                    INNER JOIN Sections s ON i.SectionID = s.SectionID 
                    WHERE i.PatientID = @PatientID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PatientID", patientID);

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable incomeTable = new DataTable();

                        await Task.Run(() => adapter.Fill(incomeTable));

                        await MergeIncomeWithSectionsAsync(incomeTable);

                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private async Task MergeIncomeWithSectionsAsync(DataTable incomeTable)
        {
            try
            {
                await J_DataGrid.Dispatcher.InvokeAsync(() =>
                {
                    foreach (DataRow incomeRow in incomeTable.Rows)
                    {
                        int sectionId = Convert.ToInt32(incomeRow["SectionID"]);
                        decimal amount = Convert.ToDecimal(incomeRow["Amount"]);

                        DataRow[] matchingRows = sectionsTable.Select($"SectionID = {sectionId}");

                        if (matchingRows.Length > 0)
                        {
                            matchingRows[0]["Income"] = amount;
                        }
                    }

                    J_DataGrid.ItemsSource = sectionsTable.DefaultView;
                    SumMoney();
                });
            }
            catch (Exception) { }
    
        }

        private void SumMoney()
        {
            try
            {
                if (J_DataGrid.ItemsSource != null)
                {
                    decimal sum = 0;

                    foreach (var item in J_DataGrid.ItemsSource)
                    {
                        var dataRowView = item as DataRowView;
                        if (dataRowView != null)
                        {
                            var value = dataRowView["Income"];
                            if (value != null && decimal.TryParse(value.ToString(), out decimal testCost))
                            {
                                sum += testCost;
                            }
                        }
                    }

                    txtAmount.Text = sum.ToString();
                }
            }
            catch (Exception) { }
     
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
           await LoadSectionsAsync();
            GenderData();
            main.LoadComboBoxDoctor(txtDoctor);
       
            if (saveOrUpdate == "u")
            {

                LoadPatientData();
                await LoadIncomeDataAsync(PID);
                myDatePicker.SeparateDate(txtSYear, txtSMonth, txtSDay, registerDate);
             
            }
            else
            {
                PID = main.GetMaxPatientID();
                myDatePicker.CurrentDate(txtSYear, txtSMonth, txtSDay);
                SumMoney();


            }
            txtName.Focus();
        }

        private void J_DataGrid_LostFocus(object sender, RoutedEventArgs e)
        {
            if (J_DataGrid.IsKeyboardFocusWithin)
            {
                SumMoney();
            }
        }

        private void txtSDay_LostFocus(object sender, RoutedEventArgs e)
        {
            myDatePicker.ValidateDay(txtSMonth, txtSDay);
        }

        private void txtSMonth_LostFocus(object sender, RoutedEventArgs e)
        {
            myDatePicker.ValidateMonth(txtSMonth);
        }

        private void txtSYear_LostFocus(object sender, RoutedEventArgs e)
        {
            myDatePicker.ValidateYear(txtSYear);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
            ClearFields();
        }
        private void PrintData()
        {
            string query = @"SELECT 
                    p.PName, 
                    p.FatherName, 
                    p.Age, 
                    p.AgeType, 
                    p.DoctorID,
                    p.RegisterDate,
                    d.Name as DoctorName,
                    i.Amount,
                    s.SectionName
                FROM Patients p
                INNER JOIN Doctors d ON p.DoctorID = d.DoctorID
                INNER JOIN Income i ON p.PatientID = i.PatientID
                INNER JOIN Sections s ON i.SectionID = s.SectionID
                WHERE p.PatientID = @id";
            main.ExportReceiptDataToXML(query, PID);
            main.PrintReceiptData(txtAge.Text, txtAgeType.Text, "p", txtAmount.Text);
        }
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
            PrintData();
            ClearFields();
        }

        private void txtAge_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void btnSave_KeyUp(object sender, KeyEventArgs e)
        {
            main.HandleKeyUP(e, txtPhon);
        }
        private void ClearFields()
        {
            PID = main.GetMaxPatientID();
            ClearTextField();
            saveOrUpdate = "s";
            check = "0";
            checkBoxCalculate.IsChecked = false;
            foreach (DataRow row in sectionsTable.Rows)
            {
                row["Income"] = 0;
            }
            txtName.Focus();
        }
   
    }
}
