# UML Diagram Generation Guide

## ?? Available Diagrams

This directory contains **two approaches** to visualizing the system architecture:

### ?? **Modular Diagrams** (Recommended for Development)
Six focused diagrams, each covering a specific architectural layer:

1. **01_SimulationCore.puml** - Core simulation engine and state management
2. **02_SchedulingAlgorithms.puml** - Algorithm implementations and strategy pattern
3. **03_Visualization.puml** - OpenGL rendering and visual effects
4. **04_ControlPanel.puml** - User controls and statistics display
5. **05_UIManagement.puml** - Application orchestration and UI management
6. **06_SystemIntegration.puml** - High-level component interaction and data flow

**See [00_README.md](00_README.md) for detailed documentation of the modular approach.**

### ?? **Comprehensive Diagram** (Reference)
**StasticsAndInfo_UML.puml** - Complete system in one diagram (45+ classes)

---

## ?? Which Approach to Use?

| Use Case | Recommended Diagram |
|----------|---------------------|
| **Learning the system** | Start with modular diagrams (01-06) |
| **Adding new features** | Relevant modular diagram |
| **Architecture presentations** | Comprehensive diagram |
| **Code reviews** | Relevant modular diagram |
| **Onboarding new developers** | Modular diagrams in sequence |
| **System-wide refactoring** | Comprehensive diagram |

---

## Overview - Comprehensive Diagram

### Complete System Architecture
The UML diagram (`StasticsAndInfo_UML.puml`) includes:

#### 1. **Main Application Layer**
- `Form1` - Main application orchestrator
- `Program` - Application entry point

#### 2. **Simulation Core** (6 classes + enum)
- `SimulationEngine` - Core simulation engine with step recording
- `SimulationState` - Current state container
- `SimulationStats` - Statistics tracker
- `SimulationStepRecorder` - History navigation system
- `SimulationSnapshot` - Point-in-time state capture
- `SchedulingAlgorithm` - Algorithm enumeration

#### 3. **Scheduling Algorithms** (11 classes)
- **Strategy Pattern**:
  - `IDiskSchedulingAlgorithm` - Interface
  - `SchedulingStrategy` - Strategy wrapper
- **Real-time Implementations**:
  - `FCFSAlgorithm`, `SSTFAlgorithm`, `ScanAlgorithm`, `LookAlgorithm`
- **Simulation/Prediction Implementations**:
  - `FCFS`, `SSTF`, `SCAN`, `LOOK`, `CLOOK`

#### 4. **Control Panel & UI** (4 classes)
- `ModeControl` - Configuration control (algorithm, speed, disk size)
- `StasticsAndInfo` - Statistics display with predictions
- `UpcomingRequestsPanel` - Queue visualization
- `MiniGraphControl` - Compact graph visualization

#### 5. **Visualization Engine** (10 classes)
- `RadialRenderer` - High-performance OpenGL renderer
- `RadialConfig` - Configuration for radial layout
- `RadialLayoutEngine` - Position calculator
- `PointerPathfinder` - Seam-aware path finding
- `VisualFeedbackManager` - Visual effects
- `DebugOverlayRenderer` - Debug visualizations
- `SKPaintFactory` - Paint object factory
- `NodePos` - Node position data
- `NodeRenderMode` - Rendering mode enum
- `NodeHoverEventArgs` - Event arguments

#### 6. **UI Management** (3 classes)
- `ControlManager` - Panel switching manager
- `InteractivityEnhancements` - Keyboard shortcuts & interactions
- `WelcomeDialog` - Welcome screen

### Relationships Visualized
- **Composition** (`*--`) - Strong ownership
- **Association** (`-->`) - Uses/manages
- **Dependency** (`..>`) - Temporary usage
- **Implementation** (`..|>`) - Interface implementation
- **Inheritance** (`--|>`) - Class inheritance

