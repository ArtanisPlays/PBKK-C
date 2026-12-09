# PBKK C — Pertemuan 13: Hello World Laravel (Pengenalan MVC Laravel)

Implementasi halaman pertama menggunakan **Laravel 12** yang mempraktikkan komponen utama arsitektur **MVC (Model–View–Controller)** sesuai materi perkuliahan:

![Pratinjau Hello World Laravel](Pratinjau-Aplikasi.png)

## Fitur & Route

| Route | Handler | Keterangan |
|---|---|---|
| `GET /` | `WelcomeController@index` | Halaman utama Hello World Laravel + info runtime & ringkasan MVC |
| `GET /helo` | Closure Route | Mengembalikan string `"Hello World"` langsung |
| `GET /hello` | `WelcomeController@beriSalam` | Halaman salam dari Controller + tabel daftar route |
| `GET /products` | `ProductController@index` | Mengambil data dari `Product` (Eloquent ORM + SQLite) ke `product/display.blade.php` |
| `GET /products/{id}` | `ProductController@show` | Menampilkan detail produk menggunakan `Product::findOrFail($id)` |

## Cara Menjalankan

```powershell
cd "Pertemuan 13\latihan-laravel"
composer install
php artisan key:generate
php artisan migrate --seed --seeder=ProductSeeder
.\serve.bat
# Buka http://127.0.0.1:8086/
```
