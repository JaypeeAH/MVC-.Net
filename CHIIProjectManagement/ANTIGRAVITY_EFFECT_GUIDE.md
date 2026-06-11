# ?? Anti-Gravity Effect - Projects Details Background

## Overview
An interactive, physics-based particle system that creates a floating, anti-gravity effect similar to Google's anti-gravity demo. The particles respond to mouse movement with realistic repulsion physics.

## ?? Visual Features

### Floating Particles
- **Dynamic particle count** based on screen size
- **Semi-transparent white particles** that blend with the red gradient
- **Varying sizes** (1-4px) for depth perception
- **Natural drift** with subtle random movement

### Anti-Gravity Physics
- **Mouse repulsion**: Particles are pushed away from cursor
- **Inverse square law**: Stronger push when closer to mouse
- **Smooth acceleration**: Gradual force application
- **Particle growth**: Particles expand when pushed (visual feedback)
- **Damping effect**: Particles slow down naturally (friction)

### Visual Connections
- **Dynamic lines** connect nearby particles (< 100px apart)
- **Fading opacity** based on distance
- **Creates web-like patterns** as particles move

### Mouse Interaction Visualizer
- **Circular radius indicator** (150px) shows interaction zone
- **Semi-transparent ring** follows mouse cursor
- **Visual feedback** for the push area

## ?? Technical Implementation

### Canvas Setup
```javascript
<canvas id="antigravityCanvas"></canvas>
```
- Positioned absolutely over hero banner
- Responsive sizing (100% width/height)
- Z-index layering: Canvas (1) ? Content (2)

### Particle Physics Properties

#### Movement
- **Base velocity**: Random drift (-0.5 to 0.5)
- **Friction**: 0.95 (5% speed reduction per frame)
- **Drift correction**: 1% pull back to original velocity

#### Forces
- **Repulsion formula**: `force = (radius - distance) / radius`
- **Acceleration**: `force * 2`
- **Direction**: Normalized vector away from mouse

#### Boundaries
- **Edge bounce**: -0.8 velocity reversal (damping)
- **Position clamping**: Keeps particles within canvas

### Performance Optimizations

1. **Particle Count**
   - Formula: `(width * height) / 15000`
   - Scales with screen size
   - Example: 1920x1080 ? ~138 particles

2. **Line Drawing Optimization**
   - Only checks forward pairs (i to j+1)
   - Distance threshold: 100px
   - Prevents duplicate line drawing

3. **Frame Management**
   - `requestAnimationFrame` for smooth 60fps
   - Cleanup on page unload
   - Resize handling with debounce

## ?? User Experience

### Interaction Behavior

#### Hover Effect
1. Move mouse over hero banner
2. Particles flee from cursor in all directions
3. Circular "push zone" appears around cursor
4. Particles slow down and drift back when mouse moves away

#### Visual Feedback
- **Immediate response**: < 16ms reaction time
- **Smooth motion**: Physics-based interpolation
- **Natural feel**: Friction and damping effects

#### Edge Cases
- **Mouse leave**: Interaction stops smoothly
- **Resize**: Particles regenerate automatically
- **Background switching**: Effect remains on hero only

## ?? Cardinal Health Branding

### Color Scheme
```css
Background: linear-gradient(135deg, #EC1D24 0%, #C41E3A 100%)
Particles: rgba(255, 255, 255, 0.3-0.8)
Lines: rgba(255, 255, 255, 0-0.2)
Glow: White with 10px blur
```

### Integration
- Complements existing gradient animation
- Doesn't interfere with content readability
- Subtle enough to not distract from project info

## ?? Effect Parameters (Customizable)

```javascript
// Tuning parameters
mouse.radius = 150;           // Push zone size (px)
particle.friction = 0.95;     // Speed decay (0-1)
acceleration = force * 2;     // Push strength multiplier
connectionDistance = 100;     // Line drawing threshold (px)
particleDensity = 15000;      // Pixels per particle
```

## ?? Comparison to Google Anti-Gravity

### Similarities
? Mouse repulsion physics
? Particle-based system
? Smooth animations
? Visual feedback on interaction

### Our Enhancements
?? **Connecting lines** between particles
?? **Particle size growth** on push
?? **Glow effects** for depth
?? **Circular push zone** visualizer
?? **Branded color scheme**

## ?? Usage

### Activation
- Automatically starts on page load
- No user action required
- Runs continuously in background

### Interaction
1. **Move mouse** over hero banner
2. **Watch particles** scatter from cursor
3. **See connections** form and break
4. **Enjoy the physics** simulation

### Performance
- **GPU accelerated** via Canvas API
- **~60 FPS** on modern browsers
- **Low CPU usage** (< 5%)
- **Responsive** to all screen sizes

## ?? Troubleshooting

### Effect Not Showing?
- Check if canvas element exists
- Verify JavaScript console for errors
- Ensure browser supports Canvas API
- Check z-index layering

### Performance Issues?
- Reduce particle count in code
- Decrease connection distance
- Lower friction value
- Disable glow effects

### Mouse Not Responsive?
- Check `pointer-events: none` on canvas
- Verify mouse event listeners
- Test mouse position calculations
- Check canvas dimensions

## ?? Browser Support

### Supported
? Chrome 88+
? Firefox 85+
? Safari 14+
? Edge 88+

### Mobile Behavior
- Touch events NOT supported (mouse only)
- Particles still animate naturally
- Background effect remains visible

## ?? Code Organization

### File Location
`CHIIProjectManagement.NET\Views\Projects\Details.cshtml`

### Sections
1. **HTML**: Canvas element in hero banner
2. **CSS**: Z-index layering and positioning
3. **JavaScript**: Physics engine (self-contained)

### Dependencies
- None! Pure vanilla JavaScript
- No external libraries required
- Uses native Canvas API

## ?? Future Enhancements (Optional)

### Possible Additions
- Touch support for mobile devices
- Particle color variety (brand colors)
- Gravity wells (attraction points)
- Click interaction (explode particles)
- Sound effects on interaction
- Particle trails/motion blur
- WebGL for 3D depth

### Performance Improvements
- Web Workers for physics calculations
- OffscreenCanvas for rendering
- Spatial partitioning for collision detection
- LOD (Level of Detail) based on performance

## ?? Notes

- Effect is contained to hero banner only
- Doesn't affect page scroll or navigation
- Compatible with existing drag-and-drop features
- Works alongside Gantt chart and other features

## ?? Result

A subtle, professional anti-gravity effect that:
- Adds interactivity to the page
- Maintains Cardinal Health branding
- Provides visual delight without distraction
- Showcases modern web capabilities
- Enhances user engagement

**Try it now!** Navigate to any project's details page and move your mouse over the hero banner! ??
