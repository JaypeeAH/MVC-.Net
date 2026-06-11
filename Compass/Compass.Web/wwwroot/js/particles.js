// Particle Drift Animation
function initParticles() {
    const particleContainer = document.getElementById('particleContainer');
    if (!particleContainer) {
        console.log('Particle container not found, skipping particle animation');
        return;
    }

    const particleCount = 25;
    
    function createParticle() {
        const particle = document.createElement('div');
        particle.className = 'particle';
        
        // Random horizontal position
        particle.style.left = Math.random() * 100 + '%';
        
        // Random animation duration between 15-40 seconds
        const duration = 15 + Math.random() * 25;
        particle.style.setProperty('--duration', duration + 's');
        
        // Random delay
        const delay = Math.random() * 10;
        particle.style.setProperty('--delay', delay + 's');
        
        // Random horizontal drift
        const driftX = (Math.random() - 0.5) * 100;
        particle.style.setProperty('--drift-x', driftX + 'px');
        
        particleContainer.appendChild(particle);
        
        // Remove and recreate particle after animation completes
        setTimeout(() => {
            particle.remove();
            createParticle();
        }, (duration + delay) * 1000);
    }
    
    // Create initial particles
    for (let i = 0; i < particleCount; i++) {
        setTimeout(() => createParticle(), i * 200);
    }
}

// Auto-initialize on load
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initParticles);
} else {
    initParticles();
}

// Cursor Proximity Effect
(function() {
    let mouseX = 0;
    let mouseY = 0;
    
    document.addEventListener('mousemove', (e) => {
        mouseX = e.clientX;
        mouseY = e.clientY;
    });
    
    function applyProximityEffect() {
        const cards = document.querySelectorAll('.card, .task-card');
        
        cards.forEach(card => {
            const rect = card.getBoundingClientRect();
            const cardCenterX = rect.left + rect.width / 2;
            const cardCenterY = rect.top + rect.height / 2;
            
            const distance = Math.sqrt(
                Math.pow(mouseX - cardCenterX, 2) + 
                Math.pow(mouseY - cardCenterY, 2)
            );
            
            const proximityThreshold = 200;
            
            if (distance < proximityThreshold) {
                const scale = 1 + (1 - distance / proximityThreshold) * 0.02;
                card.style.transform = `scale(${scale})`;
                card.style.zIndex = '2';
            } else {
                card.style.transform = 'scale(1)';
                card.style.zIndex = '1';
            }
        });
        
        requestAnimationFrame(applyProximityEffect);
    }
    
    // Start proximity effect
    requestAnimationFrame(applyProximityEffect);
})();

// Active Navigation Highlight
(function() {
    const currentPath = window.location.pathname;
    const menuLinks = document.querySelectorAll('.menu-link');
    
    menuLinks.forEach(link => {
        const linkPath = new URL(link.href).pathname;
        const menuItem = link.closest('.menu-item');
        
        if (currentPath === linkPath || (linkPath !== '/' && currentPath.startsWith(linkPath))) {
            menuItem.classList.add('active');
        } else {
            menuItem.classList.remove('active');
        }
    });
})();
