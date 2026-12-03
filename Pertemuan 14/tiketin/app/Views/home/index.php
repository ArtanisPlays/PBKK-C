<?= $this->extend('layouts/main') ?>

<?= $this->section('content') ?>

<!-- =========================================================
     1. HERO SECTION + SEARCH BAR (PRD Section 9.2 & FR-017)
========================================================= -->
<section class="tiketin-hero position-relative overflow-hidden">
    <div class="hero-orb hero-orb-1" aria-hidden="true"></div>
    <div class="hero-orb hero-orb-2" aria-hidden="true"></div>
    <div class="hero-grid-overlay" aria-hidden="true"></div>

    <div class="container position-relative z-1 py-5">
        <div class="row align-items-center g-5 pt-lg-3 pb-lg-5">
            <!-- Left Copy -->
            <div class="col-lg-7 text-white">
                <div class="hero-eyebrow d-inline-flex align-items-center gap-2 mb-3">
                    <span class="pulse-dot" aria-hidden="true"></span>
                    <span>Platform Tiket Digital &amp; Validasi QR Code</span>
                </div>

                <h1 class="hero-title fw-bold mb-3">
                    Pesan Tiket Acara Favorit, Terima <span class="text-tiketin-accent">E-Ticket QR</span> dalam Hitungan Detik
                </h1>

                <p class="hero-subtitle text-white text-opacity-75 mb-4">
                    Temukan seminar, konser, kegiatan pendidikan, festival, hingga meetup komunitas terbaik di Indonesia. Stok kuota real-time anti-overselling, pembayaran fleksibel, dan check-in super cepat.
                </p>

                <!-- Hero Event Search Bar (FR-017) -->
                <form id="heroSearchForm" class="hero-search-card p-2 p-md-3 rounded-4 shadow-lg" role="search" aria-label="Cari acara di TIKETIN">
                    <div class="row g-2 align-items-center">
                        <div class="col-md-5">
                            <label for="searchKeyword" class="visually-hidden">Cari nama acara atau lokasi</label>
                            <div class="input-group input-group-clean">
                                <span class="input-group-text bg-transparent border-0 text-secondary">
                                    <i class="bi bi-search"></i>
                                </span>
                                <input
                                    type="text"
                                    id="searchKeyword"
                                    class="form-control border-0 shadow-none"
                                    placeholder="Cari konser, seminar, venue..."
                                    autocomplete="off"
                                >
                            </div>
                        </div>

                        <div class="col-sm-6 col-md-3">
                            <label for="searchCategory" class="visually-hidden">Pilih kategori acara</label>
                            <select id="searchCategory" class="form-select border-0 shadow-none search-select">
                                <option value="all">Semua Kategori</option>
                                <?php foreach ($categories as $cat): ?>
                                    <option value="<?= esc($cat['slug']) ?>"><?= esc($cat['category_name']) ?></option>
                                <?php endforeach; ?>
                            </select>
                        </div>

                        <div class="col-sm-6 col-md-2">
                            <label for="searchCity" class="visually-hidden">Pilih kota</label>
                            <select id="searchCity" class="form-select border-0 shadow-none search-select">
                                <option value="all">Semua Kota</option>
                                <?php foreach ($cities as $city): ?>
                                    <option value="<?= esc(strtolower($city)) ?>"><?= esc($city) ?></option>
                                <?php endforeach; ?>
                            </select>
                        </div>

                        <div class="col-md-2 d-grid">
                            <button type="submit" class="btn btn-tiketin-accent fw-bold py-2 rounded-3">
                                Cari
                            </button>
                        </div>
                    </div>
                </form>

                <!-- Quick Popular Search Chips -->
                <div class="d-flex flex-wrap align-items-center gap-2 mt-3 small">
                    <span class="text-white-50">Populer:</span>
                    <button type="button" class="quick-chip" data-quick-category="seminar-workshop">Seminar AI</button>
                    <button type="button" class="quick-chip" data-quick-category="konser-pertunjukan">Konser Live</button>
                    <button type="button" class="quick-chip" data-quick-category="festival-pameran">Festival Bali</button>
                    <button type="button" class="quick-chip" data-quick-category="kegiatan-komunitas">DevFest</button>
                </div>
            </div>

            <!-- Right Interactive E-Ticket Showcase -->
            <div class="col-lg-5">
                <div class="ticket-showcase position-relative mx-auto">
                    <!-- Floating Status Pill Top -->
                    <div class="floating-badge floating-badge-top d-none d-sm-flex align-items-center gap-2 shadow">
                        <span class="floating-icon bg-success bg-opacity-10 text-success">
                            <i class="bi bi-shield-check"></i>
                        </span>
                        <div>
                            <div class="fw-bold extra-small text-dark">Stok Terkunci Atomik</div>
                            <div class="tiny text-secondary">Reservasi aman 15 menit</div>
                        </div>
                    </div>

                    <!-- Perforated Digital E-Ticket Preview -->
                    <div class="eticket-card rounded-4 shadow-lg overflow-hidden">
                        <div class="eticket-header p-4 text-white">
                            <div class="d-flex justify-content-between align-items-center mb-3">
                                <span class="badge bg-warning text-dark fw-bold px-2 py-1">E-TICKET • VIP</span>
                                <span class="font-monospace extra-small text-white-50">BK-2026-0842</span>
                            </div>
                            <h2 class="h5 fw-bold mb-1"><?= esc($featuredEvent['event_name']) ?></h2>
                            <div class="extra-small text-white text-opacity-75">
                                <i class="bi bi-geo-alt-fill text-tiketin-accent me-1"></i>
                                <?= esc($featuredEvent['venue']) ?>, <?= esc($featuredEvent['city']) ?>
                            </div>
                        </div>

                        <!-- Perforation Divider -->
                        <div class="eticket-divider position-relative" aria-hidden="true">
                            <span class="notch notch-left"></span>
                            <span class="perforation-line"></span>
                            <span class="notch notch-right"></span>
                        </div>

                        <div class="eticket-body bg-white p-4">
                            <div class="row g-3 align-items-center">
                                <div class="col-7">
                                    <div class="mb-2">
                                        <span class="tiny text-uppercase text-secondary fw-semibold d-block">Jadwal Acara</span>
                                        <span class="small fw-semibold text-dark"><?= esc($featuredEvent['date_label']) ?></span>
                                        <span class="d-block extra-small text-secondary"><?= esc($featuredEvent['start_time']) ?> – <?= esc($featuredEvent['end_time']) ?> WIB</span>
                                    </div>
                                    <div class="mb-2">
                                        <span class="tiny text-uppercase text-secondary fw-semibold d-block">Kode Tiket</span>
                                        <span class="font-monospace small fw-bold text-tiketin-primary">TKT-8841-QR9X</span>
                                    </div>
                                    <span class="badge rounded-pill text-bg-success bg-opacity-10 text-success border border-success border-opacity-25 px-2 py-1 extra-small">
                                        <i class="bi bi-patch-check-fill me-1"></i>VALID • SIAP CHECK-IN
                                    </span>
                                </div>

                                <div class="col-5 text-center">
                                    <!-- Crisp Decorative QR Preview SVG -->
                                    <div class="qr-box p-2 rounded-3 border bg-light d-inline-block">
                                        <svg viewBox="0 0 100 100" width="96" height="96" role="img" aria-label="Ilustrasi QR Code E-Ticket TIKETIN">
                                            <rect width="100" height="100" fill="#ffffff" rx="6"/>
                                            <g fill="#123B72">
                                                <!-- Top-Left Finder -->
                                                <rect x="6" y="6" width="26" height="26" rx="3"/>
                                                <rect x="11" y="11" width="16" height="16" fill="#ffffff" rx="1"/>
                                                <rect x="15" y="15" width="8" height="8" rx="1"/>
                                                <!-- Top-Right Finder -->
                                                <rect x="68" y="6" width="26" height="26" rx="3"/>
                                                <rect x="73" y="11" width="16" height="16" fill="#ffffff" rx="1"/>
                                                <rect x="77" y="15" width="8" height="8" rx="1"/>
                                                <!-- Bottom-Left Finder -->
                                                <rect x="6" y="68" width="26" height="26" rx="3"/>
                                                <rect x="11" y="73" width="16" height="16" fill="#ffffff" rx="1"/>
                                                <rect x="15" y="77" width="8" height="8" rx="1"/>
                                                <!-- Data Modules -->
                                                <rect x="38" y="8" width="6" height="6"/>
                                                <rect x="48" y="8" width="6" height="12"/>
                                                <rect x="58" y="14" width="6" height="6"/>
                                                <rect x="38" y="20" width="6" height="12"/>
                                                <rect x="48" y="26" width="12" height="6"/>
                                                <rect x="8" y="38" width="12" height="6"/>
                                                <rect x="26" y="38" width="6" height="12"/>
                                                <rect x="38" y="38" width="12" height="6" fill="#2563EB"/>
                                                <rect x="56" y="38" width="6" height="12"/>
                                                <rect x="68" y="38" width="12" height="6"/>
                                                <rect x="86" y="38" width="8" height="6"/>
                                                <rect x="8" y="50" width="6" height="12"/>
                                                <rect x="18" y="54" width="12" height="6"/>
                                                <rect x="38" y="50" width="6" height="12"/>
                                                <rect x="48" y="48" width="12" height="12" fill="#F59E0B" rx="2"/>
                                                <rect x="66" y="50" width="12" height="6"/>
                                                <rect x="82" y="50" width="12" height="12"/>
                                                <rect x="38" y="68" width="12" height="6"/>
                                                <rect x="56" y="66" width="6" height="14"/>
                                                <rect x="68" y="68" width="6" height="6"/>
                                                <rect x="78" y="68" width="16" height="6"/>
                                                <rect x="38" y="80" width="6" height="14"/>
                                                <rect x="48" y="84" width="14" height="10"/>
                                                <rect x="68" y="80" width="12" height="6"/>
                                                <rect x="86" y="80" width="8" height="14"/>
                                                <rect x="70" y="90" width="10" height="4"/>
                                            </g>
                                        </svg>
                                    </div>
                                    <div class="tiny text-secondary mt-1">PDF &amp; Mobile Pass</div>
                                </div>
                            </div>

                            <div class="mt-3 pt-3 border-top d-flex justify-content-between align-items-center">
                                <span class="extra-small text-secondary">
                                    <i class="bi bi-people-fill text-tiketin-secondary me-1"></i>
                                    Sisa <strong><?= (int) $featuredEvent['total_available'] ?></strong> kursi tersedia
                                </span>
                                <button type="button" class="btn btn-sm btn-tiketin-secondary rounded-pill px-3 fw-semibold" data-open-event="<?= (int) $featuredEvent['id'] ?>">
                                    Cek Harga
                                </button>
                            </div>
                        </div>
                    </div>

                    <!-- Floating Status Pill Bottom -->
                    <div class="floating-badge floating-badge-bottom d-none d-sm-flex align-items-center gap-2 shadow">
                        <span class="floating-icon bg-primary bg-opacity-10 text-tiketin-secondary">
                            <i class="bi bi-qr-code-scan"></i>
                        </span>
                        <div>
                            <div class="fw-bold extra-small text-dark">Validasi ≤ 3 Detik</div>
                            <div class="tiny text-secondary">QR unik per peserta</div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</section>

