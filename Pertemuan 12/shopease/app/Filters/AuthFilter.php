<?php

namespace App\Filters;

use CodeIgniter\Filters\FilterInterface;
use CodeIgniter\HTTP\RequestInterface;
use CodeIgniter\HTTP\ResponseInterface;

class AuthFilter implements FilterInterface
{
    public function before(RequestInterface $request, $arguments = null)
    {
        $session = session();

        if (!$session->get('isLoggedIn')) {
            $session->setFlashdata('error', 'Silakan login sebagai Admin atau Operator terlebih dahulu.');
            return redirect()->to('/login');
        }

        if (!empty($arguments) && !in_array($session->get('role'), $arguments, true)) {
            $session->setFlashdata('error', 'Akses ditolak. Halaman ini hanya untuk ' . implode(' / ', $arguments) . '.');
            return redirect()->to('/');
        }
    }

    public function after(RequestInterface $request, ResponseInterface $response, $arguments = null)
    {
    }
}
