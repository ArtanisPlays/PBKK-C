<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\CategoryModel;
use App\Models\ProductModel;
use CodeIgniter\Exceptions\PageNotFoundException;

class CategoryController extends BaseController
{
    protected CategoryModel $categoryModel;
    protected ProductModel $productModel;

    public function __construct()
    {
        $this->categoryModel = new CategoryModel();
        $this->productModel  = new ProductModel();
    }

    public function index()
    {
        $categories = $this->categoryModel
            ->select('categories.*, COUNT(products.id_product) AS product_count')
            ->join('products', 'products.id_category = categories.id_category', 'left')
            ->groupBy('categories.id_category')
            ->orderBy('categories.id_category', 'ASC')
            ->findAll();

        return view('admin/categories/index', [
            'title'      => 'Manajemen Kategori — ShopEase Admin',
            'activeMenu' => 'categories',
            'categories' => $categories,
        ]);
    }

    public function create()
    {
        return view('admin/categories/create', [
            'title'      => 'Tambah Kategori — ShopEase Admin',
            'activeMenu' => 'categories',
        ]);
    }

    public function store()
    {
        $rules = [
            'name' => 'required|min_length[3]|max_length[100]',
        ];
        if (!$this->validate($rules)) {
            return redirect()->back()->withInput()->with('errors', $this->validator->getErrors());
        }

        $name = trim((string) $this->request->getPost('name'));
        $slug = url_title($name, '-', true);
        if ($this->categoryModel->where('slug', $slug)->first()) {
            $slug .= '-' . time();
        }

        $this->categoryModel->insert([
            'name'        => $name,
            'slug'        => $slug,
            'description' => trim((string) $this->request->getPost('description')),
        ]);

        return redirect()->to('/admin/categories')->with('success', 'Kategori berhasil ditambahkan.');
    }

    public function edit($id)
    {
        $category = $this->categoryModel->find((int) $id);
        if (!$category) {
            throw PageNotFoundException::forPageNotFound();
        }

        return view('admin/categories/edit', [
            'title'      => 'Edit Kategori — ShopEase Admin',
            'activeMenu' => 'categories',
            'category'   => $category,
        ]);
    }

    public function update($id)
    {
        $category = $this->categoryModel->find((int) $id);
        if (!$category) {
            throw PageNotFoundException::forPageNotFound();
        }

        if (!$this->validate(['name' => 'required|min_length[3]|max_length[100]'])) {
            return redirect()->back()->withInput()->with('errors', $this->validator->getErrors());
        }

        $name = trim((string) $this->request->getPost('name'));
        $this->categoryModel->update((int) $id, [
            'name'        => $name,
            'description' => trim((string) $this->request->getPost('description')),
        ]);

        return redirect()->to('/admin/categories')->with('success', 'Kategori berhasil diperbarui.');
    }

    public function delete($id)
    {
        $used = $this->productModel->where('id_category', (int) $id)->countAllResults();
        if ($used > 0) {
            return redirect()->to('/admin/categories')
                ->with('error', "Kategori tidak dapat dihapus karena masih digunakan oleh {$used} produk.");
        }

        $this->categoryModel->delete((int) $id);
        return redirect()->to('/admin/categories')->with('success', 'Kategori berhasil dihapus.');
    }
}
