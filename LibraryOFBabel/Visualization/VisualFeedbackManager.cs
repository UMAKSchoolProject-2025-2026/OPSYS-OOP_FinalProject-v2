using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using SkiaSharp;

namespace LibraryOFBabel.Visualization
{
    /// <summary>
    /// Manages visual feedback effects like ripples, pulses, and animations
    /// </summary>
    public class VisualFeedbackManager
    {
        /// <summary>Collection of currently active ripple effects</summary>
        private readonly List<RippleEffect> activeRipples = new List<RippleEffect>();
        
        /// <summary>Collection of currently active pulse effects</summary>
        private readonly List<PulseEffect> activePulses = new List<PulseEffect>();

        /// <summary>
        /// Adds a ripple effect at the given world coordinates
        /// </summary>
        public void AddRipple(float worldX, float worldY, SKColor color, float maxRadius = 50f)
        {
            activeRipples.Add(new RippleEffect
            {
                WorldX = worldX,
                WorldY = worldY,
                Color = color,
                MaxRadius = maxRadius,
                StartTime = DateTime.Now,
                Duration = TimeSpan.FromMilliseconds(600)
            });
        }

        /// <summary>
        /// Adds a pulse effect at a node with specified repeat count
        /// </summary>
        public void AddPulse(float worldX, float worldY, SKColor color, int pulseCount = 1)
        {
            activePulses.Add(new PulseEffect
            {
                WorldX = worldX,
                WorldY = worldY,
                Color = color,
                StartTime = DateTime.Now,
                PulseCount = pulseCount,
                Duration = TimeSpan.FromMilliseconds(300 * pulseCount)
            });
        }

        /// <summary>
        /// Updates and renders all active effects, removing expired ones
        /// </summary>
        public void RenderEffects(SKCanvas canvas, float sizeScale)
        {
            var now = DateTime.Now;

            // Render ripples
            for (int i = activeRipples.Count - 1; i >= 0; i--)
            {
                var ripple = activeRipples[i];
                var elapsed = now - ripple.StartTime;

                if (elapsed >= ripple.Duration)
                {
                    activeRipples.RemoveAt(i);
                    continue;
                }

                float progress = (float)(elapsed.TotalMilliseconds / ripple.Duration.TotalMilliseconds);
                RenderRipple(canvas, ripple, progress, sizeScale);
            }

            // Render pulses
            for (int i = activePulses.Count - 1; i >= 0; i--)
            {
                var pulse = activePulses[i];
                var elapsed = now - pulse.StartTime;

                if (elapsed >= pulse.Duration)
                {
                    activePulses.RemoveAt(i);
                    continue;
                }

                float progress = (float)(elapsed.TotalMilliseconds / pulse.Duration.TotalMilliseconds);
                RenderPulse(canvas, pulse, progress, sizeScale);
            }
        }

        /// <summary>
        /// Renders a single ripple effect with ease-out animation and double-ring depth
        /// </summary>
        private void RenderRipple(SKCanvas canvas, RippleEffect ripple, float progress, float sizeScale)
        {
            // Ease-out animation
            float easedProgress = 1 - (1 - progress) * (1 - progress);

            float radius = ripple.MaxRadius * easedProgress * sizeScale;
            byte alpha = (byte)(255 * (1 - progress));

            using var paint = new SKPaint
            {
                Style = SKPaintStyle.Stroke,
                Color = ripple.Color.WithAlpha(alpha),
                StrokeWidth = Math.Max(1f, 2f * sizeScale),
                IsAntialias = true
            };

            canvas.DrawCircle(ripple.WorldX, ripple.WorldY, radius, paint);

            // Draw a second, smaller ripple for depth
            float innerRadius = radius * 0.7f;
            byte innerAlpha = (byte)(alpha * 0.6f);
            paint.Color = ripple.Color.WithAlpha(innerAlpha);
            canvas.DrawCircle(ripple.WorldX, ripple.WorldY, innerRadius, paint);
        }

        /// <summary>
        /// Renders a single pulse effect with ease-in-out animation and scaling
        /// </summary>
        private void RenderPulse(SKCanvas canvas, PulseEffect pulse, float progress, float sizeScale)
        {
            // Multiple pulses
            int currentPulse = (int)(progress * pulse.PulseCount);
            float pulseProgress = (progress * pulse.PulseCount) % 1.0f;

            // Ease-in-out
            float easedProgress = pulseProgress < 0.5f
                ? 2 * pulseProgress * pulseProgress
                : 1 - (float)Math.Pow(-2 * pulseProgress + 2, 2) / 2;

            float baseRadius = 15f * sizeScale;
            float radius = baseRadius * (1 + easedProgress * 0.5f);
            byte alpha = (byte)(200 * (1 - easedProgress));

            using var paint = new SKPaint
            {
                Style = SKPaintStyle.Fill,
                Color = pulse.Color.WithAlpha(alpha),
                IsAntialias = true
            };

            canvas.DrawCircle(pulse.WorldX, pulse.WorldY, radius, paint);
        }

        /// <summary>
        /// Clears all active effects immediately
        /// </summary>
        public void Clear()
        {
            activeRipples.Clear();
            activePulses.Clear();
        }

        /// <summary>
        /// Represents an expanding ripple effect with fade-out animation
        /// </summary>
        private class RippleEffect
        {
            /// <summary>X coordinate in world space</summary>
            public float WorldX { get; set; }
            
            /// <summary>Y coordinate in world space</summary>
            public float WorldY { get; set; }
            
            /// <summary>Color of the ripple</summary>
            public SKColor Color { get; set; }
            
            /// <summary>Maximum radius the ripple will expand to</summary>
            public float MaxRadius { get; set; }
            
            /// <summary>Time when the ripple started</summary>
            public DateTime StartTime { get; set; }
            
            /// <summary>Total duration of the ripple animation</summary>
            public TimeSpan Duration { get; set; }
        }

        /// <summary>
        /// Represents a pulsing effect that can repeat multiple times
        /// </summary>
        private class PulseEffect
        {
            /// <summary>X coordinate in world space</summary>
            public float WorldX { get; set; }
            
            /// <summary>Y coordinate in world space</summary>
            public float WorldY { get; set; }
            
            /// <summary>Color of the pulse</summary>
            public SKColor Color { get; set; }
            
            /// <summary>Time when the pulse started</summary>
            public DateTime StartTime { get; set; }
            
            /// <summary>Total duration for all pulses</summary>
            public TimeSpan Duration { get; set; }
            
            /// <summary>Number of times the pulse will repeat</summary>
            public int PulseCount { get; set; }
        }
    }
}
