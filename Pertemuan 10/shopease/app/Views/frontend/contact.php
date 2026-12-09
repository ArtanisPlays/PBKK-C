<?= $this->extend('layouts/frontend') ?>
<?= $this->section('content') ?>
<div class="row g-4">
    <div class="col-md-6">
        <div class="card border-0 shadow-sm p-4 h-100">
            <h2 class="fw-bold mb-3">Hubungi Kami</h2>
            <p class="text-secondary">Butuh bantuan mengenai pesanan atau produk ShopEase? Hubungi tim layanan pelanggan kami.</p>
            <ul class="list-unstyled text-secondary mb-0">
                <li class="mb-2"><i class="bi bi-envelope text-primary me-2"></i>support@shopease.local</li>
                <li class="mb-2"><i class="bi bi-telephone text-primary me-2"></i>(031) 555-0199</li>
                <li><i class="bi bi-geo-alt text-primary me-2"></i>Kampus ITS Sukolilo, Surabaya</li>
            </ul>
        </div>
    </div>
    <div class="col-md-6">
        <div class="card border-0 shadow-sm p-4">
            <h5 class="fw-bold mb-3">Kirim Pesan</h5>
            <div class="mb-2"><label class="form-label small">Nama</label><input type="text" class="form-control" placeholder="Nama lengkap"></div>
            <div class="mb-2"><label class="form-label small">Email</label><input type="email" class="form-control" placeholder="nama@email.com"></div>
            <div class="mb-3"><label class="form-label small">Pesan</label><textarea class="form-control" rows="3"></textarea></div>
            <button type="button" class="btn btn-primary" onclick="alert('Terima kasih, pesan Anda telah dicatat!')">Kirim</button>
        </div>
    </div>
</div>
<?= $this->endSection() ?>
