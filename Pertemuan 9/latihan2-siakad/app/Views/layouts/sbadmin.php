<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= esc($title ?? 'SIAKAD CI4') ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.2/css/all.min.css" rel="stylesheet">
    <style>
        body { background: #f8f9fc; font-family: 'Segoe UI', system-ui, sans-serif; color: #3a3b45; }
        .sb-wrap { display: flex; min-height: 100vh; }
        .sb-side { width: 240px; background: linear-gradient(180deg, #4e73df 10%, #224abe 100%); color: #fff; flex-shrink: 0; }
        .sb-brand { padding: 1.25rem 1rem; font-weight: 800; letter-spacing: .04em; border-bottom: 1px solid rgba(255,255,255,.15); }
        .sb-item { display: flex; align-items: center; gap: .75rem; padding: .8rem 1.2rem; color: rgba(255,255,255,.82); text-decoration: none; font-size: .9rem; }
        .sb-item:hover, .sb-item.active { color: #fff; background: rgba(255,255,255,.14); font-weight: 600; }
        .sb-main { flex: 1; display: flex; flex-direction: column; }
        .sb-top { background: #fff; padding: .9rem 1.75rem; box-shadow: 0 .15rem 1.2rem rgba(58,59,69,.1); display: flex; justify-content: space-between; align-items: center; }
        .card-sb { border: 0; border-radius: .5rem; box-shadow: 0 .15rem 1.25rem rgba(58,59,69,.08); }
        .border-left-primary { border-left: .28rem solid #4e73df !important; }
        .border-left-success { border-left: .28rem solid #1cc88a !important; }
        .border-left-info { border-left: .28rem solid #36b9cc !important; }
        .border-left-warning { border-left: .28rem solid #f6c23e !important; }
    </style>
</head>
<body>
<div class="sb-wrap">
    <aside class="sb-side">
        <div class="sb-brand"><i class="fa-solid fa-graduation-cap me-2"></i>SIAKAD • CI4</div>
        <div class="px-3 pt-3 pb-1 text-uppercase" style="color:rgba(255,255,255,.5);font-size:.7rem;font-weight:700;">Menu Akademik</div>
        <a href="<?= site_url('/') ?>" class="sb-item <?= ($activeMenu ?? '') === 'dashboard' ? 'active' : '' ?>"><i class="fa-solid fa-gauge-high"></i> Dashboard</a>
        <a href="<?= site_url('mahasiswa') ?>" class="sb-item <?= ($activeMenu ?? '') === 'mahasiswa' ? 'active' : '' ?>"><i class="fa-solid fa-users"></i> Data Mahasiswa</a>
        <a href="<?= site_url('matakuliah') ?>" class="sb-item <?= ($activeMenu ?? '') === 'matakuliah' ? 'active' : '' ?>"><i class="fa-solid fa-book"></i> Mata Kuliah</a>
        <a href="<?= site_url('dosen') ?>" class="sb-item <?= ($activeMenu ?? '') === 'dosen' ? 'active' : '' ?>"><i class="fa-solid fa-chalkboard-user"></i> Data Dosen</a>
    </aside>

    <div class="sb-main">
        <header class="sb-top">
            <div>
                <h5 class="mb-0 fw-bold text-dark">Sistem Informasi Akademik (SIAKAD)</h5>
                <small class="text-muted">PBKK C — Pertemuan 9 • CodeIgniter 4 + SB Admin + MySQL</small>
            </div>
            <span class="badge bg-primary-subtle text-primary border border-primary-subtle px-3 py-2">
                <i class="fa-solid fa-database me-1"></i> db_pbkk_siakad
            </span>
        </header>

        <main class="p-4">
            <?php if (session()->getFlashdata('success')): ?>
                <div class="alert alert-success"><?= esc(session()->getFlashdata('success')) ?></div>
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
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
