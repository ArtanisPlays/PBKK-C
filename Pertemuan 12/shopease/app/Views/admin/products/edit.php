<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>

<div class="row g-4">
    <div class="col-lg-7">
        <div class="card-clean p-4">
            <h5 class="fw-bold mb-3">Edit Produk</h5>
            <form method="post" enctype="multipart/form-data" action="<?= site_url('admin/products/update/' . $product['id_product']) ?>">
                <?= csrf_field() ?>
                <div class="row g-3 mb-3">
                    <div class="col-md-7">
                        <label class="form-label small fw-semibold">Nama Produk</label>
                        <input type="text" name="name" value="<?= esc(old('name', $product['name'])) ?>" class="form-control" required>
                    </div>
                    <div class="col-md-5">
                        <label class="form-label small fw-semibold">Kategori</label>
                        <select name="id_category" class="form-select" required>
                            <?php foreach ($categories as $c): ?>
                                <option value="<?= esc((string) $c['id_category']) ?>" <?= (int) $product['id_category'] === (int) $c['id_category'] ? 'selected' : '' ?>><?= esc($c['name']) ?></option>
                            <?php endforeach; ?>
                        </select>
                    </div>
                </div>
                <div class="row g-3 mb-3">
                    <div class="col-md-4">
                        <label class="form-label small fw-semibold">Harga (Rp)</label>
                        <input type="number" name="price" step="100" min="0" value="<?= esc(old('price', (string) $product['price'])) ?>" class="form-control" required>
                    </div>
                    <div class="col-md-4">
                        <label class="form-label small fw-semibold">Stok</label>
                        <input type="number" name="stock" min="0" value="<?= esc(old('stock', (string) $product['stock'])) ?>" class="form-control" required>
                    </div>
                    <div class="col-md-4">
                        <label class="form-label small fw-semibold">Status</label>
                        <select name="status" class="form-select">
                            <option value="tersedia" <?= $product['status'] === 'tersedia' ? 'selected' : '' ?>>Tersedia</option>
                            <option value="tidak_tersedia" <?= $product['status'] === 'tidak_tersedia' ? 'selected' : '' ?>>Tidak Tersedia</option>
                        </select>
                    </div>
                </div>
                <div class="mb-3">
                    <label class="form-label small fw-semibold">Deskripsi</label>
                    <textarea name="description" rows="3" class="form-control"><?= esc(old('description', (string) $product['description'])) ?></textarea>
                </div>
                <div class="mb-4">
                    <label class="form-label small fw-semibold">Tambah Gambar Baru</label>
                    <input type="file" name="images[]" accept=".jpg,.jpeg,.png,.webp" multiple class="form-control">
                </div>
                <div class="d-flex gap-2">
                    <button type="submit" class="btn btn-primary">Update Produk</button>
                    <a href="<?= site_url('admin/products') ?>" class="btn btn-outline-secondary">Kembali</a>
                </div>
            </form>
        </div>
    </div>

    <div class="col-lg-5">
        <div class="card-clean p-4">
            <h5 class="fw-bold mb-3">Galeri Gambar Produk</h5>
            <?php if (empty($images)): ?>
                <p class="text-muted small mb-0">Belum ada gambar terunggah untuk produk ini.</p>
            <?php else: ?>
                <div class="row g-3">
                    <?php foreach ($images as $img): ?>
                        <div class="col-6">
                            <div class="border rounded p-2 text-center">
                                <img src="<?= base_url('uploads/products/' . $img['image']) ?>" alt="" class="img-fluid rounded mb-2" style="height:100px;object-fit:cover;">
                                <?php if ((int) $img['is_primary'] === 1): ?>
                                    <span class="badge bg-success mb-2">Utama</span>
                                <?php else: ?>
                                    <form method="post" action="<?= site_url('admin/products/images/primary/' . $img['id_image']) ?>" class="d-inline">
                                        <?= csrf_field() ?>
                                        <button type="submit" class="btn btn-xs btn-outline-primary btn-sm mb-1">Jadikan Utama</button>
                                    </form>
                                <?php endif; ?>
                                <form method="post" action="<?= site_url('admin/products/images/delete/' . $img['id_image']) ?>" class="d-inline">
                                    <?= csrf_field() ?>
                                    <button type="submit" class="btn btn-sm btn-outline-danger">Hapus</button>
                                </form>
                            </div>
                        </div>
                    <?php endforeach; ?>
                </div>
            <?php endif; ?>
        </div>
    </div>
</div>

<?= $this->endSection() ?>
