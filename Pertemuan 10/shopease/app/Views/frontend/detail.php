<?= $this->extend('layouts/frontend') ?>
<?= $this->section('content') ?>

<a href="<?= site_url('/') ?>" class="btn btn-sm btn-outline-secondary mb-3"><i class="bi bi-arrow-left me-1"></i>Kembali ke Katalog</a>
<div class="card border-0 shadow-sm p-4">
    <div class="row g-4 align-items-center">
        <div class="col-md-5">
            <div class="product-thumb" style="height:260px;font-size:4.5rem;"><i class="bi bi-box-seam"></i></div>
        </div>
        <div class="col-md-7">
            <span class="badge bg-primary-subtle text-primary mb-2"><?= esc($product['category_name']) ?></span>
            <h2 class="fw-bold"><?= esc($product['name']) ?></h2>
            <div class="fs-3 fw-bold text-primary my-3">Rp <?= number_format((float) $product['price'], 0, ',', '.') ?></div>
            <p class="text-secondary"><?= esc($product['description']) ?></p>
            <div class="mb-3">
                <span class="badge <?= $product['status'] === 'tersedia' ? 'bg-success' : 'bg-secondary' ?> px-3 py-2">
                    Status: <?= esc($product['status']) ?> • Stok: <?= esc((string) $product['stock']) ?>
                </span>
            </div>
            <button type="button" class="btn btn-primary px-4" disabled><i class="bi bi-cart-plus me-2"></i>Keranjang (Tahap Selanjutnya)</button>
        </div>
    </div>
</div>

<?= $this->endSection() ?>
