<?php

namespace App\Services;

/**
 * LandingDataService
 *
 * Supplies structured event catalog, category, and ticket-tier data
 * matching the PRD Section 8.1 schema (`event_categories`, `events`,
 * `ticket_categories`) and Section 8.4 stock rule (`Available = Quota - Reserved - Sold`).
 *
 * Next week: swap static arrays for EventModel, EventCategoryModel,
 * and TicketCategoryModel queries with zero changes to the views.
 */
class LandingDataService
{
    public const ADMIN_FEE = 5000;

    /**
     * All 5 event categories defined in PRD Section 1.3.
     *
     * @return list<array<string, mixed>>
     */
    public function getCategories(): array
    {
        return [
            [
                'id'            => 1,
                'slug'          => 'seminar-workshop',
                'category_name' => 'Seminar & Workshop',
                'description'   => 'Upgrade skill bersama praktisi dan pembicara industri.',
                'icon'          => 'bi-easel2',
                'accent'        => '#2563EB',
            ],
            [
                'id'            => 2,
                'slug'          => 'konser-pertunjukan',
                'category_name' => 'Konser & Pertunjukan',
                'description'   => 'Musik live, orkestra, teater, dan panggung hiburan.',
                'icon'          => 'bi-music-note-beamed',
                'accent'        => '#7C3AED',
            ],
            [
                'id'            => 3,
                'slug'          => 'kegiatan-pendidikan',
                'category_name' => 'Kegiatan Pendidikan',
                'description'   => 'Kompetisi akademik, kuliah tamu, dan kelas persiapan karier.',
                'icon'          => 'bi-mortarboard',
                'accent'        => '#0D9488',
            ],
            [
                'id'            => 4,
                'slug'          => 'festival-pameran',
                'category_name' => 'Festival & Pameran',
                'description'   => 'Pameran teknologi, seni kreatif, hingga festival kuliner.',
                'icon'          => 'bi-stars',
                'accent'        => '#F59E0B',
            ],
            [
                'id'            => 5,
                'slug'          => 'kegiatan-komunitas',
                'category_name' => 'Kegiatan Komunitas',
                'description'   => 'Meetup developer, olahraga santai, dan aksi kolaboratif.',
                'icon'          => 'bi-people',
                'accent'        => '#E11D48',
            ],
        ];
    }

