@extends('layouts.app')
@section('title', 'Hello World Laravel — PBKK C Pertemuan 13')

@section('content')
<section class="hero-laravel p-4 p-lg-5 mb-4">
    <div class="row align-items-center g-4">
        <div class="col-lg-8">
            <span class="badge bg-white text-danger fw-semibold mb-2">PBKK C • Pertemuan 13</span>
            <h1 class="fw-bold display-6 mb-2">Hello World dengan Framework Laravel!</h1>
            <p class="text-white-75 mb-4">Halaman pertama aplikasi Laravel yang mendemonstrasikan alur kerja arsitektur <strong>MVC (Model–View–Controller)</strong>, <strong>Routing</strong>, <strong>Eloquent ORM</strong>, dan <strong>Blade Templating Engine</strong>.</p>
            <div class="d-flex flex-wrap gap-2">
                <a href="{{ route('hello') }}" class="btn btn-light text-danger fw-semibold px-4"><i class="bi bi-hand-wave me-1"></i>Lihat WelcomeController</a>
                <a href="{{ route('products.index') }}" class="btn btn-outline-light px-4"><i class="bi bi-box-seam me-1"></i>Demo MVC Products ({{ $productCount }})</a>
                <a href="{{ url('/helo') }}" class="btn btn-outline-light px-3">Closure <code>/helo</code></a>
            </div>
        </div>
        <div class="col-lg-4">
            <div class="bg-black bg-opacity-25 rounded-3 p-3 small">
                <div class="text-uppercase text-white-50 fw-semibold mb-2">Runtime Environment</div>
                <div class="d-flex justify-content-between py-1 border-bottom border-white border-opacity-10"><span>Framework</span><strong>Laravel {{ $laravelVersion }}</strong></div>
                <div class="d-flex justify-content-between py-1 border-bottom border-white border-opacity-10"><span>PHP Runtime</span><strong>{{ $phpVersion }}</strong></div>
                <div class="d-flex justify-content-between py-1 border-bottom border-white border-opacity-10"><span>ORM</span><strong>Eloquent + SQLite</strong></div>
                <div class="d-flex justify-content-between py-1"><span>Template Engine</span><strong>Blade</strong></div>
            </div>
        </div>
    </div>
</section>

<div class="row g-3">
    <div class="col-md-3">
        <div class="card-clean p-3 h-100">
            <div class="text-danger fs-3 mb-2"><i class="bi bi-signpost-split"></i></div>
            <h6 class="fw-bold">1. Routing</h6>
            <p class="small text-muted mb-0">Didefinisikan di <code>routes/web.php</code> menggunakan Closure route (<code>/helo</code>) maupun Controller action (<code>/hello</code>, <code>/products</code>).</p>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card-clean p-3 h-100">
            <div class="text-danger fs-3 mb-2"><i class="bi bi-database"></i></div>
            <h6 class="fw-bold">2. Model (Eloquent)</h6>
            <p class="small text-muted mb-0"><code>App\Models\Product</code> berinteraksi langsung dengan database tanpa SQL manual lewat metode <code>all()</code>, <code>orderBy()</code>, dan <code>findOrFail()</code>.</p>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card-clean p-3 h-100">
            <div class="text-danger fs-3 mb-2"><i class="bi bi-cpu"></i></div>
            <h6 class="fw-bold">3. Controller</h6>
            <p class="small text-muted mb-0"><code>WelcomeController</code> dan <code>ProductController</code> di <code>app/Http/Controllers/</code> memproses request dan meneruskan data ke View.</p>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card-clean p-3 h-100">
            <div class="text-danger fs-3 mb-2"><i class="bi bi-window-sidebar"></i></div>
            <h6 class="fw-bold">4. Blade View</h6>
            <p class="small text-muted mb-0">Template <code>.blade.php</code> di <code>resources/views/</code> memakai pewarisan layout <code>@@extends</code> dan <code>@@section</code>.</p>
        </div>
    </div>
</div>
@endsection
