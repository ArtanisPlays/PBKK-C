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
        <a class="navbar-brand fw-bold text-primary" href="<?= site_url('/') ?>">ShopEase Store</a>
        <div class="d-flex gap-2">
            <?php if (in_array(session()->get('role'), ['admin', 'operator'], true)): ?>
                <a href="<?= site_url('admin') ?>" class="btn btn-sm btn-primary">Admin Panel</a>
            <?php else: ?>
                <a href="<?= site_url('login') ?>" class="btn btn-sm btn-outline-primary">Login Admin</a>
            <?php endif; ?>
        </div>
    </div>
</nav>
<div class="container py-4">
    <h3 class="fw-bold mb-3">Katalog Produk ShopEase</h3>
    <div class="row g-3">
        <?php foreach ($products as $p): ?>
            <div class="col-md-4 col-lg-3">
                <div class="card border-0 shadow-sm h-100 p-3">
                    <?php if (!empty($primaryImages[$p['id_product']])): ?>
                        <img src="<?= base_url('uploads/products/' . $primaryImages[$p['id_product']]) ?>" class="img-fluid rounded mb-2" style="height:140px;object-fit:cover;">
                    <?php endif; ?>
                    <span class="badge bg-primary-subtle text-primary align-self-start mb-1"><?= esc($p['category_name']) ?></span>
                    <h6 class="fw-bold"><?= esc($p['name']) ?></h6>
                    <div class="mt-auto fw-bold text-primary">Rp <?= number_format((float) $p['price'], 0, ',', '.') ?></div>
                </div>
            </div>
        <?php endforeach; ?>
    </div>
</div>
</body>
</html>
