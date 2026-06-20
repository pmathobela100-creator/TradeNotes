// ==================== DRAFT SAVING FUNCTIONALITY ====================

function getDraftData() {
    const draft = localStorage.getItem('tradeDraft');
    return draft ? JSON.parse(draft) : null;
}

function saveDraft() {
    const form = document.getElementById('tradeForm');
    const formData = new FormData(form);
    const draftData = {};

    formData.forEach((value, key) => {
        draftData[key] = value;
    });

    // Save checkbox states
    const stopCheckbox = document.getElementById('StopLossPlaced');
    const targetCheckbox = document.getElementById('TakeProfitPlaced');
    const followedPlan = document.getElementById('FollowedPlan');

    if (stopCheckbox) {
        draftData['StopLossPlaced'] = stopCheckbox.checked ? 'true' : 'false';
    }
    if (targetCheckbox) {
        draftData['TakeProfitPlaced'] = targetCheckbox.checked ? 'true' : 'false';
    }
    if (followedPlan) {
        draftData['FollowedPlan'] = followedPlan.checked ? 'true' : 'false';
    }

    // Save image data from sliders
    const chartTypes = ['pretrade', 'entry', 'exit', 'highertf', 'analysis'];
    chartTypes.forEach(type => {
        const track = document.getElementById(`${type}SliderTrack`);
        const images = [];
        if (track) {
            const imgElements = track.querySelectorAll('.slider-preview-item img');
            imgElements.forEach(img => {
                images.push(img.src);
            });
        }
        draftData[`${type}Images`] = JSON.stringify(images);
    });

    localStorage.setItem('tradeDraft', JSON.stringify(draftData));
    showDraftStatus('Draft saved');
}

function loadDraft() {
    const draftData = getDraftData();
    if (!draftData) return;

    // Restore form fields
    Object.keys(draftData).forEach(key => {
        if (key.endsWith('Images')) return;

        const element = document.querySelector(`[name="${key}"]`);
        if (element) {
            if (element.type === 'checkbox') {
                element.checked = draftData[key] === 'true';
            } else if (element.type === 'radio') {
                const radio = document.querySelector(`[name="${key}"][value="${draftData[key]}"]`);
                if (radio) radio.checked = true;
            } else {
                element.value = draftData[key];
            }
        }
    });

    // Restore checkboxes and toggle inputs
    const stopCheckbox = document.getElementById('StopLossPlaced');
    const targetCheckbox = document.getElementById('TakeProfitPlaced');

    if (stopCheckbox) {
        const isChecked = draftData['StopLossPlaced'] === 'true';
        stopCheckbox.checked = isChecked;
        toggleStopLoss();
    }
    if (targetCheckbox) {
        const isChecked = draftData['TakeProfitPlaced'] === 'true';
        targetCheckbox.checked = isChecked;
        toggleTakeProfit();
    }

    // Restore images and show slider
    const chartTypes = ['pretrade', 'entry', 'exit', 'highertf', 'analysis'];
    chartTypes.forEach(type => {
        const imagesKey = `${type}Images`;
        if (draftData[imagesKey]) {
            try {
                const images = JSON.parse(draftData[imagesKey]);
                const track = document.getElementById(`${type}SliderTrack`);
                const wrapper = document.getElementById(`${type}SliderWrapper`);

                if (track && images.length > 0) {
                    // Show the slider wrapper
                    wrapper.style.display = 'flex';
                    wrapper.classList.add('visible');

                    track.innerHTML = '';
                    images.forEach((src, index) => {
                        const item = document.createElement('div');
                        item.className = 'slider-preview-item';
                        item.innerHTML = `
                            <img src="${src}" alt="Preview">
                            <div class="preview-remove" onclick="removeSliderImage(this, '${type}')">
                                <i class="fas fa-times"></i>
                            </div>
                            ${images.length > 1 ? `<div class="image-count">${index + 1}/${images.length}</div>` : ''}
                        `;
                        track.appendChild(item);
                    });
                }
            } catch (e) {
                console.log('Error restoring images for', type);
            }
        }
    });

    // Restore direction
    const tradeType = draftData['TradeType'] || 'Long';
    setDirection(tradeType);

    // Restore sleep quality
    const sleepQuality = draftData['SleepQuality'];
    if (sleepQuality) {
        setSleepQuality(sleepQuality);
    }

    // Restore order types
    const entryOrder = draftData['EntryOrderType'] || 'Market';
    setEntryOrder(entryOrder);

    const exitOrder = draftData['ExitOrderType'] || 'Market';
    setExitOrder(exitOrder);

    // Restore account type
    if (draftData['AccountType']) {
        updateAccountLabel(draftData['AccountType']);
        document.getElementById('AccountType').value = draftData['AccountType'];
    }

    showDraftStatus('Draft restored');
    calculateRiskReward();
    calculateRiskAmount();
}

