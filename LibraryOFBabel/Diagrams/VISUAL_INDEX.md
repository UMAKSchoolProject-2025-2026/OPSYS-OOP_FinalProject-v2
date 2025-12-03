# UML Diagram Visual Index

## ?? Quick Visual Reference

This document provides a **visual guide** to help you quickly identify which diagram to use for specific tasks.

---

## ?? Diagram Layers & Organization

```
???????????????????????????????????????????????????????????????
?                    06_SystemIntegration                     ?
?              (High-Level Component View)                    ?
?                                                             ?
?  ???????????????????  ???????????????????                 ?
?  ?  Presentation   ?  ?  Visualization  ?                 ?
?  ?     Layer       ?  ?      Layer      ?                 ?
?  ?                 ?  ?                 ?                 ?
?  ? 05_UIManagement ?  ? 03_Visualization ?                 ?
?  ? 04_ControlPanel ?  ?                 ?                 ?
?  ???????????????????  ???????????????????                 ?
?           ?                     ?                          ?
?           ???????????????????????                          ?
?                  ?                                          ?
?         ????????????????????                               ?
?         ?  Business Logic  ?                               ?
?         ?      Layer       ?                               ?
?         ?                  ?                               ?
?         ? 01_SimulationCore?                               ?
?         ????????????????????                               ?
?                  ?                                          ?
?         ????????????????????                               ?
?         ?   Algorithm      ?                               ?
?         ?     Layer        ?                               ?
?         ?                  ?                               ?
?         ? 02_Scheduling    ?                               ?
?         ?   Algorithms     ?                               ?
?         ????????????????????                               ?
???????????????????????????????????????????????????????????????
```

---

## ?? Diagram Purpose Matrix

| Layer | Diagram | Primary Focus | Class Count | Use When... |
|-------|---------|--------------|-------------|-------------|
| ?? **Integration** | 06 | Component interaction | 15 components | Need big picture |
| ??? **UI** | 05 | Form & orchestration | 6 classes | Working on Form1 |
| ??? **Controls** | 04 | User controls & stats | 4 classes | Building UI panels |
| ?? **Graphics** | 03 | OpenGL rendering | 10 classes | Visualization work |
| ?? **Core** | 01 | Simulation engine | 6 classes | Core logic changes |
| ?? **Algorithms** | 02 | Scheduling strategies | 11 classes | Algorithm work |

---

## ?? Component Location Guide

### Where to Find Specific Classes

#### **Form1 & Application**
? **05_UIManagement.puml**
- `Form1` - Main form
- `Program` - Entry point
- `ControlManager` - Panel hosting
- `InteractivityEnhancements` - Keyboard/mouse handlers
- `WelcomeDialog` - Startup screen

#### **Simulation Engine**
? **01_SimulationCore.puml**
- `SimulationEngine` - State machine
- `SimulationState` - Current state
- `SimulationStats` - Performance metrics
- `SimulationStepRecorder` - History navigation
- `SimulationSnapshot` - State capture
- `SchedulingAlgorithm` enum

#### **Scheduling Algorithms**
? **02_SchedulingAlgorithms.puml**
- `IDiskSchedulingAlgorithm` - Interface
- `SchedulingStrategy` - Router
- `FCFSAlgorithm`, `SSTFAlgorithm` - Real-time
- `ScanAlgorithm`, `LookAlgorithm` - Real-time
- `FCFS`, `SSTF`, `SCAN`, `LOOK`, `CLOOK` - Prediction

#### **Visualization**
? **03_Visualization.puml**
- `RadialRenderer` - OpenGL renderer
- `RadialConfig` - Visual config
- `RadialLayoutEngine` - Positioning
- `PointerPathfinder` - Navigation
- `VisualFeedbackManager` - Effects
- `DebugOverlayRenderer` - Debug
- `SKPaintFactory` - Paint utilities

#### **Control Panels**
? **04_ControlPanel.puml**
- `ModeControl` - Configuration panel
- `StasticsAndInfo` - Statistics display
- `UpcomingRequestsPanel` - Queue view
- `MiniGraphControl` - Compact graph

---

## ?? Use Case ? Diagram Mapping

### Adding New Features

| Feature | Primary Diagram | Secondary Diagrams |
|---------|----------------|-------------------|
| New scheduling algorithm | 02 | 01 (integration), 06 (flow) |
| Visual effect | 03 | 05 (integration) |
| UI control | 04 | 05 (hosting) |
| Keyboard shortcut | 05 | - |
| Statistics display | 04 | 01 (data source) |
| Step navigation | 01 | 05 (UI trigger) |

### Debugging Issues

| Issue Type | Start With | Then Check |
|------------|-----------|-----------|
| Rendering problem | 03 | 05 (event flow) |
| Algorithm incorrect | 02 | 01 (execution) |
| UI not updating | 05 | 06 (event flow) |
| Step back/forward broken | 01 | 05 (UI events) |
| Statistics wrong | 04 | 01 (calculation) |
| Performance issue | 03 + 01 | 06 (bottlenecks) |

### Refactoring

| Refactoring Task | Diagrams Needed |
|-----------------|-----------------|
| Extract interface | Relevant layer diagram |
| Split large class | Component diagram + Integration |
| Change event flow | 06 + affected layer diagrams |
| Redesign UI | 04 + 05 |
| Optimize rendering | 03 |
| Algorithm optimization | 02 |

