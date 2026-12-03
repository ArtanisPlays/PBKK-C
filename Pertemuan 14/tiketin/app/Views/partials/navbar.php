<header class="tiketin-header sticky-top" id="siteNavbar">
    <nav class="navbar navbar-expand-lg navbar-dark py-3" aria-label="Navigasi utama TIKETIN">
        <div class="container">
            <a class="navbar-brand d-flex align-items-center gap-2 fw-bold" href="<?= base_url('/') ?>">
                <span class="brand-mark d-inline-flex align-items-center justify-content-center" aria-hidden="true">
                    <i class="bi bi-ticket-perforated-fill"></i>
                </span>
                <span class="brand-wordmark">TIKET<span class="text-tiketin-accent">IN</span></span>
            </a>

            <button class="navbar-toggler border-0 shadow-none" type="button" data-bs-toggle="collapse" data-bs-target="#tiketinNav" aria-controls="tiketinNav" aria-expanded="false" aria-label="Buka navigasi">
                <span class="navbar-toggler-icon"></span>
            </button>

            <div class="collapse navbar-collapse" id="tiketinNav">
                <ul class="navbar-nav mx-auto gap-lg-2 my-3 my-lg-0">
                    <li class="nav-item">
                        <a class="nav-link" href="#kategori">Kategori</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="#event-populer">Event Populer</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="#event-terbaru">Event Terbaru</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="#cara-kerja">Cara Kerja</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="#penyelenggara">Untuk Penyelenggara</a>
                    </li>
                </ul>

                <div class="d-flex align-items-center gap-2">
                    <button type="button" class="btn btn-outline-light btn-sm px-3 py-2 fw-semibold rounded-pill" data-auth-modal="login">
                        Masuk
                    </button>
                    <button type="button" class="btn btn-tiketin-accent btn-sm px-3 py-2 fw-semibold rounded-pill" data-auth-modal="register">
                        <i class="bi bi-person-plus me-1"></i>Daftar Gratis
                    </button>
                </div>
            </div>
        </div>
    </nav>
</header>
