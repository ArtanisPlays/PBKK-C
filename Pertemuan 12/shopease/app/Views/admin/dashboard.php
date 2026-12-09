<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>

<div class="row g-3 mb-4">
    <div class="col-md-2"><div class="card-clean p-3"><div class="small text-muted fw-semibold">TOTAL PRODUK</div><div class="fs-3 fw-bold text-primary"><?= esc((string) $totalProducts) ?></div></div></div>
    <div class="col-md-2"><div class="card-clean p-3"><div class="small text-muted fw-semibold">KATEGORI</div><div class="fs-3 fw-bold text-indigo"><?= esc((string) $totalCategories) ?></div></div></div>
    <div class="col-md-2"><div class="card-clean p-3"><div class="small text-muted fw-semibold">TERSEDIA</div><div class="fs-3 fw-bold text-success"><?= esc((string) $tersedia) ?></div></div></div>
    <div class="col-md-2"><div class="card-clean p-3"><div class="small text-muted fw-semibold">TIDAK TERSEDIA</div><div class="fs-3 fw-bold text-secondary"><?= esc((string) $tidakTersedia) ?></div></div></div>
    <div class="col-md-2"><div class="card-clean p-3"><div class="small text-muted fw-semibold">STOK RENDAH</div><div class="fs-3 fw-bold text-warning"><?= esc((string) $stokRendah) ?></div></div></div>
    <div class="col-md-2"><div class="card-clean p-3"><div class="small text-muted fw-semibold">STOK HABIS</div><div class="fs-3 fw-bold text-danger"><?= esc((string) $stokHabis) ?></div></div></div>
</div>

<div class="row g-4">
    <div class="col-lg-7">
        <div class="card-clean">
            <div class="p-3 border-bottom d-flex justify-content-between align-items-center">
                <span class="fw-bold"><i class="bi bi-box-seam text-primary me-2"></i>Produk Terbaru</span>
                <a href="<?= site_url('admin/products/create') ?>" class="btn btn-sm btn-primary">+ Tambah Produk</a>
            </div>
            <div class="table-responsive">
                <table class="table table-hover align-middle mb-0">
                    <thead class="table-light">
                        <tr><th class="ps-3">Produk</th><th>Kategori</th><th>Harga</th><th>Stok</th><th>Status</th></tr>
                    </thead>
                    <tbody>
                    <?php foreach ($recentProducts as $p): ?>
                        <tr>
                            <td class="ps-3 fw-semibold"><?= esc($p['name']) ?></td>
                            <td><span class="badge bg-light text-dark border"><?= esc($p['category_name']) ?></span></td>
                            <td>Rp <?= number_format((float) $p['price'], 0, ',', '.') ?></td>
                            <td><?= esc((string) $p['stock']) ?></td>
                            <td><span class="badge <?= $p['status'] === 'tersedia' ? 'bg-success' : 'bg-secondary' ?>"><?= esc($p['status']) ?></span></td>
                        </tr>
                    <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
        </div>
    </div>

    <div class="col-lg-5">
        <div class="card-clean">
            <div class="p-3 border-bottom d-flex justify-content-between align-items-center">
                <span class="fw-bold"><i class="bi bi-exclamation-triangle text-warning me-2"></i>Peringatan Stok (&le; 5)</span>
                <a href="<?= site_url('admin/products?stock=low') ?>" class="btn btn-sm btn-outline-secondary">Lihat Semua</a>
            </div>
            <div class="table-responsive">
                <table class="table table-hover align-middle mb-0">
                    <thead class="table-light">
                        <tr><th class="ps-3">Produk</th><th>Stok</th><th class="text-end pe-3">Aksi</th></tr>
                    </thead>
                    <tbody>
                    <?php foreach ($lowStockList as $p): ?>
                        <tr>
                            <td class="ps-3 fw-semibold"><?= esc($p['name']) ?></td>
                            <td><span class="badge <?= (int) $p['stock'] === 0 ? 'bg-danger' : 'bg-warning text-dark' ?>"><?= esc((string) $p['stock']) ?></span></td>
                            <td class="text-end pe-3"><a href="<?= site_url('admin/products/edit/' . $p['id_product']) ?>" class="btn btn-sm btn-outline-primary">Update Stok</a></td>
                        </tr>
                    <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</div>

<?= $this->endSection() ?>
