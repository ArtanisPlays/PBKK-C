<?php
/** @var array<string, mixed> $event */
/** @var string $sectionTag */

$priceFormatted = 'Rp' . number_format((int) $event['min_price'], 0, ',', '.');
$isSoldOut      = (bool) $event['is_sold_out'];
$isLowStock     = (bool) $event['is_low_stock'];

if ($isSoldOut) {
    $stockClass = 'stock-badge-soldout';
    $stockIcon  = 'bi-x-circle-fill';
    $stockText  = 'Kuota Habis';
} elseif ($isLowStock) {
    $stockClass = 'stock-badge-low';
    $stockIcon  = 'bi-fire';
    $stockText  = 'Sisa ' . (int) $event['total_available'] . ' tiket';
} else {
    $stockClass = 'stock-badge-ok';
    $stockIcon  = 'bi-check-circle-fill';
    $stockText  = 'Tersedia • ' . (int) $event['total_available'] . ' kursi';
}
?>
<article
    class="event-card card h-100 border-0 shadow-sm <?= $isSoldOut ? 'event-card-soldout' : '' ?>"
    data-event-card
    data-section="<?= esc($sectionTag ?? 'catalog') ?>"
    data-event-id="<?= (int) $event['id'] ?>"
    data-category="<?= esc($event['category_slug']) ?>"
    data-city="<?= esc(strtolower($event['city'])) ?>"
    data-search="<?= esc(strtolower($event['event_name'] . ' ' . $event['venue'] . ' ' . $event['city'] . ' ' . $event['category_name'] . ' ' . $event['organizer_name'])) ?>"
>
    <!-- Stylized Poster Banner -->
    <div class="event-poster poster-<?= esc($event['poster_theme']) ?> position-relative overflow-hidden">
        <div class="poster-pattern" aria-hidden="true"></div>
        <div class="poster-top d-flex justify-content-between align-items-start position-relative z-1">
            <span class="badge poster-category-pill"><?= esc($event['category_name']) ?></span>
            <span class="stock-badge <?= esc($stockClass) ?>">
                <i class="bi <?= esc($stockIcon) ?> me-1"></i><?= esc($stockText) ?>
            </span>
        </div>

        <div class="poster-center position-relative z-1 d-flex align-items-end justify-content-between mt-auto">
            <div>
                <span class="poster-kicker d-inline-block mb-1"><?= esc($event['poster_tag']) ?></span>
                <div class="poster-city small text-white text-opacity-90">
                    <i class="bi bi-geo-alt-fill me-1"></i><?= esc($event['city']) ?>
                </div>
            </div>
            <div class="poster-emblem" aria-hidden="true">
                <i class="bi <?= esc($event['poster_icon']) ?>"></i>
            </div>
        </div>
    </div>

    <!-- Card Body -->
    <div class="card-body d-flex flex-column p-4">
        <div class="d-flex align-items-center gap-3 text-secondary small mb-2">
            <span><i class="bi bi-calendar3 text-tiketin-secondary me-1"></i><?= esc($event['date_label']) ?></span>
            <span><i class="bi bi-clock text-tiketin-secondary me-1"></i><?= esc($event['start_time']) ?> WIB</span>
        </div>

        <h3 class="event-title h6 fw-bold mb-2">
            <?= esc($event['event_name']) ?>
        </h3>

        <p class="event-venue text-secondary small mb-3">
            <i class="bi bi-building me-1"></i><?= esc($event['venue']) ?>
        </p>

        <!-- Stock Availability Progress (FR-023) -->
        <div class="mb-3">
            <div class="d-flex justify-content-between align-items-center extra-small text-secondary mb-1">
                <span>Okupansi Kuota</span>
                <span class="fw-semibold <?= $isLowStock ? 'text-warning-emphasis' : '' ?>">
                    <?= (int) $event['sold_percent'] ?>% terisi
                </span>
            </div>
            <div class="progress tiketin-progress" role="progressbar" aria-label="Okupansi kuota tiket" aria-valuenow="<?= (int) $event['sold_percent'] ?>" aria-valuemin="0" aria-valuemax="100">
                <div class="progress-bar <?= $isSoldOut ? 'bg-secondary' : ($isLowStock ? 'bg-warning' : 'bg-tiketin-secondary') ?>" style="width: <?= (int) $event['sold_percent'] ?>%"></div>
            </div>
        </div>

        <!-- Price & CTA -->
        <div class="mt-auto pt-3 border-top border-light-subtle d-flex justify-content-between align-items-center gap-2">
            <div>
                <span class="d-block extra-small text-secondary">Mulai dari</span>
                <span class="event-price fw-bold"><?= esc($priceFormatted) ?></span>
            </div>

            <?php if ($isSoldOut): ?>
                <button type="button" class="btn btn-outline-secondary btn-sm rounded-pill px-3 fw-semibold" data-open-event="<?= (int) $event['id'] ?>">
                    Lihat Detail
                </button>
            <?php else: ?>
                <button type="button" class="btn btn-tiketin-primary btn-sm rounded-pill px-3 fw-semibold" data-open-event="<?= (int) $event['id'] ?>">
                    Pesan Tiket <i class="bi bi-arrow-right ms-1"></i>
                </button>
            <?php endif; ?>
        </div>
    </div>
</article>
