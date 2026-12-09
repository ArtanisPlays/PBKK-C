<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\CategoryModel;
use App\Models\ProductModel;

class DashboardController extends BaseController
{
    public function index()
    {
        $productModel  = new ProductModel();
        $categoryModel = new CategoryModel();

        $allProducts = $productModel
            ->select('products.*, categories.name AS category_name')
            ->join('categories', 'categories.id_category = products.id_category')
            ->orderBy('products.id_product', 'DESC')
            ->findAll();

        $tersedia      = count(array_filter($allProducts, static fn ($p) => $p['status'] === 'tersedia'));
        $tidakTersedia = count($allProducts) - $tersedia;
        $stokRendah    = count(array_filter($allProducts, static fn ($p) => (int) $p['stock'] > 0 && (int) $p['stock'] <= 5));
        $stokHabis     = count(array_filter($allProducts, static fn ($p) => (int) $p['stock'] === 0));

        return view('admin/dashboard', [
            'title'         => 'Admin Dashboard — ShopEase',
            'activeMenu'    => 'dashboard',
            'totalProducts' => count($allProducts),
            'totalCategories' => $categoryModel->countAll(),
            'tersedia'      => $tersedia,
            'tidakTersedia' => $tidakTersedia,
            'stokRendah'    => $stokRendah,
            'stokHabis'     => $stokHabis,
            'lowStockList'  => array_values(array_filter($allProducts, static fn ($p) => (int) $p['stock'] <= 5)),
            'recentProducts'=> array_slice($allProducts, 0, 6),
        ]);
    }
}
