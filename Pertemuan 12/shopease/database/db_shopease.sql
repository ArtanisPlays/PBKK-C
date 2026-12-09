-- Unified ShopEase Database Schema (PBKK C Pertemuan 10, 11, 12)
CREATE DATABASE IF NOT EXISTS db_shopease CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE db_shopease;

CREATE TABLE IF NOT EXISTS users (
    id_user INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    role ENUM('customer', 'admin', 'operator') NOT NULL DEFAULT 'customer',
    phone VARCHAR(20) NULL,
    address TEXT NULL,
    created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS categories (
    id_category INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    slug VARCHAR(120) NOT NULL UNIQUE,
    description TEXT NULL,
    created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS products (
    id_product INT AUTO_INCREMENT PRIMARY KEY,
    id_category INT NOT NULL,
    name VARCHAR(150) NOT NULL,
    slug VARCHAR(180) NOT NULL UNIQUE,
    description TEXT NULL,
    price DECIMAL(12,2) NOT NULL DEFAULT 0,
    stock INT NOT NULL DEFAULT 0,
    status ENUM('tersedia', 'tidak_tersedia') NOT NULL DEFAULT 'tersedia',
    created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_product_category
        FOREIGN KEY (id_category) REFERENCES categories(id_category)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS product_images (
    id_image INT AUTO_INCREMENT PRIMARY KEY,
    id_product INT NOT NULL,
    image VARCHAR(255) NOT NULL,
    is_primary TINYINT(1) NOT NULL DEFAULT 0,
    created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_image_product
        FOREIGN KEY (id_product) REFERENCES products(id_product)
        ON UPDATE CASCADE ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS addresses (
    id_address INT AUTO_INCREMENT PRIMARY KEY,
    id_user INT NOT NULL,
    recipient_name VARCHAR(100) NOT NULL,
    phone VARCHAR(20) NOT NULL,
    street_address TEXT NOT NULL,
    city VARCHAR(80) NOT NULL,
    postal_code VARCHAR(15) NOT NULL,
    is_default TINYINT(1) NOT NULL DEFAULT 0,
    created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_address_user FOREIGN KEY (id_user) REFERENCES users(id_user) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS carts (
    id_cart INT AUTO_INCREMENT PRIMARY KEY,
    id_user INT NOT NULL,
    created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_cart_user FOREIGN KEY (id_user) REFERENCES users(id_user) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS cart_items (
    id_cart_item INT AUTO_INCREMENT PRIMARY KEY,
    id_cart INT NOT NULL,
    id_product INT NOT NULL,
    quantity INT NOT NULL DEFAULT 1,
    CONSTRAINT fk_cart_item_cart FOREIGN KEY (id_cart) REFERENCES carts(id_cart) ON DELETE CASCADE,
    CONSTRAINT fk_cart_item_product FOREIGN KEY (id_product) REFERENCES products(id_product) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS orders (
    id_order INT AUTO_INCREMENT PRIMARY KEY,
    id_user INT NOT NULL,
    order_number VARCHAR(50) NOT NULL UNIQUE,
    subtotal DECIMAL(12,2) NOT NULL,
    shipping_cost DECIMAL(12,2) NOT NULL DEFAULT 0,
    total DECIMAL(12,2) NOT NULL,
    order_status VARCHAR(30) NOT NULL DEFAULT 'pending_payment',
    created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_order_user FOREIGN KEY (id_user) REFERENCES users(id_user)
);

CREATE TABLE IF NOT EXISTS order_items (
    id_order_item INT AUTO_INCREMENT PRIMARY KEY,
    id_order INT NOT NULL,
    id_product INT NOT NULL,
    product_name VARCHAR(150) NOT NULL,
    price DECIMAL(12,2) NOT NULL,
    quantity INT NOT NULL,
    subtotal DECIMAL(12,2) NOT NULL,
    CONSTRAINT fk_order_item_order FOREIGN KEY (id_order) REFERENCES orders(id_order) ON DELETE CASCADE,
    CONSTRAINT fk_order_item_product FOREIGN KEY (id_product) REFERENCES products(id_product)
);

CREATE TABLE IF NOT EXISTS payments (
    id_payment INT AUTO_INCREMENT PRIMARY KEY,
    id_order INT NOT NULL,
    method VARCHAR(50) NOT NULL,
    amount DECIMAL(12,2) NOT NULL,
    proof_file VARCHAR(255) NULL,
    payment_status ENUM('pending', 'verified', 'rejected') NOT NULL DEFAULT 'pending',
    paid_at DATETIME NULL,
    CONSTRAINT fk_payment_order FOREIGN KEY (id_order) REFERENCES orders(id_order) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS shipments (
    id_shipment INT AUTO_INCREMENT PRIMARY KEY,
    id_order INT NOT NULL,
    courier VARCHAR(60) NOT NULL,
    tracking_number VARCHAR(80) NULL,
    shipment_status ENUM('packing', 'shipped', 'delivered') NOT NULL DEFAULT 'packing',
    shipped_at DATETIME NULL,
    CONSTRAINT fk_shipment_order FOREIGN KEY (id_order) REFERENCES orders(id_order) ON DELETE CASCADE
);

-- Seed Categories
INSERT IGNORE INTO categories (id_category, name, slug, description) VALUES
(1, 'Elektronik', 'elektronik', 'Perangkat audio, gadget, dan aksesori kerja modern.'),
(2, 'Fashion', 'fashion', 'Pakaian kasual dan alas kaki harian bergaya minimalis.'),
(3, 'Aksesoris', 'aksesoris', 'Jam tangan, tas, dan pelengkap aktivitas sehari-hari.'),
(4, 'Olahraga', 'olahraga', 'Perlengkapan kebugaran dan aktivitas luar ruang.');

-- Seed 10 Products (sesuai Tugas Praktikum 2)
INSERT IGNORE INTO products (id_product, id_category, name, slug, description, price, stock, status) VALUES
(1, 1, 'Wireless Noise-Cancelling Headphone', 'wireless-nc-headphone', 'Headphone Bluetooth 5.3 dengan Active Noise Cancellation dan daya tahan baterai hingga 36 jam.', 549000.00, 24, 'tersedia'),
(2, 1, 'Mechanical Keyboard 75% Hot-Swap', 'mechanical-keyboard-75', 'Keyboard mekanikal kompak dengan switch tactile, backlit putih, dan koneksi tri-mode.', 685000.00, 12, 'tersedia'),
(3, 1, 'USB-C 8-in-1 Multiport Hub', 'usbc-8in1-hub', 'Adapter Aluminium USB-C dengan HDMI 4K, Power Delivery 100W, Gigabit LAN, dan slot SD Card.', 279000.00, 35, 'tersedia'),
(4, 2, 'Urban Canvas Sneakers', 'urban-canvas-sneakers', 'Sepatu kasual sol karet anti-slip dengan insole empuk untuk pemakaian harian.', 369000.00, 18, 'tersedia'),
(5, 2, 'Jaket Windbreaker Ultralight', 'jaket-windbreaker-ultralight', 'Jaket tahan angin dan percikan air ringan, mudah dilipat dan nyaman untuk berkendara.', 289000.00, 9, 'tersedia'),
(6, 2, 'Kemeja Oxford Slim Fit', 'kemeja-oxford-slim-fit', 'Kemeja katun Oxford breathable yang rapi untuk kuliah maupun pertemuan resmi.', 219000.00, 4, 'tersedia'),
(7, 3, 'Smartwatch AMOLED Fitness', 'smartwatch-amoled-fitness', 'Jam tangan pintar layar AMOLED 1.43 inci, pelacak detak jantung, SpO2, dan GPS bawaan.', 799000.00, 14, 'tersedia'),
(8, 3, 'Ransel Laptop Water-Resistant 15.6"', 'ransel-laptop-water-resistant', 'Tas punggung kompartemen laptop 15.6 inci berlapis busa tebal dengan port USB.', 325000.00, 20, 'tersedia'),
(9, 4, 'Matras Yoga TPE Anti-Slip 6mm', 'matras-yoga-tpe-6mm', 'Matras olahraga ramah lingkungan dua sisi bertekstur anti-selip dengan tali jinjing.', 175000.00, 3, 'tersedia'),
(10, 4, 'Tumbler Insulated Stainless 750ml', 'tumbler-insulated-750ml', 'Botol minum vakum ganda tahan dingin 24 jam dan panas 12 jam untuk aktivitas olahraga.', 149000.00, 0, 'tidak_tersedia');
