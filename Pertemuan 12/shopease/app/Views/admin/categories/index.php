<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>

<div class="card-clean">
    <div class="p-3 border-bottom d-flex justify-content-between align-items-center">
        <span class="fw-bold">Daftar Kategori Produk</span>
        <a href="<?= site_url('admin/categories/create') ?>" class="btn btn-sm btn-primary">+ Tambah Kategori</a>
    </div>
    <div class="table-responsive">
        <table class="table table-hover align-middle mb-0">
            <thead class="table-light">
                <tr><th class="ps-3">ID</th><th>Nama Kategori</th><th>Slug</th><th>Deskripsi</th><th>Jumlah Produk</th><th class="text-end pe-3">Aksi</th></tr>
            </thead>
            <tbody>
            <?php foreach ($categories as $c): ?>
                <tr>
                    <td class="ps-3"><?= esc((string) $c['id_category']) ?></td>
                    <td class="fw-semibold"><?= esc($c['name']) ?></td>
                    <td><code><?= esc($c['slug']) ?></code></td>
                    <td class="small text-muted"><?= esc($c['description'] ?: '-') ?></td>
                    <td><span class="badge bg-primary-subtle text-primary"><?= esc((string) $c['product_count']) ?> produk</span></td>
                    <td class="text-end pe-3">
                        <a href="<?= site_url('admin/categories/edit/' . $c['id_category']) ?>" class="btn btn-sm btn-outline-primary">Edit</a>
                        <form method="post" action="<?= site_url('admin/categories/delete/' . $c['id_category']) ?>" class="d-inline" onsubmit="return confirm('Hapus kategori ini?')">
                            <?= csrf_field() ?>
                            <button type="submit" class="btn btn-sm btn-outline-danger">Hapus</button>
                        </form>
                    </td>
                </tr>
            <?php endforeach; ?>
            </tbody>
        </table>
    </div>
</div>

<?= $this->endSection() ?>
