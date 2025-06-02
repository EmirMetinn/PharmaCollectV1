// Sürücü Paneli Özel JavaScript

$(document).ready(function() {
    // Bootstrap tooltips başlat
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl)
    });

    // Form submit'lerinde loading göster
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function() {
            const button = this.querySelector('button[type="submit"]');
            if (button) {
                button.disabled = true;
                button.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span>İşleniyor...';
            }
        });
    });

    // AJAX isteklerinde loading göster
    $(document).ajaxStart(function() {
        $('body').append('<div class="loading-overlay"><div class="spinner-border text-light" role="status"><span class="visually-hidden">Yükleniyor...</span></div></div>');
    });

    $(document).ajaxStop(function() {
        $('.loading-overlay').remove();
    });

    // Bildirim göster
    function showNotification(message, type = 'success') {
        const toast = `
            <div class="toast" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="toast-header bg-${type} text-white">
                    <strong class="me-auto">Bildirim</strong>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
                <div class="toast-body">
                    ${message}
                </div>
            </div>
        `;

        const toastContainer = $('#toast-container');
        if (toastContainer.length === 0) {
            $('body').append('<div id="toast-container" class="toast-container position-fixed bottom-0 end-0 p-3"></div>');
        }

        $('#toast-container').append(toast);
        const toastElement = $('.toast').last();
        const bsToast = new bootstrap.Toast(toastElement);
        bsToast.show();

        toastElement.on('hidden.bs.toast', function() {
            $(this).remove();
        });
    }

    // Sayfa yüklendiğinde animasyonları başlat
    if (typeof AOS !== 'undefined') {
        AOS.init({
            duration: 600,
            once: true
        });
    }

    // Panel kartlarına animasyon ekle
    const kartlar = document.querySelectorAll('.panel-karti');
    kartlar.forEach((kart, index) => {
        kart.setAttribute('data-aos', 'fade-up');
        kart.setAttribute('data-aos-delay', (index * 100).toString());
    });

    // Harita kontrolleri
    if (typeof google !== 'undefined' && google.maps) {
        // Harita kontrollerini özelleştir
        const mapControls = {
            zoomControl: true,
            mapTypeControl: false,
            scaleControl: true,
            streetViewControl: false,
            rotateControl: false,
            fullscreenControl: true
        };

        // Harita oluşturulurken bu kontrolleri kullan
        window.mapOptions = {
            ...window.mapOptions,
            ...mapControls
        };
    }
}); 