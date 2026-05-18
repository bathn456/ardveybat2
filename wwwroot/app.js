let currentStep = 0;
const totalSteps = 6;

// User Selections
const booking = {
    username: "",
    password: "",
    destination: "",
    dateStart: "",
    dateEnd: "",
    departure: "",
    submarineId: -1,
    excursionId: -1,
    hotelId: -1,
    cost: 45000
};

// Set minimum dates
const today = new Date().toISOString().split('T')[0];
document.getElementById('dateStart').min = today;
document.getElementById('dateStart').addEventListener('change', (e) => {
    const start = new Date(e.target.value);
    start.setDate(start.getDate() + 1);
    document.getElementById('dateEnd').min = start.toISOString().split('T')[0];
});

// Initialization
window.onload = () => {
    updateUI();
    // Notify host we are ready
    if(window.chrome && window.chrome.webview) {
        window.chrome.webview.postMessage({ type: 'ready' });
    }
};

// Handle messages from VB.NET
if(window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener('message', event => {
        const msg = event.data;
        
        if (msg.type === 'login_result') {
            hideLoading();
            if (msg.success) {
                // Next step
                advanceStep();
            } else {
                alert(msg.message);
            }
        }
        else if (msg.type === 'payment_result') {
            hideLoading();
            if (msg.success) {
                alert("Mükemmel! " + msg.message);
            } else {
                alert("Hata: " + msg.message);
                document.getElementById('btnNext').disabled = false;
            }
        }
        else if (msg.type === 'load_data') {
            // Load submarines
            const cmbSub = document.getElementById('cmbSubmarine');
            msg.excursions.forEach(e => {
                let opt = document.createElement('option');
                opt.value = e.ExcID + "|" + e.SubID + "|" + e.Price;
                opt.text = `${e.Name} - $${e.Price}`;
                cmbSub.add(opt);
            });

            // Load hotels
            const hotelGrid = document.getElementById('hotelGrid');
            hotelGrid.innerHTML = '';
            msg.hotels.forEach(h => {
                let card = document.createElement('div');
                card.className = 'card';
                card.onclick = () => selectCard(card, 'hotel', h.HotelID);
                card.innerHTML = `<h3>${h.Name}</h3><p>${h.Desc}</p>`;
                hotelGrid.appendChild(card);
            });
        }
    });
}

function selectCard(el, group, value) {
    // Deselect others
    const siblings = el.parentElement.children;
    for (let c of siblings) c.classList.remove('selected');
    // Select this
    el.classList.add('selected');
    
    if (group === 'dest') booking.destination = value;
    if (group === 'hotel') booking.hotelId = value;
}

function showLoading(text) {
    document.getElementById('loadingText').innerText = text;
    document.getElementById('loading').style.display = 'flex';
}

function hideLoading() {
    document.getElementById('loading').style.display = 'none';
}

function goNext() {
    // Validate current step
    if (currentStep === 0) {
        booking.username = document.getElementById('txtUsername').value;
        booking.password = document.getElementById('txtPassword').value;
        if (!booking.username || !booking.password) { alert('Lütfen bilgileri girin.'); return; }
        
        showLoading('Giriş yapılıyor...');
        if(window.chrome && window.chrome.webview) {
            window.chrome.webview.postMessage({ type: 'login', username: booking.username, password: booking.password });
        } else {
            setTimeout(() => { hideLoading(); advanceStep(); }, 1000); // For testing outside C#
        }
        return;
    }
    
    if (currentStep === 1 && !booking.destination) { alert('Hedef seçin.'); return; }
    
    if (currentStep === 2) {
        booking.dateStart = document.getElementById('dateStart').value;
        booking.dateEnd = document.getElementById('dateEnd').value;
        if (!booking.dateStart || !booking.dateEnd) { alert('Tarih seçin.'); return; }
    }
    
    if (currentStep === 3) {
        booking.departure = document.getElementById('cmbDeparture').value;
        let subVal = document.getElementById('cmbSubmarine').value;
        if (!booking.departure || subVal === "-1") { alert('Kalkış ve sefer seçin.'); return; }
        let parts = subVal.split('|');
        booking.excursionId = parts[0];
        booking.submarineId = parts[1];
    }
    
    if (currentStep === 4 && booking.hotelId === -1) { alert('Otel seçin.'); return; }

    if (currentStep === 5) {
        // Prepare Payment
        // Generate AI plan
        generatePlan();
    }

    if (currentStep === 6) {
        // Process Payment
        let card = document.getElementById('txtCard').value;
        if (card.length < 16) { alert('Geçerli kart girin.'); return; }
        
        showLoading('Ödeme onaylanıyor...');
        if(window.chrome && window.chrome.webview) {
            window.chrome.webview.postMessage({ type: 'payment', data: booking });
        } else {
            setTimeout(() => { hideLoading(); alert('Test ödemesi başarılı'); }, 1500);
        }
        return;
    }

    advanceStep();
}

