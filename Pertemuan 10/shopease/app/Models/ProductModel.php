<?php

namespace App\Models;

use CodeIgniter\Model;

class ProductModel extends Model
{
    protected $table         = 'products';
    protected $primaryKey    = 'id_product';
    protected $returnType    = 'array';
    protected $allowedFields = ['id_category', 'name', 'slug', 'description', 'price', 'stock', 'status'];
    protected $useTimestamps = true;

    public function getWithCategory(?string $keyword = null, ?string $categorySlug = null): array
    {
        $builder = $this->select('products.*, categories.name AS category_name, categories.slug AS category_slug')
            ->join('categories', 'categories.id_category = products.id_category')
            ->orderBy('products.id_product', 'ASC');

        if ($keyword !== null && $keyword !== '') {
            $builder->groupStart()
                ->like('products.name', $keyword)
                ->orLike('products.description', $keyword)
                ->orLike('categories.name', $keyword)
                ->groupEnd();
        }

        if ($categorySlug !== null && $categorySlug !== '') {
            $builder->where('categories.slug', $categorySlug);
        }

        return $builder->findAll();
    }
}
