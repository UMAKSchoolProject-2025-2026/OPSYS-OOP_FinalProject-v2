using System;
using SkiaSharp;

namespace LibraryOFBabel.Visualization
{
    /// <summary>
    /// Configuration container for radial visualization parameters.
    /// Manages layout geometry, colors, scaling behavior, and derived values for the disk scheduling visualization.
    /// Changing any public parameter automatically triggers recalculation of derived helper values.
    /// </summary>
    public sealed class RadialConfig
    {
        #region Backing Fields
        
        /// <summary>
        /// Backing field for the number of nodes around the ring.
        /// </summary>
        private int nodeCount = 200;
        
        /// <summary>
        /// Backing field for the global viewport scale applied when rendering.
        /// </summary>
        private float viewportScale = 1.0f;
        
        /// <summary>
        /// Backing field for the walkway's inner radius in world units.
        /// </summary>
        private float walkwayInnerRadius = 100f;
        
        /// <summary>
        /// Backing field for the walkway's thickness in world units.
        /// </summary>
        private float walkwayThickness = 10f;
        
        /// <summary>
        /// Backing field for the radial gap from walkway to nodes.
        /// </summary>
        private float nodeDistanceFromWalkway = -2.5f;
        
        /// <summary>
        /// Backing field for node size (will be overwritten by autoscaling when enabled).
        /// </summary>
        private float nodeSize = 6f;
        
        /// <summary>
        /// Backing field for pointer/head size in world units.
        /// </summary>
        private float pointerSize = 3f;
        
        /// <summary>
        /// Backing field for wall thickness between nodes.
        /// </summary>
        private float wallThickness = 15f;

        #endregion

        #region Autoscaling Controls
        
        /// <summary>
        /// Gets or sets whether node size should be automatically scaled based on available space.
        /// When true, NodeSize is computed to fit nodes around the ring without overlap.
        /// </summary>
        public bool AutoScaleNodeSize { get; set; } = true;
        
        /// <summary>
        /// Minimum allowed node size when autoscaling is enabled (world units).
        /// </summary>
        public float MinNodeSize { get; set; } = 2f;
        
        /// <summary>
        /// Maximum allowed node size when autoscaling is enabled (world units).
        /// </summary>
        public float MaxNodeSize { get; set; } = 40f;

        #endregion

        #region Viewport Fitting Controls
        
        /// <summary>
        /// Gets or sets whether the renderer should automatically compute a scale to fit the scene to the viewport.
        /// When enabled, the renderer adjusts ViewportScale per-frame to fill the control.
        /// </summary>
        public bool AutoFitToViewport { get; set; } = true;
        
        /// <summary>
        /// Padding in device pixels applied when auto-fitting to viewport.
        /// Creates a margin around the scene to prevent clipping at edges.
        /// </summary>
        public float FitPaddingPixels { get; set; } = 20f;

        #endregion

        #region Node Border Configuration
        
        /// <summary>
        /// Factor applied to WallThickness to derive node border stroke width (world units).
        /// Border width = Max(NodeBorderMinWidth, WallThickness * NodeBorderWidthFactor).
        /// </summary>
        public float NodeBorderWidthFactor { get; set; } = 0.15f;
        
        /// <summary>
        /// Minimum world-space border width to ensure borders remain visible.
        /// </summary>
        public float NodeBorderMinWidth { get; set; } = 0.5f;

        #endregion

        #region Label Configuration
        
        /// <summary>
        /// Fraction of node diameter reserved as padding for label (0 to 0.5). Smaller values allow larger text.
        /// Accepts fractional (0..1) or percentage (1..100) values for backwards compatibility.
        /// </summary>
        public float NodeLabelPaddingFactor { get; set; } = 0.30f;

        /// <summary>
        /// Gets or sets whether node labels should be displayed.
        /// </summary>
        public bool ShowNodeLabels { get; set; } = true;

        /// <summary>
        /// Global multiplier applied to computed text size (world units).
        /// Use to scale labels up or down uniformly.
        /// </summary>
        public float NodeLabelScale { get; set; } = 1.0f;

        /// <summary>
        /// Inset factor applied to hex apothem to compute radial label offset (0 to 1).
        /// Controls how far labels are positioned from the node center.
        /// </summary>
        public float NodeLabelInsetFactor { get; set; } = 0f;

        /// <summary>
        /// Scale factor applied to single-digit labels for visual balance (0 to 1).
        /// Single-digit numbers can appear too large; this factor shrinks them.
        /// </summary>
        public float SingleDigitScaleFactor { get; set; } = 0.5f;

