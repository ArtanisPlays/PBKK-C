<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\CategoryModel;
use App\Models\ProductImageModel;
use App\Models\ProductModel;
use CodeIgniter\Exceptions\PageNotFoundException;

class ProductController extends BaseController
{
    protected ProductModel $productModel;
    protected CategoryModel $categoryModel;
    protected ProductImageModel $imageModel;

    public function __construct()
    {
        $this->productModel  = new ProductModel();
        $this->categoryModel = new CategoryModel();
        $this->imageModel    = new ProductImageModel();
    }

    public function index()
    {
        $q          = trim((string) $this->request->getGet('q'));
        $categoryId = (int) $this->request->getGet('category');
        $stockMode  = trim((string) $this->request->getGet('stock'));

        $builder = $this->productModel
            ->select('products.*, categories.name AS category_name')
            ->join('categories', 'categories.id_category = products.id_category');

        if ($q !== '') {
            $builder->groupStart()
                ->like('products.name', $q)
                ->orLike('products.description', $q)
                ->groupEnd();
        }
        if ($categoryId > 0) {
            $builder->where('products.id_category', $categoryId);
        }
        if ($stockMode === 'low') {
            $builder->where('products.stock >', 0)->where('products.stock <=', 5);
        } elseif ($stockMode === 'out') {
            $builder->where('products.stock', 0);
        } elseif ($stockMode === 'tersedia' || $stockMode === 'tidak_tersedia') {
            $builder->where('products.status', $stockMode);
        }

        $products = $builder->orderBy('products.id_product', 'DESC')->paginate(8, 'products');
        $primaryImages = [];
        foreach ($this->imageModel->where('is_primary', 1)->findAll() as $img) {
            $primaryImages[$img['id_product']] = $img['image'];
        }

        return view('admin/products/index', [
            'title'         => 'Manajemen Produk — ShopEase Admin',
            'activeMenu'    => 'products',
            'products'      => $products,
            'pager'         => $this->productModel->pager,
            'categories'    => $this->categoryModel->findAll(),
            'primaryImages' => $primaryImages,
            'q'             => $q,
            'categoryId'    => $categoryId,
            'stockMode'     => $stockMode,
        ]);
    }

    public function create()
    {
        return view('admin/products/create', [
            'title'      => 'Tambah Produk — ShopEase Admin',
            'activeMenu' => 'products',
            'categories' => $this->categoryModel->findAll(),
        ]);
    }

    public function store()
    {
        $rules = [
            'id_category' => 'required|is_natural_no_zero|is_not_unique[categories.id_category]',
            'name'        => 'required|min_length[3]|max_length[150]',
            'price'       => 'required|decimal|greater_than_equal_to[0]',
            'stock'       => 'required|is_natural',
            'status'      => 'required|in_list[tersedia,tidak_tersedia]',
        ];

        if (!$this->validate($rules)) {
            return redirect()->back()->withInput()->with('errors', $this->validator->getErrors());
        }

        $db = \Config\Database::connect();
        $db->transStart();

        $name = trim((string) $this->request->getPost('name'));
        $id = $this->productModel->insert([
            'id_category' => (int) $this->request->getPost('id_category'),
            'name'        => $name,
            'slug'        => url_title($name, '-', true) . '-' . time(),
            'description' => trim((string) $this->request->getPost('description')),
            'price'       => (float) $this->request->getPost('price'),
            'stock'       => (int) $this->request->getPost('stock'),
            'status'      => (string) $this->request->getPost('status'),
        ]);

        $this->saveUploadedImages((int) $id);
        $db->transComplete();

        return redirect()->to('/admin/products')->with('success', 'Produk berhasil ditambahkan.');
    }

    public function edit($id)
    {
        $product = $this->productModel->find((int) $id);
        if (!$product) {
            throw PageNotFoundException::forPageNotFound();
        }

        return view('admin/products/edit', [
            'title'      => 'Edit Produk — ShopEase Admin',
            'activeMenu' => 'products',
            'product'    => $product,
            'categories' => $this->categoryModel->findAll(),
            'images'     => $this->imageModel->where('id_product', (int) $id)->findAll(),
        ]);
    }