### Total Coverage
- **~45 classes/interfaces**
- **6 enums**
- **100+ methods** across all classes
- **50+ relationships** between components
- **Color-coded packages** for visual clarity

## Prerequisites

### Option 1: Online PlantUML Editor (Easiest) ?
1. Visit [PlantUML Online Editor](http://www.plantuml.com/plantuml/uml/)
2. Copy the contents of `StasticsAndInfo_UML.puml`
3. Paste into the editor
4. View and download the generated diagram

### Option 2: VS Code Extension ??
1. Install the **PlantUML** extension by jebbs
2. Install Java Runtime (required for PlantUML rendering)
3. Open `StasticsAndInfo_UML.puml` in VS Code
4. Press `Alt+D` to preview the diagram
5. Right-click and select "Export Current Diagram" to save as PNG/SVG

### Option 3: Command Line (Advanced) ???
1. Download PlantUML JAR from [plantuml.com](https://plantuml.com/download)
2. Install Java Runtime Environment (JRE 8 or later)
3. Run the following command:
   ```bash
   java -jar plantuml.jar StasticsAndInfo_UML.puml
   ```
4. Output will be generated as `StasticsAndInfo_UML.png`

### Option 4: Visual Studio Extension ??
1. Install **PlantUML Visualizer** from Visual Studio Marketplace
2. Right-click on the `.puml` file
3. Select "Preview PlantUML"

## ?? Diagram Features

### Visual Enhancements
- **Color-Coded Packages**:
  - ?? Main Application (Green)
  - ?? Simulation Core (Red)
  - ?? Algorithms (Blue)
  - ?? Control Panel (Orange)
  - ?? Visualization (Purple)
  - ?? UI Management (Yellow)

- **Comprehensive Notes**:
  - Key responsibilities for major components
  - Feature lists
  - Architecture decisions

- **Professional Styling**:
  - Clean, modern appearance
  - Consistent color scheme
  - Clear hierarchy

### Information Density
The diagram balances completeness with readability:
- ? All public APIs shown
- ? Key private fields for context
- ? Event system fully mapped
- ? Algorithm relationships clear
- ? Data flow visible

## ?? Diagram Size Recommendations

Due to the comprehensive nature (45+ classes), recommended viewing:
- **Screen**: Use zoom controls, recommend 150-200% zoom
- **Print**: A3 or Tabloid size (11x17 inches) minimum
- **Export**: SVG format for infinite zoom without quality loss

## ??? Customization

To modify the diagram:
1. Edit the `.puml` file using any text editor
2. Add/remove classes using PlantUML syntax
3. Adjust colors by modifying the `!define` directives
4. Change layout by adding layout hints

### Common PlantUML Syntax
```plantuml
' Add a new class
class MyNewClass {
    + publicField : type
    - privateField : type
    + publicMethod() : returnType
}

' Add relationships
ClassA --> ClassB : uses
ClassA *-- ClassB : composition
ClassA o-- ClassB : aggregation
ClassA ..|> Interface : implements

' Add a note
note right of MyNewClass
  This is an explanatory note
  about this class
end note
```

### Package Organization
```plantuml
package "Package Name" #ColorCode {
    class ClassInPackage {
    }
}
```

## ?? How to Navigate the Diagram

### Understanding the Architecture
1. **Start at Form1** - The application entry point
2. **Follow to SimulationEngine** - Core logic
3. **Explore Algorithms** - Scheduling implementations
4. **Review Visualization** - Rendering pipeline
5. **Check UI Controls** - User interface components

### Key Pathways
1. **User Input Flow**:
   ```
   Form1 ? ModeControl ? SimulationEngine ? Algorithms
   ```

2. **Visualization Flow**:
   ```
   SimulationEngine ? RadialRenderer ? RadialLayoutEngine ? Screen
   ```

3. **Statistics Flow**:
   ```
   SimulationEngine ? StasticsAndInfo ? MiniGraphControl
   ```

4. **Step Navigation**:
   ```
   ModeControl ? Form1 ? SimulationEngine ? SimulationStepRecorder
   ```

## ?? Architecture Highlights

### Design Patterns Used
1. **Strategy Pattern** - Algorithm selection (`IDiskSchedulingAlgorithm`)
2. **Observer Pattern** - Event-driven updates (`StateChanged`, `StatisticsChanged`)
3. **Facade Pattern** - `ControlManager` simplifies UI management
4. **Factory Pattern** - `SKPaintFactory` for paint objects
5. **Memento Pattern** - `SimulationSnapshot` for state preservation

### Key Architectural Decisions
- **Separation of Concerns**: Clear layers (UI, Logic, Visualization)
- **Event-Driven**: Loose coupling via events
- **Performance**: SkiaSharp/OpenGL for smooth rendering
- **Extensibility**: Easy to add new algorithms via interface
- **Maintainability**: Each component has single responsibility

## Troubleshooting

### "Graphviz not found" Error
PlantUML requires Graphviz for complex layouts. Install from [graphviz.org](https://graphviz.org/download/)

### Preview Not Working in VS Code
1. Ensure Java is installed: `java -version`
2. Restart VS Code after installing the extension
3. Check extension settings for PlantUML path

### Diagram Too Large / Text Too Small
1. **Export as SVG** for scalable output
2. Use the online editor's zoom controls
3. Split into multiple focused diagrams if needed
4. Adjust `skinparam` font sizes in the `.puml` file

### Layout Issues
If classes overlap or layout looks poor:
1. Add explicit layout directions:
   ```plantuml
   ClassA -down-> ClassB
   ClassC -right-> ClassD
   ```
2. Use `together` blocks to group related classes
3. Try different layout engines (add `!pragma layout smetana` at top)

## ?? Additional Resources
- [PlantUML Official Documentation](https://plantuml.com/)
- [PlantUML Class Diagram Guide](https://plantuml.com/class-diagram)
- [PlantUML Cheat Sheet](https://ogom.github.io/draw_uml/plantuml/)
- [SkiaSharp Documentation](https://docs.microsoft.com/en-us/xamarin/xamarin-forms/user-interface/graphics/skiasharp/)

## ?? Integration with Documentation
The generated UML diagrams can be embedded in markdown documentation:

```markdown
![Complete System Architecture](./Diagrams/StasticsAndInfo_UML.png)
```

## ?? Automated Generation
For CI/CD integration, add PlantUML generation to your build pipeline:

```yaml
# Example GitHub Actions workflow
- name: Generate PlantUML Diagrams
  uses: cloudbees/plantuml-github-action@master
  with:
    args: -v -tpng Diagrams/*.puml
```

Or using a script:
```bash
# Generate all diagrams in the Diagrams folder
for file in Diagrams/*.puml; do
    java -jar plantuml.jar "$file"
done
```

## ?? Maintenance Tips

### Keeping the Diagram Updated
1. **When adding new classes**: Add to appropriate package
2. **When adding relationships**: Use correct arrow type
3. **When refactoring**: Update method signatures
4. **Regular reviews**: Sync diagram with code monthly

### Version Control
- Commit both `.puml` source and generated `.png`/`.svg`
- Use meaningful commit messages for diagram changes
- Consider using GitHub's image diff feature

## ?? Use Cases

This comprehensive diagram is useful for:
- **Onboarding new developers** - See the big picture
- **Architecture reviews** - Identify dependencies
- **Refactoring planning** - Understand impact
- **Documentation** - Professional system overview
- **Presentations** - Explain system design
- **Code reviews** - Reference relationships
- **Technical debt analysis** - Identify coupling

---

**Generated**: This diagram was created on January 2025  
**Coverage**: ~100% of core system components  
**Complexity**: High (45+ classes, 50+ relationships)  
**Recommended Viewing**: 150-200% zoom or A3+ print size
