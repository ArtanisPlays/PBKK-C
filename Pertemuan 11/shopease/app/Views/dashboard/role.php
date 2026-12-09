<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= esc($title) ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
<nav class="navbar bg-white border-bottom py-3">
    <div class="container">
        <a class="navbar-brand fw-bold text-primary" href="<?= site_url('/') ?>">ShopEase • <?= esc($roleLabel) ?></a>
        <div class="d-flex align-items-center gap-2">
            <span class="badge <?= esc($badge) ?> px-3 py-2"><?= esc(session()->get('role')) ?></span>
            <form method="post" action="<?= site_url('logout') ?>">
                <?= csrf_field() ?>
                <button type="submit" class="btn btn-sm btn-outline-danger">Logout</button>
            </form>
        </div>
    </div>
</nav>

<div class="container py-4">
    <div class="card border-0 shadow-sm p-4 mb-4">
        <h3 class="fw-bold">Selamat datang, <?= esc(session()->get('name')) ?>!</h3>
        <p class="text-muted mb-0">Halaman ini dilindungi oleh <code>AuthFilter</code> khusus untuk peran <strong><?= esc($roleLabel) ?></strong> (email: <code><?= esc(session()->get('email')) ?></code>).</p>
    </div>

    <?php if (!empty($users)): ?>
        <div class="card border-0 shadow-sm">
            <div class="card-header bg-white fw-bold py-3">Daftar Pengguna Terdaftar (tabel <code>users</code>)</div>
            <div class="card-body p-0">
                <table class="table table-hover mb-0">
                    <thead class="table-light">
                        <tr><th class="ps-3">ID</th><th>Nama</th><th>Email</th><th>Role</th><th>Telepon</th></tr>
                    </thead>
                    <tbody>
                    <?php foreach ($users as $u): ?>
                        <tr>
                            <td class="ps-3"><?= esc((string) $u['id_user']) ?></td>
                            <td class="fw-semibold"><?= esc($u['name']) ?></td>
                            <td><?= esc($u['email']) ?></td>
                            <td><span class="badge bg-secondary"><?= esc($u['role']) ?></span></td>
                            <td><?= esc($u['phone'] ?: '-') ?></td>
                        </tr>
                    <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
        </div>
    <?php endif; ?>
</div>
</body>
</html>
