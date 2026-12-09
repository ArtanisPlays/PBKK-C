# PBKK C — Pertemuan 10: MVC dan Routing CodeIgniter 4 (ShopEase: Online Store)

Tahap awal Hands-On Lab **ShopEase — Online Store** menggunakan **CodeIgniter 4** dan **MySQL** (`db_shopease`):

![Pratinjau ShopEase MVC & Routing](Pratinjau-Aplikasi.png)

## Cakupan Praktikum

1. **Setup Proyek CodeIgniter 4 & Database MySQL (`db_shopease`):**
   - Skrip lengkap `shopease/database/db_shopease.sql` mencakup seluruh tabel inti ERD PRD (`users`, `categories`, `products`, `product_images`, `addresses`, `carts`, `cart_items`, `orders`, `order_items`, `payments`, `shipments`) beserta relasi Primary Key & Foreign Key.
   - Data awal 4 kategori dan 10 produk.
2. **Routing, Controller, Model, dan View:**
   - `HomeController` menangani route `/` (Beranda & Katalog dengan pencarian + filter kategori), `/products/{slug}` (Detail Produk), `/about`, dan `/contact`.
   - `CategoryModel` & `ProductModel` menghubungkan tampilan ke database MySQL.

## Cara Menjalankan

```powershell
cd "Pertemuan 10\shopease"
.\serve.bat
# Buka http://localhost:8083/
```
