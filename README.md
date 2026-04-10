TactileAR: Real-Time Mesh Deformation in Augmented Reality
TactileAR is a development project built in Unity 6 designed to bridge the gap between physical interaction and digital geometry. The project focuses on "Virtual Clay" mechanics, allowing users to manipulate and deform 3D meshes in real-time within an AR environment.

Technical Specifications
Engine: Unity 6 (6000.x Series)

Framework: AR Foundation

Graphics: Universal Render Pipeline (URP)

Language: C#

Core Functionalities
Dynamic Mesh Manipulation: Implements custom vertex displacement logic within ClayMolder.cs to simulate physical indentation upon interaction.

XR Simulation Integration: Configured for Unity XR Simulation, enabling full interaction testing on desktop environments without external head-mounted displays.

Architecture: Developed on AR Foundation to ensure cross-platform compatibility across ARKit (iOS) and ARCore (Android) devices.

Repository Organization
Assets/ClayMolder.cs: Primary script containing the mathematical logic for mesh deformation and vertex recalculation.

Assets/Settings: Configuration files for the URP and AR hardware abstraction layers.

Assets/Scenes: Interaction-ready scene containing the XR Origin and the target mesh objects.

Development Roadmap
Current Milestone: Environment Stabilization
Accomplished: Core interaction logic, XR Origin hierarchy, and initial URP configuration.

Active Sprint: Debugging XR Simulation render pipeline artifacts and optimizing vertex calculation performance.

Developer Profile
This project is a technical exploration into the capabilities of Unity 6 and XR interaction design. It serves as a proof-of-concept for tactile, high-engagement augmented reality experiences.
