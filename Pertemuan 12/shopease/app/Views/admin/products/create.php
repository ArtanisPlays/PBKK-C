<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>

<div class="card-clean p-4" style="max-width:760px;">
    <h5 class="fw-bold mb-3">Tambah Produk Baru</h5>
    <form method="post" enctype="multipart/form-data" action="<?= site_url('admin/products/store') ?>">
        <?= csrf_field() ?>
        <div class="row g-3 mb-3">
            <div class="col-md-7">
                <label class="form-label small fw-semibold">Nama Produk</label>
                <input type="text" name="name" value="<?= esc(old('name')) ?>" class="form-control" required>
            </div>
            <div class="col-md-5">
                <label class="form-label small fw-semibold">Kategori</label>
                <select name="id_category" class="form-select" required>
                    <option value="">-- Pilih Kategori --</option>
                    <?php foreach ($categories as $c): ?>
                        <option value="<?= esc((string) $c['id_category']) ?>" <?= old('id_category') == $c['id_category'] ? 'selected' : '' ?>><?= esc($c['name']) ?></option>
                    <?php endforeach; ?>
                </select>
            </div>
        </div>
        <div class="row g-3 mb-3">
            <div class="col-md-4">
                <label class="form-label small fw-semibold">Harga (Rp)</label>
                <input type="number" name="price" step="100" min="0" value="<?= esc(old('price', '0')) ?>" class="form-control" required>
            </div>
            <div class="col-md-4">
                <label class="form-label small fw-semibold">Stok</label>
                <input type="number" name="stock" min="0" value="<?= esc(old('stock', '0')) ?>" class="form-control" required>
            </div>
            <div class="col-md-4">
                <label class="form-label small fw-semibold">Status</label>
                <select name="status" class="form-select">
                    <option value="tersedia">Tersedia</option>
                    <option value="tidak_tersedia">Tidak Tersedia</option>
                </select>
            </div>
        </div>
        <div class="mb-3">
            <label class="form-label small fw-semibold">Deskripsi</label>
            <textarea name="description" rows="3" class="form-control"><?= esc(old('description')) ?></textarea>
        </div>
        <div class="mb-4">
            <label class="form-label small fw-semibold">Gambar Produk (JPG/PNG/WEBP, maks. 2MB, boleh lebih dari satu)</label>
            <input type="file" name="images[]" accept=".jpg,.jpeg,.png,.webp" multiple class="form-control">
        </div>
        <div class="d-flex gap-2">
            <button type="submit" class="btn btn-primary">Simpan Produk</button>
            <a href="<?= site_url('admin/products') ?>" class="btn btn-outline-secondary">Kembali</a>
        </div>
    </form>
</div>

<?= $this->endSection() ?>