        /// <summary>
        /// Extra rotation applied to node labels in degrees.
        /// Positive values rotate further clockwise after the inward rotation is applied.
        /// </summary>
        public float NodeLabelRotationDegrees { get; set; } = 0f;

        #endregion

        #region Color Configuration
        
        /// <summary>
        /// Dark gold color used for walls and node borders (SKColor includes alpha).
        /// Default is DarkGoldenrod (#B8860B).
        /// </summary>
        public SKColor WallAndBorderColor { get; set; } = new SKColor(184, 134, 11);
        
        /// <summary>
        /// Light gold color used for hexagon fill and walkway (SKColor includes alpha).
        /// Default is Gold (#FFD700).
        /// </summary>
        public SKColor WalkwayAndNodeFillColor { get; set; } = new SKColor(255, 215, 0);

        #endregion

        #region Wall Glow Configuration
        
        /// <summary>
        /// Gets or sets whether wall glow effect is enabled.
        /// </summary>
        public bool WallGlowEnabled { get; set; } = true;
        
        /// <summary>
        /// Glow width in world units (how "thick" the glow appears).
        /// This is multiplied by the effective viewport scale for the blur sigma.
        /// </summary>
        public float WallGlowWidth { get; set; } = 3f;
        
        /// <summary>
        /// Glow color with alpha controlling intensity.
        /// Default is Gold with 120 alpha for semi-transparency.
        /// </summary>
        public SKColor WallGlowColor { get; set; } = new SKColor(255, 215, 0, 120);

        #endregion

        #region Density Scaling Configuration
        
        /// <summary>
        /// Reference node count for density scaling calculations.
        /// Visual sizes are scaled relative to this reference value.
        /// </summary>
        public int DensityReferenceNodeCount { get; set; } = 200;
        
        /// <summary>
        /// Exponent applied in density scaling formula (0.5 gives sqrt behavior).
        /// Controls how aggressively visuals shrink as node count increases.
        /// </summary>
        public float DensityScaleExponent { get; set; } = 0.5f;
        
        /// <summary>
        /// Minimum density scale factor (prevents visuals from becoming too small).
        /// </summary>
        public float DensityMinScale { get; set; } = 0.25f;
        
        /// <summary>
        /// Maximum density scale factor (prevents visuals from becoming too large).
        /// </summary>
        public float DensityMaxScale { get; set; } = 1.0f;

        #endregion

        #region Radius Scaling Configuration
        
        /// <summary>
        /// Reference node count for radius/layout scaling calculations.
        /// Ring radii are scaled relative to this reference value (separate from visual density).
        /// </summary>
        public int RadiusReferenceNodeCount { get; set; } = 200;
        
        /// <summary>
        /// Exponent applied in radius scaling formula (0.5 gives sqrt behavior).
        /// Controls how much the ring compresses inward as node count increases.
        /// </summary>
        public float RadiusScaleExponent { get; set; } = 0.5f;
        
        /// <summary>
        /// Minimum radius scale factor to prevent the ring from collapsing too much.
        /// </summary>
        public float RadiusMinScale { get; set; } = 0.4f;
        
        /// <summary>
        /// Maximum radius scale factor to prevent the ring from expanding too much.
        /// </summary>
        public float RadiusMaxScale { get; set; } = 1.0f;

        #endregion

        #region NodeSize-Derived Effective Sizes
        
        /// <summary>
        /// Factor to compute effective wall thickness from NodeSize (wall thickness = NodeSize * factor).
        /// </summary>
        public float WallThicknessNodeFactor { get; set; } = 2.5f;
        
        /// <summary>
        /// Factor to compute effective walkway thickness from NodeSize (walkway thickness = NodeSize * factor).
        /// </summary>
        public float WalkwayThicknessNodeFactor { get; set; } = 1.5f;
        
        /// <summary>
        /// Factor to compute effective pointer size from NodeSize (kept for compatibility).
        /// </summary>
        public float PointerSizeNodeFactor { get; set; } = 1.0f;

        /// <summary>
        /// Minimum effective wall thickness in world units to avoid disappearing geometry.
        /// </summary>
        public float MinEffectiveWallThickness { get; set; } = 0.5f;
        
        /// <summary>
        /// Minimum effective walkway thickness in world units to avoid disappearing geometry.
        /// </summary>
        public float MinEffectiveWalkwayThickness { get; set; } = 0.5f;
        
        /// <summary>
        /// Minimum effective pointer size in world units to avoid disappearing geometry.
        /// </summary>
        public float MinEffectivePointerSize { get; set; } = 0.5f;

