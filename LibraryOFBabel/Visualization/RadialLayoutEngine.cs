using System;
using System.Collections.Generic;

namespace LibraryOFBabel.Visualization
{
    /// <summary>
    /// Deterministic layout engine that computes node positions around a radial ring.
    /// Generates stable, reproducible positions based on the provided <see cref="RadialConfig"/>.
    /// Ensures same configuration always produces same node ordering and coordinate values.
    /// </summary>
    public sealed class RadialLayoutEngine
    {
        /// <summary>
        /// The configuration containing all layout parameters (radius, node count, etc.).
        /// </summary>
        private readonly RadialConfig config;

        /// <summary>
        /// Initializes a new instance of the RadialLayoutEngine with the specified configuration.
        /// Ensures derived values are recalculated for deterministic results.
        /// </summary>
        /// <param name="config">The radial configuration defining the layout parameters.</param>
        /// <exception cref="ArgumentNullException">Thrown when config is null.</exception>
        public RadialLayoutEngine(RadialConfig config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            // Ensure derived values are up-to-date for deterministic results
            this.config.Recalculate();
        }

        /// <summary>
        /// Generates world-space positions for each node placed on the node ring.
        /// The returned list is stable and deterministic: same config produces same ordering and values.
        /// Nodes are distributed evenly around the ring starting at 0 degrees (right side, positive X-axis).
        /// </summary>
        /// <returns>List of NodePos structures containing position and angle information for each node.</returns>
        public List<NodePos> GenerateNodePositions()
        {
            // Ensure config is fresh in case callers modified it after construction
            config.Recalculate();

            /// <summary>
            /// Total number of nodes to place around the ring (minimum of 1).
            /// </summary>
            int count = Math.Max(1, config.NodeCount);
            
            /// <summary>
            /// Pre-allocated result list with exact capacity to avoid reallocations.
            /// </summary>
            var result = new List<NodePos>(count);

            /// <summary>
            /// Angular step between consecutive nodes in degrees (360° divided by node count).
            /// </summary>
            float angleStep = 360f / count;

            /// <summary>
            /// Radius at which node centers are positioned (from config's calculated node ring radius).
            /// </summary>
            float radius = config.NodeRingRadius;

            for (int i = 0; i < count; i++)
            {
                /// <summary>
                /// Angle for this node in degrees (0° = right side, increases clockwise).
                /// </summary>
                float angleDeg = i * angleStep;
                
                /// <summary>
                /// Angle for this node in radians (converted from degrees for trigonometric functions).
                /// </summary>
                double angleRad = angleDeg * (Math.PI / 180.0);

                // Use deterministic double-precision trigonometry (System.Math) then cast to float
                // This ensures consistent results across different runs and platforms
                
                /// <summary>
                /// X coordinate in world space (cosine gives horizontal position on unit circle, scaled by radius).
                /// </summary>
                float x = (float)(Math.Cos(angleRad) * radius);
                
                /// <summary>
                /// Y coordinate in world space (sine gives vertical position on unit circle, scaled by radius).
                /// </summary>
                float y = (float)(Math.Sin(angleRad) * radius);

                result.Add(new NodePos(x, y, angleDeg, (float)angleRad));
            }

            return result;
        }
    }

    /// <summary>
    /// Immutable structure containing position and angle information for a single node on the ring.
    /// Stores both Cartesian coordinates (X, Y) and polar coordinates (angle in degrees and radians).
    /// </summary>
    public readonly struct NodePos
    {
        /// <summary>
        /// Initializes a new instance of NodePos with the specified position and angle information.
        /// </summary>
        /// <param name="x">X coordinate in world space.</param>
        /// <param name="y">Y coordinate in world space.</param>
        /// <param name="angleDegrees">Angular position in degrees (0° = right, increases clockwise).</param>
        /// <param name="angleRadians">Angular position in radians (0 = right, increases clockwise).</param>
        public NodePos(float x, float y, float angleDegrees, float angleRadians)
        {
            X = x;
            Y = y;
            AngleDegrees = angleDegrees;
            AngleRadians = angleRadians;
        }

        /// <summary>
        /// Gets the X coordinate in world space.
        /// </summary>
        public float X { get; }
        
        /// <summary>
        /// Gets the Y coordinate in world space.
        /// </summary>
        public float Y { get; }
        
        /// <summary>
        /// Gets the angular position in degrees (0° = right/positive X-axis, increases clockwise).
        /// </summary>
        public float AngleDegrees { get; }
        
        /// <summary>
        /// Gets the angular position in radians (0 = right/positive X-axis, increases clockwise).
        /// </summary>
        public float AngleRadians { get; }
    }
}
