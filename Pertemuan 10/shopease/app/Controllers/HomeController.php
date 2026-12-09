<?php

namespace App\Controllers;

use App\Models\CategoryModel;
use App\Models\ProductModel;
use CodeIgniter\Exceptions\PageNotFoundException;

class HomeController extends BaseController
{
    public function index()
    {
        $categoryModel = new CategoryModel();
        $productModel  = new ProductModel();

        $q        = trim((string) $this->request->getGet('q'));
        $catSlug  = trim((string) $this->request->getGet('category'));

        return view('frontend/home', [
            'title'          => 'ShopEase — Toko Online Modern',
            'activeNav'      => 'home',
            'categories'     => $categoryModel->findAll(),
            'products'       => $productModel->getWithCategory($q, $catSlug),
            'keyword'        => $q,
            'activeCategory' => $catSlug,
        ]);
    }

    public function detail(string $slug)
    {
        $productModel = new ProductModel();
        $product = $productModel
            ->select('products.*, categories.name AS category_name, categories.slug AS category_slug')
            ->join('categories', 'categories.id_category = products.id_category')
            ->where('products.slug', $slug)
            ->first();

        if (!$product) {
            throw PageNotFoundException::forPageNotFound('Produk tidak ditemukan.');
        }

        return view('frontend/detail', [
            'title'     => $product['name'] . ' — ShopEase',
            'activeNav' => 'home',
            'product'   => $product,
        ]);
    }

    public function about()
    {
        return view('frontend/about', [
            'title'     => 'Tentang Kami — ShopEase',
            'activeNav' => 'about',
        ]);
    }

    public function contact()
    {
        return view('frontend/contact', [
            'title'     => 'Hubungi Kami — ShopEase',
            'activeNav' => 'contact',
        ]);
    }
}