    /**
     * Published events with nested ticket_categories and calculated available stock.
     *
     * @return list<array<string, mixed>>
     */
    public function getEvents(): array
    {
        $rawEvents = [
            [
                'id'            => 101,
                'organizer_name'=> 'Nusantara Cloud Guild',
                'category_id'   => 1,
                'category_slug' => 'seminar-workshop',
                'category_name' => 'Seminar & Workshop',
                'event_name'    => 'Indonesia AI & Cloud Engineering Summit 2026',
                'slug'          => 'indonesia-ai-cloud-summit-2026',
                'description'   => 'Konferensi rekayasa perangkat lunak dan kecerdasan buatan yang menghadirkan 18 arsitek sistem, sesi hands-on lab, serta networking eksklusif bagi engineer dan mahasiswa teknologi.',
                'poster_theme'  => 'tech-navy',
                'poster_tag'    => 'SUMMIT 2026',
                'poster_icon'   => 'bi-cpu',
                'event_date'    => '2026-12-19',
                'date_label'    => 'Sab, 19 Des 2026',
                'start_time'    => '09:00',
                'end_time'      => '17:00',
                'city'          => 'Surabaya',
                'venue'         => 'Dyandra Convention Center',
                'address'       => 'Jl. Basuki Rahmat No. 93–105, Surabaya',
                'status'        => 'published',
                'is_popular'    => true,
                'is_new'        => false,
                'ticket_categories' => [
                    [
                        'id'            => 1,
                        'ticket_name'   => 'Early Bird',
                        'price'         => 125000,
                        'quota'         => 100,
                        'reserved_qty'  => 0,
                        'sold_qty'      => 100,
                        'max_per_order' => 2,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 2,
                        'ticket_name'   => 'Regular Pass',
                        'price'         => 185000,
                        'quota'         => 200,
                        'reserved_qty'  => 6,
                        'sold_qty'      => 182,
                        'max_per_order' => 4,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 3,
                        'ticket_name'   => 'VIP All-Access',
                        'price'         => 350000,
                        'quota'         => 60,
                        'reserved_qty'  => 2,
                        'sold_qty'      => 49,
                        'max_per_order' => 2,
                        'status'        => 'active',
                    ],
                ],
            ],
            [
                'id'            => 102,
                'organizer_name'=> 'Harmoni Live Production',
                'category_id'   => 2,
                'category_slug' => 'konser-pertunjukan',
                'category_name' => 'Konser & Pertunjukan',
                'event_name'    => 'Senja Harmoni Live Orchestra & Indie Fest',
                'slug'          => 'senja-harmoni-live-orchestra-2026',
                'description'   => 'Pertunjukan musik kolaborasi 40 musisi orkestra simfoni bersama musisi indie papan atas Indonesia dalam tata panggung audio imersif dan pencahayaan spektakuler.',
                'poster_theme'  => 'concert-violet',
                'poster_tag'    => 'LIVE CONCERT',
                'poster_icon'   => 'bi-vinyl',
                'event_date'    => '2026-12-26',
                'date_label'    => 'Sab, 26 Des 2026',
                'start_time'    => '18:30',
                'end_time'      => '22:30',
                'city'          => 'Jakarta',
                'venue'         => 'Tennis Indoor Senayan',
                'address'       => 'Kawasan GBK, Jl. Pintu Satu Senayan, Jakarta',
                'status'        => 'published',
                'is_popular'    => true,
                'is_new'        => false,
                'ticket_categories' => [
                    [
                        'id'            => 4,
                        'ticket_name'   => 'Festival Standing',
                        'price'         => 220000,
                        'quota'         => 500,
                        'reserved_qty'  => 14,
                        'sold_qty'      => 471,
                        'max_per_order' => 4,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 5,
                        'ticket_name'   => 'Tribune Seated',
                        'price'         => 295000,
                        'quota'         => 300,
                        'reserved_qty'  => 8,
                        'sold_qty'      => 260,
                        'max_per_order' => 4,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 6,
                        'ticket_name'   => 'VIP Front Row',
                        'price'         => 550000,
                        'quota'         => 80,
                        'reserved_qty'  => 1,
                        'sold_qty'      => 74,
                        'max_per_order' => 2,
                        'status'        => 'active',
                    ],
                ],
            ],
            [
                'id'            => 103,
                'organizer_name'=> 'Karya Kreatif Bali',
                'category_id'   => 4,
                'category_slug' => 'festival-pameran',
                'category_name' => 'Festival & Pameran',
                'event_name'    => 'Nusantara Creative Tech & Culinary Expo',
                'slug'          => 'nusantara-creative-tech-culinary-expo',
                'description'   => 'Pameran inovasi produk kreatif, instalasi seni interaktif, 75+ tenant kuliner lokal kurasi, serta talkshow founder ekonomi kreatif selama akhir pekan.',
                'poster_theme'  => 'expo-amber',
                'poster_tag'    => 'WEEKEND EXPO',
                'poster_icon'   => 'bi-compass',
                'event_date'    => '2026-12-20',
                'date_label'    => 'Min, 20 Des 2026',
                'start_time'    => '10:00',
                'end_time'      => '21:00',
                'city'          => 'Bali',
                'venue'         => 'Bali Nusa Dua Convention Center',
                'address'       => 'Kawasan Pariwisata Nusa Dua Lot NW/1, Badung',
                'status'        => 'published',
                'is_popular'    => true,
                'is_new'        => false,
                'ticket_categories' => [
                    [
                        'id'            => 7,
                        'ticket_name'   => '1-Day Entry Pass',
                        'price'         => 75000,
                        'quota'         => 600,
                        'reserved_qty'  => 12,
                        'sold_qty'      => 490,
                        'max_per_order' => 5,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 8,
                        'ticket_name'   => 'Weekend + Workshop',
                        'price'         => 165000,
                        'quota'         => 150,
                        'reserved_qty'  => 4,
                        'sold_qty'      => 128,
                        'max_per_order' => 3,
                        'status'        => 'active',
                    ],
                ],
            ],
            [
                'id'            => 104,
                'organizer_name'=> 'EduBridge Indonesia',
                'category_id'   => 3,
                'category_slug' => 'kegiatan-pendidikan',
                'category_name' => 'Kegiatan Pendidikan',
                'event_name'    => 'Beasiswa LPDP & Global Career Masterclass',
                'slug'          => 'beasiswa-lpdp-global-career-masterclass',
                'description'   => 'Kelas intensif bedah esai beasiswa, simulasi wawancara panelis awardee universitas top dunia, serta review CV internasional langsung bersama mentor.',
                'poster_theme'  => 'edu-teal',
                'poster_tag'    => 'MASTERCLASS',
                'poster_icon'   => 'bi-award',
                'event_date'    => '2026-12-13',
                'date_label'    => 'Min, 13 Des 2026',
                'start_time'    => '13:00',
                'end_time'      => '17:30',
                'city'          => 'Jakarta',
                'venue'         => 'Balai Kartini – Rafflesia Hall',
                'address'       => 'Jl. Jend. Gatot Subroto Kav. 37, Jakarta Selatan',
                'status'        => 'published',
                'is_popular'    => true,
                'is_new'        => true,
                'ticket_categories' => [
                    [
                        'id'            => 9,
                        'ticket_name'   => 'Mahasiswa / Pelajar',
                        'price'         => 65000,
                        'quota'         => 250,
                        'reserved_qty'  => 5,
                        'sold_qty'      => 237,
                        'max_per_order' => 3,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 10,
                        'ticket_name'   => 'Regular + Essay Review',
                        'price'         => 140000,
                        'quota'         => 100,
                        'reserved_qty'  => 2,
                        'sold_qty'      => 84,
                        'max_per_order' => 2,
                        'status'        => 'active',
                    ],
                ],
            ],
            [
                'id'            => 105,
                'organizer_name'=> 'Jogja Web Artisan',
                'category_id'   => 1,
                'category_slug' => 'seminar-workshop',
                'category_name' => 'Seminar & Workshop',
                'event_name'    => 'CodeIgniter 4 & Clean Architecture Bootcamp',
                'slug'          => 'codeigniter-4-clean-architecture-bootcamp',
                'description'   => 'Workshop praktik membangun aplikasi backend aman dengan CodeIgniter 4, Service Layer, database transaction locking, dan integrasi webhook payment gateway.',
                'poster_theme'  => 'code-blue',
                'poster_tag'    => 'HANDS-ON LAB',
                'poster_icon'   => 'bi-code-slash',
                'event_date'    => '2026-12-15',
                'date_label'    => 'Sel, 15 Des 2026',
                'start_time'    => '09:00',
                'end_time'      => '16:00',
                'city'          => 'Yogyakarta',
                'venue'         => 'Grha Sabha Pramana UGM',
                'address'       => 'Bulaksumur, Caturtunggal, Sleman, DIY',
                'status'        => 'published',
                'is_popular'    => false,
                'is_new'        => true,
                'ticket_categories' => [
                    [
                        'id'            => 11,
                        'ticket_name'   => 'Early Bird Lab',
                        'price'         => 95000,
                        'quota'         => 80,
                        'reserved_qty'  => 3,
                        'sold_qty'      => 51,
                        'max_per_order' => 2,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 12,
                        'ticket_name'   => 'Regular + E-Certificate',
                        'price'         => 135000,
                        'quota'         => 120,
                        'reserved_qty'  => 1,
                        'sold_qty'      => 42,
                        'max_per_order' => 4,
                        'status'        => 'active',
                    ],
                ],
            ],
            [
                'id'            => 106,
                'organizer_name'=> 'Surabaya Tech Collective',
                'category_id'   => 5,
                'category_slug' => 'kegiatan-komunitas',
                'category_name' => 'Kegiatan Komunitas',
                'event_name'    => 'Surabaya DevFest & Open Source Meetup',
                'slug'          => 'surabaya-devfest-open-source-meetup',
                'description'   => 'Temu komunitas developer Jawa Timur: lightning talks, demo proyek open source, diskusi karier engineering, dan sesi ngopi santai bareng kontributor lokal.',
                'poster_theme'  => 'community-rose',
                'poster_tag'    => 'COMMUNITY',
                'poster_icon'   => 'bi-terminal',
                'event_date'    => '2026-12-12',
                'date_label'    => 'Sab, 12 Des 2026',
                'start_time'    => '14:00',
                'end_time'      => '19:00',
                'city'          => 'Surabaya',
                'venue'         => 'Koridor Coworking Space – Siola',
                'address'       => 'Jl. Tunjungan No. 1, Genteng, Surabaya',
                'status'        => 'published',
                'is_popular'    => false,
                'is_new'        => true,
                'ticket_categories' => [
                    [
                        'id'            => 13,
                        'ticket_name'   => 'Community Pass',
                        'price'         => 35000,
                        'quota'         => 150,
                        'reserved_qty'  => 2,
                        'sold_qty'      => 112,
                        'max_per_order' => 3,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 14,
                        'ticket_name'   => 'Supporter + Merch Pack',
                        'price'         => 110000,
                        'quota'         => 50,
                        'reserved_qty'  => 0,
                        'sold_qty'      => 27,
                        'max_per_order' => 2,
                        'status'        => 'active',
                    ],
                ],
            ],
            [
                'id'            => 107,
                'organizer_name'=> 'Bandung Jazz Circle',
                'category_id'   => 2,
                'category_slug' => 'konser-pertunjukan',
                'category_name' => 'Konser & Pertunjukan',
                'event_name'    => 'Malam Jazz Nusantara: Intimate Acoustic',
                'slug'          => 'malam-jazz-nusantara-intimate-acoustic',
                'description'   => 'Pertunjukan akustik jazz intim di tengah sejuknya perbukitan Dago dengan sajian aransemen klasik nusantara dan kolaborasi musisi lintas generasi.',
                'poster_theme'  => 'jazz-indigo',
                'poster_tag'    => 'ACOUSTIC NIGHT',
                'poster_icon'   => 'bi-soundwave',
                'event_date'    => '2026-12-22',
                'date_label'    => 'Sel, 22 Des 2026',
                'start_time'    => '19:00',
                'end_time'      => '22:00',
                'city'          => 'Bandung',
                'venue'         => 'Teater Tertutup Taman Budaya',
                'address'       => 'Jl. Bukit Dago Selatan No. 53A, Bandung',
                'status'        => 'published',
                'is_popular'    => false,
                'is_new'        => true,
                'ticket_categories' => [
                    [
                        'id'            => 15,
                        'ticket_name'   => 'Regular Seat',
                        'price'         => 150000,
                        'quota'         => 180,
                        'reserved_qty'  => 3,
                        'sold_qty'      => 109,
                        'max_per_order' => 4,
                        'status'        => 'active',
                    ],
                    [
                        'id'            => 16,
                        'ticket_name'   => 'VIP Lounge',
                        'price'         => 275000,
                        'quota'         => 40,
                        'reserved_qty'  => 1,
                        'sold_qty'      => 22,
                        'max_per_order' => 2,
                        'status'        => 'active',
                    ],
                ],
            ],
            [
                'id'            => 108,
                'organizer_name'=> 'Himpunan Inovasi Kampus',
                'category_id'   => 3,
                'category_slug' => 'kegiatan-pendidikan',
                'category_name' => 'Kegiatan Pendidikan',
                'event_name'    => 'National Campus Startup Pitch & Demo Day',
                'slug'          => 'national-campus-startup-pitch-demo-day',
                'description'   => 'Final presentasi 15 tim startup mahasiswa terbaik se-Indonesia di hadapan investor modal ventura, lengkap dengan booth pameran produk digital.',
                'poster_theme'  => 'campus-emerald',
                'poster_tag'    => 'DEMO DAY',
                'poster_icon'   => 'bi-rocket-takeoff',
                'event_date'    => '2026-12-18',
                'date_label'    => 'Jum, 18 Des 2026',
                'start_time'    => '08:30',
                'end_time'      => '16:30',
                'city'          => 'Surabaya',
                'venue'         => 'Graha ITS Sukolilo',
                'address'       => 'Jl. Raya ITS, Keputih, Sukolilo, Surabaya',
                'status'        => 'published',
                'is_popular'    => false,
                'is_new'        => true,
                'ticket_categories' => [
                    [
                        'id'            => 17,
                        'ticket_name'   => 'Audience Pass',
                        'price'         => 45000,
                        'quota'         => 300,
                        'reserved_qty'  => 0,
                        'sold_qty'      => 300,
                        'max_per_order' => 3,
                        'status'        => 'active',
                    ],
                ],
            ],
        ];

        // Enrich each event with PRD Section 8.4 stock calculations & starting prices
        return array_map(static function (array $event): array {
            $totalQuota     = 0;
            $totalAvailable = 0;
            $minPrice       = null;

            foreach ($event['ticket_categories'] as &$tier) {
                $available         = max(0, $tier['quota'] - $tier['reserved_qty'] - $tier['sold_qty']);
                $tier['available'] = $available;
                $totalQuota       += $tier['quota'];
                $totalAvailable   += $available;

                if ($minPrice === null || $tier['price'] < $minPrice) {
                    $minPrice = $tier['price'];
                }
            }
            unset($tier);

            $event['total_quota']     = $totalQuota;
            $event['total_available'] = $totalAvailable;
            $event['sold_percent']    = $totalQuota > 0
                ? (int) round((($totalQuota - $totalAvailable) / $totalQuota) * 100)
                : 100;
            $event['min_price']       = $minPrice ?? 0;
            $event['is_sold_out']     = $totalAvailable === 0;
            $event['is_low_stock']    = $totalAvailable > 0 && $totalAvailable <= 25;

            return $event;
        }, $rawEvents);
    }