        /// <summary>
        /// Gets the effective wall thickness (world units) derived from NodeSize and factor.
        /// This is the authoritative wall thickness used by the renderer before applying size scale.
        /// </summary>
        public float EffectiveWallThickness => MathF.Max(MinEffectiveWallThickness, WallThicknessNodeFactor * NodeSize);

        /// <summary>
        /// Gets the effective walkway thickness (world units) derived from NodeSize and factor.
        /// </summary>
        public float EffectiveWalkwayThickness => MathF.Max(MinEffectiveWalkwayThickness, WalkwayThicknessNodeFactor * NodeSize);

        /// <summary>
        /// Gets the effective pointer/librarian/head size (world units).
        /// When PointerSizeAuto is true, returns approximately 50% of the effective walkway thickness (modified by PointerSizeNodeFactor).
        /// Setting explicit PointerSize disables automatic sizing.
        /// </summary>
        public float EffectivePointerSize => MathF.Max(MinEffectivePointerSize, EffectiveWalkwayThickness * 0.5f * PointerSizeNodeFactor);

        #endregion

        #region Pointer Configuration
        
        /// <summary>
        /// Gets or sets whether pointer size is automatically derived from walkway thickness.
        /// When true (default), PointerSize is computed automatically. When false, uses explicitly set value.
        /// </summary>
        public bool PointerSizeAuto { get; set; } = true;

        /// <summary>
        /// Fraction (0 to 1) of walkway thickness where the pointer should be centered.
        /// 0 = inner edge, 1 = outer edge. Default 0.5 centers the pointer in the walkway.
        /// Use this to fine-tune pointer placement without changing layout.
        /// </summary>
        public float PointerAnchorFactor { get; set; } = 0.5f;
        
        /// <summary>
        /// Small additional fractional offset applied to PointerAnchorFactor.
        /// Interpreted as fraction of walkway thickness. Positive moves pointer outward toward outer edge.
        /// Final anchor is clamped to [0,1].
        /// </summary>
        public float PointerAnchorOffsetFraction { get; set; } = 0f;

        /// <summary>
        /// Gets or sets the size of pointer/head visuals in world units.
        /// When PointerSizeAuto is true, returns a value derived from effective walkway thickness (50% by default).
        /// Setting this property disables PointerSizeAuto and uses the explicit size.
        /// </summary>
        public float PointerSize
        {
            get => PointerSizeAuto ? EffectivePointerSize : pointerSize;
            set
            {
                if (Math.Abs(value - pointerSize) < float.Epsilon) return;
                pointerSize = Math.Max(0f, value);
                PointerSizeAuto = false; // Explicit set disables automatic derivation
                Recalculate();
            }
        }

        /// <summary>
        /// Gets the anchor radius for the pointer, computed from walkway inner radius plus a fractional inset.
        /// The combined factor (PointerAnchorFactor + PointerAnchorOffsetFraction) is clamped to [0,1]
        /// so the anchor always stays inside the walkway band.
        /// </summary>
        public float PointerAnchorRadius
        {
            get
            {
                /// <summary>
                /// Combined anchor factor clamped to valid range.
                /// </summary>
                float f = Math.Clamp(PointerAnchorFactor + PointerAnchorOffsetFraction, 0f, 1f);
                
                // Use WalkwayThickness (geometry) rather than EffectiveWalkwayThickness (visual stroke)
                // so the anchor follows the actual walkway center regardless of stroke scaling.
                return WalkwayInnerRadius + (WalkwayThickness * f);
            }
        }

        #endregion

        #region Cached Derived Values
        
        /// <summary>
        /// Cached outer radius of the walkway (inner + thickness).
        /// </summary>
        private float walkwayOuterRadius;
        
        /// <summary>
        /// Cached radius at which node centers are placed.
        /// </summary>
        private float nodeRingRadius;
        
        /// <summary>
        /// Cached total radius required for the entire layout.
        /// </summary>
        private float totalRadius;

        #endregion

        #region Scaling Methods

        /// <summary>
        /// Computes a multiplicative scale (0 to 1+) to shrink visuals as NodeCount increases.
        /// Used in the renderer to scale node sizes, stroke widths, pointer, glow, text, etc.
        /// Formula: scale = (ReferenceNodeCount / NodeCount)^Exponent, clamped to [Min, Max].
        /// </summary>
        /// <returns>Density scale factor to apply to visual elements.</returns>
        public float GetDensityScale()
        {
            /// <summary>
            /// Safe node count to protect against divide-by-zero.
            /// </summary>
            int nc = Math.Max(1, NodeCount);
            
            /// <summary>
            /// Safe reference node count.
            /// </summary>
            float refN = Math.Max(1f, DensityReferenceNodeCount);
            
            /// <summary>
            /// Raw scale computed from power formula.
            /// </summary>
            float raw = MathF.Pow(refN / (float)nc, DensityScaleExponent);
            
            return Math.Clamp(raw, DensityMinScale, DensityMaxScale);
        }

