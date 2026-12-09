<?php

use App\Http\Controllers\ProductController;
use App\Http\Controllers\WelcomeController;
use Illuminate\Support\Facades\Route;

// Halaman utama Hello World Laravel
Route::get('/', [WelcomeController::class, 'index'])->name('home');

// Closure Route dasar (sesuai materi pengenalan routing Laravel)
Route::get('/helo', function () {
    return 'Hello World';
});

// Controller Action Route
Route::get('/hello', [WelcomeController::class, 'beriSalam'])->name('hello');

// MVC Route: Model Product (Eloquent) -> ProductController -> Blade View
Route::get('/products', [ProductController::class, 'index'])->name('products.index');
Route::get('/products/{id}', [ProductController::class, 'show'])->name('products.show');
