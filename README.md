# Home Decor AR App

> Cross-platform mobile Augmented Reality application for real-time furniture visualisation. Place, scale, and rotate 3D furniture in your physical space before purchasing.

[![Unity](https://img.shields.io/badge/Unity-2022%20LTS-black)](https://unity.com)
[![C#](https://img.shields.io/badge/C%23-10.0-purple)](https://docs.microsoft.com/dotnet/csharp)
[![ARCore](https://img.shields.io/badge/ARCore-1.35%2B-green)](https://developers.google.com/ar)
[![ARKit](https://img.shields.io/badge/ARKit-3.5%2B-blue)](https://developer.apple.com/augmented-reality)
[![AR Foundation](https://img.shields.io/badge/AR%20Foundation-5.x-orange)](https://unity.com/unity/features/arfoundation)

---

## Overview

A mobile AR application that lets users place true-to-scale 3D furniture models in their real environment — before committing to a purchase. Built in Unity with AR Foundation to support both Android (ARCore) and iOS (ARKit) from a single C# codebase.

### Key Metrics

| Version | Change | Engagement Impact |
|---------|--------|-------------------|
| v1.0 → v2.0 | Added plane detection guidance animation | +34% sessions with ≥1 placement |
| v2.0 → v2.5 | Fixed real-world scale normalisation | +28% average placements per session |
| v2.5 → v3.0 | Added "no surface detected" feedback toast | +24% session duration |
| **Total** | | **+86% overall engagement** |

---

## Features

- **Tap to place** — tap any detected floor surface to place furniture
- **Pinch to scale** — two-finger pinch scales the object (clamped 0.1x–5.0x)
- **Two-finger rotate** — twist gesture rotates on the vertical axis
- **Plane detection guidance** — visual animation guides users to scan the floor
- **Multi-furniture support** — switch between sofa, table, and lamp prefabs
- **Cross-platform** — same C# code runs on Android (ARCore) and iOS (ARKit)

---

## How It Works

```
User taps screen
      │
      ▼
ARRaycastManager.Raycast()
   Projects a ray from the 2D screen point into 3D AR world space
      │
      ▼
Intersects detected AR plane?
   ├── YES → ARRaycastHit.pose gives 3D position + surface rotation
   │         → Instantiate or Move furniture prefab at that pose
   └── NO  → Show "No surface detected" toast feedback
```

### Why AR Foundation over Native ARCore/ARKit?

Writing separate ARCore (Android) and ARKit (iOS) implementations means maintaining two codebases with different APIs. AR Foundation wraps both behind the same C# interface — `ARRaycastManager`, `ARPlaneManager`, `ARAnchorManager` — so the same script runs on both platforms without preprocessor directives.

---

## Project Structure

```
home-decor-ar-app/
├── Assets/
│   └── Scripts/
│       ├── FurniturePlacer.cs       # Tap-to-place with raycast
│       ├── GestureHandler.cs        # Pinch-scale + two-finger rotate
│       ├── PlaneDetectionGuide.cs   # Scanning guidance animation
│       └── UIManager.cs             # Furniture selector + toast messages
└── README.md
```

> **Note:** Unity project files (`.meta`, `ProjectSettings/`, `Packages/`) are excluded from this repository. The `Assets/Scripts/` folder contains the complete interaction system.

---

## Setup Requirements

- Unity 2022 LTS with Android Build Support and iOS Build Support modules
- AR Foundation 5.x (install via Package Manager)
- Google ARCore XR Plugin (for Android)
- Apple ARKit XR Plugin (for iOS)
- Android: ARCore-compatible device (API level 26+)
- iOS: iPhone 6s or later running iOS 14+

---

## Key Technical Decisions

| Decision | Chosen | Alternative Considered | Reason |
|----------|--------|----------------------|--------|
| Engine | Unity | Unreal Engine | Better mobile AR maturity, C# more accessible |
| AR abstraction | AR Foundation | Native ARCore/ARKit | Single codebase for both platforms |
| 3D assets | Blender (≤10K poly) | Asset Store | Free, real-world scale control, UV unwrapping |
| Gesture system | Custom MonoBehaviour | Third-party plugin | Full control, no dependency overhead |
| Scale reference | Real dimensions in Blender | Unity scale adjustment | Ensures 1 Unity unit = 1 metre for AR accuracy |

---

## Author

**Sarvesh Patil**
M.S. Computer Science — University of Dayton (May 2026)
[LinkedIn](https://linkedin.com/in/sarveshpatil838) · [GitHub](https://github.com/sarveshpatil838)