function advanceStep() {
    if (currentStep < totalSteps) {
        document.getElementById(`step${currentStep}`).classList.remove('active');
        currentStep++;
        document.getElementById(`step${currentStep}`).classList.add('active');
        updateUI();
    }
}

function goPrev() {
    if (currentStep > 0) {
        document.getElementById(`step${currentStep}`).classList.remove('active');
        currentStep--;
        document.getElementById(`step${currentStep}`).classList.add('active');
        updateUI();
    }
}

function updateUI() {
    const titles = [
        "Oceangate'e Hoş Geldiniz",
        "Adım 1: Gidilecek Yeri Seçin",
        "Adım 2: Tarih Aralığı",
        "Adım 3: Kalkış ve Denizaltı",
        "Adım 4: Su Altı Oteli",
        "Adım 5: Seyahat Planınız",
        "Adım 6: Ödeme ve Onay"
    ];
    const subtitles = [
        "Bizimle inanılmaz bir su altı dünyasına var mısınız?",
        "Efsanevi hedeflerimizden birini belirleyin.",
        "Müsaitlik durumu için seyahat tarihlerinizi seçin.",
        "Özel jet transferiniz ve VIP denizaltı modülünüz.",
        "Sefer sonrası lüks konaklama deneyiminiz.",
        "Sizin için özel olarak hazırlanan rota.",
        "İşlemi tamamlayıp yerinizi ayırtın."
    ];

    document.getElementById('title').innerText = titles[currentStep];
    document.getElementById('subtitle').innerText = subtitles[currentStep];

    const btnPrev = document.getElementById('btnPrev');
    const btnNext = document.getElementById('btnNext');

    if (currentStep === 0) {
        btnPrev.style.display = 'none';
        btnNext.innerText = 'Giriş Yap / Kayıt Ol';
    } else {
        btnPrev.style.display = 'block';
        if (currentStep === totalSteps) {
            btnNext.innerText = 'Ödemeyi Tamamla';
        } else {
            btnNext.innerText = 'İleri';
        }
    }
}

function generatePlan() {
    const sDate = new Date(booking.dateStart).toLocaleDateString('tr-TR');
    const eDate = new Date(booking.dateEnd).toLocaleDateString('tr-TR');
    
    let plan = `OCEANGATE ÖZEL SEYAHAT PLANI\n─────────────────────────────────────────────────────\n`;
    plan += `HEDEF: ${booking.destination}\n`;
    plan += `TARİH: ${sDate} - ${eDate}\n\n`;
    plan += `[AŞAMA 1] TRANSFER (${sDate} 08:00)\n`;
    plan += `- VIP aracımız sizi bulunduğunuz konumdan alarak havalimanına transfer edecektir.\n`;
    plan += `- Özel jet ile ${booking.departure} noktasına varış.\n\n`;
    plan += `[AŞAMA 2] DENİZALTI SEFERİ\n`;
    plan += `- Seçilen özel denizaltı ile ${booking.destination} bölgesine dalış.\n\n`;
    plan += `[AŞAMA 3] OTEL VE DİNLENME\n`;
    plan += `- Sefer dönüşü denizaltı doğrudan su altı otel modülüne kenetlenecektir.\n\n`;
    plan += `[AŞAMA 4] DÖNÜŞ (${eDate} 15:00)\n`;
    plan += `- Otelden yüzeye çıkış ve ${booking.departure} üzerinden evinize VIP dönüş transferi.\n`;
    plan += `─────────────────────────────────────────────────────\n`;
    plan += `Her şey ayarlandı. Ödemeyi tamamlayarak yerinizi ayırtın.`;

    document.getElementById('txtPlan').innerText = plan;
}
