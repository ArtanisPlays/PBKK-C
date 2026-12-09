<?= $this->extend('layouts/frontend') ?>
<?= $this->section('content') ?>

<section class="hero-se p-4 p-lg-5 mb-4">
    <div class="row align-items-center g-4">
        <div class="col-lg-8">
            <span class="badge bg-warning text-dark mb-2">Hands-On Lab • ShopEase Online Store</span>
            <h1 class="fw-bold mb-2">Belanja Online Mudah, Aman, dan Terstruktur</h1>
            <p class="mb-4 text-white-50">Fondasi e-commerce ShopEase menggunakan arsitektur MVC, Routing, dan database relasional MySQL (<code>db_shopease</code>) pada CodeIgniter 4.</p>
            <form method="get" action="<?= site_url('/') ?>" class="d-flex gap-2" style="max-width:520px;">
                <input type="text" name="q" value="<?= esc($keyword ?? '') ?>" class="form-control" placeholder="Cari produk elektronik, fashion, olahraga...">
                <?php if (!empty($activeCategory)): ?>
                    <input type="hidden" name="category" value="<?= esc($activeCategory) ?>">
                <?php endif; ?>
                <button class="btn btn-warning fw-semibold px-4" type="submit"><i class="bi bi-search me-1"></i>Cari</button>
            </form>
        </div>
        <div class="col-lg-4 text-lg-end">
            <div class="bg-white bg-opacity-10 rounded-3 p-3 text-start">
                <div class="small text-white-50">Katalog Aktif</div>
                <div class="fs-2 fw-bold"><?= count($products) ?> Produk</div>
                <div class="small text-white-50"><?= count($categories) ?> Kategori Tersedia di MySQL</div>
            </div>
        </div>
    </div>
</section>

<!-- Filter Kategori -->
<div class="d-flex flex-wrap align-items-center gap-2 mb-4">
    <span class="small fw-semibold text-muted me-1">Kategori:</span>
    <a href="<?= site_url('/') ?>" class="btn btn-sm <?= empty($activeCategory) ? 'btn-primary' : 'btn-outline-secondary' ?>">Semua</a>
    <?php foreach ($categories as $cat): ?>
        <a href="<?= site_url('/?category=' . urlencode($cat['slug'])) ?>"
           class="btn btn-sm <?= ($activeCategory ?? '') === $cat['slug'] ? 'btn-primary' : 'btn-outline-secondary' ?>">
            <?= esc($cat['name']) ?>
        </a>
    <?php endforeach; ?>
</div>

<?php
$iconMap = [
    'elektronik' => 'bi-headphones',
    'fashion'    => 'bi-bag-heart',
    'aksesoris'  => 'bi-smartwatch',
    'olahraga'   => 'bi-bicycle',
];
?>

<div class="row g-3">
    <?php foreach ($products as $p): ?>
        <?php $icon = $iconMap[$p['category_slug']] ?? 'bi-box-seam'; ?>
        <div class="col-md-6 col-lg-3">
            <div class="product-card p-3 h-100 d-flex flex-column">
                <div class="product-thumb mb-3"><i class="bi <?= esc($icon) ?>"></i></div>
                <div class="d-flex justify-content-between align-items-center mb-1">
                    <span class="badge bg-primary-subtle text-primary"><?= esc($p['category_name']) ?></span>
                    <span class="badge <?= $p['status'] === 'tersedia' ? 'bg-success-subtle text-success' : 'bg-secondary-subtle text-secondary' ?>">
                        <?= $p['status'] === 'tersedia' ? 'Stok ' . $p['stock'] : 'Habis' ?>
                    </span>
                </div>
                <h6 class="fw-bold mb-1"><?= esc($p['name']) ?></h6>
                <p class="small text-muted flex-grow-1 mb-2"><?= esc(mb_strimwidth((string) $p['description'], 0, 78, '...')) ?></p>
                <div class="d-flex justify-content-between align-items-center pt-2 border-top">
                    <span class="fw-bold text-primary">Rp <?= number_format((float) $p['price'], 0, ',', '.') ?></span>
                    <a href="<?= site_url('products/' . $p['slug']) ?>" class="btn btn-sm btn-outline-primary">Detail</a>
                </div>
            </div>
        </div>
    <?php endforeach; ?>
</div>

<?= $this->endSection() ?>