function clearDraft() {
    localStorage.removeItem('tradeDraft');
}

function showDraftStatus(message) {
    const status = document.getElementById('draftStatus');
    const messageEl = document.getElementById('draftMessage');
    const timeEl = document.getElementById('draftTime');

    messageEl.textContent = message;
    const now = new Date();
    timeEl.textContent = ` • ${now.toLocaleTimeString()}`;

    status.classList.add('show');

    clearTimeout(window.draftTimeout);
    window.draftTimeout = setTimeout(() => {
        status.classList.remove('show');
    }, 3000);
}

// ==================== TOGGLE SL/TP INPUTS ====================

function toggleStopLoss() {
    const checkbox = document.getElementById('StopLossPlaced');
    const input = document.getElementById('StopLoss');

    if (checkbox.checked) {
        input.disabled = false;
        input.placeholder = 'Enter stop loss price';
        input.focus();
    } else {
        input.disabled = true;
        input.value = '';
        input.placeholder = 'Enter stop loss price';
    }
    calculateRiskReward();
    saveDraft();
}

function toggleTakeProfit() {
    const checkbox = document.getElementById('TakeProfitPlaced');
    const input = document.getElementById('TakeProfit');

    if (checkbox.checked) {
        input.disabled = false;
        input.placeholder = 'Enter take profit price';
        input.focus();
    } else {
        input.disabled = true;
        input.value = '';
        input.placeholder = 'Enter take profit price';
    }
    calculateRiskReward();
    saveDraft();
}

// ==================== FILE UPLOAD HANDLER ====================

function handleFileUpload(type, input) {
    const track = document.getElementById(`${type}SliderTrack`);
    const wrapper = document.getElementById(`${type}SliderWrapper`);
    const files = input.files;

    if (files.length > 0) {
        // Show the slider wrapper
        wrapper.style.display = 'block';
        wrapper.classList.add('visible');

        Array.from(files).forEach((file, index) => {
            const reader = new FileReader();
            reader.onload = function (e) {
                const item = document.createElement('div');
                item.className = 'slider-preview-item';
                item.innerHTML = `
                    <img src="${e.target.result}" alt="Preview">
                    <div class="preview-remove" onclick="removeSliderImage(this, '${type}')">
                        <i class="fas fa-times"></i>
                    </div>
                    ${files.length > 1 ? `<div class="image-count">${index + 1}/${files.length}</div>` : ''}
                `;
                track.appendChild(item);
                // Auto-scroll to show the new image
                setTimeout(() => {
                    track.scrollLeft = track.scrollWidth;
                }, 100);
            };
            reader.readAsDataURL(file);
        });
    }
    saveDraft();
}

function removeSliderImage(element, type) {
    const item = element.closest('.slider-preview-item');
    const track = document.getElementById(`${type}SliderTrack`);
    const wrapper = document.getElementById(`${type}SliderWrapper`);
    const input = document.getElementById(`${type}Input`);

    if (item) {
        item.remove();
    }

    // Check if there are any images left
    const remainingItems = track.querySelectorAll('.slider-preview-item');
    if (remainingItems.length === 0) {
        wrapper.style.display = 'none';
        wrapper.classList.remove('visible');
        input.value = '';
    }
    saveDraft();
}

