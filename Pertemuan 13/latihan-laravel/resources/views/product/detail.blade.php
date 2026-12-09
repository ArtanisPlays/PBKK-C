@extends('layouts.app')
@section('title', $product->name . ' — Laravel MVC')

@section('content')
<a href="{{ route('products.index') }}" class="btn btn-sm btn-outline-secondary mb-3"><i class="bi bi-arrow-left me-1"></i>Kembali ke Produk</a>
<div class="card-clean p-4">
    <span class="badge bg-danger-subtle text-danger mb-2">{{ $product->category }} • {{ $product->code }}</span>
    <h2 class="fw-bold">{{ $product->name }}</h2>
    <div class="fs-3 fw-bold text-danger my-2">Rp {{ number_format($product->price, 0, ',', '.') }}</div>
    <p class="text-secondary">{{ $product->description }}</p>
    <span class="badge bg-light text-dark border">Stok tersedia: {{ $product->stock }}</span>
</div>
@endsection
