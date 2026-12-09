<?= $this->extend('layouts/sbadmin') ?>
<?= $this->section('content') ?>

<div class="card card-sb">
    <div class="card-header bg-white py-3 fw-bold text-primary"><i class="fa-solid fa-chalkboard-user me-2"></i>Daftar Dosen Pengampu</div>
    <div class="card-body p-0">
        <table class="table table-hover align-middle mb-0">
            <thead class="table-light">
                <tr><th class="ps-3">NIP</th><th>Nama Dosen</th><th>Bidang Keahlian</th><th>Email</th></tr>
            </thead>
            <tbody>
            <?php foreach ($dosenList as $d): ?>
                <tr>
                    <td class="ps-3 fw-semibold"><?= esc($d['nip']) ?></td>
                    <td><?= esc($d['nama']) ?></td>
                    <td><?= esc($d['bidang']) ?></td>
                    <td><?= esc($d['email']) ?></td>
                </tr>
            <?php endforeach; ?>
            </tbody>
        </table>
    </div>
</div>

<?= $this->endSection() ?>
