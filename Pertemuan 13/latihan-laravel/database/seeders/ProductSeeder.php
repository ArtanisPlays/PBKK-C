<?php

namespace Database\Seeders;

use App\Models\Product;
use Illuminate\Database\Seeder;

class ProductSeeder extends Seeder
{
    public function run(): void
    {
        $items = [
            [
                'code'        => 'PRD-001',
                'name'        => 'Mechanical Keyboard 75%',
                'category'    => 'Elektronik',
                'price'       => 685000,
                'stock'       => 14,
                'description' => 'Keyboard mekanikal kompak dengan switch tactile dan koneksi tri-mode.',
            ],
            [
                'code'        => 'PRD-002',
                'name'        => 'Wireless Noise-Cancelling Headphone',
                'category'    => 'Elektronik',
                'price'       => 549000,
                'stock'       => 22,
                'description' => 'Headphone Bluetooth 5.3 dengan ANC aktif untuk fokus belajar dan coding.',
            ],
            [
                'code'        => 'PRD-003',
                'name'        => 'Ransel Laptop Water-Resistant',
                'category'    => 'Aksesoris',
                'price'       => 325000,
                'stock'       => 18,
                'description' => 'Tas punggung kompartemen laptop 15.6 inci tahan percikan air.',
            ],
            [
                'code'        => 'PRD-004',
                'name'        => 'Tumbler Stainless Insulated 750ml',
                'category'    => 'Lifestyle',
                'price'       => 149000,
                'stock'       => 30,
                'description' => 'Botol minum vakum ganda menjaga suhu minuman dingin hingga 24 jam.',
            ],
        ];

        foreach ($items as $item) {
            Product::updateOrCreate(['code' => $item['code']], $item);
        }
    }
}
