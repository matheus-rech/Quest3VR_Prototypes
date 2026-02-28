# Free Build Options for Quest 3 VR

You have **3 completely FREE options** to build this project without paying for Unity Pro/Business.

---

## Option 1: Unity Personal License (Recommended - FREE)

Unity Personal is **100% free** for individuals and small teams with revenue under $100K/year.

### What's Included (FREE):
- ✅ All Unity engine features
- ✅ XR Interaction Toolkit
- ✅ Oculus integration
- ✅ Android builds
- ✅ CI/CD with GitHub Actions

### Setup Steps:

#### 1. Create Free Unity Account
- Go to [unity.com](https://unity.com)
- Click "Get started" → "Individual" → "Personal"
- Create account (FREE)

#### 2. Get Personal License
```bash
# Run this workflow in GitHub Actions first:
# Actions → "Acquire Unity License" → Run workflow

# Download the .alf file from artifacts
# Upload to: https://license.unity3d.com/manual
# Download the .ulf file
# Add content to GitHub Secret: UNITY_LICENSE
```

#### 3. Add GitHub Secrets (FREE)
Go to GitHub → Settings → Secrets → Actions:

| Secret | Value | Cost |
|--------|-------|------|
| `UNITY_EMAIL` | Your Unity email | FREE |
| `UNITY_PASSWORD` | Your Unity password | FREE |
| `UNITY_LICENSE` | Personal license content | FREE |

#### 4. Trigger Build
```bash
git push origin main
# GitHub Actions will build automatically!
```

### Limitations (Personal License):
- Revenue limit: $100K/year
- Must show "Made with Unity" splash screen (can be disabled in Player Settings)
- No priority support

---

## Option 2: Local Build (Simplest - FREE)

Just build on your own computer. No GitHub Actions needed!

### Steps:

#### 1. Install Unity (FREE)
```bash
# Download Unity Hub: https://unity3d.com/get-unity/download
# Install Unity 2022.3 LTS with Android Build Support
```

#### 2. Open Project
```bash
# Extract the zip file
# Open Unity Hub → Add Project → Select Quest3VR_Prototype folder
```

#### 3. Build APK
```
In Unity Editor:
Build → Configure Quest 3 Settings  (one-time setup)
Build → Build Quest 3 APK           (creates APK)
```

#### 4. Install to Quest 3
```bash
# Enable Developer Mode on Quest 3
# Connect via USB
adb install -r build/Android/Quest3VR_Prototype.apk
```

### Pros:
- ✅ No GitHub setup needed
- ✅ No secrets to configure
- ✅ Fast iteration
- ✅ FREE forever

### Cons:
- ❌ Manual builds only
- ❌ No automatic CI/CD

---

## Option 3: Self-Hosted GitHub Runner (Advanced - FREE)

Use your own PC as a GitHub Actions runner. Builds run on your machine.

### Setup:

#### 1. Install GitHub Actions Runner
```bash
# On your Windows PC with Unity installed:
# Go to GitHub → Settings → Actions → Runners → New self-hosted runner
# Follow instructions to install
```

#### 2. Enable in Workflow
Uncomment the `build-self-hosted` job in `.github/workflows/quest3-build-personal.yml`

#### 3. Trigger Build
```bash
git push origin main
# Build runs on YOUR machine using YOUR Unity installation
```

### Pros:
- ✅ Uses your existing Unity license
- ✅ Automatic builds on push
- ✅ FREE

### Cons:
- ❌ Your PC must be online
- ❌ More complex setup

---

## Quick Comparison

| Option | Cost | Setup | Automation | Best For |
|--------|------|-------|------------|----------|
| **Personal License** | FREE | Easy | ✅ Automatic | Most users |
| **Local Build** | FREE | Easiest | ❌ Manual | Quick testing |
| **Self-Hosted** | FREE | Complex | ✅ Automatic | Power users |

---

## Getting Unity Personal License (Step-by-Step)

### Method 1: Via GitHub Actions (Automated)

1. **Fork/Upload** this repo to GitHub
2. **Go to Actions** → "Acquire Unity License"
3. **Click** "Run workflow"
4. **Wait** 2-3 minutes
5. **Download** the `.alf` file from artifacts
6. **Go to** https://license.unity3d.com/manual
7. **Upload** the `.alf` file
8. **Download** the `.ulf` file
9. **Open** the `.ulf` file in text editor
10. **Copy** all content
11. **Go to** GitHub → Settings → Secrets → Actions
12. **Add** secret: `UNITY_LICENSE` = pasted content
13. **Done!** Now builds will work

### Method 2: Via Unity Hub (Manual)

1. **Install** Unity Hub
2. **Sign in** with free Unity account
3. **Click** your profile → "Manage licenses"
4. **Click** "Add" → "Get a free personal license"
5. **License file** is stored at:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - Mac: `/Library/Application Support/Unity/Unity_lic.ulf`
6. **Copy** file content to GitHub Secret `UNITY_LICENSE`

---

## Android Keystore (Optional - For Signed Builds)

Unsigned APKs work fine for testing! Only need signing for Store submission.

### Generate Free Keystore:
```bash
# Install Java (free)
# Run:
keytool -genkey -v -keystore quest3vr.keystore -alias quest3vr \
  -keyalg RSA -keysize 2048 -validity 10000

# Convert to base64 for GitHub:
base64 -i quest3vr.keystore -o keystore.b64
```

### Or Use Debug Keystore (FREE):
Unity automatically creates a debug keystore. Use it for testing:
- Location: `~/.android/debug.keystore`
- Password: `android`
- Alias: `androiddebugkey`

---

## FAQ

### Q: Do I need to pay for Unity?
**A:** No! Unity Personal is completely free for revenue under $100K/year.

### Q: Can I use this commercially?
**A:** Yes, with Personal license if your revenue is under $100K/year.

### Q: Will the APK work on Quest 3?
**A:** Yes! Both signed and unsigned APKs install and run fine.

### Q: Do I need Oculus Developer account?
**A:** Only if you want to publish to Oculus Store. For testing, just enable Developer Mode on your Quest 3.

### Q: Can I skip GitHub Actions entirely?
**A:** Absolutely! Just use local builds (Option 2).

---

## Recommended Workflow (FREE)

### For Development:
1. Use **Local Build** (Option 2) for quick iteration
2. Test directly on Quest 3 via ADB

### For Sharing/Release:
1. Setup **Personal License** (Option 1)
2. Push to GitHub → Automatic build
3. Download APK from GitHub Actions
4. Share APK with testers

---

## Need Help?

- Unity Personal License: https://unity.com/products/unity-personal
- Game CI Documentation: https://game.ci/docs/github/getting-started
- Quest 3 Dev Setup: https://developer.oculus.com/documentation/unity/unity-gsg/