function removeSliderImage(element, type) {
    const item = element.closest('.slider-preview-item');
    const track = document.getElementById(`${type}SliderTrack`);
    const wrapper = document.getElementById(`${type}SliderWrapper`);
    const input = document.getElementById(`${type}Input`);

    if (item) {
        item.remove();
    }

    // Check if there are any images left
    const remainingItems = track.querySelectorAll('.slider-preview-item');
    if (remainingItems.length === 0) {
        wrapper.style.display = 'none';
        wrapper.classList.remove('visible');
        input.value = '';
    }
    saveDraft();
}

// ==================== SLIDER SCROLLING ====================

function scrollSlider(type, direction) {
    const track = document.getElementById(`${type}SliderTrack`);
    if (!track) return;

    const scrollAmount = 200;
    const currentScroll = track.scrollLeft;
    const newScroll = currentScroll + (direction * scrollAmount);

    track.scrollTo({
        left: newScroll,
        behavior: 'smooth'
    });
}

// ==================== UI HELPERS ====================

function setDirection(direction) {
    document.querySelectorAll('.dir-btn').forEach(b => b.classList.remove('active'));
    if (direction === 'Long') {
        document.querySelector('.dir-btn.long').classList.add('active');
    } else {
        document.querySelector('.dir-btn.short').classList.add('active');
    }
    document.getElementById('TradeType').value = direction;
    calculateRiskReward();
}

function setSleepQuality(value) {
    document.querySelectorAll('.sleep-btn').forEach(b => b.classList.remove('active'));
    document.querySelectorAll('.sleep-btn').forEach(b => {
        if (b.getAttribute('data-sleep') === value) {
            b.classList.add('active');
        }
    });
    document.getElementById('SleepQuality').value = value;
}

function setEntryOrder(order) {
    document.querySelectorAll('.market-entry, .limit-entry, .stop-entry').forEach(b => b.classList.remove('active'));
    document.querySelectorAll('.market-entry, .limit-entry, .stop-entry').forEach(b => {
        if (b.getAttribute('data-order') === order) {
            b.classList.add('active');
        }
    });
    document.getElementById('EntryOrderType').value = order;

    document.getElementById('LimitPriceRow').style.display = order === 'Limit' ? 'flex' : 'none';
    document.getElementById('StopPriceRow').style.display = order === 'Stop' ? 'flex' : 'none';
}

function setExitOrder(order) {
    document.querySelectorAll('.market-exit, .limit-exit, .stop-exit, .trailing-exit').forEach(b => b.classList.remove('active'));
    document.querySelectorAll('.market-exit, .limit-exit, .stop-exit, .trailing-exit').forEach(b => {
        if (b.getAttribute('data-exit') === order) {
            b.classList.add('active');
        }
    });
    document.getElementById('ExitOrderType').value = order;
}

function updateAccountLabel(selectedType) {
    const accountType = selectedType || document.getElementById('AccountType').value;
    const label = document.getElementById('AccountLabel');
    const input = document.getElementById('PropFirmName');

    switch (accountType) {
        case 'Personal':
            label.textContent = 'Personal Account Broker';
            input.placeholder = 'e.g., Interactive Brokers, TD Ameritrade';
            break;
        case 'PropFirm':
            label.textContent = 'Prop Firm Name';
            input.placeholder = 'e.g., FTMO, MyFundedFX, Topstep';
            break;
        case 'Demo':
            label.textContent = 'Demo Account Broker';
            input.placeholder = 'e.g., Demo account provider';
            break;
        case 'Corporate':
            label.textContent = 'Corporate Account Broker';
            input.placeholder = 'e.g., Corporate trading account';
            break;
        case 'Managed':
            label.textContent = 'Managed Account Provider';
            input.placeholder = 'e.g., Fund manager name';
            break;
        default:
            label.textContent = 'Broker / Firm Name';
            input.placeholder = 'e.g., FTMO, MyFundedFX, or your broker';
    }
}

