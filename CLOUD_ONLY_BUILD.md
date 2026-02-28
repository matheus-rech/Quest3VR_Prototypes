# Cloud-Only Build Guide (No Local Unity)

**Build and test Quest 3 apps without installing Unity on your computer.**

Perfect for:
- 💾 Limited storage space
- 💻 Low-end computers  
- 🌐 Prefer cloud workflows
- 📱 Build from any device

---

## How It Works

```
Your Code → GitHub → Cloud Build → APK Download → Quest 3
     ↑                                              ↓
  Any device                                    Test VR
```

**Storage needed on your PC: ~0 MB** (just text files)

---

## Option 1: GitHub Actions (Recommended - FREE)

### What You Need (All FREE):
- GitHub account (free)
- Unity account (free)
- ~50 MB storage for project files

### Setup Steps:

#### 1. Create GitHub Repository
```bash
# On any device with git (even your phone!)
# Extract the project zip

cd Quest3VR_Prototype
git init
git add .
git commit -m "Initial commit"

# Create repo on GitHub (via website or app)
git remote add origin https://github.com/YOUR_USERNAME/Quest3VR_Prototype.git
git push -u origin main
```

#### 2. Get Free Unity License
```
1. Go to GitHub → Actions → "Acquire Unity License"
2. Click "Run workflow"
3. Wait 2-3 minutes
4. Download the .alf file from artifacts
5. Go to https://license.unity3d.com/manual
6. Upload .alf file → Download .ulf file
7. Open .ulf in text editor → Copy ALL content
8. Go to GitHub → Settings → Secrets → Actions
9. Add secret: UNITY_LICENSE = pasted content
10. Also add: UNITY_EMAIL and UNITY_PASSWORD
```

#### 3. Trigger Build
```bash
# Just push any change
git push origin main

# OR trigger manually:
# GitHub → Actions → "Build Quest 3 (Personal)" → Run workflow
```

#### 4. Download APK
```
GitHub → Actions → Select your run → Artifacts
Download: Quest3VR_Prototype-Android-Unsigned
```

#### 5. Install to Quest 3
```bash
# Using SideQuest (no command line needed!)
# Or ADB:
adb install -r Quest3VR_Prototype.apk
```

---

## Option 2: Unity Cloud Build (FREE Tier)

### What You Need:
- Unity account (free)
- GitHub repo with your project

### Setup:

#### 1. Enable Cloud Build
```
1. Go to https://dashboard.unity3d.com
2. Sign in with Unity account
3. Click "Cloud Build"
4. Connect your GitHub repository
```

#### 2. Configure Build Target
```
Platform: Android
Target: Quest 3
Build Type: APK
```

#### 3. Trigger Build
```
- Automatic: Push to main branch
- Manual: Click "Build" in dashboard
```

#### 4. Download & Install
```
Download APK from Unity dashboard
Install to Quest 3 via SideQuest
```

### Free Tier Limits:
- 1 concurrent build
- 25 GB storage
- Perfect for prototyping!

---

## Option 3: GitHub Codespaces (Edit Online)

### Edit Code Without Local IDE

```
1. Go to your GitHub repository
2. Click "Code" → "Codespaces" → "Create codespace"
3. Edit files in browser-based VS Code
4. Commit and push → Triggers build
```

**Storage needed: 0 MB on your device**

---

## Storage Comparison

| Method | Local Storage Needed | Build Location |
|--------|---------------------|----------------|
| **Local Unity** | 10+ GB | Your PC |
| **GitHub Actions** | ~50 MB (project files) | Cloud |
| **Unity Cloud Build** | ~50 MB (project files) | Cloud |
| **GitHub Codespaces** | 0 MB (edit online) | Cloud |

---

## Minimal Setup (Phone/Tablet Only)

### You Can Do Everything From Your Phone:

#### 1. Create GitHub Repo (GitHub App)
```
Download GitHub mobile app
Create new repository
Upload project files (zip extraction)
```

#### 2. Setup Secrets (Mobile Browser)
```
Open browser → GitHub.com
Settings → Secrets → Add secrets
```

#### 3. Trigger Build (GitHub App)
```
GitHub app → Actions → Run workflow
```

#### 4. Download APK (Mobile)
```
GitHub app → Actions → Artifacts → Download
```

#### 5. Install to Quest 3
```
Option A: Use SideQuest Android app
Option B: Transfer to PC → ADB install
Option C: Use Quest's built-in file manager
```

---

## Workflow for Low-Storage Devices

### Daily Development:
```
1. Edit code (GitHub Codespaces or any text editor)
2. git push origin main
3. GitHub Actions builds automatically (~10 min)
4. Download APK when ready
5. Install to Quest 3
6. Test in VR
```

### Storage on Your Device:
- Project files: ~50 MB
- Downloaded APK: ~50 MB
- **Total: ~100 MB**

---

## Quick Reference: No-Install Workflow

```bash
# ONE-TIME SETUP (any device):
# 1. Create GitHub repo
# 2. Add Unity license secrets
# 3. Push project

# DAILY WORKFLOW:
# Edit files (GitHub Codespaces or local editor)
git add .
git commit -m "Update"
git push origin main

# Wait for email notification (build complete)
# Download APK from GitHub Actions
# Install to Quest 3
```

---

## Troubleshooting

### "Build failed - no license"
- Make sure UNITY_LICENSE secret is set correctly
- Run "Acquire Unity License" workflow first

### "Build takes too long"
- First build: ~15-20 minutes (downloads Unity)
- Subsequent builds: ~5-10 minutes (cached)

### "Can't download APK on mobile"
- Use GitHub mobile app
- Or use browser in desktop mode
- Or use GitHub CLI: `gh run download`

### "APK won't install"
- Enable Developer Mode on Quest 3
- Make sure previous version is uninstalled
- Check APK file isn't corrupted

---

## Alternative: Use a Friend's PC

If you have NO storage:
```
1. Upload project to GitHub
2. Ask friend with Unity to:
   - Clone repo
   - Build APK
   - Send you APK
3. Install APK to your Quest 3
```

---

## Services Summary

| Service | Free Tier | Best For |
|---------|-----------|----------|
| **GitHub Actions** | 2000 min/month | Most users |
| **Unity Cloud Build** | 1 build at a time | Unity users |
| **GitHub Codespaces** | 120 hours/month | Code editing |

---

## Minimum Requirements (Your Device)

| Task | Storage Needed |
|------|---------------|
| Store project files | 50 MB |
| Git client | 50 MB (or use web) |
| Download APK | 50 MB |
| SideQuest | 100 MB (optional) |
| **Total** | **~100-200 MB** |

**Compare to Unity install: 10+ GB**

---

## Recommended Setup

### For Zero Local Storage:
1. Use **GitHub Codespaces** to edit code
2. Use **GitHub Actions** to build
3. Download APK directly to Quest 3

### For Minimal Storage (100 MB):
1. Keep project files locally
2. Edit with any text editor
3. Push to GitHub
4. Download APK when built

---

## Next Steps

1. ✅ Create GitHub account (free)
2. ✅ Upload this project
3. ✅ Setup Unity license (free)
4. ✅ Trigger first build
5. ✅ Download and test on Quest 3

**No Unity install needed!** 🎉

---

## Questions?

- GitHub Actions: https://github.com/features/actions
- Unity Cloud Build: https://unity.com/products/cloud-build
- GitHub Codespaces: https://github.com/features/codespaces
