<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Registrasi — ShopEase</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet">
    <style>
        body { background: linear-gradient(135deg, #0f172a 0%, #1e3a8a 60%, #2563eb 100%); min-height: 100vh; display: flex; align-items: center; }
        .auth-card { border: 0; border-radius: 1rem; box-shadow: 0 20px 50px rgba(15,23,42,.35); }
    </style>
</head>
<body>
<div class="container py-5">
    <div class="row justify-content-center">
        <div class="col-md-6">
            <div class="card auth-card p-4 p-md-5 bg-white">
                <div class="text-center mb-4">
                    <a href="<?= site_url('/') ?>" class="text-decoration-none fw-bold fs-3 text-primary"><i class="bi bi-bag-check-fill me-2"></i>ShopEase</a>
                    <p class="text-muted small mb-0 mt-1">Registrasi Akun Customer Baru (Role default: <code>customer</code>)</p>
                </div>

                <?php if (isset($validation)): ?>
                    <div class="alert alert-danger small"><?= $validation->listErrors() ?></div>
                <?php endif; ?>

                <form method="post" action="<?= site_url('register') ?>">
                    <?= csrf_field() ?>
                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Nama Lengkap</label>
                        <input type="text" name="name" value="<?= esc(old('name')) ?>" class="form-control" required>
                    </div>
                    <div class="row g-3 mb-3">
                        <div class="col-md-7">
                            <label class="form-label small fw-semibold">Email</label>
                            <input type="email" name="email" value="<?= esc(old('email')) ?>" class="form-control" required>
                        </div>
                        <div class="col-md-5">
                            <label class="form-label small fw-semibold">No. Telepon</label>
                            <input type="text" name="phone" value="<?= esc(old('phone')) ?>" class="form-control">
                        </div>
                    </div>
                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Alamat</label>
                        <textarea name="address" rows="2" class="form-control"><?= esc(old('address')) ?></textarea>
                    </div>
                    <div class="row g-3 mb-4">
                        <div class="col-md-6">
                            <label class="form-label small fw-semibold">Password (min. 8 karakter)</label>
                            <input type="password" name="password" class="form-control" required>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label small fw-semibold">Konfirmasi Password</label>
                            <input type="password" name="password_confirm" class="form-control" required>
                        </div>
                    </div>
                    <button type="submit" class="btn btn-primary w-100 py-2 fw-semibold">Buat Akun Customer</button>
                </form>

                <div class="text-center mt-3 small">
                    Sudah punya akun? <a href="<?= site_url('login') ?>" class="fw-semibold text-decoration-none">Login di sini</a>
                </div>
            </div>
        </div>
    </div>
</div>
</body>
</html>
