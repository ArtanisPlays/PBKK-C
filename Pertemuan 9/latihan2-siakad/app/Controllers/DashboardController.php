<?php

namespace App\Controllers;

use App\Models\DosenModel;
use App\Models\MahasiswaModel;
use App\Models\MataKuliahModel;

class DashboardController extends BaseController
{
    public function index()
    {
        $mhsModel   = new MahasiswaModel();
        $mkModel    = new MataKuliahModel();
        $dosenModel = new DosenModel();

        $allMhs = $mhsModel->orderBy('id', 'DESC')->findAll();
        $avgIpk = count($allMhs) > 0
            ? array_sum(array_map(static fn ($m) => (float) $m['ipk'], $allMhs)) / count($allMhs)
            : 0.0;

        $mataKuliah = $mkModel
            ->select('mata_kuliah.*, dosen.nama AS nama_dosen')
            ->join('dosen', 'dosen.id = mata_kuliah.dosen_id', 'left')
            ->findAll();

        return view('siakad/dashboard', [
            'title'         => 'Dashboard — SIAKAD CI4',
            'activeMenu'    => 'dashboard',
            'totalMhs'      => count($allMhs),
            'totalMk'       => count($mataKuliah),
            'totalDosen'    => $dosenModel->countAll(),
            'avgIpk'        => number_format($avgIpk, 2),
            'recentMhs'     => array_slice($allMhs, 0, 6),
            'mataKuliah'    => $mataKuliah,
        ]);
    }
}