<!-- =========================================================
     2. KPI TRUST STRIP (PRD Section 2.1)
========================================================= -->
<section class="kpi-strip-section position-relative z-2">
    <div class="container">
        <div class="kpi-strip bg-white rounded-4 shadow-sm p-3 p-md-4 border border-light-subtle">
            <div class="row g-3 text-center text-md-start">
                <?php foreach ($kpiHighlights as $idx => $kpi): ?>
                    <div class="col-6 col-lg-3 <?= $idx > 0 ? 'kpi-divider' : '' ?>">
                        <div class="px-md-3">
                            <div class="kpi-value fw-bold text-tiketin-primary"><?= esc($kpi['value']) ?></div>
                            <div class="kpi-label small text-secondary"><?= esc($kpi['label']) ?></div>
                        </div>
                    </div>
                <?php endforeach; ?>
            </div>
        </div>
    </div>
</section>

<!-- =========================================================
     3. KATEGORI ACARA (PRD Section 1.3 & 9.2)
========================================================= -->
<section id="kategori" class="py-5 mt-3">
    <div class="container">
        <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-end gap-3 mb-4">
            <div>
                <span class="section-eyebrow">Jelajahi Berdasarkan Minat</span>
                <h2 class="section-title fw-bold mb-1">Kategori Acara Pilihan</h2>
                <p class="text-secondary mb-0">Lima kategori utama acara terkurasi sesuai kebutuhan belajar, hiburan, hingga jejaring komunitas.</p>
            </div>
            <button type="button" class="btn btn-outline-primary btn-sm rounded-pill px-3 fw-semibold align-self-start align-self-md-auto" data-filter-category="all">
                Lihat Semua Acara <i class="bi bi-grid ms-1"></i>
            </button>
        </div>

        <div class="row row-cols-1 row-cols-sm-2 row-cols-lg-5 g-3">
            <?php foreach ($categories as $cat): ?>
                <div class="col">
                    <button
                        type="button"
                        class="category-card w-100 text-start p-4 rounded-4 border bg-white h-100 d-flex flex-column"
                        data-category-card="<?= esc($cat['slug']) ?>"
                        style="--cat-accent: <?= esc($cat['accent']) ?>;"
                    >
                        <span class="category-icon-wrap d-inline-flex align-items-center justify-content-center rounded-3 mb-3">
                            <i class="bi <?= esc($cat['icon']) ?> fs-4"></i>
                        </span>
                        <h3 class="h6 fw-bold text-dark mb-1"><?= esc($cat['category_name']) ?></h3>
                        <p class="extra-small text-secondary mb-3 flex-grow-1"><?= esc($cat['description']) ?></p>
                        <div class="d-flex justify-content-between align-items-center w-100 pt-2 border-top border-light-subtle">
                            <span class="extra-small fw-semibold text-tiketin-primary"><?= (int) $cat['event_count'] ?> Acara</span>
                            <i class="bi bi-arrow-right-short fs-5 text-tiketin-secondary"></i>
                        </div>
                    </button>
                </div>
            <?php endforeach; ?>
        </div>
    </div>