    /**
     * Category list augmented with published event count.
     *
     * @return list<array<string, mixed>>
     */
    public function getCategoriesWithCounts(): array
    {
        $events = $this->getEvents();
        $counts = [];
        foreach ($events as $ev) {
            $slug          = $ev['category_slug'];
            $counts[$slug] = ($counts[$slug] ?? 0) + 1;
        }

        return array_map(static function (array $cat) use ($counts): array {
            $cat['event_count'] = $counts[$cat['slug']] ?? 0;

            return $cat;
        }, $this->getCategories());
    }

    /**
     * Unique city list for the hero search bar.
     *
     * @return list<string>
     */
    public function getCities(): array
    {
        $cities = array_unique(array_column($this->getEvents(), 'city'));
        sort($cities);

        return array_values($cities);
    }

    /**
     * End-to-end customer workflow (PRD Section 5.1).
     *
     * @return list<array<string, string>>
     */
    public function getWorkflowSteps(): array
    {
        return [
            [
                'number' => '01',
                'icon'   => 'bi-search-heart',
                'title'  => 'Pilih Acara & Tiket',
                'desc'   => 'Jelajahi acara berdasarkan kategori, cek ketersediaan stok real-time, lalu pilih kategori Early Bird, Regular, atau VIP.',
            ],
            [
                'number' => '02',
                'icon'   => 'bi-shield-check',
                'title'  => 'Reservasi & Bayar',
                'desc'   => 'Stok terkunci otomatis selama 15 menit. Selesaikan pembayaran lewat QRIS, Virtual Account, E-Wallet, atau transfer bank.',
            ],
            [
                'number' => '03',
                'icon'   => 'bi-ticket-perforated',
                'title'  => 'E-Ticket Terbit Instan',
                'desc'   => 'Setelah pembayaran terverifikasi, sistem menerbitkan e-ticket PDF & token QR unik dalam waktu ≤ 1 menit langsung ke akun Anda.',
            ],
            [
                'number' => '04',
                'icon'   => 'bi-qr-code-scan',
                'title'  => 'Check-in ≤ 3 Detik',
                'desc'   => 'Tunjukkan QR Code di pintu masuk. Ticket Officer memindai secara atomik sehingga bebas antre dan anti tiket ganda.',
            ],
        ];
    }

