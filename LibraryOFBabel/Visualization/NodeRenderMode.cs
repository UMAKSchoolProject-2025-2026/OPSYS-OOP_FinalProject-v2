namespace LibraryOFBabel.Visualization
{
    /// <summary>
    /// Defines the available rendering modes for nodes in the radial visualization.
    /// Determines the shape used to draw each node in the disk scheduling visualization.
    /// </summary>
    public enum NodeRenderMode
    {
        /// <summary>
        /// Renders nodes as circles (default mode).
        /// Provides smooth, traditional appearance suitable for most visualizations.
        /// </summary>
        Circle,
        
        /// <summary>
        /// Renders nodes as hexagons.
        /// Provides a more geometric, tessellated appearance with distinct edges.
        /// </summary>
        Hexagon
    }
}
