using System.Globalization;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PBKKC.Pertemuan6.Data;
using PBKKC.Pertemuan6.Models;

namespace PBKKC.Pertemuan6;

public partial class MainWindow : Window
{
    private readonly RegistrationRepository _repo = new();
    private List<Department> _departments = new();
    private int? _editingId;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            _repo.EnsureDatabaseReady();
            LoadDepartments();
            LoadStudents();
            ExecuteChallenge(1);
            FooterStatusText.Text = "Terhubung ke StudentRegistrationDB (Part 1 & Part 2 siap diuji).";
        }
        catch (Exception ex)
        {
            DbStatusText.Text = "Connection Failed";
            DbBadge.Background = new SolidColorBrush(Color.FromRgb(153, 27, 27));
            DbDot.Fill = new SolidColorBrush(Color.FromRgb(248, 113, 113));
            ShowMessage($"Gagal menginisialisasi database: {ex.Message}", true);
        }
    }

    private void LoadDepartments()
    {
        _departments = _repo.GetDepartments();
        DepartmentComboBox.ItemsSource = _departments;
        if (_departments.Count > 0) DepartmentComboBox.SelectedIndex = 0;

        var filterItems = new List<Department>
        {
            new() { DepartmentId = 0, Code = "ALL", DepartmentName = "Semua Departemen" }
        };
        filterItems.AddRange(_departments);
        FilterDepartmentComboBox.ItemsSource = filterItems;
        FilterDepartmentComboBox.SelectedIndex = 0;
    }

    private void LoadStudents()
    {
        var deptId = (FilterDepartmentComboBox.SelectedItem as Department)?.DepartmentId;
        var rows = _repo.GetStudents(SearchTextBox.Text, deptId == 0 ? null : deptId);
        StudentsGrid.ItemsSource = rows;
        DirectoryCountText.Text = $"{rows.Count} mahasiswa terdaftar";
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        HideMessage();

        var nim = NimTextBox.Text.Trim();
        var fullName = FullNameTextBox.Text.Trim();
        var dept = DepartmentComboBox.SelectedItem as Department;
        var gender = MaleRadio.IsChecked == true ? "Laki-laki" : "Perempuan";
        var dob = DobPicker.SelectedDate ?? new DateTime(2006, 1, 1);
        var email = EmailTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(nim) || !nim.All(char.IsDigit))
        {
            ShowMessage("NIM wajib diisi dan hanya berupa angka.", true);
            return;
        }
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length < 3)
        {
            ShowMessage("Nama lengkap minimal 3 karakter.", true);
            return;
        }
        if (dept == null)
        {
            ShowMessage("Pilih departemen terlebih dahulu.", true);
            return;
        }
        if (!int.TryParse(YearTextBox.Text.Trim(), out var year) || year < 2000 || year > 2030)
        {
            ShowMessage("Angkatan harus berupa tahun valid (2000–2030).", true);
            return;
        }
        if (!decimal.TryParse(GpaTextBox.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var gpa) || gpa < 0m || gpa > 4.00m)
        {
            ShowMessage("IPK harus berada pada rentang 0.00 – 4.00.", true);
            return;
        }
        if (!IsValidEmail(email))
        {
            ShowMessage("Format email tidak valid.", true);
            return;
        }

        var record = new StudentRecord
        {
            StudentId = _editingId ?? 0,
            NIM = nim,
            FullName = fullName,
            DepartmentId = dept.DepartmentId,
            Gender = gender,
            DateOfBirth = dob,
            Email = email,
            Phone = PhoneTextBox.Text.Trim(),
            Address = AddressTextBox.Text.Trim(),
            EnrollmentYear = year,
            GPA = Math.Round(gpa, 2)
        };

        try
        {
            if (_editingId.HasValue)
            {
                _repo.UpdateStudent(record);
                ShowMessage($"Data {record.FullName} berhasil diperbarui.", false);
                FooterStatusText.Text = $"Update berhasil untuk NIM {record.NIM}.";
            }
            else
            {
                _repo.RegisterUsingStoredProcedure(record);
                ShowMessage($"Mahasiswa {record.FullName} berhasil didaftarkan via sp_RegisterStudent.", false);
                FooterStatusText.Text = $"Registrasi berhasil untuk NIM {record.NIM}.";
            }

            ResetForm(keepMessage: true);
            LoadStudents();
        }
        catch (Exception ex)
        {
            ShowMessage($"Gagal menyimpan: {ex.Message}", true);
        }
    }

    private void EditRow_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not StudentRecord row) return;

        HideMessage();
        _editingId = row.StudentId;
        NimTextBox.Text = row.NIM;
        FullNameTextBox.Text = row.FullName;
        DepartmentComboBox.SelectedItem = _departments.FirstOrDefault(d => d.DepartmentId == row.DepartmentId);
        MaleRadio.IsChecked = row.Gender.Equals("Laki-laki", StringComparison.OrdinalIgnoreCase);
        FemaleRadio.IsChecked = !MaleRadio.IsChecked;
        DobPicker.SelectedDate = row.DateOfBirth;
        EmailTextBox.Text = row.Email;
        PhoneTextBox.Text = row.Phone;
        AddressTextBox.Text = row.Address;
        YearTextBox.Text = row.EnrollmentYear.ToString();
        GpaTextBox.Text = row.GPA.ToString("0.00", CultureInfo.InvariantCulture);

        FormHeaderText.Text = $"Edit Mahasiswa ({row.NIM})";
        SaveButton.Content = "Update Data";
    }

    private void DeleteRow_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not StudentRecord row) return;

        if (MessageBox.Show($"Hapus mahasiswa {row.FullName} ({row.NIM})?", "Konfirmasi Hapus",
            MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            _repo.DeleteStudent(row.StudentId);
            if (_editingId == row.StudentId) ResetForm();
            LoadStudents();
            FooterStatusText.Text = $"Mahasiswa {row.FullName} telah dihapus.";
        }
        catch (Exception ex)
        {
            ShowMessage($"Gagal menghapus: {ex.Message}", true);
        }
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e) => ResetForm();

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        SearchTextBox.Clear();
        FilterDepartmentComboBox.SelectedIndex = 0;
        LoadStudents();
    }

    private void FilterChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded) LoadStudents();
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        SearchPlaceholder.Visibility = string.IsNullOrEmpty(SearchTextBox.Text) ? Visibility.Visible : Visibility.Collapsed;
        if (IsLoaded) LoadStudents();
    }

    private void RunChallenge_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is string tag && int.TryParse(tag, out var number))
        {
            ExecuteChallenge(number);
        }
    }

    private void ExecuteChallenge(int challengeNumber)
    {
        try
        {
            var table = _repo.RunChallengeQuery(challengeNumber, out var sql);
            ChallengeSqlBox.Text = sql;
            ChallengeResultGrid.ItemsSource = table.DefaultView;
            FooterStatusText.Text = $"Challenge {challengeNumber} dieksekusi ({table.Rows.Count} baris hasil).";
        }
        catch (Exception ex)
        {
            FooterStatusText.Text = $"Error Challenge {challengeNumber}: {ex.Message}";
        }
    }

    private void ResetForm(bool keepMessage = false)
    {
        _editingId = null;
        NimTextBox.Clear();
        FullNameTextBox.Clear();
        if (_departments.Count > 0) DepartmentComboBox.SelectedIndex = 0;
        MaleRadio.IsChecked = true;
        DobPicker.SelectedDate = new DateTime(2006, 1, 15);
        EmailTextBox.Clear();
        PhoneTextBox.Clear();
        AddressTextBox.Clear();
        YearTextBox.Text = "2024";
        GpaTextBox.Text = "3.75";
        FormHeaderText.Text = "Registrasi Mahasiswa";
        SaveButton.Content = "Daftarkan Mahasiswa";
        if (!keepMessage) HideMessage();
    }

    private void ShowMessage(string text, bool isError)
    {
        FormMessageText.Text = text;
        FormMessageText.Foreground = new SolidColorBrush(isError ? Color.FromRgb(220, 38, 38) : Color.FromRgb(22, 163, 74));
        FormMessageText.Visibility = Visibility.Visible;
    }

    private void HideMessage()
    {
        FormMessageText.Text = string.Empty;
        FormMessageText.Visibility = Visibility.Collapsed;
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        try { return new MailAddress(email).Address == email; }
        catch { return false; }
    }
}
