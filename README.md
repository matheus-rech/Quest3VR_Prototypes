# Quest 3 VR Prototype Package

A complete Unity VR starter project optimized for Meta Quest 3, featuring essential VR interactions, haptics, and a functional UI dashboard.

## ☁️ Cloud Build Available! (No Unity Install Needed)

**Limited storage?** Build entirely in the cloud without installing Unity locally!

| Method | Storage Needed | Unity Install |
|--------|---------------|---------------|
| ☁️ **Cloud Build** | ~50 MB | ❌ Not needed |
| 💻 **Local Build** | 10+ GB | ✅ Required |

👉 See [CLOUD_ONLY_BUILD.md](CLOUD_ONLY_BUILD.md) for cloud-only instructions!

---

## Features

- **XR Rig Setup** - Pre-configured Quest 3 optimized VR rig
- **Grab Interactions** - Direct grab, throw physics, and visual feedback
- **Teleportation** - Arc-based teleportation with preview and fade transitions
- **Haptic Feedback** - Advanced haptics with customizable patterns
- **UI Dashboard** - Floating VR dashboard with interactive panels

## Requirements

- **Unity 2022.3 LTS** (Personal License = FREE)
- XR Plugin Management (FREE)
- Oculus XR Plugin (FREE)
- XR Interaction Toolkit 2.5+ (FREE)

### 💰 Cost: **$0** (Unity Personal is FREE!)

---

## Free Build Options

| Method | Cost | Storage | Unity Install |
|--------|------|---------|---------------|
| ☁️ **Cloud Build** | FREE | ~50 MB | ❌ No |
| 💻 **Local Build** | FREE | 10+ GB | ✅ Yes |
| 🔧 **GitHub Actions** | FREE | ~50 MB | ❌ No |

See [CLOUD_ONLY_BUILD.md](CLOUD_ONLY_BUILD.md) for cloud building.
See [FREE_BUILD_OPTIONS.md](FREE_BUILD_OPTIONS.md) for all methods.

## Quick Start

1. Open the project in Unity 2022.3+
2. Open `Assets/Scenes/VRStarterScene.unity`
3. Ensure XR Plugin Management is configured for Oculus
4. Build and deploy to Quest 3

## Project Structure

```
Assets/
├── Scripts/
│   ├── VRRigSetup.cs           # VR rig initialization
│   ├── VRGrabInteraction.cs    # Grab system
│   ├── VRTeleportation.cs      # Teleportation system
│   ├── VRHapticsManager.cs     # Haptic feedback
│   ├── VRDashboardController.cs # UI dashboard
│   └── GrabbableObject.cs      # Grabbable component
├── Prefabs/
│   ├── XR_Rig_Quest3.prefab    # Main VR rig
│   ├── VR_Dashboard.prefab     # UI dashboard
│   └── Grabbable_Cube.prefab   # Sample grabbable
├── Scenes/
│   └── VRStarterScene.unity    # Starter scene
└── Materials/
    ├── Prototype_Grid.mat      # Floor material
    └── Grabbable_Highlight.mat # Highlight material
```

## Controls

| Action | Controller Input |
|--------|-----------------|
| Grab | Grip Button |
| Teleport | Thumbstick Press + Aim |
| Dashboard | Menu Button / M Key |
| Recenter | Dashboard Button |

## Scripts Overview

### VRRigSetup
Configures XR settings, tracking space, and Quest 3 optimizations.

### VRGrabInteraction
Handles object grabbing with throw physics and haptic feedback.

### VRTeleportation
Arc-based teleportation with visual preview and fade transitions.

### VRHapticsManager
Centralized haptic system with preset patterns (tap, strong, double, warning, success, error).

### VRDashboardController
Floating UI dashboard that follows the user's gaze.

### GrabbableObject
Makes objects interactable with hover highlights and grab events.

## Building for Quest 3

### ☁️ Option 1: Cloud Build (No Unity Install!)

**Perfect for limited storage!** Build entirely in GitHub's cloud.

```bash
# 1. Upload project to GitHub
# 2. Add free Unity license to Secrets
# 3. Trigger build → Download APK → Install to Quest 3
```

**Storage needed:** ~50 MB (just project files)  
**See:** [CLOUD_ONLY_BUILD.md](CLOUD_ONLY_BUILD.md)

### 💻 Option 2: Local Build (With Unity)

Build on your computer with Unity installed:

```bash
# 1. Install Unity 2022.3 (FREE): https://unity.com/download
# 2. Open this project in Unity
# 3. Click: Build → Build Quest 3 APK
# 4. Install to Quest 3
```

**Storage needed:** 10+ GB (Unity + project)

### 📱 Option 3: ADB Install

```bash
# Enable Developer Mode on Quest 3
# Connect USB cable
adb install -r Quest3VR_Prototype.apk
```

## Documentation

| File | Description |
|------|-------------|
| [CLOUD_ONLY_BUILD.md](CLOUD_ONLY_BUILD.md) | ☁️ **Cloud build guide** (no Unity install) |
| [QUICKSTART.md](QUICKSTART.md) | ⚡ 5-minute quick start |
| [FREE_BUILD_OPTIONS.md](FREE_BUILD_OPTIONS.md) | 💰 All free build methods |
| [GITHUB_SETUP.md](GITHUB_SETUP.md) | 🔧 GitHub Actions setup |

## License

MIT License - Free for commercial and personal use.

---

**Made with ❤️ for the VR community. Completely FREE to use!**
