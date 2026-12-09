<?php

namespace App\Controllers;

use App\Models\CategoryModel;
use App\Models\ProductImageModel;
use App\Models\ProductModel;

class HomeController extends BaseController
{
    public function index()
    {
        $productModel  = new ProductModel();
        $categoryModel = new CategoryModel();
        $imageModel    = new ProductImageModel();

        $products = $productModel
            ->select('products.*, categories.name AS category_name')
            ->join('categories', 'categories.id_category = products.id_category')
            ->orderBy('products.id_product', 'DESC')
            ->findAll();

        $primaryImages = [];
        foreach ($imageModel->where('is_primary', 1)->findAll() as $img) {
            $primaryImages[$img['id_product']] = $img['image'];
        }

        return view('frontend/home', [
            'title'         => 'ShopEase — Katalog Produk',
            'products'      => $products,
            'categories'    => $categoryModel->findAll(),
            'primaryImages' => $primaryImages,
        ]);
    }
}
