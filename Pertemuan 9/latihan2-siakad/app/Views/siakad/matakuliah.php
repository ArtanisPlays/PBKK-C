<?= $this->extend('layouts/sbadmin') ?>
<?= $this->section('content') ?>

<div class="card card-sb">
    <div class="card-header bg-white py-3 fw-bold text-primary"><i class="fa-solid fa-book me-2"></i>Daftar Mata Kuliah</div>
    <div class="card-body p-0">
        <table class="table table-hover align-middle mb-0">
            <thead class="table-light">
                <tr><th class="ps-3">Kode MK</th><th>Nama Mata Kuliah</th><th>SKS</th><th>Semester</th><th>Dosen Pengampu</th></tr>
            </thead>
            <tbody>
            <?php foreach ($list as $mk): ?>
                <tr>
                    <td class="ps-3 fw-semibold"><?= esc($mk['kode_mk']) ?></td>
                    <td><?= esc($mk['nama_mk']) ?></td>
                    <td><?= esc((string) $mk['sks']) ?></td>
                    <td>Semester <?= esc((string) $mk['semester']) ?></td>
                    <td><?= esc($mk['nama_dosen'] ?? '-') ?></td>
                </tr>
            <?php endforeach; ?>
            </tbody>
        </table>
    </div>
</div>

<?= $this->endSection() ?>
