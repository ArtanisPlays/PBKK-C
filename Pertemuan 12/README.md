# PBKK C — Pertemuan 12: CRUD dalam CodeIgniter 4 (Product & Category Management ShopEase)

Implementasi modul **Product Management (CRUD Produk, Kategori, dan Galeri Gambar)** pada sisi Admin & Operator aplikasi **ShopEase** menggunakan **CodeIgniter 4** dan **MySQL** (`db_shopease`).

![Pratinjau Admin CRUD Produk ShopEase](Pratinjau-Aplikasi.png)

## Fitur Utama

- **Dashboard Product & Inventory (`/admin`):** Ringkasan Total Produk, Total Kategori, Produk Tersedia, Tidak Tersedia, Stok Rendah (&le; 5), dan Stok Habis (0).
- **CRUD Kategori (`/admin/categories`):** Tambah, lihat (beserta jumlah produk per kategori), edit, dan hapus kategori dengan validasi integritas Foreign Key (menolak penghapusan kategori yang masih digunakan produk).
- **CRUD Produk (`/admin/products`):**
  - Pencarian nama produk, filter kategori, filter status/stok rendah/stok habis, dan pagination.
  - Tambah & edit produk dengan validasi server-side dan transaksi database.
  - Upload multi-gambar produk (`public/uploads/products/`), pemilihan gambar utama, serta penghapusan gambar beserta file fisiknya.
- **Proteksi Akses Role (`AuthFilter`):** Seluruh route `/admin/*` dibatasi hanya untuk peran `admin` dan `operator`.

## Cara Menjalankan

```powershell
cd "Pertemuan 12\shopease"
.\serve.bat
# Login di http://localhost:8085/login (admin@shopease.com / admin1234)
```
