<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>

<div class="card-clean">
    <div class="p-3 border-bottom d-flex flex-wrap justify-content-between align-items-center gap-2">
        <form method="get" action="<?= site_url('admin/products') ?>" class="d-flex flex-wrap gap-2">
            <input type="text" name="q" value="<?= esc($q ?? '') ?>" class="form-control form-control-sm" style="width:210px;" placeholder="Cari nama produk...">
            <select name="category" class="form-select form-select-sm" style="width:165px;">
                <option value="0">Semua Kategori</option>
                <?php foreach ($categories as $c): ?>
                    <option value="<?= esc((string) $c['id_category']) ?>" <?= ((int) ($categoryId ?? 0)) === (int) $c['id_category'] ? 'selected' : '' ?>><?= esc($c['name']) ?></option>
                <?php endforeach; ?>
            </select>
            <select name="stock" class="form-select form-select-sm" style="width:160px;">
                <option value="">Semua Stok/Status</option>
                <option value="tersedia" <?= ($stockMode ?? '') === 'tersedia' ? 'selected' : '' ?>>Tersedia</option>
                <option value="tidak_tersedia" <?= ($stockMode ?? '') === 'tidak_tersedia' ? 'selected' : '' ?>>Tidak Tersedia</option>
                <option value="low" <?= ($stockMode ?? '') === 'low' ? 'selected' : '' ?>>Stok Rendah (&le; 5)</option>
                <option value="out" <?= ($stockMode ?? '') === 'out' ? 'selected' : '' ?>>Stok Habis (0)</option>
            </select>
            <button type="submit" class="btn btn-sm btn-outline-primary">Filter</button>
        </form>
        <a href="<?= site_url('admin/products/create') ?>" class="btn btn-sm btn-primary"><i class="bi bi-plus-lg me-1"></i>Tambah Produk</a>
    </div>

    <div class="table-responsive">
        <table class="table table-hover align-middle mb-0">
            <thead class="table-light">
                <tr><th class="ps-3">Produk</th><th>Kategori</th><th>Harga</th><th>Stok</th><th>Status</th><th class="text-end pe-3">Aksi</th></tr>
            </thead>
            <tbody>
            <?php foreach ($products as $p): ?>
                <tr>
                    <td class="ps-3">
                        <div class="d-flex align-items-center gap-2">
                            <?php if (!empty($primaryImages[$p['id_product']])): ?>
                                <img src="<?= base_url('uploads/products/' . $primaryImages[$p['id_product']]) ?>" alt="" style="width:40px;height:40px;object-fit:cover;border-radius:6px;">
                            <?php else: ?>
                                <div class="bg-primary-subtle text-primary rounded d-flex align-items-center justify-content-center" style="width:40px;height:40px;"><i class="bi bi-box-seam"></i></div>
                            <?php endif; ?>
                            <div>
                                <div class="fw-semibold"><?= esc($p['name']) ?></div>
                                <small class="text-muted"><?= esc($p['slug']) ?></small>
                            </div>
                        </div>
                    </td>
                    <td><span class="badge bg-light text-dark border"><?= esc($p['category_name']) ?></span></td>
                    <td class="fw-semibold">Rp <?= number_format((float) $p['price'], 0, ',', '.') ?></td>
                    <td>
                        <span class="badge <?= (int) $p['stock'] === 0 ? 'bg-danger' : ((int) $p['stock'] <= 5 ? 'bg-warning text-dark' : 'bg-info-subtle text-info border') ?>">
                            <?= esc((string) $p['stock']) ?>
                        </span>
                    </td>
                    <td><span class="badge <?= $p['status'] === 'tersedia' ? 'bg-success' : 'bg-secondary' ?>"><?= esc($p['status']) ?></span></td>
                    <td class="text-end pe-3">
                        <a href="<?= site_url('admin/products/edit/' . $p['id_product']) ?>" class="btn btn-sm btn-outline-primary">Edit</a>
                        <form method="post" action="<?= site_url('admin/products/delete/' . $p['id_product']) ?>" class="d-inline" onsubmit="return confirm('Hapus produk ini?')">
                            <?= csrf_field() ?>
                            <button type="submit" class="btn btn-sm btn-outline-danger">Hapus</button>
                        </form>
                    </td>
                </tr>
            <?php endforeach; ?>
            </tbody>
        </table>
    </div>
    <div class="p-3 border-top">
        <?= $pager->links('products') ?>
    </div>
</div>

<?= $this->endSection() ?>
