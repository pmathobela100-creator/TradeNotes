// ==================== TOAST NOTIFICATIONS ====================

function showToast(message, type = 'success') {
    const toast = $(`
        <div class="toast-notification ${type}">
            <i class="fas ${type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle'}"></i>
            <span>${message}</span>
        </div>
    `);
    $('#toastContainer').append(toast);
    setTimeout(() => toast.fadeOut(300, () => toast.remove()), 3000);
}

// Check for TempData messages
(function checkTempData() {
    // This will be replaced by server-side rendering
    // The actual implementation is in the Razor view
})();

// ==================== NAVBAR STATS ====================

function refreshNavbarStats() {
    $.get('/Trade/GetNavStats', function (data) {
        if (data) {
            $('#totalTrades').text(data.totalTrades || 0);
            $('#winRate').text((data.winRate?.toFixed(1) || 0));
            $('#totalPnL').text('$' + (data.totalPnL?.toFixed(2) || 0));
        }
    }).fail(function () {
        console.log('Failed to fetch stats');
    });
}

// ==================== USER PROFILE DROPDOWN ====================

function toggleUserMenu() {
    const menu = document.getElementById('userMenu');
    if (menu) {
        if (menu.style.display === 'none') {
            menu.style.display = 'block';
            setTimeout(() => {
                document.addEventListener('click', function closeMenu(e) {
                    if (!menu.contains(e.target) && !e.target.closest('.user-profile')) {
                        menu.style.display = 'none';
                        document.removeEventListener('click', closeMenu);
                    }
                });
            }, 0);
        } else {
            menu.style.display = 'none';
        }
    }
}

function logout() {
    // Add logout logic here
    console.log('Logout clicked');
    // Example: window.location.href = '/Account/Logout';
}

// ==================== INITIALIZATION ====================

document.addEventListener('DOMContentLoaded', function () {
    // Refresh stats every 30 seconds if on dashboard
    if (window.location.href.indexOf('Dashboard') > -1) {
        refreshNavbarStats();
        setInterval(refreshNavbarStats, 30000);
    }

    // Update last sync time every minute
    const syncTimeElement = document.getElementById('lastSyncTime');
    if (syncTimeElement) {
        setInterval(function () {
            const now = new Date();
            const timeString = now.getHours().toString().padStart(2, '0') + ':' +
                now.getMinutes().toString().padStart(2, '0');
            syncTimeElement.textContent = timeString;
        }, 60000);
    }
});

// ==================== USER DROPDOWN ====================

function toggleUserMenu() {
    const menu = document.getElementById('userMenu');
    if (!menu) return;

    if (menu.style.display === 'none' || menu.style.display === '') {
        menu.style.display = 'block';
        // Close menu when clicking outside
        setTimeout(() => {
            document.addEventListener('click', function closeMenu(e) {
                if (!menu.contains(e.target) && !e.target.closest('.user-profile')) {
                    menu.style.display = 'none';
                    document.removeEventListener('click', closeMenu);
                }
            });
        }, 0);
    } else {
        menu.style.display = 'none';
    }
}

function logout() {
    // Add logout logic here
    console.log('Logout clicked');
    // Example: window.location.href = '/Account/Logout';
}

// ==================== TOAST NOTIFICATIONS ====================

function showToast(message, type = 'success') {
    const toast = $(`
        <div class="toast-notification ${type}">
            <i class="fas ${type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle'}"></i>
            <span>${message}</span>
        </div>
    `);
    $('#toastContainer').append(toast);
    setTimeout(() => toast.fadeOut(300, () => toast.remove()), 3000);
}

// ==================== NAVBAR STATS ====================

function refreshNavbarStats() {
    $.get('/Trade/GetNavStats', function (data) {
        if (data) {
            $('#totalTrades').text(data.totalTrades || 0);
            $('#winRate').text((data.winRate?.toFixed(1) || 0));
            $('#totalPnL').text('$' + (data.totalPnL?.toFixed(2) || 0));
        }
    }).fail(function () {
        console.log('Failed to fetch stats');
    });
}

// ==================== INITIALIZATION ====================

document.addEventListener('DOMContentLoaded', function () {
    // Refresh stats every 30 seconds if on dashboard
    if (window.location.href.indexOf('Dashboard') > -1) {
        refreshNavbarStats();
        setInterval(refreshNavbarStats, 30000);
    }

    // Update last sync time every minute
    const syncTimeElement = document.getElementById('lastSyncTime');
    if (syncTimeElement) {
        setInterval(function () {
            const now = new Date();
            const timeString = now.getHours().toString().padStart(2, '0') + ':' +
                now.getMinutes().toString().padStart(2, '0');
            syncTimeElement.textContent = timeString;
        }, 60000);
    }

    // Close user dropdown when clicking outside (global handler)
    document.addEventListener('click', function (e) {
        const menu = document.getElementById('userMenu');
        const profile = document.querySelector('.user-profile');
        if (menu && profile) {
            if (!menu.contains(e.target) && !profile.contains(e.target)) {
                menu.style.display = 'none';
            }
        }
    });
});