</section>

<!-- =========================================================
     4. EVENT POPULER (PRD Section 9.2)
========================================================= -->
<section id="event-populer" class="py-5">
    <div class="container">
        <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-end gap-3 mb-4">
            <div>
                <span class="section-eyebrow"><i class="bi bi-fire text-warning me-1"></i>Paling Banyak Dipesan</span>
                <h2 class="section-title fw-bold mb-1">Event Populer Minggu Ini</h2>
                <p class="text-secondary mb-0">Pantau sisa kuota secara real-time dan amankan kursi Anda sebelum kategori tiket habis.</p>
            </div>
            <a href="#event-terbaru" class="text-decoration-none fw-semibold small text-tiketin-secondary">
                Jelajahi Katalog Lengkap <i class="bi bi-arrow-down-circle ms-1"></i>
            </a>
        </div>

        <div class="row row-cols-1 row-cols-md-2 row-cols-xl-4 g-4">
            <?php foreach ($popularEvents as $event): ?>
                <div class="col">
                    <?= view('partials/event_card', ['event' => $event, 'sectionTag' => 'popular']) ?>
                </div>
            <?php endforeach; ?>
        </div>
    </div>
</section>

<!-- =========================================================
     5. EVENT TERBARU & KATALOG INTERAKTIF (PRD 9.2 & FR-017)
