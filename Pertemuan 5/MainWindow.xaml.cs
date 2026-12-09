using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PBKKC.Pertemuan5.Data;
using PBKKC.Pertemuan5.Models;

namespace PBKKC.Pertemuan5;

public partial class MainWindow : Window
{
    private readonly StudentDatabase _db = new();
    private int? _editingId;
    private List<Student> _allStudents = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        InitializeDatabaseAndLoad();
    }

    private void InitializeDatabaseAndLoad()
    {
        try
        {
            _db.EnsureDatabaseReady();
            SetDbStatus(true, "Database Connected");
            LoadStudents();
            StatusFooterText.Text = "Terhubung ke SQL Server LocalDB (StudentManagerDB).";
        }
        catch (Exception ex)
        {
            SetDbStatus(false, "Database Error");
            ShowFeedback($"Gagal terhubung ke database: {ex.Message}", isError: true);
            StatusFooterText.Text = "Koneksi database gagal.";
        }
    }

    private void SetDbStatus(bool connected, string label)
    {
        DbStatusText.Text = label;
        DbStatusBadge.Background = new SolidColorBrush(connected
            ? Color.FromRgb(22, 101, 52)
            : Color.FromRgb(153, 27, 27));
        DbStatusDot.Fill = new SolidColorBrush(connected
            ? Color.FromRgb(74, 222, 128)
            : Color.FromRgb(248, 113, 113));
    }

    private void LoadStudents(string? keyword = null)
    {
        _allStudents = _db.GetAll();
        var displayed = string.IsNullOrWhiteSpace(keyword)
            ? _allStudents
            : _db.GetAll(keyword);

        StudentsDataGrid.ItemsSource = displayed;
        TableInfoText.Text = string.IsNullOrWhiteSpace(keyword)
            ? $"Menampilkan {displayed.Count} mahasiswa"
            : $"Menampilkan {displayed.Count} dari {_allStudents.Count} mahasiswa untuk \"{keyword.Trim()}\"";

        UpdateStatistics(_allStudents);
    }

    private void UpdateStatistics(List<Student> students)
    {
        StatTotalText.Text = students.Count.ToString();
        StatInformatikaText.Text = students.Count(s => s.Jurusan.Equals("Teknik Informatika", StringComparison.OrdinalIgnoreCase)).ToString();
        StatSiText.Text = students.Count(s => s.Jurusan.Equals("Sistem Informasi", StringComparison.OrdinalIgnoreCase)).ToString();
        StatMaleText.Text = students.Count(s => s.Gender.Equals("Laki-laki", StringComparison.OrdinalIgnoreCase)).ToString();
        StatFemaleText.Text = students.Count(s => s.Gender.Equals("Perempuan", StringComparison.OrdinalIgnoreCase)).ToString();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        HideFeedback();

        var nim = NimTextBox.Text.Trim();
        var nama = NamaTextBox.Text.Trim();
        var jurusan = (JurusanComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;
        var gender = MaleRadio.IsChecked == true ? "Laki-laki" : FemaleRadio.IsChecked == true ? "Perempuan" : string.Empty;
        var email = EmailTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(nim) || !nim.All(char.IsDigit))
        {
            ShowFeedback("NIM wajib diisi dan hanya boleh berisi angka.", isError: true);
            NimTextBox.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(nama) || nama.Length < 3)
        {
            ShowFeedback("Nama lengkap wajib diisi minimal 3 karakter.", isError: true);
            NamaTextBox.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(jurusan))
        {
            ShowFeedback("Pilih jurusan terlebih dahulu.", isError: true);
            return;
        }

        if (string.IsNullOrWhiteSpace(gender))
        {
            ShowFeedback("Pilih gender terlebih dahulu.", isError: true);
            return;
        }

        if (!IsValidEmail(email))
        {
            ShowFeedback("Masukkan alamat email yang valid.", isError: true);
            EmailTextBox.Focus();
            return;
        }

        try
        {
            if (_db.ExistsByNim(nim, _editingId))
            {
                ShowFeedback($"NIM {nim} sudah terdaftar pada mahasiswa lain.", isError: true);
                NimTextBox.Focus();
                return;
            }

            var student = new Student
            {
                Id = _editingId ?? 0,
                NIM = nim,
                Nama = nama,
                Jurusan = jurusan,
                Gender = gender,
                Email = email
            };

            if (_editingId.HasValue)
            {
                _db.Update(student);
                StatusFooterText.Text = $"Data mahasiswa {student.Nama} ({student.NIM}) berhasil diperbarui.";
                ShowFeedback("Data mahasiswa berhasil diperbarui.", isError: false);
            }
            else
            {
                _db.Insert(student);
                StatusFooterText.Text = $"Data mahasiswa {student.Nama} ({student.NIM}) berhasil ditambahkan.";
                ShowFeedback("Data mahasiswa berhasil ditambahkan.", isError: false);
            }

            ResetForm(keepFeedback: true);
            LoadStudents(SearchTextBox.Text);
        }
        catch (Exception ex)
        {
            ShowFeedback($"Operasi gagal: {ex.Message}", isError: true);
        }
    }

    private void RowEditButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not Student student) return;

        HideFeedback();
        _editingId = student.Id;
        NimTextBox.Text = student.NIM;
        NamaTextBox.Text = student.Nama;
        EmailTextBox.Text = student.Email;

        foreach (ComboBoxItem item in JurusanComboBox.Items)
        {
            if (string.Equals(item.Content?.ToString(), student.Jurusan, StringComparison.OrdinalIgnoreCase))
            {
                JurusanComboBox.SelectedItem = item;
                break;
            }
        }

        MaleRadio.IsChecked = student.Gender.Equals("Laki-laki", StringComparison.OrdinalIgnoreCase);
        FemaleRadio.IsChecked = student.Gender.Equals("Perempuan", StringComparison.OrdinalIgnoreCase);

        FormTitleText.Text = "Edit Mahasiswa";
        FormSubtitleText.Text = $"Mengubah data {student.Nama} (NIM {student.NIM})";
        SaveButton.Content = "Update Data";
        StatusFooterText.Text = $"Mode edit aktif untuk {student.Nama}.";
    }

    private void RowDeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not Student student) return;

        var result = MessageBox.Show(
            $"Hapus data mahasiswa {student.Nama} ({student.NIM})?",
            "Konfirmasi Hapus",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        try
        {
            _db.Delete(student.Id);
            if (_editingId == student.Id) ResetForm();
            LoadStudents(SearchTextBox.Text);
            StatusFooterText.Text = $"Data mahasiswa {student.Nama} berhasil dihapus.";
            ShowFeedback($"Data {student.Nama} telah dihapus.", isError: false);
        }
        catch (Exception ex)
        {
            ShowFeedback($"Gagal menghapus data: {ex.Message}", isError: true);
        }
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        ResetForm();
        StatusFooterText.Text = "Form dikosongkan.";
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        SearchTextBox.Clear();
        LoadStudents();
        StatusFooterText.Text = "Daftar mahasiswa dimuat ulang dari database.";
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        SearchPlaceholder.Visibility = string.IsNullOrEmpty(SearchTextBox.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;

        try
        {
            LoadStudents(SearchTextBox.Text);
        }
        catch (Exception ex)
        {
            ShowFeedback($"Gagal mencari data: {ex.Message}", isError: true);
        }
    }

    private void ResetForm(bool keepFeedback = false)
    {
        _editingId = null;
        NimTextBox.Clear();
        NamaTextBox.Clear();
        EmailTextBox.Clear();
        JurusanComboBox.SelectedIndex = 0;
        MaleRadio.IsChecked = true;

        FormTitleText.Text = "Input Mahasiswa";
        FormSubtitleText.Text = "Tambahkan atau perbarui data mahasiswa";
        SaveButton.Content = "Simpan Data";

        if (!keepFeedback) HideFeedback();
    }

    private void ShowFeedback(string message, bool isError)
    {
        FeedbackText.Text = message;
        FeedbackText.Foreground = new SolidColorBrush(isError
            ? Color.FromRgb(220, 38, 38)
            : Color.FromRgb(22, 163, 74));
        FeedbackText.Visibility = Visibility.Visible;
    }

    private void HideFeedback()
    {
        FeedbackText.Text = string.Empty;
        FeedbackText.Visibility = Visibility.Collapsed;
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
