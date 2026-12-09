<?= $this->extend('layouts/sbadmin') ?>
<?= $this->section('content') ?>

<div class="row g-4">
    <div class="col-lg-4">
        <div class="card card-sb">
            <div class="card-header bg-white py-3 fw-bold text-primary">
                <i class="fa-solid fa-user-plus me-2"></i>Tambah Mahasiswa
            </div>
            <div class="card-body">
                <form method="post" action="<?= site_url('mahasiswa/store') ?>">
                    <?= csrf_field() ?>
                    <div class="mb-2">
                        <label class="form-label small fw-semibold">NRP</label>
                        <input type="text" name="nrp" class="form-control form-control-sm" value="<?= esc(old('nrp')) ?>" required>
                    </div>
                    <div class="mb-2">
                        <label class="form-label small fw-semibold">Nama Lengkap</label>
                        <input type="text" name="nama" class="form-control form-control-sm" value="<?= esc(old('nama')) ?>" required>
                    </div>
                    <div class="mb-2">
                        <label class="form-label small fw-semibold">Program Studi</label>
                        <select name="prodi" class="form-select form-select-sm">
                            <option value="Teknik Informatika">Teknik Informatika</option>
                            <option value="Sistem Informasi">Sistem Informasi</option>
                            <option value="Teknologi Informasi">Teknologi Informasi</option>
                            <option value="Teknik Komputer">Teknik Komputer</option>
                        </select>
                    </div>
                    <div class="row g-2 mb-3">
                        <div class="col-4">
                            <label class="form-label small fw-semibold">Angkatan</label>
                            <input type="number" name="angkatan" class="form-control form-control-sm" value="2024" required>
                        </div>
                        <div class="col-4">
                            <label class="form-label small fw-semibold">IPK</label>
                            <input type="number" step="0.01" min="0" max="4" name="ipk" class="form-control form-control-sm" value="3.75" required>
                        </div>
                        <div class="col-4">
                            <label class="form-label small fw-semibold">Status</label>
                            <select name="status" class="form-select form-select-sm">
                                <option value="Aktif">Aktif</option>
                                <option value="Cuti">Cuti</option>
                                <option value="Lulus">Lulus</option>
                            </select>
                        </div>
                    </div>
                    <button type="submit" class="btn btn-primary btn-sm w-100">Simpan Mahasiswa</button>
                </form>
            </div>
        </div>
    </div>

    <div class="col-lg-8">
        <div class="card card-sb">
            <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
                <span class="fw-bold text-primary"><i class="fa-solid fa-table me-2"></i>Daftar Mahasiswa</span>
                <form method="get" action="<?= site_url('mahasiswa') ?>" class="d-flex gap-2">
                    <input type="text" name="q" value="<?= esc($q ?? '') ?>" class="form-control form-control-sm" placeholder="Cari NRP / Nama / Prodi...">
                    <button class="btn btn-sm btn-outline-primary" type="submit">Cari</button>
                </form>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <table class="table table-hover align-middle mb-0">
                        <thead class="table-light">
                            <tr><th class="ps-3">NRP</th><th>Nama</th><th>Prodi</th><th>Angkatan</th><th>IPK</th><th>Status</th><th class="text-end pe-3">Aksi</th></tr>
                        </thead>
                        <tbody>
                        <?php foreach ($mahasiswa as $m): ?>
                            <tr>
                                <td class="ps-3 fw-semibold"><?= esc($m['nrp']) ?></td>
                                <td><?= esc($m['nama']) ?></td>
                                <td><?= esc($m['prodi']) ?></td>
                                <td><?= esc((string) $m['angkatan']) ?></td>
                                <td><?= number_format((float) $m['ipk'], 2) ?></td>
                                <td><span class="badge <?= $m['status'] === 'Aktif' ? 'bg-success' : 'bg-secondary' ?>"><?= esc($m['status']) ?></span></td>
                                <td class="text-end pe-3">
                                    <form method="post" action="<?= site_url('mahasiswa/delete/' . $m['id']) ?>" class="d-inline" onsubmit="return confirm('Hapus mahasiswa ini?')">
                                        <?= csrf_field() ?>
                                        <button type="submit" class="btn btn-outline-danger btn-sm"><i class="fa-solid fa-trash"></i></button>
                                    </form>
                                </td>
                            </tr>
                        <?php endforeach; ?>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </div>
</div>

<?= $this->endSection() ?>