========================================================= -->
<section id="event-terbaru" class="py-5 bg-white border-top border-bottom border-light-subtle">
    <div class="container">
        <div class="row align-items-end g-3 mb-4">
            <div class="col-lg-6">
                <span class="section-eyebrow">Baru Dipublikasikan</span>
                <h2 class="section-title fw-bold mb-1">Event Terbaru &amp; Katalog Acara</h2>
                <p class="text-secondary mb-0">Filter berdasarkan kategori, kota, atau kata kunci untuk menemukan acara terdekat.</p>
            </div>
            <div class="col-lg-6 d-flex flex-wrap justify-content-lg-end align-items-center gap-2">
                <span id="catalogCountBadge" class="badge rounded-pill text-bg-light border text-secondary px-3 py-2 fw-semibold">
                    Menampilkan <?= count($events) ?> acara
                </span>
                <select id="catalogSort" class="form-select form-select-sm rounded-pill w-auto px-3" aria-label="Urutkan acara">
                    <option value="default">Urutkan: Terbaru</option>
                    <option value="price-asc">Harga: Terendah</option>
                    <option value="price-desc">Harga: Tertinggi</option>
                    <option value="stock-low">Kuota: Hampir Habis</option>
                </select>
            </div>
        </div>

        <!-- Filter Pills -->
        <div class="d-flex flex-wrap gap-2 mb-4" role="tablist" aria-label="Filter kategori acara">
            <button type="button" class="filter-pill active" data-filter-category="all">
                Semua (<?= count($events) ?>)
            </button>
            <?php foreach ($categories as $cat): ?>
                <button type="button" class="filter-pill" data-filter-category="<?= esc($cat['slug']) ?>">
                    <i class="bi <?= esc($cat['icon']) ?> me-1"></i><?= esc($cat['category_name']) ?>
                </button>
            <?php endforeach; ?>
        </div>

        <!-- Active Search Banner (shown dynamically by JS when filtering) -->
        <div id="activeFilterNotice" class="alert alert-primary d-none align-items-center justify-content-between py-2 px-3 rounded-3 mb-4 small" role="status">
            <span id="activeFilterText"></span>
            <button type="button" id="resetFilterBtn" class="btn btn-sm btn-link text-decoration-none fw-semibold p-0">
                Reset Filter
            </button>
        </div>

        <!-- Filterable Event Grid -->
        <div id="catalogGrid" class="row row-cols-1 row-cols-md-2 row-cols-lg-3 row-cols-xl-4 g-4">
            <?php foreach ($events as $event): ?>
                <div
                    class="col"
                    data-catalog-item
                    data-price="<?= (int) $event['min_price'] ?>"
                    data-available="<?= (int) $event['total_available'] ?>"
                    data-date="<?= esc($event['event_date']) ?>"
                >
                    <?= view('partials/event_card', ['event' => $event, 'sectionTag' => 'catalog']) ?>
                </div>
            <?php endforeach; ?>
        </div>

        <!-- Empty State -->
        <div id="catalogEmptyState" class="text-center py-5 d-none">
            <div class="empty-state-icon mx-auto mb-3">
                <i class="bi bi-calendar-x fs-2 text-tiketin-secondary"></i>
            </div>
            <h3 class="h5 fw-bold mb-1">Acara tidak ditemukan</h3>
            <p class="text-secondary small mb-3">Coba ubah kata kunci pencarian, kategori, atau pilihan kota Anda.</p>
            <button type="button" id="emptyResetBtn" class="btn btn-tiketin-primary btn-sm rounded-pill px-4">
                Tampilkan Semua Acara
            </button>
        </div>
    </div>