        /// <summary>
        /// Computes a multiplicative scale applied to radii/positions as NodeCount increases.
        /// Separate from GetDensityScale which controls visual sizes. This affects layout geometry.
        /// Formula: scale = (ReferenceNodeCount / NodeCount)^Exponent, clamped to [Min, Max].
        /// </summary>
        /// <returns>Radius scale factor to apply to layout positions.</returns>
        public float GetRadiusScale()
        {
            int nc = Math.Max(1, NodeCount);
            float refN = Math.Max(1f, RadiusReferenceNodeCount);
            float raw = MathF.Pow(refN / (float)nc, RadiusScaleExponent);
            return Math.Clamp(raw, RadiusMinScale, RadiusMaxScale);
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of RadialConfig with default values.
        /// Automatically calculates derived values.
        /// </summary>
        public RadialConfig()
        {
            Recalculate();
        }

        #endregion

        #region Public Properties with Setters

        /// <summary>
        /// Gets or sets the number of nodes around the ring.
        /// Triggers recalculation when changed.
        /// </summary>
        public int NodeCount
        {
            get => nodeCount;
            set
            {
                if (value == nodeCount) return;
                nodeCount = Math.Max(1, value);
                Recalculate();
            }
        }

        /// <summary>
        /// Gets or sets the global viewport scale applied to all world distances when rendering.
        /// When AutoFitToViewport is enabled, the renderer may override this per-frame to best-fit the canvas.
        /// </summary>
        public float ViewportScale
        {
            get => viewportScale;
            set
            {
                if (Math.Abs(value - viewportScale) < float.Epsilon) return;
                viewportScale = Math.Max(0f, value);
                Recalculate();
            }
        }

        /// <summary>
        /// Gets or sets the inner radius of the walkway (distance from center to inner edge) in world units.
        /// Triggers recalculation when changed.
        /// </summary>
        public float WalkwayInnerRadius
        {
            get => walkwayInnerRadius;
            set
            {
                if (Math.Abs(value - walkwayInnerRadius) < float.Epsilon) return;
                walkwayInnerRadius = Math.Max(0f, value);
                Recalculate();
            }
        }

        /// <summary>
        /// Gets or sets the thickness of the walkway ring in world units.
        /// Triggers recalculation when changed.
        /// </summary>
        public float WalkwayThickness
        {
            get => walkwayThickness;
            set
            {
                if (Math.Abs(value - walkwayThickness) < float.Epsilon) return;
                walkwayThickness = Math.Max(0f, value);
                Recalculate();
            }
        }

        /// <summary>
        /// Gets or sets the radial gap from the walkway outer edge to the center of nodes.
        /// Triggers recalculation when changed.
        /// </summary>
        public float NodeDistanceFromWalkway
        {
            get => nodeDistanceFromWalkway;
            set
            {
                if (Math.Abs(value - nodeDistanceFromWalkway) < float.Epsilon) return;
                nodeDistanceFromWalkway = Math.Max(0f, value);
                Recalculate();
            }
        }

        /// <summary>
        /// Gets or sets the visual node radius (from center to vertex) in world units.
        /// When AutoScaleNodeSize is enabled, this value is computed automatically.
        /// Setting this property manually disables autoscaling to respect explicit intent.
        /// </summary>
        public float NodeSize
        {
            get => nodeSize;
            set
            {
                if (Math.Abs(value - nodeSize) < float.Epsilon) return;
                nodeSize = Math.Max(0f, value);
                AutoScaleNodeSize = false; // Disable autoscaling when user sets explicit value
                Recalculate();
            }
        }

        /// <summary>
        /// Gets or sets the thickness of the wall drawn between nodes in world units.
        /// Triggers recalculation when changed.
        /// </summary>
        public float WallThickness
        {
            get => wallThickness;
            set
            {
                if (Math.Abs(value - wallThickness) < float.Epsilon) return;
                wallThickness = Math.Max(0f, value);
                Recalculate();
            }
        }

        #endregion

        #region Derived Helper Properties

        /// <summary>
        /// Gets the outer radius of the walkway (inner + thickness).
        /// Updated automatically when inputs change.
        /// </summary>
        public float WalkwayOuterRadius => walkwayOuterRadius;

        /// <summary>
        /// Gets the radius at which node centers are placed (walkway outer + offset + node size).
        /// Updated automatically when inputs change.
        /// </summary>
        public float NodeRingRadius => nodeRingRadius;

        /// <summary>
        /// Gets the total radius required for the layout including walls and pointer.
        /// Updated automatically when inputs change.
        /// </summary>
        public float TotalRadius => totalRadius;

        #endregion

        #region Recalculation Logic

        /// <summary>
        /// Forces recalculation of all derived values.
        /// Called automatically when any input parameter changes.
        /// When AutoScaleNodeSize is true, iteratively computes NodeSize to fit nodes around the ring.
        /// Uses convergence algorithm to avoid circular dependencies between NodeSize and NodeRingRadius.
        /// </summary>
        public void Recalculate()
        {
            // Compute basic derived values
            walkwayOuterRadius = WalkwayInnerRadius + WalkwayThickness;
            if (walkwayOuterRadius < 0f) walkwayOuterRadius = 0f;

            /// <summary>
            /// Node border stroke width (centered on hexagon edges), computed for consistent geometry.
            /// </summary>
            float nodeBorderWidth = Math.Max(NodeBorderMinWidth, WallThickness * NodeBorderWidthFactor);
            
            /// <summary>
            /// Half of the border width for positioning calculations.
            /// </summary>
            float borderHalf = nodeBorderWidth * 0.5f;
            
            /// <summary>
            /// Apothem factor for regular hexagon (cos(30°) = sqrt(3)/2).
            /// </summary>
            const float hexApothemFactor = 0.8660254037844386f;

            // AutoScale NodeSize using iterative convergence to avoid circular dependency
            if (AutoScaleNodeSize)
            {
                /// <summary>
                /// Current size estimate for convergence iteration.
                /// </summary>
                float size = MathF.Min(MaxNodeSize, MathF.Max(MinNodeSize, nodeSize));
                
                /// <summary>
                /// Maximum iterations for convergence.
                /// </summary>
                const int maxIter = 20;
                
                /// <summary>
                /// Convergence epsilon threshold.
                /// </summary>
                const float eps = 0.01f;

                for (int i = 0; i < maxIter; i++)
                {
                    // Compute apothem for current size guess
                    float ap = size * hexApothemFactor;

                    // Compute ring radius based on current size guess
                    float r = walkwayOuterRadius + NodeDistanceFromWalkway + (ap - borderHalf);
                    if (r < 0f) r = 0f;

                    // Available arc length per node
                    float arc = 2f * MathF.PI * r / Math.Max(1, nodeCount);

                    // Maximum fitting node radius from arc length (with 0.9 padding to avoid touching)
                    float maxFittingRadius = (arc * 0.5f) * 0.9f;

                    // Desired size: use as much space as possible but respect min/max bounds
                    float desiredSize = MathF.Min(MaxNodeSize, MathF.Max(MinNodeSize, maxFittingRadius));

                    // Check for convergence
                    if (Math.Abs(desiredSize - size) < eps)
                    {
                        size = desiredSize;
                        break;
                    }

                    size = desiredSize;
                }

                // Update backing field directly to avoid triggering setter that disables autoscale
                nodeSize = size;
            }

            // Compute final node ring radius and total radius
            
            /// <summary>
            /// Apothem (distance from center to flat side) for the final node size.
            /// </summary>
            float apothem = nodeSize * hexApothemFactor;

            // Place node centers so hexagon fill + inner border edge touches walkway outer
            nodeRingRadius = walkwayOuterRadius + NodeDistanceFromWalkway + (apothem - borderHalf);
            if (nodeRingRadius < 0f) nodeRingRadius = 0f;

            /// <summary>
            /// Outer edge of the wall ring.
            /// </summary>
            float wallOuter = walkwayOuterRadius + WallThickness;
            
            /// <summary>
            /// Outer edge of the node ring (node centers + node size).
            /// </summary>
            float nodesOuter = nodeRingRadius + nodeSize;

            /// <summary>
            /// Pointer anchor position (center of walkway band).
            /// </summary>
            float pointerAnchor = WalkwayInnerRadius + (EffectiveWalkwayThickness * 0.5f);
            
            /// <summary>
            /// Outer edge of the pointer (anchor + half pointer size).
            /// </summary>
            float pointerOuter = pointerAnchor + PointerSize * 0.5f;

            // Total radius is the maximum extent of all elements
            totalRadius = MathF.Max(wallOuter, MathF.Max(nodesOuter, pointerOuter));
            if (totalRadius < 0f) totalRadius = 0f;
        }

        #endregion
    }
}