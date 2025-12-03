using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryOFBabel.Visualization
{
    /// <summary>
    /// Utility class that builds node location information and provides seam-aware neighbor/path helpers for pointer animation.
    /// The seam (edge between node 0 and node N-1) can be treated as impassable to prevent wrapping animations.
    /// Useful for computing paths that the disk head pointer should follow during animations.
    /// </summary>
    public sealed class PointerPathfinder
    {
        /// <summary>
        /// The radial configuration used to generate node positions.
        /// </summary>
        private RadialConfig cfg;
        
        /// <summary>
        /// Array of computed node positions in the radial layout.
        /// </summary>
        private NodePos[] nodes = Array.Empty<NodePos>();

        /// <summary>
        /// Gets or sets whether the seam (edge between node 0 and node N-1) should be treated as impassable.
        /// When true, paths and neighbors will not wrap around the seam.
        /// </summary>
        public bool PreventSeamCrossing { get; set; } = true;

        /// <summary>
        /// Initializes a new instance of the PointerPathfinder with the specified radial configuration.
        /// </summary>
        /// <param name="cfg">The radial configuration to use for generating node positions.</param>
        /// <exception cref="ArgumentNullException">Thrown when cfg is null.</exception>
        public PointerPathfinder(RadialConfig cfg)
        {
            this.cfg = cfg ?? throw new ArgumentNullException(nameof(cfg));
            Rebuild();
        }

        /// <summary>
        /// Rebuilds node positions from the current configuration.
        /// Call this method when the config, node count, or layout changes.
        /// </summary>
        public void Rebuild()
        {
            /// <summary>
            /// Layout engine used to generate node positions based on the configuration.
            /// </summary>
            var engine = new RadialLayoutEngine(cfg);
            
            /// <summary>
            /// Generated node positions from the layout engine.
            /// </summary>
            var positions = engine.GenerateNodePositions();
            nodes = positions.ToArray();
        }

        /// <summary>
        /// Gets the total number of nodes in the layout (minimum of 1).
        /// </summary>
        public int NodeCount => Math.Max(1, nodes.Length);

        /// <summary>
        /// Gets the node at the specified index, with wrapping support.
        /// Negative indices and indices beyond the node count are wrapped appropriately.
        /// </summary>
        /// <param name="index">The index of the node to retrieve (supports negative and out-of-range values).</param>
        /// <returns>The NodePos at the wrapped index.</returns>
        /// <exception cref="InvalidOperationException">Thrown when no nodes are available.</exception>
        public NodePos GetNode(int index)
        {
            if (NodeCount == 0) throw new InvalidOperationException("No nodes available");
            
            /// <summary>
            /// Wrapped index ensuring it falls within valid node range (0 to NodeCount-1).
            /// </summary>
            int i = ((index % NodeCount) + NodeCount) % NodeCount;
            return nodes[i];
        }

        /// <summary>
        /// Returns the neighboring indices (previous and next) for the specified index.
        /// Behavior depends on <see cref="PreventSeamCrossing"/>:
        /// - When true: neighbors are clamped to [0, N-1] and do not wrap across the seam.
        /// - When false: neighbors wrap around normally.
        /// </summary>
        /// <param name="index">The index to find neighbors for.</param>
        /// <returns>A tuple containing (previous index, next index).</returns>
        public (int prev, int next) GetNeighbors(int index)
        {
            /// <summary>
            /// Total number of nodes.
            /// </summary>
            int n = NodeCount;
            if (n == 0) return (0, 0);
            
            /// <summary>
            /// Wrapped index ensuring it falls within valid node range.
            /// </summary>
            int i = ((index % n) + n) % n;
            
            /// <summary>
            /// Previous neighbor index (before wrapping/clamping).
            /// </summary>
            int prev = i - 1;
            
            /// <summary>
            /// Next neighbor index (before wrapping/clamping).
            /// </summary>
            int next = i + 1;

            if (PreventSeamCrossing)
            {
                // Clamp neighbors to valid range without wrapping
                prev = Math.Max(0, prev);
                next = Math.Min(n - 1, next);
            }
            else
            {
                // Allow wrapping around the ring
                prev = (prev + n) % n;
                next = next % n;
            }

            return (prev, next);
        }

        /// <summary>
        /// Determines if an edge between two indices crosses the seam (edge between node 0 and node N-1).
        /// </summary>
        /// <param name="a">First index.</param>
        /// <param name="b">Second index.</param>
        /// <returns>True if the edge crosses the seam, false otherwise.</returns>
        public bool IsSeamEdge(int a, int b)
        {
            int n = NodeCount;
            if (n <= 1) return false;
            
            /// <summary>
            /// Wrapped version of index a.
            /// </summary>
            int aa = ((a % n) + n) % n;
            
            /// <summary>
            /// Wrapped version of index b.
            /// </summary>
            int bb = ((b % n) + n) % n;
            
            return (aa == 0 && bb == n - 1) || (aa == n - 1 && bb == 0);
        }

        /// <summary>
        /// Computes an angular delta (in degrees) from fromIndex to toIndex that avoids crossing the seam.
        /// The returned delta is non-wrapping: it represents the straight arc along increasing indices if to >= from,
        /// or decreasing if to &lt; from.
        /// </summary>
        /// <param name="fromIndex">The starting index.</param>
        /// <param name="toIndex">The target index.</param>
        /// <returns>Angular delta in degrees. Positive for forward (clockwise) movement, negative for backward (counter-clockwise).</returns>
        public float ComputeDeltaDegAvoidingSeam(int fromIndex, int toIndex)
        {
            int n = NodeCount;
            if (n <= 0) return 0f;
            
            /// <summary>
            /// Wrapped from index.
            /// </summary>
            int f = ((fromIndex % n) + n) % n;
            
            /// <summary>
            /// Wrapped to index.
            /// </summary>
            int t = ((toIndex % n) + n) % n;
            
            if (f == t) return 0f;

            // If seam prevention is disabled, choose shortest angular step (may wrap)
            if (!PreventSeamCrossing)
            {
                /// <summary>
                /// Raw delta between indices (may be positive or negative).
                /// </summary>
                int rawDelta = t - f;
                
                // Normalize into (-n/2..n/2] range for shortest path
                if (rawDelta > n / 2) rawDelta -= n;
                if (rawDelta <= - (n + 1) / 2) rawDelta += n;
                return rawDelta / (float)n * 360f;
            }

            // With seam prevented: do NOT wrap. If t >= f move forward, else move backward.
            if (t >= f)
            {
                // Forward non-wrapping path
                return (t - f) / (float)n * 360f;
            }
            else
            {
                // Backward non-wrapping path
                return -((f - t) / (float)n * 360f);
            }
        }

        /// <summary>
        /// Computes the list of indices visited when moving from fromIndex to toIndex without crossing the seam.
        /// The direction parameter controls path selection:
        /// - 0: Choose non-wrap arc (forward if to >= from, else backward)
        /// - Positive: Force forward movement (increasing indices, stops at N-1 if PreventSeamCrossing)
        /// - Negative: Force backward movement (decreasing indices, stops at 0 if PreventSeamCrossing)
        /// </summary>
        /// <param name="fromIndex">The starting index.</param>
        /// <param name="toIndex">The target index.</param>
        /// <param name="direction">Direction preference: 0 = auto, >0 = force forward, &lt;0 = force backward.</param>
        /// <returns>List of indices representing the path from fromIndex to toIndex (inclusive).</returns>
        public List<int> ComputeNonWrappingPathIndices(int fromIndex, int toIndex, int direction = 0)
        {
            int n = NodeCount;
            
            /// <summary>
            /// List of indices representing the path from fromIndex to toIndex.
            /// </summary>
            var path = new List<int>();
            
            if (n == 0) return path;
            
            /// <summary>
            /// Wrapped from index.
            /// </summary>
            int f = ((fromIndex % n) + n) % n;
            
            /// <summary>
            /// Wrapped to index.
            /// </summary>
            int t = ((toIndex % n) + n) % n;
            
            if (f == t) { path.Add(f); return path; }

            if (direction == 0)
            {
                // Auto-select direction based on relative positions
                if (t >= f)
                {
                    // Forward path (increasing indices)
                    for (int i = f; i <= t; i++) path.Add(i);
                }
                else
                {
                    // Backward path (decreasing indices)
                    for (int i = f; i >= t; i--) path.Add(i);
                }
            }
            else if (direction > 0)
            {
                // Force forward movement
                if (t >= f)
                {
                    for (int i = f; i <= t; i++) path.Add(i);
                }
                else
                {
                    // Would need wrapping; clamp to N-1 if seam crossing is prevented
                    for (int i = f; i <= n - 1; i++) path.Add(i);
                }
            }
            else
            {
                // Force backward movement
                if (t <= f)
                {
                    for (int i = f; i >= t; i--) path.Add(i);
                }
                else
                {
                    // Would need wrapping; clamp to 0 if seam crossing is prevented
                    for (int i = f; i >= 0; i--) path.Add(i);
                }
            }

            return path;
        }
    }
}