// ==================== CALCULATIONS ====================

function calculateRiskReward() {
    const entry = parseFloat(document.getElementById('EntryPrice')?.value) || 0;
    const stopCheckbox = document.getElementById('StopLossPlaced');
    const stopInput = document.getElementById('StopLoss');
    const targetCheckbox = document.getElementById('TakeProfitPlaced');
    const targetInput = document.getElementById('TakeProfit');

    // Only use stop loss if checkbox is checked
    const stop = (stopCheckbox && stopCheckbox.checked) ? parseFloat(stopInput?.value) || 0 : 0;
    // Only use take profit if checkbox is checked
    const target = (targetCheckbox && targetCheckbox.checked) ? parseFloat(targetInput?.value) || 0 : 0;

    const type = document.getElementById('TradeType')?.value;

    if (entry && stop && target && type) {
        let risk, reward;
        if (type === 'Long') {
            risk = entry - stop;
            reward = target - entry;
        } else {
            risk = stop - entry;
            reward = entry - target;
        }
        if (risk > 0 && reward > 0) {
            document.getElementById('RiskRewardRatio').value = `1:${(reward / risk).toFixed(2)}`;
        } else {
            document.getElementById('RiskRewardRatio').value = '';
        }
    } else {
        document.getElementById('RiskRewardRatio').value = '';
    }
}

function calculateRiskAmount() {
    const accountSize = parseFloat(document.getElementById('AccountSize')?.value) || 0;
    const riskPercent = parseFloat(document.getElementById('RiskPercent')?.value) || 0;

    if (accountSize > 0 && riskPercent > 0) {
        const riskAmount = (accountSize * riskPercent) / 100;
        const currency = document.getElementById('Currency')?.value || 'USD';
        const symbol = getCurrencySymbol(currency);
        document.getElementById('RiskAmount').value = `${symbol}${riskAmount.toFixed(2)}`;
    } else {
        document.getElementById('RiskAmount').value = '';
    }
}

function getCurrencySymbol(currency) {
    const symbols = {
        'USD': '$', 'EUR': '€', 'GBP': '£', 'ZAR': 'R',
        'JPY': '¥', 'AUD': 'A$', 'CAD': 'C$', 'CHF': 'Fr',
        'CNY': '¥', 'NZD': 'NZ$', 'BTC': '₿', 'ETH': 'Ξ'
    };
    return symbols[currency] || '$';
}

// ==================== CHART TABS ====================

function initChartTabs() {
    document.querySelectorAll('.chart-tab').forEach(tab => {
        tab.addEventListener('click', function () {
            const tabId = this.getAttribute('data-tab');
            document.querySelectorAll('.chart-tab').forEach(t => t.classList.remove('active'));
            document.querySelectorAll('.chart-tab-content').forEach(c => c.classList.remove('active'));
            this.classList.add('active');
            document.getElementById(`${tabId}-tab`).classList.add('active');
        });
    });
}

// ==================== SET DEFAULT DATES ====================

function setDefaultDates() {
    const today = new Date();
    const dateString = today.toISOString().split('T')[0];
    const timeString = today.toTimeString().slice(0, 5);

    const entryDate = document.getElementById('EntryDateOnly');
    const entryTime = document.getElementById('EntryTime');
    const exitDate = document.getElementById('ExitDateOnly');
    const exitTime = document.getElementById('ExitTime');

    if (entryDate && !entryDate.value) {
        entryDate.value = dateString;
    }
    if (entryTime && !entryTime.value) {
        entryTime.value = timeString;
    }

    if (exitDate && !exitDate.value) {
        exitDate.value = dateString;
    }
    if (exitTime && !exitTime.value) {
        const later = new Date();
        later.setHours(later.getHours() + 1);
        exitTime.value = later.toTimeString().slice(0, 5);
    }
}

