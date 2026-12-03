<footer class="tiketin-footer text-white pt-5 pb-4">
    <div class="container">
        <div class="row g-4 pb-4 border-bottom border-white border-opacity-10">
            <div class="col-lg-4 col-md-6">
                <a class="d-inline-flex align-items-center gap-2 text-decoration-none text-white fw-bold mb-3" href="<?= base_url('/') ?>">
                    <span class="brand-mark d-inline-flex align-items-center justify-content-center">
                        <i class="bi bi-ticket-perforated-fill"></i>
                    </span>
                    <span class="brand-wordmark fs-4">TIKET<span class="text-tiketin-accent">IN</span></span>
                </a>
                <p class="text-white-50 small lh-lg mb-3">
                    Platform pemesanan dan pengelolaan tiket digital yang mudah digunakan, aman, transparan, dan efisien bagi penyelenggara maupun pelanggan.
                </p>
                <div class="d-flex flex-wrap gap-2">
                    <span class="footer-chip"><i class="bi bi-shield-lock me-1"></i>HTTPS &amp; CSRF</span>
                    <span class="footer-chip"><i class="bi bi-qr-code me-1"></i>Anti-Duplikat QR</span>
                </div>
            </div>

            <div class="col-lg-2 col-md-6 col-6">
                <h6 class="footer-heading mb-3">Jelajahi</h6>
                <ul class="list-unstyled footer-links small">
                    <li><a href="#event-populer">Event Populer</a></li>
                    <li><a href="#event-terbaru">Event Terbaru</a></li>
                    <li><a href="#kategori">Semua Kategori</a></li>
                    <li><a href="#cara-kerja">Alur Pemesanan</a></li>
                    <li><a href="#faq">Bantuan &amp; FAQ</a></li>
                </ul>
            </div>

            <div class="col-lg-3 col-md-6 col-6">
                <h6 class="footer-heading mb-3">Kategori Acara</h6>
                <ul class="list-unstyled footer-links small">
                    <?php foreach (($categories ?? []) as $cat): ?>
                        <li>
                            <a href="#event-terbaru" data-footer-category="<?= esc($cat['slug']) ?>">
                                <?= esc($cat['category_name']) ?>
                            </a>
                        </li>
                    <?php endforeach; ?>
                </ul>
            </div>

            <div class="col-lg-3 col-md-6">
                <h6 class="footer-heading mb-3">Portal &amp; Pembayaran</h6>
                <ul class="list-unstyled footer-links small mb-3">
                    <li><a href="#penyelenggara">Portal Event Organizer</a></li>
                    <li><a href="#penyelenggara">Check-in Ticket Officer</a></li>
                    <li><a href="#" data-auth-modal="login">Customer Dashboard</a></li>
                </ul>
                <div class="d-flex flex-wrap gap-2">
                    <?php foreach (($paymentMethods ?? []) as $pm): ?>
                        <span class="payment-pill-dark">
                            <i class="bi <?= esc($pm['icon']) ?> me-1"></i><?= esc($pm['name']) ?>
                        </span>
                    <?php endforeach; ?>
                </div>
            </div>
        </div>

        <div class="d-flex flex-column flex-md-row justify-content-between align-items-center gap-2 pt-4 small text-white-50">
            <div>&copy; <?= date('Y') ?> <strong class="text-white">TIKETIN</strong> — Online Ticket Booking &amp; Management System.</div>
            <div>Dibangun dengan CodeIgniter 4, PHP 8.2+, Bootstrap 5 &amp; MySQL.</div>
        </div>
    </div>
</footer>
