# TIKETIN — Online Ticket Booking & Management System (Week 14 Landing Page)

Implementasi **Landing Page** untuk **TIKETIN** berdasarkan `PRD_Aplikasi_TIKETIN_CodeIgniter4.pdf`, dibangun langsung di atas fondasi **CodeIgniter 4** agar siap dilanjutkan ke implementasi aplikasi penuh pada minggu berikutnya.

## Struktur Proyek (Mengikuti PRD Bagian 7.3)
- `app/Config/Routes.php` — Routing publik (`/`, `/events`, `/events/(:segment)`)
- `app/Controllers/HomeController.php` — Controller halaman utama
- `app/Services/LandingDataService.php` — Service penyedia data kategori, acara, dan kalkulasi stok (`Available = Quota - Reserved - Sold`)
- `app/Views/layouts/main.php` — Master layout Bootstrap 5 + Bootstrap Icons + Google Fonts (Poppins & Inter)
- `app/Views/partials/navbar.php` — Navigasi utama
- `app/Views/partials/footer.php` — Footer multi-kolom & metode pembayaran
- `app/Views/partials/event_card.php` — Komponen kartu acara dengan indikator sisa kuota
- `app/Views/home/index.php` — Halaman Landing Page (Hero + Search Bar, KPI Strip, 5 Kategori Acara, Event Populer, Event Terbaru & Katalog Filterable, Alur 4 Langkah, Portal Event Organizer, FAQ, dan Modal Simulator Harga)
- `public/assets/css/tiketin.css` — Design System sesuai PRD Bagian 9.1 (`#123B72`, `#2563EB`, `#F59E0B`, `#F1F5F9`)
- `public/assets/js/tiketin.js` — Pencarian live, filter kategori/kota, sorting, dan simulator perhitungan harga tiket (`Total = (Harga × Qty) + Biaya Admin Rp5.000`)

## Cara Menjalankan Secara Lokal

### Opsi 1 — Batch Launcher (Direkomendasikan — bebas ExecutionPolicy & bisa double-click)
```powershell
cd "Pertemuan 14\tiketin"
.\serve.bat
```

### Opsi 2 — PHP Built-in Server Langsung (XAMPP PHP 8.2+)
```powershell
cd "Pertemuan 14\tiketin"
C:\xampp\php\php.exe -d extension=intl -S localhost:8080 -t public system/rewrite.php
```
*(Catatan: Jika `extension=intl` sudah diaktifkan permanen di `C:\xampp\php\php.ini`, Anda juga bisa menjalankan `php spark serve` secara langsung.)*

Buka browser dan kunjungi **http://localhost:8080/**.

## Kesiapan Menuju Aplikasi Penuh (Minggu 15)
Struktur proyek ini sudah menggunakan kerangka CodeIgniter 4 penuh (`app/`, `public/`, `writable/`, `spark`). Untuk tahap berikutnya, kita tinggal menambahkan:
1. Migrations & Seeds untuk 13 tabel database (PRD Bagian 8.1)
2. AuthController, RBAC Filter (`Super Admin`, `Event Organizer`, `Ticket Officer`, `Customer`)
3. EventModel, TicketCategoryModel, BookingService (dengan DB transaction & row locking)
4. PaymentController & webhook callback idempotency
5. ETicketService (Dompdf + QR Code) & ValidationController (QR Scanner)
6. ReportService (PDF & Excel)
