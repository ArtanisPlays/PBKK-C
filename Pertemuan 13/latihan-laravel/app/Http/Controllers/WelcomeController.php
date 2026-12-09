<?php

namespace App\Http\Controllers;

use App\Models\Product;

class WelcomeController extends Controller
{
    public function index()
    {
        return view('welcome', [
            'laravelVersion' => app()->version(),
            'phpVersion'     => PHP_VERSION,
            'productCount'   => Product::count(),
        ]);
    }

    public function beriSalam()
    {
        return view('hello', [
            'greeting' => 'Hello World dari Laravel Controller!',
            'course'   => 'Pemrograman Berbasis Kerangka Kerja (PBKK C) — Pertemuan 13',
            'routes'   => [
                ['method' => 'GET', 'path' => '/', 'desc' => 'Halaman utama MVC Hello World Laravel'],
                ['method' => 'GET', 'path' => '/helo', 'desc' => 'Closure Route mengembalikan string "Hello World"'],
                ['method' => 'GET', 'path' => '/hello', 'desc' => 'Controller Route WelcomeController@beriSalam'],
                ['method' => 'GET', 'path' => '/products', 'desc' => 'Controller + Eloquent Model Product + Blade View'],
            ],
        ]);
    }
}
