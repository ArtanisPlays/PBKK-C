<?php

namespace App\Controllers;

use App\Models\MahasiswaModel;

class MahasiswaController extends BaseController
{
    protected MahasiswaModel $model;

    public function __construct()
    {
        $this->model = new MahasiswaModel();
    }

    public function index()
    {
        $q = trim((string) $this->request->getGet('q'));
        $builder = $this->model->orderBy('id', 'DESC');
        if ($q !== '') {
            $builder->groupStart()
                ->like('nrp', $q)
                ->orLike('nama', $q)
                ->orLike('prodi', $q)
                ->groupEnd();
        }

        return view('siakad/mahasiswa/index', [
            'title'      => 'Data Mahasiswa — SIAKAD CI4',
            'activeMenu' => 'mahasiswa',
            'mahasiswa'  => $builder->findAll(),
            'q'          => $q,
        ]);
    }

    public function store()
    {
        $rules = [
            'nrp'      => 'required|min_length[5]|max_length[20]|is_unique[mahasiswa.nrp]',
            'nama'     => 'required|min_length[3]|max_length[120]',
            'prodi'    => 'required|max_length[100]',
            'angkatan' => 'required|integer',
            'ipk'      => 'required|decimal',
            'status'   => 'required|in_list[Aktif,Cuti,Lulus]',
        ];

        if (!$this->validate($rules)) {
            return redirect()->back()->withInput()->with('errors', $this->validator->getErrors());
        }

        $this->model->insert([
            'nrp'      => trim((string) $this->request->getPost('nrp')),
            'nama'     => trim((string) $this->request->getPost('nama')),
            'prodi'    => trim((string) $this->request->getPost('prodi')),
            'angkatan' => (int) $this->request->getPost('angkatan'),
            'ipk'      => (float) $this->request->getPost('ipk'),
            'status'   => (string) $this->request->getPost('status'),
        ]);

        return redirect()->to('/mahasiswa')->with('success', 'Data mahasiswa berhasil ditambahkan.');
    }

    public function update($id)
    {
        $rules = [
            'nama'     => 'required|min_length[3]|max_length[120]',
            'prodi'    => 'required|max_length[100]',
            'angkatan' => 'required|integer',
            'ipk'      => 'required|decimal',
            'status'   => 'required|in_list[Aktif,Cuti,Lulus]',
        ];

        if (!$this->validate($rules)) {
            return redirect()->back()->with('errors', $this->validator->getErrors());
        }

        $this->model->update((int) $id, [
            'nama'     => trim((string) $this->request->getPost('nama')),
            'prodi'    => trim((string) $this->request->getPost('prodi')),
            'angkatan' => (int) $this->request->getPost('angkatan'),
            'ipk'      => (float) $this->request->getPost('ipk'),
            'status'   => (string) $this->request->getPost('status'),
        ]);

        return redirect()->to('/mahasiswa')->with('success', 'Data mahasiswa berhasil diperbarui.');
    }

    public function delete($id)
    {
        $this->model->delete((int) $id);
        return redirect()->to('/mahasiswa')->with('success', 'Data mahasiswa dihapus.');
    }
}
