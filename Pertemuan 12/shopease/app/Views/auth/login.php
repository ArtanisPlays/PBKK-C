<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Login Admin — ShopEase</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light d-flex align-items-center" style="min-height:100vh;">
<div class="container">
    <div class="row justify-content-center">
        <div class="col-md-5">
            <div class="card border-0 shadow p-4">
                <h4 class="fw-bold text-primary text-center mb-1">ShopEase Admin Panel</h4>
                <p class="text-muted small text-center mb-4">Masuk sebagai Admin / Operator untuk mengelola produk &amp; kategori</p>
                <?php if (session()->getFlashdata('error')): ?>
                    <div class="alert alert-danger small"><?= esc(session()->getFlashdata('error')) ?></div>
                <?php endif; ?>
                <?php if (session()->getFlashdata('success')): ?>
                    <div class="alert alert-success small"><?= esc(session()->getFlashdata('success')) ?></div>
                <?php endif; ?>
                <form method="post" action="<?= site_url('login') ?>">
                    <?= csrf_field() ?>
                    <div class="mb-3"><label class="form-label small fw-semibold">Email</label><input type="email" name="email" value="<?= esc(old('email', 'admin@shopease.com')) ?>" class="form-control" required></div>
                    <div class="mb-3"><label class="form-label small fw-semibold">Password</label><input type="password" name="password" class="form-control" required></div>
                    <button type="submit" class="btn btn-primary w-100">Masuk ke Admin</button>
                </form>
                <div class="bg-light rounded p-2 mt-3 small text-muted">
                    Demo Admin: <code>admin@shopease.com</code> / <code>admin1234</code><br>
                    Demo Operator: <code>operator@shopease.com</code> / <code>operator1234</code>
                </div>
            </div>
        </div>
    </div>
</div>
</body>
</html>
