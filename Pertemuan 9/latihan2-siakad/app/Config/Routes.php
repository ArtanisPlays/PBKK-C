<?php

use CodeIgniter\Router\RouteCollection;

/**
 * @var RouteCollection $routes
 */
$routes->get('/', 'DashboardController::index');
$routes->get('mahasiswa', 'MahasiswaController::index');
$routes->post('mahasiswa/store', 'MahasiswaController::store');
$routes->post('mahasiswa/update/(:num)', 'MahasiswaController::update/$1');
$routes->post('mahasiswa/delete/(:num)', 'MahasiswaController::delete/$1');
$routes->get('matakuliah', 'AkademikController::matakuliah');
$routes->post('matakuliah/store', 'AkademikController::storeMatakuliah');
$routes->get('dosen', 'AkademikController::dosen');
