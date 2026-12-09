@extends('layouts.app')
@section('title', 'Hello Controller — Laravel PBKK C')

@section('content')
<div class="card-clean p-4 mb-4">
    <span class="badge bg-danger-subtle text-danger mb-2">WelcomeController@beriSalam</span>
    <h2 class="fw-bold mb-2">{{ $greeting }}</h2>
    <p class="text-muted mb-0">{{ $course }}</p>
</div>

<div class="card-clean">
    <div class="p-3 border-bottom fw-bold">Daftar Route Aktif (<code>routes/web.php</code>)</div>
    <table class="table table-hover align-middle mb-0">
        <thead class="table-light">
            <tr><th class="ps-3">Method</th><th>Path</th><th>Keterangan</th><th class="text-end pe-3">Uji</th></tr>
        </thead>
        <tbody>
        @foreach ($routes as $r)
            <tr>
                <td class="ps-3"><span class="badge bg-success">{{ $r['method'] }}</span></td>
                <td><code>{{ $r['path'] }}</code></td>
                <td class="text-muted small">{{ $r['desc'] }}</td>
                <td class="text-end pe-3"><a href="{{ url($r['path']) }}" class="btn btn-sm btn-outline-danger">Buka</a></td>
            </tr>
        @endforeach
        </tbody>
    </table>
</div>
@endsection
