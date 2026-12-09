<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= esc($title ?? 'ShopEase Admin') ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet">
    <style>
        body { background: #f1f5f9; font-family: 'Segoe UI', system-ui, sans-serif; color: #0f172a; }
        .admin-wrap { display: flex; min-height: 100vh; }
        .admin-side { width: 245px; background: #0f172a; color: #e2e8f0; flex-shrink: 0; }
        .admin-brand { padding: 1.25rem 1.25rem; font-weight: 800; font-size: 1.1rem; color: #fff; border-bottom: 1px solid rgba(255,255,255,.1); }
        .admin-link { display: flex; align-items: center; gap: .7rem; padding: .75rem 1.25rem; color: #94a3b8; text-decoration: none; font-size: .9rem; }
        .admin-link:hover, .admin-link.active { color: #fff; background: rgba(37,99,235,.28); border-right: 3px solid #3b82f6; font-weight: 600; }
        .admin-main { flex: 1; display: flex; flex-direction: column; }
        .admin-top { background: #fff; padding: .9rem 1.75rem; border-bottom: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items: center; }
        .card-clean { border: 1px solid #e2e8f0; border-radius: .75rem; background: #fff; }
        .pagination { display: flex; gap: 6px; list-style: none; padding: 0; margin: 0; }
        .pagination li a { display: inline-block; padding: .35rem .75rem; border: 1px solid #cbd5e1; border-radius: 6px; text-decoration: none; color: #334155; font-size: .85rem; }
        .pagination li.active a { background: #2563eb; border-color: #2563eb; color: #fff; font-weight: 600; }
    </style>
</head>
<body>
<div class="admin-wrap">
    <aside class="admin-side">
        <div class="admin-brand"><i class="bi bi-bag-check-fill text-primary me-2"></i>ShopEase Admin</div>
        <div class="px-3 pt-3 pb-1 text-uppercase" style="font-size:.7rem;color:#64748b;font-weight:700;">Product Management</div>
        <a href="<?= site_url('admin') ?>" class="admin-link <?= ($activeMenu ?? '') === 'dashboard' ? 'active' : '' ?>"><i class="bi bi-speedometer2"></i> Dashboard</a>
        <a href="<?= site_url('admin/products') ?>" class="admin-link <?= ($activeMenu ?? '') === 'products' ? 'active' : '' ?>"><i class="bi bi-box-seam"></i> Produk</a>
        <a href="<?= site_url('admin/categories') ?>" class="admin-link <?= ($activeMenu ?? '') === 'categories' ? 'active' : '' ?>"><i class="bi bi-tags"></i> Kategori</a>
        <div class="px-3 pt-3 pb-1 text-uppercase" style="font-size:.7rem;color:#64748b;font-weight:700;">Storefront</div>
        <a href="<?= site_url('/') ?>" class="admin-link"><i class="bi bi-shop"></i> Lihat Toko</a>
    </aside>

    <div class="admin-main">
        <header class="admin-top">
            <div>
                <h5 class="mb-0 fw-bold"><?= esc($title ?? 'Admin Panel') ?></h5>
                <small class="text-muted">PBKK C • Pertemuan 12 — CRUD Produk &amp; Kategori (CodeIgniter 4)</small>
            </div>
            <div class="d-flex align-items-center gap-2">
                <span class="badge bg-primary-subtle text-primary border px-3 py-2">
                    <i class="bi bi-person-badge me-1"></i><?= esc(session()->get('name')) ?> (<?= esc(session()->get('role')) ?>)
                </span>
                <form method="post" action="<?= site_url('logout') ?>">
                    <?= csrf_field() ?>
                    <button type="submit" class="btn btn-sm btn-outline-danger">Logout</button>
                </form>
            </div>
        </header>

        <main class="p-4">
            <?php if (session()->getFlashdata('success')): ?>
                <div class="alert alert-success"><?= esc(session()->getFlashdata('success')) ?></div>
            <?php endif; ?>
            <?php if (session()->getFlashdata('error')): ?>
                <div class="alert alert-danger"><?= esc(session()->getFlashdata('error')) ?></div>
            <?php endif; ?>
            <?php if (session()->getFlashdata('errors')): ?>
                <div class="alert alert-danger">
                    <ul class="mb-0">
                        <?php foreach (session()->getFlashdata('errors') as $err): ?>
                            <li><?= esc($err) ?></li>
                        <?php endforeach; ?>
                    </ul>
                </div>
            <?php endif; ?>
            <?= $this->renderSection('content') ?>
        </main>
    </div>
</div>
</body>
</html>
