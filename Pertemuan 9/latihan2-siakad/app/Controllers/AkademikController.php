<?php

namespace App\Controllers;

use App\Models\DosenModel;
use App\Models\MataKuliahModel;

class AkademikController extends BaseController
{
    public function matakuliah()
    {
        $mkModel    = new MataKuliahModel();
        $dosenModel = new DosenModel();

        $list = $mkModel
            ->select('mata_kuliah.*, dosen.nama AS nama_dosen')
            ->join('dosen', 'dosen.id = mata_kuliah.dosen_id', 'left')
            ->orderBy('semester', 'ASC')
            ->findAll();

        return view('siakad/matakuliah', [
            'title'      => 'Mata Kuliah — SIAKAD CI4',
            'activeMenu' => 'matakuliah',
            'list'       => $list,
            'dosenList'  => $dosenModel->findAll(),
        ]);
    }

    public function storeMatakuliah()
    {
        $mkModel = new MataKuliahModel();
        $mkModel->insert([
            'kode_mk'  => strtoupper(trim((string) $this->request->getPost('kode_mk'))),
            'nama_mk'  => trim((string) $this->request->getPost('nama_mk')),
            'sks'      => (int) $this->request->getPost('sks'),
            'semester' => (int) $this->request->getPost('semester'),
            'dosen_id' => $this->request->getPost('dosen_id') ?: null,
        ]);

        return redirect()->to('/matakuliah')->with('success', 'Mata kuliah ditambahkan.');
    }

    public function dosen()
    {
        $dosenModel = new DosenModel();
        return view('siakad/dosen', [
            'title'      => 'Data Dosen — SIAKAD CI4',
            'activeMenu' => 'dosen',
            'dosenList'  => $dosenModel->findAll(),
        ]);
    }
}
