<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= esc($title ?? 'ShopEase Online Store') ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet">
    <style>
        :root { --se-navy: #0f172a; --se-blue: #2563eb; --se-bg: #f8fafc; }
        body { background: var(--se-bg); font-family: 'Segoe UI', system-ui, sans-serif; color: #0f172a; }
        .navbar-se { background: #fff; border-bottom: 1px solid #e2e8f0; }
        .hero-se { background: linear-gradient(135deg, #0f172a 0%, #1e3a8a 60%, #2563eb 100%); color: #fff; border-radius: 1rem; }
        .product-card { border: 1px solid #e2e8f0; border-radius: .85rem; transition: transform .15s ease, box-shadow .15s ease; background: #fff; }
        .product-card:hover { transform: translateY(-2px); box-shadow: 0 10px 24px rgba(15,23,42,.08); }
        .product-thumb { height: 145px; border-radius: .65rem; background: linear-gradient(135deg, #eff6ff, #dbeafe); display: flex; align-items: center; justify-content: center; color: #1d4ed8; font-size: 2.6rem; }
    </style>
</head>
<body>
<nav class="navbar navbar-expand-lg navbar-se sticky-top py-3">
    <div class="container">
        <a class="navbar-brand fw-bold text-primary fs-4" href="<?= site_url('/') ?>"><i class="bi bi-bag-check-fill me-2"></i>ShopEase</a>
        <div class="collapse navbar-collapse show">
            <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                <li class="nav-item"><a class="nav-link <?= ($activeNav ?? '') === 'home' ? 'active fw-semibold text-primary' : '' ?>" href="<?= site_url('/') ?>">Beranda &amp; Katalog</a></li>
                <li class="nav-item"><a class="nav-link <?= ($activeNav ?? '') === 'about' ? 'active fw-semibold text-primary' : '' ?>" href="<?= site_url('about') ?>">Tentang Kami</a></li>
                <li class="nav-item"><a class="nav-link <?= ($activeNav ?? '') === 'contact' ? 'active fw-semibold text-primary' : '' ?>" href="<?= site_url('contact') ?>">Kontak</a></li>
            </ul>
            <span class="badge bg-primary-subtle text-primary border border-primary-subtle px-3 py-2">PBKK C • Pertemuan 10 (MVC &amp; Routing CI4)</span>
        </div>
    </div>
</nav>

<main class="container py-4">
    <?= $this->renderSection('content') ?>
</main>

<footer class="border-top bg-white py-4 mt-5">
    <div class="container d-flex justify-content-between align-items-center small text-muted">
        <span>&copy; 2026 ShopEase Online Store — Praktikum PBKK C CodeIgniter 4</span>
        <span>Database: <code>db_shopease</code> (MySQL)</span>
    </div>
</footer>
</body>
</html>
