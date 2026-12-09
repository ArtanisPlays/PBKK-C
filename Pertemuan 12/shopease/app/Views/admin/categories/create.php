<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card-clean p-4" style="max-width:600px;">
    <h5 class="fw-bold mb-3">Tambah Kategori</h5>
    <form method="post" action="<?= site_url('admin/categories/store') ?>">
        <?= csrf_field() ?>
        <div class="mb-3">
            <label class="form-label small fw-semibold">Nama Kategori</label>
            <input type="text" name="name" value="<?= esc(old('name')) ?>" class="form-control" required>
        </div>
        <div class="mb-4">
            <label class="form-label small fw-semibold">Deskripsi</label>
            <textarea name="description" rows="3" class="form-control"><?= esc(old('description')) ?></textarea>
        </div>
        <button type="submit" class="btn btn-primary">Simpan Kategori</button>
        <a href="<?= site_url('admin/categories') ?>" class="btn btn-outline-secondary">Kembali</a>
    </form>
</div>
<?= $this->endSection() ?>
