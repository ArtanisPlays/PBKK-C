@extends('layouts.app')
@section('title', 'Display Products — Laravel MVC')

@section('content')
<div class="d-flex justify-content-between align-items-center mb-3">
    <div>
        <h3 class="fw-bold mb-0">Daftar Produk (Eloquent ORM + Blade)</h3>
        <small class="text-muted">View <code>resources/views/product/display.blade.php</code> menerima data dari <code>ProductController@index</code></small>
    </div>
    <span class="badge bg-success-subtle text-success border px-3 py-2">View display product siap</span>
</div>

<div class="row g-3">
    @foreach ($products as $p)
        <div class="col-md-6 col-lg-3">
            <div class="card-clean p-3 h-100 d-flex flex-column">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <span class="badge bg-danger-subtle text-danger">{{ $p->category }}</span>
                    <small class="text-muted"><code>{{ $p->code }}</code></small>
                </div>
                <h6 class="fw-bold mb-1">{{ $p->name }}</h6>
                <p class="small text-muted flex-grow-1">{{ $p->description }}</p>
                <div class="d-flex justify-content-between align-items-center pt-2 border-top">
                    <span class="fw-bold text-danger">Rp {{ number_format($p->price, 0, ',', '.') }}</span>
                    <a href="{{ route('products.show', $p->id) }}" class="btn btn-sm btn-outline-danger">Detail</a>
                </div>
            </div>
        </div>
    @endforeach
</div>
@endsection
