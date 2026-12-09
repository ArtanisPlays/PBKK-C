<?php

namespace App\Controllers;

use App\Models\BiodataModel;
use App\Models\CatatanModel;

class HomeController extends BaseController
{
    public function index()
    {
        $biodataModel = new BiodataModel();
        $catatanModel = new CatatanModel();

        $profil  = $biodataModel->first();
        $catatan = $catatanModel->orderBy('id', 'DESC')->findAll();

        $skills = [];
        if (!empty($profil['skills'])) {
            $skills = array_map('trim', explode(',', $profil['skills']));
        }

        return view('biodata/index', [
            'title'   => 'Latihan 1 — Biodata & Warm-up CI4',
            'profil'  => $profil,
            'skills'  => $skills,
            'catatan' => $catatan,
            'totalSelesai'  => count(array_filter($catatan, static fn ($c) => $c['status'] === 'Selesai')),
            'totalBerjalan' => count(array_filter($catatan, static fn ($c) => $c['status'] === 'Berjalan')),
        ]);
    }

    public function storeCatatan()
    {
        $rules = [
            'judul'     => 'required|min_length[3]|max_length[150]',
            'topik'     => 'required|max_length[80]',
            'ringkasan' => 'required|min_length[5]',
            'status'    => 'required|in_list[Selesai,Berjalan]',
        ];

        if (!$this->validate($rules)) {
            return redirect()->back()->withInput()->with('errors', $this->validator->getErrors());
        }

        $model = new CatatanModel();
        $model->insert([
            'judul'     => trim((string) $this->request->getPost('judul')),
            'topik'     => trim((string) $this->request->getPost('topik')),
            'ringkasan' => trim((string) $this->request->getPost('ringkasan')),
            'status'    => (string) $this->request->getPost('status'),
        ]);

        return redirect()->to('/')->with('success', 'Catatan belajar berhasil disimpan ke MySQL.');
    }

    public function deleteCatatan($id)
    {
        $model = new CatatanModel();
        $model->delete((int) $id);

        return redirect()->to('/')->with('success', 'Catatan belajar dihapus.');
    }
}
