# Quick Start Guide - Quest 3 VR Prototype

**Get started in 5 minutes. Completely FREE.**

---

## ☁️ Method 1: Cloud Build (No Unity Install!)

**Limited storage?** Build entirely in the cloud! Only ~50 MB needed.

### Step 1: Create GitHub Repo
```bash
cd Quest3VR_Prototype
./setup-cloud-only.sh    # Run setup script

# Then follow the instructions to:
# - Create GitHub repository
# - Add Unity license secrets
# - Trigger cloud build
```

### Step 2: Get Free Unity License
```
1. Go to GitHub → Actions → "Acquire Unity License"
2. Click "Run workflow"
3. Download .alf file → Upload to https://license.unity3d.com/manual
4. Download .ulf file → Copy content
5. Add to GitHub Secrets: UNITY_LICENSE
```

### Step 3: Trigger Build
```bash
git push origin main
# GitHub builds automatically (~10-15 min)
```

### Step 4: Download & Install
```
1. Download APK from GitHub Actions artifacts
2. Install to Quest 3:
   adb install -r Quest3VR_Prototype.apk
   
# Or use SideQuest: https://sidequestvr.com/
```

**Done!** 🎉 Your app is running on Quest 3.

**Storage needed:** ~50 MB | **See:** [CLOUD_ONLY_BUILD.md](CLOUD_ONLY_BUILD.md)

---

## 💻 Method 2: Local Build (With Unity)

**Have 10+ GB free?** Build locally for faster iteration.

### Step 1: Install Unity (FREE)
```bash
# Download Unity Hub: https://unity.com/download
# Install Unity 2022.3 LTS with "Android Build Support"
```

### Step 2: Open Project
1. Extract the ZIP file
2. Open Unity Hub → Add Project → Select folder

### Step 3: Build & Run
```
In Unity menu:
Build → Configure Quest 3 Settings    # One-time
Build → Build Quest 3 APK             # Creates APK
```

### Step 4: Install to Quest 3
```bash
adb install -r build/Android/Quest3VR_Prototype.apk
```

**Storage needed:** 10+ GB | **See:** [BUILD_METHODS_COMPARISON.md](BUILD_METHODS_COMPARISON.md)

---

## 🔄 Method 3: GitHub Actions (Automatic Builds)

### Step 1: Create GitHub Repo
```bash
cd Quest3VR_Prototype
git init
git add .
git commit -m "Initial commit"
git remote add origin https://github.com/YOUR_USERNAME/Quest3VR_Prototype.git
git push -u origin main
```

### Step 2: Get Free Unity License
```bash
# Go to GitHub → Actions → "Acquire Unity License"
# Click "Run workflow"
# Download the .alf file from artifacts
# Upload to: https://license.unity3d.com/manual
# Download .ulf file
# Copy content to GitHub Secret: UNITY_LICENSE
```

### Step 3: Add Secrets
Go to GitHub → Settings → Secrets → Actions:
- `UNITY_EMAIL` = your Unity email
- `UNITY_PASSWORD` = your Unity password  
- `UNITY_LICENSE` = content from .ulf file

### Step 4: Trigger Build
```bash
git push origin main
```

GitHub Actions will automatically build and upload the APK!

---

## Controls (Once Running)

| Action | Button |
|--------|--------|
| Grab objects | Grip button |
| Teleport | Thumbstick press + aim |
| Open dashboard | Menu button |
| Recenter VR | Dashboard button |

---

## Troubleshooting

### "Unity not found"
- Install Unity 2022.3+ with Android Build Support

### "ADB not recognized"
- Install Android SDK Platform Tools
- Or use SideQuest (includes ADB)

### "Build fails"
- Check Unity version: Help → About Unity
- Verify Android module installed: Unity Hub → Installs → Gear icon

### "App won't install"
- Enable Developer Mode on Quest 3
- Check USB connection: `adb devices`
- Uninstall old version: `adb uninstall com.quest3vr.prototype`

---

## Need Help?

- 📖 [FREE_BUILD_OPTIONS.md](FREE_BUILD_OPTIONS.md) - All free build methods
- 📖 [GITHUB_SETUP.md](GITHUB_SETUP.md) - GitHub Actions detailed guide
- 🌐 Unity Forums: https://forum.unity.com/
- 🌐 Oculus Dev: https://developer.oculus.com/

---

## Next Steps

1. ✅ Build and test on Quest 3
2. ✅ Modify the scene in Unity
3. ✅ Add your own interactions
4. ✅ Share with friends!

**Happy VR Development! 🥽**