</section>

<!-- =========================================================
     6. CARA KERJA / ALUR PEMESANAN (PRD Section 5.1 & 5.2)
========================================================= -->
<section id="cara-kerja" class="py-5">
    <div class="container py-lg-3">
        <div class="text-center max-w-680 mx-auto mb-5">
            <span class="section-eyebrow">Proses Cepat &amp; Transparan</span>
            <h2 class="section-title fw-bold mb-2">Dari Cari Acara Sampai Check-in dalam 4 Langkah</h2>
            <p class="text-secondary mb-0">
                Dirancang untuk memangkas antrean manual dengan alur reservasi stok atomik, verifikasi pembayaran otomatis, dan validasi QR Code instan.
            </p>
        </div>

        <div class="row g-4 position-relative workflow-row">
            <?php foreach ($workflowSteps as $step): ?>
                <div class="col-md-6 col-lg-3">
                    <div class="workflow-card bg-white rounded-4 p-4 h-100 border border-light-subtle shadow-sm position-relative">
                        <div class="d-flex justify-content-between align-items-center mb-3">
                            <span class="workflow-icon d-inline-flex align-items-center justify-content-center rounded-3">
                                <i class="bi <?= esc($step['icon']) ?> fs-4"></i>
                            </span>
                            <span class="workflow-step-num fw-bold"><?= esc($step['number']) ?></span>
                        </div>
                        <h3 class="h6 fw-bold mb-2"><?= esc($step['title']) ?></h3>
                        <p class="small text-secondary mb-0 lh-base"><?= esc($step['desc']) ?></p>
                    </div>
                </div>
            <?php endforeach; ?>
        </div>

        <!-- Supported Payment Methods Bar (PRD Section 4.5) -->
        <div class="payment-strip mt-5 bg-white rounded-4 p-4 border border-light-subtle d-flex flex-column flex-lg-row align-items-center justify-content-between gap-3">
            <div class="d-flex align-items-center gap-3">
                <span class="payment-shield d-inline-flex align-items-center justify-content-center rounded-circle">
                    <i class="bi bi-lock-fill"></i>
                </span>
                <div>
                    <div class="fw-bold small text-dark">Pembayaran Terverifikasi Otomatis</div>
                    <div class="extra-small text-secondary">Terintegrasi payment gateway dengan validasi signature &amp; proteksi callback idempotent.</div>
                </div>
            </div>
            <div class="d-flex flex-wrap justify-content-center gap-2">
                <?php foreach ($paymentMethods as $pm): ?>
                    <span class="payment-badge">
                        <i class="bi <?= esc($pm['icon']) ?> text-tiketin-secondary me-1"></i><?= esc($pm['name']) ?>
                    </span>
                <?php endforeach; ?>
            </div>
        </div>
    </div>
</section>

<!-- =========================================================
     7. DUAL PORTAL & ORGANIZER CTA (PRD Section 3, 9.4 & 18)