// ==================== EVENT LISTENERS ====================

let saveTimeout;

function initEventListeners() {
    // Auto-save on input with debounce
    document.querySelectorAll('input, select, textarea').forEach(el => {
        el.addEventListener('input', function () {
            clearTimeout(saveTimeout);
            saveTimeout = setTimeout(saveDraft, 500);
        });
    });

    // Clear draft on successful form submission
    document.getElementById('tradeForm').addEventListener('submit', function () {
        clearDraft();
    });

    // Risk calculation events
    document.getElementById('EntryPrice')?.addEventListener('input', calculateRiskReward);
    document.getElementById('StopLoss')?.addEventListener('input', calculateRiskReward);
    document.getElementById('TakeProfit')?.addEventListener('input', calculateRiskReward);
    document.getElementById('AccountSize')?.addEventListener('input', calculateRiskAmount);
    document.getElementById('RiskPercent')?.addEventListener('input', calculateRiskAmount);
    document.getElementById('Currency')?.addEventListener('change', calculateRiskAmount);
}

// ==================== INITIALIZATION ====================

document.addEventListener('DOMContentLoaded', function () {
    // Set default dates
    setDefaultDates();

    // Update account label
    updateAccountLabel();

    // Initialize chart tabs
    initChartTabs();

    // Initialize event listeners
    initEventListeners();

    // Load draft if exists
    const draftData = getDraftData();
    if (draftData) {
        loadDraft();
        showDraftStatus('Draft loaded');
    }
});

// ==================== DYNAMIC SLIDER VALUES ====================

function updateSliderValue(slider) {
    const container = slider.closest('.slider-container');
    if (!container) return;

    const valueDisplay = container.querySelector('.slider-value');
    if (valueDisplay) {
        valueDisplay.textContent = slider.value;

        // Update color based on value
        const value = parseInt(slider.value);
        if (value <= 3) {
            valueDisplay.style.backgroundColor = '#ff6b6b';
            valueDisplay.style.color = 'white';
        } else if (value <= 6) {
            valueDisplay.style.backgroundColor = '#ffd93d';
            valueDisplay.style.color = '#0a0e17';
        } else {
            valueDisplay.style.backgroundColor = '#00d4aa';
            valueDisplay.style.color = '#0a0e17';
        }
    }
}

// Initialize all slider values on page load
function initSliderValues() {
    document.querySelectorAll('.slider').forEach(slider => {
        updateSliderValue(slider);
    });
}

// ==================== TRADE ENTRY REASON ====================

// Add this to the saveDraft function
function saveDraft() {
    const form = document.getElementById('tradeForm');
    const formData = new FormData(form);
    const draftData = {};

    formData.forEach((value, key) => {
        draftData[key] = value;
    });

    // Save checkbox states
    const checkboxIds = ['StopLossPlaced', 'TakeProfitPlaced', 'FollowedPlan', 'JournaledTrade', 'ReviewedRules', 'TookBreaks'];
    checkboxIds.forEach(id => {
        const checkbox = document.getElementById(id);
        if (checkbox) {
            draftData[id] = checkbox.checked ? 'true' : 'false';
        }
    });

    // Save textarea for trade entry reason
    const tradeEntryReason = document.getElementById('TradeEntryReason');
    if (tradeEntryReason) {
        draftData['TradeEntryReason'] = tradeEntryReason.value;
    }

    // Save image data
    const chartTypes = ['pretrade', 'entry', 'exit', 'highertf', 'analysis'];
    chartTypes.forEach(type => {
        const track = document.getElementById(`${type}SliderTrack`);
        const images = [];
        if (track) {
            const imgElements = track.querySelectorAll('.slider-preview-item img');
            imgElements.forEach(img => {
                images.push(img.src);
            });
        }
        draftData[`${type}Images`] = JSON.stringify(images);
    });

    localStorage.setItem('tradeDraft', JSON.stringify(draftData));
    showDraftStatus('Draft saved');
}