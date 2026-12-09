<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= esc($title) ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet">
</head>
<body class="bg-light">
<nav class="navbar navbar-expand-lg bg-white border-bottom py-3">
    <div class="container">
        <a class="navbar-brand fw-bold text-primary fs-4" href="<?= site_url('/') ?>"><i class="bi bi-bag-check-fill me-2"></i>ShopEase</a>
        <div class="d-flex align-items-center gap-2">
            <?php if (session()->get('isLoggedIn')): ?>
                <span class="badge bg-primary-subtle text-primary px-3 py-2">
                    <?= esc(session()->get('name')) ?> (<?= esc(session()->get('role')) ?>)
                </span>
                <?php if (session()->get('role') === 'admin'): ?>
                    <a href="<?= site_url('admin') ?>" class="btn btn-sm btn-outline-danger">Dashboard Admin</a>
                <?php elseif (session()->get('role') === 'operator'): ?>
                    <a href="<?= site_url('operator') ?>" class="btn btn-sm btn-outline-warning">Dashboard Operator</a>
                <?php else: ?>
                    <a href="<?= site_url('customer') ?>" class="btn btn-sm btn-outline-primary">Profil Saya</a>
                <?php endif; ?>
                <form method="post" action="<?= site_url('logout') ?>" class="d-inline">
                    <?= csrf_field() ?>
                    <button type="submit" class="btn btn-sm btn-outline-secondary">Logout</button>
                </form>
            <?php else: ?>
                <a href="<?= site_url('login') ?>" class="btn btn-sm btn-outline-primary">Login</a>
                <a href="<?= site_url('register') ?>" class="btn btn-sm btn-primary">Daftar</a>
            <?php endif; ?>
        </div>
    </div>
</nav>

<main class="container py-4">
    <?php if (session()->getFlashdata('error')): ?>
        <div class="alert alert-danger"><?= esc(session()->getFlashdata('error')) ?></div>
    <?php endif; ?>
    <div class="p-4 rounded-4 text-white mb-4" style="background:linear-gradient(135deg,#0f172a,#1e3a8a,#2563eb);">
        <span class="badge bg-warning text-dark mb-2">Pertemuan 11 • Model &amp; Authentication CI4</span>
        <h2 class="fw-bold">ShopEase dengan Sistem Autentikasi &amp; Otorisasi Role</h2>
        <p class="mb-0 text-white-50">Dilengkapi <code>UserModel</code>, password hashing (<code>password_hash</code>), session regeneration, serta <code>AuthFilter</code> untuk memisahkan akses <strong>Customer</strong>, <strong>Operator</strong>, dan <strong>Admin</strong>.</p>
    </div>

    <div class="row g-3">
        <?php foreach ($products as $p): ?>
            <div class="col-md-4">
                <div class="card border-0 shadow-sm h-100 p-3">
                    <span class="badge bg-primary-subtle text-primary align-self-start mb-2"><?= esc($p['category_name']) ?></span>
                    <h6 class="fw-bold"><?= esc($p['name']) ?></h6>
                    <p class="small text-muted flex-grow-1"><?= esc(mb_strimwidth((string) $p['description'], 0, 80, '...')) ?></p>
                    <div class="fw-bold text-primary">Rp <?= number_format((float) $p['price'], 0, ',', '.') ?></div>
                </div>
            </div>
        <?php endforeach; ?>
    </div>
</main>
</body>
</html>
