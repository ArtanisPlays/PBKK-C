<?php

namespace App\Controllers;

use App\Services\LandingDataService;

class HomeController extends BaseController
{
    public function index(): string
    {
        $service    = new LandingDataService();
        $allEvents  = $service->getEvents();
        $popular    = array_values(array_filter($allEvents, static fn (array $ev): bool => $ev['is_popular']));
        $latest     = array_values(array_filter($allEvents, static fn (array $ev): bool => $ev['is_new']));

        return view('home/index', [
            'pageTitle'      => 'TIKETIN — Pemesanan Tiket Acara Online & E-Ticket Instan',
            'metaDescription'=> 'Platform pemesanan tiket seminar, konser, festival, pendidikan, dan komunitas berbasis web dengan e-ticket PDF dan validasi QR Code instan.',
            'categories'     => $service->getCategoriesWithCounts(),
            'cities'         => $service->getCities(),
            'events'         => $allEvents,
            'popularEvents'  => $popular,
            'latestEvents'   => $latest,
            'featuredEvent'  => $popular[0] ?? $allEvents[0],
            'workflowSteps'  => $service->getWorkflowSteps(),
            'kpiHighlights'  => $service->getKpiHighlights(),
            'paymentMethods' => $service->getPaymentMethods(),
            'faqs'           => $service->getFaqs(),
            'adminFee'       => LandingDataService::ADMIN_FEE,
        ]);
    }
}
