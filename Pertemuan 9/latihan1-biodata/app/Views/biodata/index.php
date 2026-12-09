<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= esc($title ?? 'Biodata CI4') ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.2/css/all.min.css" rel="stylesheet">
    <style>
        :root { --sb-primary: #4e73df; --sb-dark: #224abe; --sb-bg: #f8f9fc; }
        body { background: var(--sb-bg); font-family: 'Segoe UI', system-ui, sans-serif; color: #3a3b45; }
        .sb-wrapper { display: flex; min-height: 100vh; }
        .sb-sidebar { width: 240px; background: linear-gradient(180deg, #4e73df 10%, #224abe 100%); color: #fff; flex-shrink: 0; }
        .sb-brand { padding: 1.25rem 1rem; font-weight: 800; letter-spacing: .04em; border-bottom: 1px solid rgba(255,255,255,.15); font-size: 1rem; }
        .sb-nav-link { display: flex; align-items: center; gap: .75rem; padding: .8rem 1.2rem; color: rgba(255,255,255,.85); text-decoration: none; font-size: .9rem; }
        .sb-nav-link:hover, .sb-nav-link.active { color: #fff; background: rgba(255,255,255,.12); font-weight: 600; }
        .sb-content { flex: 1; display: flex; flex-direction: column; }
        .sb-topbar { background: #fff; padding: .9rem 1.75rem; box-shadow: 0 .15rem 1.2rem rgba(58,59,69,.1); display: flex; justify-content: space-between; align-items: center; }
        .card-sb { border: 0; border-radius: .5rem; box-shadow: 0 .15rem 1.25rem rgba(58,59,69,.08); }
        .border-left-primary { border-left: .28rem solid #4e73df !important; }
        .border-left-success { border-left: .28rem solid #1cc88a !important; }
        .border-left-info { border-left: .28rem solid #36b9cc !important; }
        .border-left-warning { border-left: .28rem solid #f6c23e !important; }
    </style>
</head>
<body>
<div class="sb-wrapper">
    <aside class="sb-sidebar">
        <div class="sb-brand"><i class="fa-solid fa-code me-2"></i>PBKK C • CI4</div>
        <div class="px-3 pt-3 pb-1 text-uppercase small" style="color:rgba(255,255,255,.5);font-size:.7rem;font-weight:700;">Latihan 1</div>
        <a href="<?= site_url('/') ?>" class="sb-nav-link active"><i class="fa-solid fa-id-card"></i> Biodata &amp; Warm-up</a>
        <div class="px-3 pt-3 pb-1 text-uppercase small" style="color:rgba(255,255,255,.5);font-size:.7rem;font-weight:700;">Info Stack</div>
        <div class="px-3 py-2 small" style="color:rgba(255,255,255,.8);line-height:1.6;">
            <div><i class="fa-solid fa-circle-check text-success me-1"></i> CodeIgniter 4</div>
            <div><i class="fa-solid fa-circle-check text-success me-1"></i> SB Admin Layout</div>
            <div><i class="fa-solid fa-circle-check text-success me-1"></i> MySQL Connected</div>
        </div>
    </aside>

    <div class="sb-content">
        <header class="sb-topbar">
            <div>
                <h5 class="mb-0 fw-bold text-dark">Pertemuan 9 — Latihan 1: Biodata &amp; Warm-up CodeIgniter 4</h5>
                <small class="text-muted">Template SB Admin terintegrasi MySQL (<code>db_pbkk_latihan1</code>)</small>
            </div>
            <span class="badge bg-success-subtle text-success border border-success-subtle px-3 py-2">
                <i class="fa-solid fa-database me-1"></i> MySQL Terhubung
            </span>
        </header>

        <main class="p-4">
            <?php if (session()->getFlashdata('success')): ?>
                <div class="alert alert-success alert-dismissible fade show"><?= esc(session()->getFlashdata('success')) ?></div>
            <?php endif; ?>
            <?php if (session()->getFlashdata('errors')): ?>
                <div class="alert alert-danger">
                    <ul class="mb-0">
                        <?php foreach (session()->getFlashdata('errors') as $err): ?>
                            <li><?= esc($err) ?></li>
                        <?php endforeach; ?>
                    </ul>
                </div>
            <?php endif; ?>

            <!-- KPI Cards -->
            <div class="row g-3 mb-4">
                <div class="col-md-3">
                    <div class="card card-sb border-left-primary p-3">
                        <div class="text-uppercase text-primary fw-bold small">Framework</div>
                        <div class="h5 fw-bold mb-0 mt-1">CodeIgniter 4</div>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card card-sb border-left-success p-3">
                        <div class="text-uppercase text-success fw-bold small">Catatan Selesai</div>
                        <div class="h5 fw-bold mb-0 mt-1"><?= esc((string) $totalSelesai) ?> Topik</div>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card card-sb border-left-warning p-3">
                        <div class="text-uppercase text-warning fw-bold small">Sedang Berjalan</div>
                        <div class="h5 fw-bold mb-0 mt-1"><?= esc((string) $totalBerjalan) ?> Topik</div>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card card-sb border-left-info p-3">
                        <div class="text-uppercase text-info fw-bold small">Keahlian Tercatat</div>
                        <div class="h5 fw-bold mb-0 mt-1"><?= count($skills) ?> Teknologi</div>
                    </div>
                </div>
            </div>

            <div class="row g-4">
                <!-- Biodata Card -->
                <div class="col-lg-5">
                    <div class="card card-sb mb-4">
                        <div class="card-header bg-white py-3 fw-bold text-primary">
                            <i class="fa-solid fa-user-graduate me-2"></i>Profil Biodata (MySQL)
                        </div>
                        <div class="card-body">
                            <?php if ($profil): ?>
                                <div class="d-flex align-items-center mb-3">
                                    <div class="rounded-circle bg-primary text-white d-flex align-items-center justify-content-center fw-bold fs-4 me-3" style="width:56px;height:56px;">
                                        <?= esc(strtoupper(substr($profil['nama'], 0, 1))) ?>
                                    </div>
                                    <div>
                                        <h5 class="mb-0 fw-bold"><?= esc($profil['nama']) ?></h5>
                                        <small class="text-muted"><?= esc($profil['prodi']) ?> • <?= esc($profil['kelas']) ?></small>
                                    </div>
                                </div>
                                <table class="table table-sm table-borderless mb-3">
                                    <tr><td class="text-muted" style="width:110px;">NRP / NIM</td><td class="fw-semibold"><?= esc($profil['nim']) ?></td></tr>
                                    <tr><td class="text-muted">Email</td><td><?= esc($profil['email']) ?></td></tr>
                                    <tr><td class="text-muted">Domisili</td><td><?= esc($profil['kota']) ?></td></tr>
                                </table>
                                <p class="small text-secondary mb-3"><?= esc($profil['bio']) ?></p>
                                <div class="d-flex flex-wrap gap-1">
                                    <?php foreach ($skills as $skill): ?>
                                        <span class="badge bg-primary-subtle text-primary border border-primary-subtle"><?= esc($skill) ?></span>
                                    <?php endforeach; ?>
                                </div>
                            <?php endif; ?>
                        </div>
                    </div>

                    <div class="card card-sb">
                        <div class="card-header bg-white py-3 fw-bold text-primary">
                            <i class="fa-solid fa-plus-circle me-2"></i>Tambah Catatan Belajar
                        </div>
                        <div class="card-body">
                            <form method="post" action="<?= site_url('catatan/store') ?>">
                                <?= csrf_field() ?>
                                <div class="mb-2">
                                    <label class="form-label small fw-semibold">Judul</label>
                                    <input type="text" name="judul" class="form-control form-control-sm" placeholder="Contoh: Routing CI4" required>
                                </div>
                                <div class="row g-2 mb-2">
                                    <div class="col-7">
                                        <label class="form-label small fw-semibold">Topik</label>
                                        <input type="text" name="topik" class="form-control form-control-sm" placeholder="MVC / Model" required>
                                    </div>
                                    <div class="col-5">
                                        <label class="form-label small fw-semibold">Status</label>
                                        <select name="status" class="form-select form-select-sm">
                                            <option value="Selesai">Selesai</option>
                                            <option value="Berjalan">Berjalan</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <label class="form-label small fw-semibold">Ringkasan</label>
                                    <textarea name="ringkasan" rows="2" class="form-control form-control-sm" required></textarea>
                                </div>
                                <button type="submit" class="btn btn-primary btn-sm w-100">Simpan ke MySQL</button>
                            </form>
                        </div>
                    </div>
                </div>

                <!-- Catatan Table -->
                <div class="col-lg-7">
                    <div class="card card-sb">
                        <div class="card-header bg-white py-3 fw-bold text-primary">
                            <i class="fa-solid fa-book-open me-2"></i>Log Pembelajaran CodeIgniter 4
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <table class="table table-hover align-middle mb-0">
                                    <thead class="table-light">
                                        <tr>
                                            <th class="ps-3">Judul &amp; Ringkasan</th>
                                            <th>Topik</th>
                                            <th>Status</th>
                                            <th class="text-end pe-3">Aksi</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                    <?php foreach ($catatan as $row): ?>
                                        <tr>
                                            <td class="ps-3">
                                                <div class="fw-semibold"><?= esc($row['judul']) ?></div>
                                                <div class="small text-muted"><?= esc($row['ringkasan']) ?></div>
                                            </td>
                                            <td><span class="badge bg-light text-dark border"><?= esc($row['topik']) ?></span></td>
                                            <td>
                                                <span class="badge <?= $row['status'] === 'Selesai' ? 'bg-success' : 'bg-warning text-dark' ?>">
                                                    <?= esc($row['status']) ?>
                                                </span>
                                            </td>
                                            <td class="text-end pe-3">
                                                <form method="post" action="<?= site_url('catatan/delete/' . $row['id']) ?>" class="d-inline">
                                                    <?= csrf_field() ?>
                                                    <button class="btn btn-outline-danger btn-sm" type="submit"><i class="fa-solid fa-trash"></i></button>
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
        </main>
    </div>
</div>
</body>
</html>