========================================================= -->
<section id="penyelenggara" class="py-5">
    <div class="container">
        <div class="organizer-banner rounded-4 p-4 p-lg-5 text-white position-relative overflow-hidden shadow-lg">
            <div class="organizer-glow" aria-hidden="true"></div>
            <div class="row align-items-center g-5 position-relative z-1">
                <div class="col-lg-6">
                    <span class="badge bg-warning bg-opacity-25 text-warning border border-warning border-opacity-25 rounded-pill px-3 py-2 mb-3 fw-semibold">
                        <i class="bi bi-building-gear me-1"></i>Management Portal &amp; Ticket Officer
                    </span>
                    <h2 class="display-6 fw-bold mb-3">
                        Selenggarakan Acara Lebih Rapi, Pantau Penjualan Real-Time
                    </h2>
                    <p class="text-white text-opacity-75 mb-4">
                        TIKETIN menyediakan portal terpadu bagi <strong>Event Organizer</strong>, <strong>Super Admin</strong>, dan <strong>Ticket Officer</strong> dengan hak akses berbasis peran (RBAC).
                    </p>

                    <div class="row g-3 mb-4">
                        <div class="col-sm-6">
                            <div class="organizer-feature d-flex gap-2">
                                <i class="bi bi-check-circle-fill text-tiketin-accent mt-1"></i>
                                <div class="small">
                                    <strong class="d-block">Multi Kategori Tiket</strong>
                                    <span class="text-white-50">Atur Early Bird, Regular, VIP, kuota, dan batas beli.</span>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="organizer-feature d-flex gap-2">
                                <i class="bi bi-check-circle-fill text-tiketin-accent mt-1"></i>
                                <div class="small">
                                    <strong class="d-block">Scanner QR Petugas</strong>
                                    <span class="text-white-50">Validasi keaslian &amp; tolak tiket yang sudah terpakai.</span>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="organizer-feature d-flex gap-2">
                                <i class="bi bi-check-circle-fill text-tiketin-accent mt-1"></i>
                                <div class="small">
                                    <strong class="d-block">Laporan PDF &amp; Excel</strong>
                                    <span class="text-white-50">Rekap transaksi, pendapatan per acara, dan kehadiran.</span>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="organizer-feature d-flex gap-2">
                                <i class="bi bi-check-circle-fill text-tiketin-accent mt-1"></i>
                                <div class="small">
                                    <strong class="d-block">Audit &amp; Keamanan Penuh</strong>
                                    <span class="text-white-50">Database transaction locking &amp; activity log tercatat.</span>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="d-flex flex-wrap gap-2">
                        <button type="button" class="btn btn-tiketin-accent fw-bold px-4 py-2 rounded-pill" data-auth-modal="organizer">
                            Daftar Sebagai Organizer <i class="bi bi-arrow-right ms-1"></i>
                        </button>
                        <button type="button" class="btn btn-outline-light fw-semibold px-4 py-2 rounded-pill" data-auth-modal="officer">
                            <i class="bi bi-qr-code-scan me-1"></i>Mode Ticket Officer
                        </button>
                    </div>
                </div>

                <!-- Right Mini Management Dashboard Mockup -->
                <div class="col-lg-6">
                    <div class="dashboard-preview rounded-4 p-4">
                        <div class="d-flex justify-content-between align-items-center pb-3 mb-3 border-bottom border-white border-opacity-10">
                            <div class="d-flex align-items-center gap-2">
                                <span class="dot dot-red"></span>
                                <span class="dot dot-amber"></span>
                                <span class="dot dot-green"></span>
                                <span class="extra-small text-white-50 ms-2 font-monospace">/admin/dashboard</span>
                            </div>
                            <span class="badge bg-success bg-opacity-25 text-success border border-success border-opacity-25 extra-small">
                                Live Sync
                            </span>
                        </div>

                        <div class="row g-3 mb-3">
                            <div class="col-6">
                                <div class="dash-stat-box p-3 rounded-3">
                                    <span class="tiny text-white-50 d-block">Total Pendapatan</span>
                                    <span class="h5 fw-bold text-white mb-0">Rp248,5 Jt</span>
                                    <span class="d-block tiny text-success mt-1"><i class="bi bi-graph-up-arrow me-1"></i>+18,4% minggu ini</span>
                                </div>
                            </div>
                            <div class="col-6">
                                <div class="dash-stat-box p-3 rounded-3">
                                    <span class="tiny text-white-50 d-block">Tiket Terjual &amp; Check-in</span>
                                    <span class="h5 fw-bold text-white mb-0">1.959 / 2.240</span>
                                    <span class="d-block tiny text-warning mt-1"><i class="bi bi-check2-all me-1"></i>Akurasi stok 100%</span>
                                </div>
                            </div>
                        </div>

                        <!-- Mini Visual Sales Bar Chart -->
                        <div class="dash-stat-box p-3 rounded-3 mb-3">
                            <div class="d-flex justify-content-between align-items-center mb-2">
                                <span class="extra-small fw-semibold">Grafik Penjualan per Kategori</span>
                                <span class="tiny text-white-50">Desember 2026</span>
                            </div>
                            <div class="mini-bars d-flex align-items-end gap-2 pt-2">
                                <div class="mini-bar-col">
                                    <div class="mini-bar" style="height: 82%"></div>
                                    <span class="tiny text-white-50">Seminar</span>
                                </div>
                                <div class="mini-bar-col">
                                    <div class="mini-bar mini-bar-accent" style="height: 96%"></div>
                                    <span class="tiny text-white-50">Konser</span>
                                </div>
                                <div class="mini-bar-col">
                                    <div class="mini-bar" style="height: 68%"></div>
                                    <span class="tiny text-white-50">Edukasi</span>
                                </div>
                                <div class="mini-bar-col">
                                    <div class="mini-bar" style="height: 75%"></div>
                                    <span class="tiny text-white-50">Festival</span>
                                </div>
                                <div class="mini-bar-col">
                                    <div class="mini-bar" style="height: 54%"></div>
                                    <span class="tiny text-white-50">Komunitas</span>
                                </div>
                            </div>
                        </div>

                        <!-- Recent Check-in Log Preview -->
                        <div class="d-flex justify-content-between align-items-center dash-log-row px-3 py-2 rounded-3">
                            <div class="d-flex align-items-center gap-2">
                                <i class="bi bi-qr-code-scan text-tiketin-accent"></i>
                                <span class="extra-small">TKT-8841 • <strong>Check-in Valid (VIP)</strong></span>
                            </div>
                            <span class="tiny text-white-50 font-monospace">0,8 dtk</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</section>

