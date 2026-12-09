<?php

use CodeIgniter\Router\RouteCollection;

/**
 * @var RouteCollection $routes
 */
$routes->get('/', 'HomeController::index');
$routes->get('products/(:segment)', 'HomeController::detail/$1');
$routes->get('about', 'HomeController::about');
$routes->get('contact', 'HomeController::contact');
