/**
 * TIKETIN Landing Page Interactivity
 * - Synced Hero Search, Category Cards, Filter Pills & Catalog Sorting
 * - Interactive Event Detail & Price Calculator Modal (PRD Section 11.1)
 * - Portal / Auth Preview Modal
 */
document.addEventListener('DOMContentLoaded', () => {
    const data = window.TIKETIN_DATA || { adminFee: 5000, events: [] };
    const eventsById = new Map(data.events.map((ev) => [Number(ev.id), ev]));

    const formatIDR = (amount) =>
        'Rp' + Number(amount || 0).toLocaleString('id-ID');

    /* ----------------------------------------------------------------------
       1. Navbar Scroll Elevation
       ---------------------------------------------------------------------- */
    const siteNavbar = document.getElementById('siteNavbar');
    if (siteNavbar) {
        const syncNav = () => {
            siteNavbar.classList.toggle('is-scrolled', window.scrollY > 16);
        };
        syncNav();
        window.addEventListener('scroll', syncNav, { passive: true });
    }

    /* ----------------------------------------------------------------------
       2. Live Catalog Search, Category Filter & Sorting
       ---------------------------------------------------------------------- */
    const heroSearchForm = document.getElementById('heroSearchForm');
    const searchKeyword = document.getElementById('searchKeyword');
    const searchCategory = document.getElementById('searchCategory');
    const searchCity = document.getElementById('searchCity');
    const catalogSort = document.getElementById('catalogSort');
    const catalogGrid = document.getElementById('catalogGrid');
    const catalogCountBadge = document.getElementById('catalogCountBadge');
    const catalogEmptyState = document.getElementById('catalogEmptyState');
    const activeFilterNotice = document.getElementById('activeFilterNotice');
    const activeFilterText = document.getElementById('activeFilterText');
    const resetFilterBtn = document.getElementById('resetFilterBtn');
    const emptyResetBtn = document.getElementById('emptyResetBtn');

    const filterPills = Array.from(document.querySelectorAll('[data-filter-category]'));
    const categoryCards = Array.from(document.querySelectorAll('[data-category-card]'));
    const quickChips = Array.from(document.querySelectorAll('[data-quick-category]'));
    const footerCategories = Array.from(document.querySelectorAll('[data-footer-category]'));

    const state = {
        keyword: '',
        category: 'all',
        city: 'all',
        sort: 'default',
    };

    const getCatalogItems = () =>
        catalogGrid ? Array.from(catalogGrid.querySelectorAll('[data-catalog-item]')) : [];

    const scrollToCatalog = () => {
        const target = document.getElementById('event-terbaru');
        if (target) {
            target.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    };

    const syncFilterUI = () => {
        if (searchCategory) searchCategory.value = state.category;
        if (searchCity) searchCity.value = state.city;
        if (searchKeyword && document.activeElement !== searchKeyword) {
            searchKeyword.value = state.keyword;
        }

        filterPills.forEach((pill) => {
            const matches = pill.getAttribute('data-filter-category') === state.category;
            pill.classList.toggle('active', matches);
        });

        categoryCards.forEach((card) => {
            const matches = card.getAttribute('data-category-card') === state.category;
            card.classList.toggle('is-active', matches);
        });
    };

    const applyCatalogFilters = () => {
        if (!catalogGrid) return;

        const items = getCatalogItems();
        const kw = state.keyword.trim().toLowerCase();

        // Sort DOM nodes according to selected sort order
        const sorted = [...items].sort((a, b) => {
            if (state.sort === 'price-asc') {
                return Number(a.dataset.price) - Number(b.dataset.price);
            }
            if (state.sort === 'price-desc') {
                return Number(b.dataset.price) - Number(a.dataset.price);
            }
            if (state.sort === 'stock-low') {
                const avA = Number(a.dataset.available);
                const avB = Number(b.dataset.available);
                // Keep available low-stock items above completely sold-out items
                const rankA = avA === 0 ? 999999 : avA;
                const rankB = avB === 0 ? 999999 : avB;
                return rankA - rankB;
            }
            return (a.dataset.date || '').localeCompare(b.dataset.date || '');
        });

        sorted.forEach((el) => catalogGrid.appendChild(el));

        let visibleCount = 0;
        sorted.forEach((item) => {
            const card = item.querySelector('[data-event-card]');
            if (!card) return;

            const cardCat = card.getAttribute('data-category') || '';
            const cardCity = card.getAttribute('data-city') || '';
            const cardSearch = card.getAttribute('data-search') || '';

            const matchCat = state.category === 'all' || cardCat === state.category;
            const matchCity = state.city === 'all' || cardCity === state.city;
            const matchKw = kw === '' || cardSearch.includes(kw);

            const isVisible = matchCat && matchCity && matchKw;
            item.classList.toggle('d-none', !isVisible);
            if (isVisible) visibleCount += 1;
        });

        if (catalogCountBadge) {
            catalogCountBadge.textContent = `Menampilkan ${visibleCount} acara`;
        }

        if (catalogEmptyState) {
            catalogEmptyState.classList.toggle('d-none', visibleCount > 0);
        }

        const hasActiveFilters = state.category !== 'all' || state.city !== 'all' || kw !== '';
        if (activeFilterNotice && activeFilterText) {
            if (hasActiveFilters) {
                const parts = [];
                if (kw) parts.push(`kata kunci "${state.keyword.trim()}"`);
                if (state.category !== 'all') {
                    const activeOpt = searchCategory?.querySelector(`option[value="${state.category}"]`);
                    parts.push(`kategori ${activeOpt ? activeOpt.textContent : state.category}`);
                }
                if (state.city !== 'all') {
                    const activeCity = searchCity?.querySelector(`option[value="${state.city}"]`);
                    parts.push(`kota ${activeCity ? activeCity.textContent : state.city}`);
                }
                activeFilterText.textContent = `Filter aktif: ${parts.join(' • ')}`;
                activeFilterNotice.classList.remove('d-none');
                activeFilterNotice.classList.add('d-flex');
            } else {
                activeFilterNotice.classList.add('d-none');
                activeFilterNotice.classList.remove('d-flex');
            }
        }

        syncFilterUI();
    };

    const resetAllFilters = () => {
        state.keyword = '';
        state.category = 'all';
        state.city = 'all';
        state.sort = 'default';
        if (searchKeyword) searchKeyword.value = '';
        if (catalogSort) catalogSort.value = 'default';
        applyCatalogFilters();
    };

    if (heroSearchForm) {
        heroSearchForm.addEventListener('submit', (e) => {
            e.preventDefault();
            state.keyword = searchKeyword ? searchKeyword.value : '';
            state.category = searchCategory ? searchCategory.value : 'all';
            state.city = searchCity ? searchCity.value : 'all';
            applyCatalogFilters();
            scrollToCatalog();
        });
    }

    if (searchKeyword) {
        searchKeyword.addEventListener('input', () => {
            state.keyword = searchKeyword.value;
            applyCatalogFilters();
        });
    }

    if (searchCategory) {
        searchCategory.addEventListener('change', () => {
            state.category = searchCategory.value;
            applyCatalogFilters();
        });
    }

    if (searchCity) {
        searchCity.addEventListener('change', () => {
            state.city = searchCity.value;
            applyCatalogFilters();
        });
    }

    if (catalogSort) {
        catalogSort.addEventListener('change', () => {
            state.sort = catalogSort.value;
            applyCatalogFilters();
        });
    }

    filterPills.forEach((pill) => {
        pill.addEventListener('click', () => {
            state.category = pill.getAttribute('data-filter-category') || 'all';
            applyCatalogFilters();
        });
    });

    categoryCards.forEach((card) => {
        card.addEventListener('click', () => {
            state.category = card.getAttribute('data-category-card') || 'all';
            applyCatalogFilters();
            scrollToCatalog();
        });
    });

    quickChips.forEach((chip) => {
        chip.addEventListener('click', () => {
            state.category = chip.getAttribute('data-quick-category') || 'all';
            state.keyword = '';
            state.city = 'all';
            applyCatalogFilters();
            scrollToCatalog();
        });
    });

    footerCategories.forEach((link) => {
        link.addEventListener('click', () => {
            state.category = link.getAttribute('data-footer-category') || 'all';
            applyCatalogFilters();
        });
    });

    if (resetFilterBtn) resetFilterBtn.addEventListener('click', resetAllFilters);
    if (emptyResetBtn) emptyResetBtn.addEventListener('click', resetAllFilters);

    /* ----------------------------------------------------------------------
       3. Interactive Event Detail & Price Calculator Modal (PRD Sec 11.1)
       ---------------------------------------------------------------------- */
    const eventModalEl = document.getElementById('eventDetailModal');
    const eventModal = eventModalEl ? new bootstrap.Modal(eventModalEl) : null;

    const modalBanner = document.getElementById('eventModalBanner');
    const modalCategory = document.getElementById('eventModalCategory');
    const modalTitle = document.getElementById('eventModalTitle');
    const modalOrganizer = document.getElementById('eventModalOrganizer');
    const modalDate = document.getElementById('eventModalDate');
    const modalTime = document.getElementById('eventModalTime');
    const modalVenue = document.getElementById('eventModalVenue');
    const modalAddress = document.getElementById('eventModalAddress');
    const modalDesc = document.getElementById('eventModalDesc');
    const modalTiers = document.getElementById('eventModalTiers');
    const modalCalculator = document.getElementById('eventModalCalculator');
    const qtyInput = document.getElementById('ticketQtySelect');
    const qtyMinusBtn = document.getElementById('qtyMinusBtn');
    const qtyPlusBtn = document.getElementById('qtyPlusBtn');
    const qtyMaxHint = document.getElementById('qtyMaxHint');
    const summaryTierName = document.getElementById('summaryTierName');
    const summarySubtotal = document.getElementById('summarySubtotal');
    const summaryAdminFee = document.getElementById('summaryAdminFee');
    const summaryTotal = document.getElementById('summaryTotal');
    const proceedBookingBtn = document.getElementById('proceedBookingBtn');

    let activeEvent = null;
    let selectedTier = null;
    let selectedQty = 1;

    const updatePriceSummary = () => {
        if (!selectedTier) {
            if (modalCalculator) modalCalculator.classList.add('d-none');
            if (proceedBookingBtn) {
                proceedBookingBtn.disabled = true;
                proceedBookingBtn.innerHTML = 'Tiket Habis';
            }
            return;
        }

        if (modalCalculator) modalCalculator.classList.remove('d-none');

        const maxAllowed = Math.min(Number(selectedTier.max_per_order), Number(selectedTier.available));
        selectedQty = Math.max(1, Math.min(selectedQty, maxAllowed));

        const subtotal = Number(selectedTier.price) * selectedQty;
        const adminFee = Number(data.adminFee || 5000);
        const total = subtotal + adminFee;

        if (qtyInput) qtyInput.value = String(selectedQty);
        if (qtyMinusBtn) qtyMinusBtn.disabled = selectedQty <= 1;
        if (qtyPlusBtn) qtyPlusBtn.disabled = selectedQty >= maxAllowed;
        if (qtyMaxHint) qtyMaxHint.textContent = `Maks. ${maxAllowed} tiket / transaksi`;

        if (summaryTierName) summaryTierName.textContent = `${selectedTier.ticket_name} × ${selectedQty}`;
        if (summarySubtotal) summarySubtotal.textContent = formatIDR(subtotal);
        if (summaryAdminFee) summaryAdminFee.textContent = formatIDR(adminFee);
        if (summaryTotal) summaryTotal.textContent = formatIDR(total);

        if (proceedBookingBtn) {
            proceedBookingBtn.disabled = false;
            proceedBookingBtn.innerHTML = 'Lanjut ke Booking <i class="bi bi-arrow-right ms-1"></i>';
        }
    };

    const renderTierOptions = (eventObj) => {
        if (!modalTiers) return;
        modalTiers.innerHTML = '';

        const tiers = eventObj.ticket_categories || [];
        selectedTier = tiers.find((t) => Number(t.available) > 0) || null;
        selectedQty = 1;

        tiers.forEach((tier) => {
            const avail = Number(tier.available);
            const isOut = avail <= 0;
            const isSelected = selectedTier && selectedTier.id === tier.id;

            const wrapper = document.createElement('div');
            wrapper.className = `tier-option d-flex justify-content-between align-items-center gap-3 ${
                isOut ? 'tier-disabled' : ''
            } ${isSelected ? 'tier-selected' : ''}`;
            wrapper.setAttribute('role', 'button');
            wrapper.setAttribute('tabindex', isOut ? '-1' : '0');

            const statusBadge = isOut
                ? '<span class="badge text-bg-secondary extra-small">Habis</span>'
                : avail <= 15
                    ? `<span class="badge text-bg-warning text-dark extra-small">Sisa ${avail} tiket</span>`
                    : `<span class="badge text-bg-success bg-opacity-10 text-success extra-small">Tersedia (${avail})</span>`;

            wrapper.innerHTML = `
                <div>
                    <div class="d-flex align-items-center gap-2 mb-1">
                        <span class="fw-bold text-dark small">${tier.ticket_name}</span>
                        ${statusBadge}
                    </div>
                    <div class="extra-small text-secondary">
                        Kuota ${tier.quota} • Maks. ${tier.max_per_order} per pesanan
                    </div>
                </div>
                <div class="text-end">
                    <div class="fw-bold text-tiketin-primary">${formatIDR(tier.price)}</div>
                    <div class="tiny text-secondary">/ tiket</div>
                </div>
            `;

            if (!isOut) {
                const selectThis = () => {
                    selectedTier = tier;
                    selectedQty = 1;
                    modalTiers.querySelectorAll('.tier-option').forEach((el) => el.classList.remove('tier-selected'));
                    wrapper.classList.add('tier-selected');
                    updatePriceSummary();
                };
                wrapper.addEventListener('click', selectThis);
                wrapper.addEventListener('keydown', (e) => {
                    if (e.key === 'Enter' || e.key === ' ') {
                        e.preventDefault();
                        selectThis();
                    }
                });
            }

            modalTiers.appendChild(wrapper);
        });

        updatePriceSummary();
    };

    const openEventDetail = (eventId) => {
        const ev = eventsById.get(Number(eventId));
        if (!ev || !eventModal) return;

        activeEvent = ev;

        if (modalBanner) {
            modalBanner.className = `modal-header border-0 text-white p-4 align-items-start poster-${ev.poster_theme}`;
        }
        if (modalCategory) modalCategory.textContent = ev.category_name;
        if (modalTitle) modalTitle.textContent = ev.event_name;
        if (modalOrganizer) modalOrganizer.textContent = `Diselenggarakan oleh ${ev.organizer_name}`;
        if (modalDate) modalDate.textContent = ev.date_label;
        if (modalTime) modalTime.textContent = `${ev.start_time} – ${ev.end_time} WIB`;
        if (modalVenue) modalVenue.textContent = `${ev.venue}, ${ev.city}`;
        if (modalAddress) modalAddress.textContent = ev.address;
        if (modalDesc) modalDesc.textContent = ev.description;

        renderTierOptions(ev);
        eventModal.show();
    };

    document.querySelectorAll('[data-open-event]').forEach((btn) => {
        btn.addEventListener('click', () => {
            openEventDetail(btn.getAttribute('data-open-event'));
        });
    });

    if (qtyMinusBtn) {
        qtyMinusBtn.addEventListener('click', () => {
            selectedQty = Math.max(1, selectedQty - 1);
            updatePriceSummary();
        });
    }

    if (qtyPlusBtn) {
        qtyPlusBtn.addEventListener('click', () => {
            selectedQty += 1;
            updatePriceSummary();
        });
    }

    /* ----------------------------------------------------------------------
       4. Portal / Auth Preview Modal
       ---------------------------------------------------------------------- */
    const authModalEl = document.getElementById('authPreviewModal');
    const authModal = authModalEl ? new bootstrap.Modal(authModalEl) : null;
    const authModalTitle = document.getElementById('authModalTitle');
    const authModalDesc = document.getElementById('authModalDesc');
    const authSubmitBtn = document.getElementById('authSubmitBtn');
    const authPreviewForm = document.getElementById('authPreviewForm');
    const authNotice = document.getElementById('authNotice');

    const authCopy = {
        login: {
            title: 'Masuk ke Akun TIKETIN',
            desc: 'Akses riwayat booking, unduh e-ticket PDF, dan pantau status pembayaran Anda.',
            cta: 'Masuk Sekarang',
        },
        register: {
            title: 'Daftar Akun Pelanggan Gratis',
            desc: 'Buat akun Customer untuk memesan tiket acara lebih cepat dan menyimpan QR Code Anda.',
            cta: 'Buat Akun',
        },
        organizer: {
            title: 'Daftar Sebagai Event Organizer',
            desc: 'Publikasikan acara, atur kategori & kuota tiket, serta ekspor laporan PDF/Excel secara terintegrasi.',
            cta: 'Ajukan Akun Organizer',
        },
        officer: {
            title: 'Login Ticket Officer (QR Check-in)',
            desc: 'Khusus petugas lapangan untuk memindai QR Code e-ticket dan mencatat kehadiran peserta secara atomik.',
            cta: 'Masuk Portal Petugas',
        },
        booking: {
            title: 'Lanjutkan Pemesanan Tiket',
            desc: 'Silakan masuk terlebih dahulu agar sistem dapat mereservasi stok tiket selama 15 menit atas nama akun Anda.',
            cta: 'Masuk & Kunci Kuota',
        },
    };

    const openAuthModal = (mode) => {
        if (!authModal) return;
        const cfg = authCopy[mode] || authCopy.login;
        if (authModalTitle) authModalTitle.textContent = cfg.title;
        if (authModalDesc) authModalDesc.textContent = cfg.desc;
        if (authSubmitBtn) authSubmitBtn.textContent = cfg.cta;
        if (authNotice) authNotice.classList.add('d-none');
        authModal.show();
    };

    document.querySelectorAll('[data-auth-modal]').forEach((trigger) => {
        trigger.addEventListener('click', (e) => {
            e.preventDefault();
            openAuthModal(trigger.getAttribute('data-auth-modal') || 'login');
        });
    });

    if (proceedBookingBtn) {
        proceedBookingBtn.addEventListener('click', () => {
            if (!activeEvent || !selectedTier) return;
            if (eventModal) eventModal.hide();
            setTimeout(() => openAuthModal('booking'), 240);
        });
    }

    if (authPreviewForm) {
        authPreviewForm.addEventListener('submit', (e) => {
            e.preventDefault();
            if (authNotice) authNotice.classList.remove('d-none');
        });
    }
});