<!-- =========================================================
     8. FAQ RINGKAS
========================================================= -->
<section id="faq" class="py-5">
    <div class="container pb-3">
        <div class="row g-4 align-items-start">
            <div class="col-lg-4">
                <span class="section-eyebrow">Pertanyaan Umum</span>
                <h2 class="section-title fw-bold mb-2">Yang Sering Ditanyakan</h2>
                <p class="text-secondary small mb-3">
                    Ringkasan aturan reservasi stok, penerbitan e-ticket, validasi QR Code, dan pendaftaran Event Organizer di TIKETIN.
                </p>
                <div class="p-3 rounded-4 bg-white border border-light-subtle small">
                    <div class="fw-bold text-tiketin-primary mb-1"><i class="bi bi-info-circle-fill me-1"></i>Butuh bantuan lebih lanjut?</div>
                    <div class="text-secondary extra-small">Tim dukungan TIKETIN siap membantu kendala transaksi maupun publikasi acara Anda.</div>
                </div>
            </div>

            <div class="col-lg-8">
                <div class="accordion tiketin-accordion" id="tiketinFaq">
                    <?php foreach ($faqs as $idx => $faq): ?>
                        <div class="accordion-item border-0 mb-3 rounded-4 overflow-hidden shadow-sm">
                            <h3 class="accordion-header">
                                <button
                                    class="accordion-button fw-semibold <?= $idx === 0 ? '' : 'collapsed' ?>"
                                    type="button"
                                    data-bs-toggle="collapse"
                                    data-bs-target="#faqCollapse<?= $idx ?>"
                                    aria-expanded="<?= $idx === 0 ? 'true' : 'false' ?>"
                                    aria-controls="faqCollapse<?= $idx ?>"
                                >
                                    <?= esc($faq['q']) ?>
                                </button>
                            </h3>
                            <div
                                id="faqCollapse<?= $idx ?>"
                                class="accordion-collapse collapse <?= $idx === 0 ? 'show' : '' ?>"
                                data-bs-parent="#tiketinFaq"
                            >
                                <div class="accordion-body text-secondary small lh-lg pt-0">
                                    <?= esc($faq['a']) ?>
                                </div>
                            </div>
                        </div>
                    <?php endforeach; ?>
                </div>
            </div>
        </div>
    </div>
</section>

<!-- =========================================================
     MODAL 1: INTERACTIVE EVENT DETAIL & PRICE SIMULATOR
     (Demonstrates PRD FR-026..FR-029 & Section 11.1 Formula)
