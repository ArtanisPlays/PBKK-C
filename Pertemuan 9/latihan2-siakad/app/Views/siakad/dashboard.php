<?= $this->extend('layouts/sbadmin') ?>
<?= $this->section('content') ?>

<div class="row g-3 mb-4">
    <div class="col-md-3">
        <div class="card card-sb border-left-primary p-3">
            <div class="text-uppercase text-primary fw-bold small">Total Mahasiswa</div>
            <div class="h4 fw-bold mb-0 mt-1"><?= esc((string) $totalMhs) ?></div>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card card-sb border-left-success p-3">
            <div class="text-uppercase text-success fw-bold small">Mata Kuliah</div>
            <div class="h4 fw-bold mb-0 mt-1"><?= esc((string) $totalMk) ?></div>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card card-sb border-left-info p-3">
            <div class="text-uppercase text-info fw-bold small">Dosen Pengampu</div>
            <div class="h4 fw-bold mb-0 mt-1"><?= esc((string) $totalDosen) ?></div>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card card-sb border-left-warning p-3">
            <div class="text-uppercase text-warning fw-bold small">Rata-rata IPK</div>
            <div class="h4 fw-bold mb-0 mt-1"><?= esc($avgIpk) ?></div>
        </div>
    </div>
</div>

<div class="row g-4">
    <div class="col-lg-7">
        <div class="card card-sb">
            <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
                <span class="fw-bold text-primary"><i class="fa-solid fa-users me-2"></i>Mahasiswa Terbaru</span>
                <a href="<?= site_url('mahasiswa') ?>" class="btn btn-sm btn-primary">Kelola Mahasiswa</a>
            </div>
            <div class="card-body p-0">
                <table class="table table-hover align-middle mb-0">
                    <thead class="table-light">
                        <tr><th class="ps-3">NRP</th><th>Nama</th><th>Prodi</th><th>IPK</th><th>Status</th></tr>
                    </thead>
                    <tbody>
                    <?php foreach ($recentMhs as $m): ?>
                        <tr>
                            <td class="ps-3 fw-semibold"><?= esc($m['nrp']) ?></td>
                            <td><?= esc($m['nama']) ?></td>
                            <td><?= esc($m['prodi']) ?></td>
                            <td><?= number_format((float) $m['ipk'], 2) ?></td>
                            <td><span class="badge <?= $m['status'] === 'Aktif' ? 'bg-success' : 'bg-secondary' ?>"><?= esc($m['status']) ?></span></td>
                        </tr>
                    <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
        </div>
    </div>

    <div class="col-lg-5">
        <div class="card card-sb">
            <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
                <span class="fw-bold text-primary"><i class="fa-solid fa-book me-2"></i>Kurikulum Mata Kuliah</span>
                <a href="<?= site_url('matakuliah') ?>" class="btn btn-sm btn-outline-primary">Detail</a>
            </div>
            <div class="card-body p-0">
                <table class="table table-hover align-middle mb-0">
                    <thead class="table-light">
                        <tr><th class="ps-3">Kode</th><th>Mata Kuliah</th><th>SKS</th></tr>
                    </thead>
                    <tbody>
                    <?php foreach ($mataKuliah as $mk): ?>
                        <tr>
                            <td class="ps-3 fw-semibold"><?= esc($mk['kode_mk']) ?></td>
                            <td>
                                <div><?= esc($mk['nama_mk']) ?></div>
                                <small class="text-muted"><?= esc($mk['nama_dosen'] ?? '-') ?></small>
                            </td>
                            <td><span class="badge bg-info-subtle text-info border"><?= esc((string) $mk['sks']) ?> SKS</span></td>
                        </tr>
                    <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</div>

<?= $this->endSection() ?>
