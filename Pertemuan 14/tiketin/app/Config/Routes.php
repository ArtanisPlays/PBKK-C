<?php

use CodeIgniter\Router\RouteCollection;

/** @var RouteCollection $routes */

// Public Landing & Catalog Routes (PRD Section 10.1 & 10.2)
$routes->get('/', 'HomeController::index');
$routes->get('events', 'HomeController::index');
$routes->get('events/(:segment)', 'HomeController::index');