========================================================= -->
<div class="modal fade" id="eventDetailModal" tabindex="-1" aria-labelledby="eventModalTitle" aria-hidden="true">
    <div class="modal-dialog modal-lg modal-dialog-centered modal-dialog-scrollable">
        <div class="modal-content border-0 rounded-4 overflow-hidden shadow-lg">
            <div id="eventModalBanner" class="modal-header border-0 text-white p-4 align-items-start">
                <div>
                    <span id="eventModalCategory" class="badge poster-category-pill mb-2"></span>
                    <h3 id="eventModalTitle" class="modal-title h4 fw-bold mb-1"></h3>
                    <div id="eventModalOrganizer" class="extra-small text-white text-opacity-75"></div>
                </div>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Tutup"></button>
            </div>

            <div class="modal-body p-4">
                <div class="row g-3 mb-4 small">
                    <div class="col-md-6">
                        <div class="p-3 rounded-3 bg-light h-100">
                            <div class="tiny text-uppercase text-secondary fw-semibold mb-1">Jadwal Acara</div>
                            <div class="fw-semibold text-dark" id="eventModalDate"></div>
                            <div class="extra-small text-secondary" id="eventModalTime"></div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="p-3 rounded-3 bg-light h-100">
                            <div class="tiny text-uppercase text-secondary fw-semibold mb-1">Lokasi &amp; Alamat</div>
                            <div class="fw-semibold text-dark" id="eventModalVenue"></div>
                            <div class="extra-small text-secondary" id="eventModalAddress"></div>
                        </div>
                    </div>
                </div>

                <p id="eventModalDesc" class="small text-secondary lh-lg mb-4"></p>

                <h4 class="h6 fw-bold mb-3">Pilih Kategori Tiket</h4>
                <div id="eventModalTiers" class="d-flex flex-column gap-2 mb-4"></div>

                <!-- Price Summary (PRD Section 11.1) -->
                <div id="eventModalCalculator" class="p-3 rounded-4 border bg-light">
                    <div class="row g-3 align-items-center mb-3">
                        <div class="col-sm-6">
                            <label for="ticketQtySelect" class="form-label small fw-semibold mb-1">Jumlah Tiket</label>
                            <div class="d-flex align-items-center gap-2">
                                <button type="button" id="qtyMinusBtn" class="btn btn-outline-secondary btn-sm rounded-circle qty-btn" aria-label="Kurangi jumlah">−</button>
                                <input type="text" id="ticketQtySelect" class="form-control form-control-sm text-center fw-bold" value="1" readonly style="width: 56px;">
                                <button type="button" id="qtyPlusBtn" class="btn btn-outline-secondary btn-sm rounded-circle qty-btn" aria-label="Tambah jumlah">+</button>
                                <span id="qtyMaxHint" class="extra-small text-secondary ms-1"></span>
                            </div>
                        </div>
                        <div class="col-sm-6 text-sm-end">
                            <span class="badge bg-warning bg-opacity-25 text-dark extra-small">
                                <i class="bi bi-hourglass-split me-1"></i>Batas bayar 15 menit setelah booking
                            </span>
                        </div>
                    </div>

                    <div class="border-top pt-3 small">
                        <div class="d-flex justify-content-between mb-1">
                            <span class="text-secondary">Subtotal (<span id="summaryTierName">-</span>)</span>
                            <span class="fw-semibold" id="summarySubtotal">Rp0</span>
                        </div>
                        <div class="d-flex justify-content-between mb-2">
                            <span class="text-secondary">Biaya Admin</span>
                            <span class="fw-semibold" id="summaryAdminFee">Rp<?= number_format($adminFee, 0, ',', '.') ?></span>
                        </div>
                        <div class="d-flex justify-content-between align-items-center pt-2 border-top">
                            <span class="fw-bold text-dark">Total Pembayaran</span>
                            <span class="h5 fw-bold text-tiketin-primary mb-0" id="summaryTotal">Rp0</span>
                        </div>
                    </div>
                </div>
            </div>

            <div class="modal-footer border-0 bg-light px-4 py-3 d-flex justify-content-between">
                <button type="button" class="btn btn-outline-secondary rounded-pill px-4" data-bs-dismiss="modal">Tutup</button>
                <button type="button" id="proceedBookingBtn" class="btn btn-tiketin-accent fw-bold rounded-pill px-4">
                    Lanjut ke Booking <i class="bi bi-arrow-right ms-1"></i>
                </button>
            </div>
        </div>
    </div>
</div>

<!-- =========================================================
     MODAL 2: PORTAL / AUTH PREVIEW MODAL (Week 15 Integration)
========================================================= -->
<div class="modal fade" id="authPreviewModal" tabindex="-1" aria-labelledby="authModalTitle" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content border-0 rounded-4 overflow-hidden shadow-lg">
            <div class="modal-header bg-tiketin-primary text-white border-0 p-4">
                <div>
                    <span class="badge bg-warning text-dark extra-small mb-2">TIKETIN Portal</span>
                    <h3 id="authModalTitle" class="modal-title h5 fw-bold mb-0">Masuk ke Akun TIKETIN</h3>
                </div>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Tutup"></button>
            </div>
            <div class="modal-body p-4">
                <p id="authModalDesc" class="small text-secondary mb-3"></p>
                <form id="authPreviewForm">
                    <div class="mb-3">
                        <label for="authEmail" class="form-label small fw-semibold">Email</label>
                        <input type="email" id="authEmail" class="form-control" placeholder="nama@email.com" required>
                    </div>
                    <div class="mb-3">
                        <label for="authPassword" class="form-label small fw-semibold">Password</label>
                        <input type="password" id="authPassword" class="form-control" placeholder="Minimal 8 karakter" required>
                    </div>
                    <div id="authNotice" class="alert alert-info extra-small py-2 px-3 d-none mb-3">
                        <i class="bi bi-info-circle me-1"></i>
                        <strong>Pratinjau Landing Page (Minggu 14):</strong> Endpoint autentikasi RBAC &amp; checkout database (<code>/auth/login</code>, <code>/customer/bookings</code>) akan diaktifkan pada tahap aplikasi penuh minggu depan.
                    </div>
                    <button type="submit" id="authSubmitBtn" class="btn btn-tiketin-primary w-100 fw-semibold rounded-pill py-2">
                        Lanjutkan
                    </button>
                </form>
            </div>
        </div>
    </div>
</div>

<!-- Structured Event Data for Client-Side Interactivity -->
<script>
    window.TIKETIN_DATA = {
        adminFee: <?= (int) $adminFee ?>,
        events: <?= json_encode($events, JSON_HEX_TAG | JSON_HEX_APOS | JSON_HEX_AMP | JSON_HEX_QUOT) ?>
    };
</script>

<?= $this->endSection() ?>
