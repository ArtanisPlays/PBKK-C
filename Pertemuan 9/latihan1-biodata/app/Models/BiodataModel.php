<?php

namespace App\Models;

use CodeIgniter\Model;

class BiodataModel extends Model
{
    protected $table         = 'biodata';
    protected $primaryKey    = 'id';
    protected $returnType    = 'array';
    protected $allowedFields = ['nama', 'nim', 'prodi', 'kelas', 'email', 'kota', 'bio', 'skills'];
}
