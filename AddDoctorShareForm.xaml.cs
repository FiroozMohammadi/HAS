using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace HMS.SaveData.Doctor
{
    
    public partial class AddDoctorShareForm : Window
    {
        public int DoctorID = 0;
        MainClass main = new MainClass();

        public AddDoctorShareForm()
        {
            InitializeComponent();
        }
        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Minimized)
            {
                this.WindowState = WindowState.Normal;
            }
        }
        private decimal[] GetDistributionPercentages(int doctorID, int sectionID)
        {
            decimal[] percentages = new decimal[4];

            using (SqlConnection conn = new SqlConnection(main.connectionValue))
            {
                conn.Open();
                string query = @"
                    SELECT DoctorPercentage, HospitalPercentage,EmployeePercentage, ExpensesPercentage
                    FROM DoctorDistribution
                    WHERE DoctorID = @DoctorID AND SectionID = @SectionID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DoctorID", doctorID);
                    cmd.Parameters.AddWithValue("@SectionID", sectionID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            percentages[0] = reader.IsDBNull(0) ? 0 : reader.GetDecimal(0);
                            percentages[1] = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1);
                            percentages[2] = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2);
                            percentages[3] = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3);
                        }
                    }
                }
            }

            return percentages;
        }
        private List<Section> GetSections()
        {
            List<Section> sections = new List<Section>();

            using (SqlConnection conn = new SqlConnection(main.connectionValue))
            {
                conn.Open();
                string query = "SELECT SectionID, SectionName FROM Sections";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sections.Add(new Section
                            {
                                SectionID = reader.GetInt32(0),
                                SectionName = reader.GetString(1)
                            });
                        }
                    }
                }
            }

            return sections;
        }
        private void SaveDistributionPercentages(int sectionID, int doctorID, decimal doctorPercent, decimal hospitalPercent, decimal expensesPercent, decimal employeePercent)
        {
            using (SqlConnection conn = new SqlConnection(main.connectionValue))
            {
                conn.Open();
                string query = @"
                    IF EXISTS (SELECT 1 FROM DoctorDistribution WHERE SectionID = @SectionID AND DoctorID = @DoctorID)
                    BEGIN
                        UPDATE DoctorDistribution
                        SET HospitalPercentage = @HospitalPercentage,
                            DoctorPercentage = @DoctorPercentage,
                            ExpensesPercentage = @ExpensesPercentage,
                            EmployeePercentage = @EmployeePercentage
                        WHERE SectionID = @SectionID AND DoctorID = @DoctorID;
                    END
                    ELSE
                    BEGIN
                        INSERT INTO DoctorDistribution (SectionID, DoctorID, HospitalPercentage, DoctorPercentage, ExpensesPercentage, EmployeePercentage)
                        VALUES (@SectionID, @DoctorID, @HospitalPercentage, @DoctorPercentage, @ExpensesPercentage, @EmployeePercentage);
                    END";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SectionID", sectionID);
                    cmd.Parameters.AddWithValue("@DoctorID", doctorID);
                    cmd.Parameters.AddWithValue("@HospitalPercentage", hospitalPercent);
                    cmd.Parameters.AddWithValue("@DoctorPercentage", doctorPercent);
                    cmd.Parameters.AddWithValue("@EmployeePercentage", employeePercent);
                    cmd.Parameters.AddWithValue("@ExpensesPercentage", expensesPercent);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public class Section
        {
            public int SectionID { get; set; }
            public string SectionName { get; set; }
        }
        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SectionID", typeof(int));
            dt.Columns.Add("SectionName", typeof(string));
            dt.Columns.Add("Doctor%", typeof(decimal));
            dt.Columns.Add("Hospital%", typeof(decimal));
            dt.Columns.Add("Employee%", typeof(decimal));
            dt.Columns.Add("Masarif%", typeof(decimal));
            dt.Columns.Add("Total%", typeof(decimal));
            return dt;
        }

        private void CalculateTotalPercentages(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                decimal total = CalculateRowTotal(row);
                row["Total%"] = total;
            }
        }
   
        private decimal CalculateRowTotal(DataRow row)
        {
            return Convert.ToDecimal(row["Doctor%"]) +
                   Convert.ToDecimal(row["Hospital%"]) +
                       Convert.ToDecimal(row["Employee%"]) +
            Convert.ToDecimal(row["Masarif%"]);

        }
        private void LoadData()
        {
            var sections = GetSections();
            DataTable dt = CreateDataTable();

            foreach (var section in sections)
            {
                decimal[] percentages = GetDistributionPercentages(DoctorID, section.SectionID);
                dt.Rows.Add(section.SectionID, section.SectionName, percentages[0], percentages[1], percentages[2], percentages[3], 0);
            }

            CalculateTotalPercentages(dt);
            J_DataGrid.ItemsSource = dt.DefaultView;
        }
        private void J_DataGrid_LostFocus(object sender, RoutedEventArgs e)
        {

        }
   
        private void SaveData(int doctorID)
        {
            foreach (var item in J_DataGrid.Items)
            {
                var distribution = item as DistributionModel; 
                if (distribution != null)
                {
                    SaveDistributionPercentages(
                        distribution.SectionID,
                        doctorID,
                        distribution.DoctorPercent,
                        distribution.HospitalPercent,
                        distribution.MasarifPercent,
                        distribution.EmployeePercent
                    );
                }
            }

            foreach (DataRowView row in J_DataGrid.Items)
            {
                int sectionID = Convert.ToInt32(row["SectionID"]);
                decimal doctorPercent = Convert.ToDecimal(row["Doctor%"]);
                decimal hospitalPercent = Convert.ToDecimal(row["Hospital%"]);
                decimal employeePercent = Convert.ToDecimal(row["Employee%"]);
                decimal masarifPercent = Convert.ToDecimal(row["Masarif%"]);

                SaveDistributionPercentages(sectionID, doctorID, doctorPercent, hospitalPercent, masarifPercent, employeePercent);
            }

            var itemsCollection = J_DataGrid.ItemsSource as IEnumerable<DistributionModel>;
            if (itemsCollection != null)
            {
                foreach (var item in itemsCollection)
                {
                    SaveDistributionPercentages(
                        item.SectionID,
                        doctorID,
                        item.DoctorPercent,
                        item.HospitalPercent,
                        item.MasarifPercent,
                        item.EmployeePercent
                    );
                }
            }

            MessageBox.Show("به موفقیت ذخیره شد", "ذخیره اطلاعات", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        public class DistributionModel : INotifyPropertyChanged
        {
            private int _sectionID;
            private decimal _doctorPercent;
            private decimal _hospitalPercent;
            private decimal _employeePercent;
            private decimal _masarifPercent;
            private decimal _totalPercent;

            public int SectionID
            {
                get => _sectionID;
                set { _sectionID = value; OnPropertyChanged(); }
            }

            public decimal DoctorPercent
            {
                get => _doctorPercent;
                set { _doctorPercent = value; CalculateTotal(); OnPropertyChanged(); }
            }

            public decimal HospitalPercent
            {
                get => _hospitalPercent;
                set { _hospitalPercent = value; CalculateTotal(); OnPropertyChanged(); }
            }

            public decimal EmployeePercent
            {
                get => _employeePercent;
                set { _employeePercent = value; CalculateTotal(); OnPropertyChanged(); }
            }

            public decimal MasarifPercent
            {
                get => _masarifPercent;
                set { _masarifPercent = value; CalculateTotal(); OnPropertyChanged(); }
            }

            public decimal TotalPercent
            {
                get => _totalPercent;
                set { _totalPercent = value; OnPropertyChanged(); }
            }

            private void CalculateTotal()
            {
                TotalPercent = DoctorPercent + HospitalPercent + MasarifPercent + EmployeePercent;
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }



        private void J_DataGrid_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private static bool IsTextAllowed(string text)
        {
            Regex regex = new Regex("[^0-9.]+"); 
            return !regex.IsMatch(text);
        }

    

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
                if (e.Key == Key.S)
                {
                    e.Handled = true;
                    btnSave.Focus();
                    SaveData(DoctorID);
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

 
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            btnSave.Focus();
            SaveData(DoctorID);

        }

    }
}
