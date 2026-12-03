<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <meta name="description" content="<?= esc($metaDescription ?? 'TIKETIN — Online Ticket Booking & Management System berbasis CodeIgniter 4') ?>">
    <title><?= esc($pageTitle ?? 'TIKETIN — Pemesanan Tiket Online') ?></title>

    <!-- Typography: Poppins (Headings) & Inter (Body) — PRD Section 9.1 -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Poppins:wght@600;700;800&display=swap" rel="stylesheet">

    <!-- Bootstrap 5.3 & Bootstrap Icons — PRD Section 7.2 -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet">

    <!-- TIKETIN Custom Design System -->
    <link rel="stylesheet" href="<?= base_url('assets/css/tiketin.css') ?>">
    <?= $this->renderSection('styles') ?>
</head>
<body class="tiketin-body">

    <?= $this->include('partials/navbar') ?>

    <main id="main-content">
        <?= $this->renderSection('content') ?>
    </main>

    <?= $this->include('partials/footer') ?>

    <!-- Bootstrap 5 Bundle JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js" integrity="sha384-YvpcrYf0tY3lHB60NNkmXc5s9fDVZLESaAA55NDzOxhy9GkcIdslK1eN7N6jIeHz" crossorigin="anonymous"></script>

    <!-- TIKETIN Landing Page Interactivity -->
    <script src="<?= base_url('assets/js/tiketin.js') ?>"></script>
    <?= $this->renderSection('scripts') ?>
</body>
</html>