    /**
     * Platform KPI highlights directly from PRD Section 2.1.
     *
     * @return list<array<string, string>>
     */
    public function getKpiHighlights(): array
    {
        return [
            ['value' => '100%', 'label' => 'Akurasi Stok Anti-Overselling'],
            ['value' => '≤ 1 mnt', 'label' => 'Penerbitan E-Ticket Otomatis'],
            ['value' => '≤ 3 dtk', 'label' => 'Kecepatan Validasi QR Check-in'],
            ['value' => '99%+', 'label' => 'Ketersediaan Sistem Terjaga'],
        ];
    }

    /**
     * Supported payment methods from PRD Section 4.5.
     *
     * @return list<array<string, string>>
     */
    public function getPaymentMethods(): array
    {
        return [
            ['name' => 'QRIS', 'icon' => 'bi-qr-code'],
            ['name' => 'Virtual Account', 'icon' => 'bi-bank'],
            ['name' => 'E-Wallet', 'icon' => 'bi-wallet2'],
            ['name' => 'Transfer Bank', 'icon' => 'bi-credit-card-2-front'],
        ];
    }

    /**
     * Concise FAQs addressing PRD business rules.
     *
     * @return list<array<string, string>>
     */
    public function getFaqs(): array
    {
        return [
            [
                'q' => 'Berapa lama batas waktu pembayaran setelah membuat booking?',
                'a' => 'Setelah Anda mengonfirmasi pesanan, sistem langsung mereservasi stok tiket selama 15 menit. Jika pembayaran belum selesai melewati batas waktu, booking otomatis berstatus Expired dan kuota tiket dikembalikan.',
            ],
            [
                'q' => 'Bagaimana cara mendapatkan e-ticket setelah pembayaran berhasil?',
                'a' => 'Begitu callback payment gateway terverifikasi dan status berubah menjadi Paid, e-ticket beserta QR Code unik diterbitkan otomatis dalam waktu ≤ 1 menit. Anda dapat mengunduh format PDF dari halaman My Tickets maupun email.',
            ],
            [
                'q' => 'Apakah satu e-ticket bisa digunakan lebih dari satu kali saat check-in?',
                'a' => 'Tidak. Setiap tiket membawa token QR acak yang diverifikasi secara atomik di server. Setelah dipindai oleh Ticket Officer, status tiket segera berubah menjadi Used dan sistem menolak pemindaian ulang.',
            ],
            [
                'q' => 'Bagaimana cara Event Organizer mendaftarkan acara di TIKETIN?',
                'a' => 'Penyelenggara dapat mendaftar akun Event Organizer untuk mengakses Management Portal—mengatur kategori tiket, harga, kuota, penugasan Ticket Officer, hingga ekspor laporan penjualan PDF dan Excel.',
            ],
        ];
    }
}
