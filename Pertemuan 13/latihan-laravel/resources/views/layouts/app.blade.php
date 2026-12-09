<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>@yield('title', 'Hello World Laravel — PBKK C')</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet">
    <style>
        body { background: #f8fafc; font-family: 'Segoe UI', system-ui, sans-serif; color: #0f172a; }
        .hero-laravel { background: linear-gradient(135deg, #18181b 0%, #991b1b 55%, #ef4444 100%); color: #fff; border-radius: 1rem; }
        .card-clean { border: 1px solid #e2e8f0; border-radius: .85rem; background: #fff; }
        .nav-link.active { color: #dc2626 !important; font-weight: 600; }
    </style>
</head>
<body>
<nav class="navbar navbar-expand-lg bg-white border-bottom sticky-top py-3">
    <div class="container">
        <a class="navbar-brand fw-bold text-danger fs-4" href="{{ route('home') }}"><i class="bi bi-fire me-2"></i>Laravel PBKK C</a>
        <div class="collapse navbar-collapse show">
            <ul class="navbar-nav me-auto">
                <li class="nav-item"><a class="nav-link {{ request()->routeIs('home') ? 'active' : '' }}" href="{{ route('home') }}">Home</a></li>
                <li class="nav-item"><a class="nav-link {{ request()->routeIs('hello') ? 'active' : '' }}" href="{{ route('hello') }}">Hello Controller</a></li>
                <li class="nav-item"><a class="nav-link" href="{{ url('/helo') }}">Closure <code>/helo</code></a></li>
                <li class="nav-item"><a class="nav-link {{ request()->routeIs('products.*') ? 'active' : '' }}" href="{{ route('products.index') }}">MVC Products</a></li>
            </ul>
            <span class="badge bg-danger-subtle text-danger border border-danger-subtle px-3 py-2">Pertemuan 13 • Hello World Laravel</span>
        </div>
    </div>
</nav>

<main class="container py-4">
    @yield('content')
</main>

<footer class="border-top bg-white py-3 mt-5">
    <div class="container d-flex justify-content-between small text-muted">
        <span>PBKK C 2026 — Pertemuan 13 (Pengenalan Framework Laravel MVC)</span>
        <span>Laravel {{ app()->version() }} • PHP {{ PHP_VERSION }}</span>
    </div>
</footer>
</body>
</html>
