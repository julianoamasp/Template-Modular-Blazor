window.startDragPx = function (dotnetHelper, elementId, startX, startY) {
    var element = document.querySelector('[data-window-id="' + elementId + '"]');
    if (!element) {
        var windows = document.querySelectorAll('.absolute.bg-gray-800');
        element = windows[windows.length - 1];
    }
    
    if (!element) return;
    
    var initialLeft = element.offsetLeft;
    var initialTop = element.offsetTop;

    function onMouseMove(e) {
        var dx = e.clientX - startX;
        var dy = e.clientY - startY;
        
        var newX = initialLeft + dx;
        var newY = initialTop + dy;
        
        dotnetHelper.invokeMethodAsync('OnDragMove', elementId, newX, newY);
    }

    function onMouseUp() {
        document.removeEventListener('pointermove', onMouseMove);
        document.removeEventListener('pointerup', onMouseUp);
    }

    document.addEventListener('pointermove', onMouseMove);
    document.addEventListener('pointerup', onMouseUp);
};

window.startResizePx = function (dotnetHelper, elementId, startX, startY) {
    var element = document.querySelector('[data-window-id="' + elementId + '"]');
    if (!element) {
        var windows = document.querySelectorAll('.absolute.bg-gray-800');
        element = windows[windows.length - 1];
    }
    
    if (!element) return;
    
    var initialWidth = element.offsetWidth;
    var initialHeight = element.offsetHeight;

    function onMouseMove(e) {
        var dx = e.clientX - startX;
        var dy = e.clientY - startY;
        
        var newWidth = initialWidth + dx;
        var newHeight = initialHeight + dy;
        
        dotnetHelper.invokeMethodAsync('OnResizeMove', elementId, newWidth, newHeight);
    }

    function onMouseUp() {
        document.removeEventListener('pointermove', onMouseMove);
        document.removeEventListener('pointerup', onMouseUp);
    }

    document.addEventListener('pointermove', onMouseMove);
    document.addEventListener('pointerup', onMouseUp);
};

window.getDesktopSize = function () {
    var desktop = document.getElementById('desktop-area');
    if (!desktop) return { width: 1024, height: 768 };
    return { width: desktop.clientWidth, height: desktop.clientHeight };
};

window.setUserSession = function (userId, login) {
    sessionStorage.setItem('userId', userId);
    sessionStorage.setItem('userLogin', login);
};

window.getUserSession = function () {
    var userId = sessionStorage.getItem('userId');
    var login = sessionStorage.getItem('userLogin');
    if (userId && login) {
        return JSON.stringify({ userId: parseInt(userId), login: login });
    }
    return null;
};

window.clearUserSession = function () {
    sessionStorage.removeItem('userId');
    sessionStorage.removeItem('userLogin');
};

window.getUserAgent = function () {
    return navigator.userAgent;
};

window.toggleFullscreen = function () {
    if (!document.fullscreenElement) {
        document.documentElement.requestFullscreen();
    } else {
        document.exitFullscreen();
    }
};

window.playAlertSound = function () {
    try {
        var ctx = new (window.AudioContext || window.webkitAudioContext)();
        var osc = ctx.createOscillator();
        var gain = ctx.createGain();
        osc.type = 'sine';
        osc.frequency.value = 880;
        gain.gain.setValueAtTime(0.3, ctx.currentTime);
        gain.gain.exponentialRampToValueAtTime(0.01, ctx.currentTime + 0.4);
        osc.connect(gain);
        gain.connect(ctx.destination);
        osc.start(ctx.currentTime);
        osc.stop(ctx.currentTime + 0.4);
    } catch(e) {}
};

window.applyTheme = function (theme) {
    var existing = document.getElementById('theme-css');
    if (existing) existing.remove();
    
    document.documentElement.className = '';
    document.documentElement.classList.add('theme-' + theme);
    
    if (theme !== 'default-dark') {
        var link = document.createElement('link');
        link.id = 'theme-css';
        link.rel = 'stylesheet';
        link.href = 'css/tema-' + theme + '.css';
        document.head.appendChild(link);
    }
};