---

## ?? Navigation Flowchart

```
                    Start Here
                        ?
                        ?
        ?????????????????????????????????
        ?  What are you working on?     ?
        ?????????????????????????????????
                        ?
        ?????????????????????????????????????
        ?               ?                   ?
        ?               ?                   ?
   Algorithm?      Visualization?      UI/Controls?
        ?               ?                   ?
        ?               ?                   ?
      ?????          ?????              ?????
      ? 02?          ? 03?              ? 04?
      ?????          ?????              ? 05?
        ?               ?                ?????
        ?               ?                   ?
      ?????          ?????                 ?
      ? 01???????????? 05???????????????????
      ?????          ?????             ? 06?
        ?               ?               ?????
        ?????????????????                 ?
                ?                         ?
                ?                         ?
         Need integration??????????????????
```

---

## ?? Color Coding Reference

Each diagram uses consistent colors for package grouping:

| Color | Layer | Diagrams |
|-------|-------|----------|
| ?? **Green** | UI Management | 05, 06 |
| ?? **Red** | Simulation Core | 01, 06 |
| ?? **Blue** | Algorithms | 02, 06 |
| ?? **Purple** | Visualization | 03, 06 |
| ?? **Orange** | Control Panel | 04, 06 |
| ?? **Yellow** | Notes/Documentation | All |

---

## ?? Complexity & Detail Levels

```
Detail Level:  Low ??????????????????????? High
                 ?                          ?
Diagrams:     [06]????[05]????[04]????[01]????[02,03]
                 ?                          ?
Use Case:    Overview                  Deep dive
             Learning                   Implementation
             Planning                   Debugging
```

### Level 1: Overview (Low Detail)
- **06_SystemIntegration** - Component boxes and data flow

### Level 2: Architectural (Medium Detail)
- **05_UIManagement** - Key methods and events
- **04_ControlPanel** - Public APIs and events

### Level 3: Implementation (High Detail)
- **01_SimulationCore** - Full method signatures
- **02_SchedulingAlgorithms** - Algorithm specifics
- **03_Visualization** - Rendering details

---

## ?? Quick Start Workflows

### **Workflow 1: New Developer Onboarding**
```
Day 1: 06_SystemIntegration (understand architecture)
Day 2: 01_SimulationCore (learn core logic)
Day 3: 02_SchedulingAlgorithms (understand algorithms)
Day 4: 05_UIManagement (see how it connects)
Day 5: 03_Visualization OR 04_ControlPanel (based on role)
```

### **Workflow 2: Adding New Algorithm**
```
1. Review 02_SchedulingAlgorithms (strategy pattern)
2. Check 01_SimulationCore (integration point)
3. Verify 06_SystemIntegration (data flow)
4. Implement new algorithm class
5. Update 02 diagram
```

### **Workflow 3: UI Enhancement**
```
1. Review 04_ControlPanel OR 05_UIManagement
2. Check 06_SystemIntegration (event flow)
3. Verify 01_SimulationCore (data source)
4. Implement changes
5. Update relevant diagrams
```

### **Workflow 4: Performance Optimization**
```
1. Profile application (identify bottleneck)
2. If rendering: 03_Visualization
3. If algorithm: 02_SchedulingAlgorithms + 01_SimulationCore
4. If events: 06_SystemIntegration
5. Optimize identified components
```

---

## ?? Relationship Patterns

### Common Patterns by Diagram

#### **01_SimulationCore**
- **Pattern**: State Machine + Memento
- **Key Relationships**: Composition, Events

#### **02_SchedulingAlgorithms**
- **Pattern**: Strategy
- **Key Relationships**: Interface implementation, Dependency

#### **03_Visualization**
- **Pattern**: Component + Observer
- **Key Relationships**: Composition, Association

#### **04_ControlPanel**
- **Pattern**: Observer + Composite
- **Key Relationships**: Events, Containment

#### **05_UIManagement**
- **Pattern**: Mediator + Facade
- **Key Relationships**: Orchestration, Management

#### **06_SystemIntegration**
- **Pattern**: Layered Architecture
- **Key Relationships**: Data flow, Event propagation

---

## ?? Symbol Legend

```
???????????????????????????????????????????????
?  Relationship Arrow Types                   ?
???????????????????????????????????????????????
?  *??      Composition (owns, strong)        ?
?  o??      Aggregation (has, weak)           ?
?  ??>      Association (uses)                ?
?  ..>      Dependency (temporary)            ?
?  ??|>     Inheritance (is-a)                ?
?  ..|>     Interface implementation          ?
?  ???      Data flow                         ?
?  ???      Event flow                        ?
???????????????????????????????????????????????
```

---

## ?? Recommended Reading Order

### For Understanding
1. **06_SystemIntegration** - See the big picture
2. **01_SimulationCore** - Understand the heart
3. **05_UIManagement** - See how it's controlled
4. Choose based on interest:
   - Algorithms? ? **02**
   - Graphics? ? **03**
   - UI? ? **04**

### For Implementation
1. Find component in location guide (above)
2. Open relevant diagram
3. Check **06_SystemIntegration** for dependencies
4. Implement and update diagrams

---

**Last Updated**: January 2025  
**Quick Reference**: Use this as your first stop when navigating the architecture  
**Tip**: Bookmark this page for quick reference during development

