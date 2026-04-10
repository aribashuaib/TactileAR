# TactileAR: Real-Time Mesh Deformation in Augmented Reality

TactileAR is a technical development project built in **Unity 6** designed to bridge the gap between physical interaction and digital geometry. The project focuses on "Virtual Clay" mechanics, allowing users to manipulate, dent, and shape 3D meshes in real-time within an Augmented Reality environment.

---

## Technical Specifications
* **Engine:** Unity 6 (6000.x Series)
* **Framework:** AR Foundation
* **Graphics:** Universal Render Pipeline (URP)
* **Scripting:** C# (.NET Standard 2.1)
* **Input System:** Unity Input System (New)

---

## Core Functionalities

### Dynamic Mesh Manipulation
The heart of this project is the `ClayMolder.cs` system. Unlike static 3D objects, TactileAR utilizes real-time vertex displacement. When a touch or interaction is detected, the system calculates the proximity of the input to the mesh vertices and applies a mathematical offset to simulate physical indentation.

### XR Simulation Integration
To streamline the development workflow, the project is fully integrated with **Unity XR Simulation**. This allows for high-fidelity testing of AR interactions, lighting, and physics directly within the Unity Editor, bypassing the need for constant builds to mobile hardware or head-mounted displays.

### Cross-Platform Architecture
By leveraging **AR Foundation**, the project maintains a hardware-agnostic abstraction layer. This ensures that the interaction logic remains consistent whether deployed to **iOS (ARKit)** or **Android (ARCore)** devices.

---

## Repository Organization
* **`Assets/ClayMolder.cs`**: Contains the core vertex manipulation logic and mesh recalculation algorithms.
* **`Assets/Settings`**: Configuration assets for the URP, XR Plug-in Management, and Simulation environments.
* **`Assets/Scenes`**: The primary production scene featuring the XR Origin, AR Session, and the target "Clay" mesh.
* **`Assets/XR`**: Dedicated configuration for trackable managers and environment probes.

---

## Getting Started
### Prerequisites
* **Unity Version:** Unity 6 (6000.0.1f1 or higher recommended).
* **Render Pipeline:** Ensure the Universal Render Pipeline (URP) package is installed via Package Manager.

### Installation
1. Clone the repository: `git clone https://github.com/aribashuaib/TactileAR.git`
2. Open the project in Unity Hub.
3. Navigate to `Edit > Project Settings > XR Plug-in Management` and ensure **XR Simulation** is enabled for the Desktop platform.
4. Open `Assets/Scenes/SampleScene` and enter **Play Mode**.

---

## Development Roadmap
### Current Milestone: Environment Stabilization
* **Accomplished**: Implementation of the base `ClayMolder` deformation logic and XR Origin hierarchy setup.
* **Active Sprint**: Resolving XR Simulation render pipeline artifacts and refining the "Tactile Feel" of the deformation brush.
* **Future Goals**: Implementation of haptic feedback and multi-touch molding support.

---

## Developer Profile
This project is an ongoing technical exploration into the capabilities of Unity 6 and advanced XR interaction design. It serves as a proof-of-concept for tactile, high-engagement augmented reality experiences where digital objects respond physically to user input.
