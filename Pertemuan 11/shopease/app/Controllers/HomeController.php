<?php

namespace App\Controllers;

use App\Models\UserModel;

class HomeController extends BaseController
{
    public function index()
    {
        $db = \Config\Database::connect();
        $products = $db->table('products')
            ->select('products.*, categories.name AS category_name')
            ->join('categories', 'categories.id_category = products.id_category')
            ->limit(6)
            ->get()
            ->getResultArray();

        return view('home/index', [
            'title'    => 'ShopEase — Beranda',
            'products' => $products,
        ]);
    }

    public function adminDashboard()
    {
        $users = (new UserModel())->orderBy('id_user', 'DESC')->findAll();
        return view('dashboard/role', [
            'title'     => 'Dashboard Administrator — ShopEase',
            'roleLabel' => 'Administrator',
            'badge'     => 'bg-danger',
            'users'     => $users,
        ]);
    }

    public function operatorDashboard()
    {
        return view('dashboard/role', [
            'title'     => 'Dashboard Operator — ShopEase',
            'roleLabel' => 'Operator',
            'badge'     => 'bg-warning text-dark',
            'users'     => [],
        ]);
    }

    public function customerDashboard()
    {
        return view('dashboard/role', [
            'title'     => 'Profil Customer — ShopEase',
            'roleLabel' => 'Customer',
            'badge'     => 'bg-primary',
            'users'     => [],
        ]);
    }
}
