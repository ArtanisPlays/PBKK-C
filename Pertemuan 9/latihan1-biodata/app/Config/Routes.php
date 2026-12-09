<?php

use CodeIgniter\Router\RouteCollection;

/**
 * @var RouteCollection $routes
 */
$routes->get('/', 'HomeController::index');
$routes->post('catatan/store', 'HomeController::storeCatatan');
$routes->post('catatan/delete/(:num)', 'HomeController::deleteCatatan/$1');
