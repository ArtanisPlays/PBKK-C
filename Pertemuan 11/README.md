# PBKK C — Pertemuan 11: Model dalam CodeIgniter 4 (Autentikasi & Otorisasi ShopEase)

Implementasi modul **Authentication & Authorization** untuk aplikasi toko online **ShopEase** menggunakan **CodeIgniter 4** dan **MySQL** (`db_shopease`).

![Pratinjau Login ShopEase](Pratinjau-Aplikasi.png)

## Fitur Implementasi

- **`UserModel` (`app/Models/UserModel.php`):** Mengelola tabel `users` (`id_user`, `name`, `email`, `password`, `role`, `phone`, `address`, `created_at`, `updated_at`) dengan `useTimestamps = true`.
- **`AuthController` (`app/Controllers/AuthController.php`):**
  - Registrasi akun publik dengan role default `customer` (validasi email unik, password minimal 8 karakter, konfirmasi password, dan hashing `password_hash(..., PASSWORD_DEFAULT)`).
  - Login dengan `password_verify()`, `session()->regenerate(true)`, serta redirect otomatis berdasarkan role (`admin` → `/admin`, `operator` → `/operator`, `customer` → `/`).
  - Logout aman melalui metode `POST` dan penghapusan session.
- **`AuthFilter` (`app/Filters/AuthFilter.php`):** Didaftarkan sebagai alias `'auth'` di `app/Config/Filters.php` untuk membatasi route `/admin`, `/operator`, dan `/customer`.

## Akun Demo Pengujian

| Role | Email | Password |
|---|---|---|
| Admin | `admin@shopease.com` | `admin1234` |
| Operator | `operator@shopease.com` | `operator1234` |
| Customer | `customer@shopease.com` | `customer1234` |

## Cara Menjalankan

```powershell
cd "Pertemuan 11\shopease"
.\serve.bat
# Buka http://localhost:8084/login
```