    public function update($id)
    {
        $product = $this->productModel->find((int) $id);
        if (!$product) {
            throw PageNotFoundException::forPageNotFound();
        }

        $rules = [
            'id_category' => 'required|is_natural_no_zero|is_not_unique[categories.id_category]',
            'name'        => 'required|min_length[3]|max_length[150]',
            'price'       => 'required|decimal|greater_than_equal_to[0]',
            'stock'       => 'required|is_natural',
            'status'      => 'required|in_list[tersedia,tidak_tersedia]',
        ];

        if (!$this->validate($rules)) {
            return redirect()->back()->withInput()->with('errors', $this->validator->getErrors());
        }

        $db = \Config\Database::connect();
        $db->transStart();

        $this->productModel->update((int) $id, [
            'id_category' => (int) $this->request->getPost('id_category'),
            'name'        => trim((string) $this->request->getPost('name')),
            'description' => trim((string) $this->request->getPost('description')),
            'price'       => (float) $this->request->getPost('price'),
            'stock'       => (int) $this->request->getPost('stock'),
            'status'      => (string) $this->request->getPost('status'),
        ]);

        $this->saveUploadedImages((int) $id);
        $db->transComplete();

        return redirect()->to('/admin/products')->with('success', 'Produk berhasil diperbarui.');
    }

    public function setPrimaryImage($imageId)
    {
        $img = $this->imageModel->find((int) $imageId);
        if (!$img) {
            return redirect()->back()->with('error', 'Gambar tidak ditemukan.');
        }

        $this->imageModel->where('id_product', $img['id_product'])->set(['is_primary' => 0])->update();
        $this->imageModel->update((int) $imageId, ['is_primary' => 1]);

        return redirect()->to('/admin/products/edit/' . $img['id_product'])->with('success', 'Gambar utama diperbarui.');
    }

    public function deleteImage($imageId)
    {
        $img = $this->imageModel->find((int) $imageId);
        if ($img) {
            $path = FCPATH . 'uploads/products/' . $img['image'];
            if (is_file($path)) {
                @unlink($path);
            }
            $this->imageModel->delete((int) $imageId);
            return redirect()->to('/admin/products/edit/' . $img['id_product'])->with('success', 'Gambar produk dihapus.');
        }
        return redirect()->back();
    }

    public function delete($id)
    {
        $images = $this->imageModel->where('id_product', (int) $id)->findAll();
        foreach ($images as $img) {
            $path = FCPATH . 'uploads/products/' . $img['image'];
            if (is_file($path)) {
                @unlink($path);
            }
        }
        $this->productModel->delete((int) $id);
        return redirect()->to('/admin/products')->with('success', 'Produk berhasil dihapus.');
    }

    private function saveUploadedImages(int $productId): void
    {
        $files = $this->request->getFiles();
        if (empty($files['images'])) {
            return;
        }

        $uploadDir = FCPATH . 'uploads/products';
        if (!is_dir($uploadDir)) {
            mkdir($uploadDir, 0775, true);
        }

        $hasPrimary = $this->imageModel->where('id_product', $productId)->where('is_primary', 1)->countAllResults() > 0;
        $allowedExt = ['jpg', 'jpeg', 'png', 'webp'];

        foreach ($files['images'] as $file) {
            if (!$file->isValid() || $file->hasMoved()) {
                continue;
            }
            $ext = strtolower($file->getClientExtension());
            if (!in_array($ext, $allowedExt, true) || $file->getSizeByUnit('kb') > 2048) {
                continue;
            }
            $newName = $file->getRandomName();
            $file->move($uploadDir, $newName);

            $this->imageModel->insert([
                'id_product' => $productId,
                'image'      => $newName,
                'is_primary' => $hasPrimary ? 0 : 1,
            ]);
            $hasPrimary = true;
        }
    }
}
