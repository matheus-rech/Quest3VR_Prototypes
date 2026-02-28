# GitHub Setup Guide for Quest 3 VR

This guide walks you through setting up GitHub Actions to automatically build and deploy your Quest 3 VR project.

## Prerequisites

1. GitHub account
2. Unity Pro/Plus license (for Game CI)
3. Oculus Developer account (for Store deployment)
4. Android Keystore (for signing APKs)

## Step 1: Create GitHub Repository

```bash
# Initialize git in your project folder
cd Quest3VR_Prototype
git init

# Add all files
git add .

# Commit
git commit -m "Initial commit"

# Create GitHub repo and push
git remote add origin https://github.com/YOUR_USERNAME/Quest3VR_Prototype.git
git branch -M main
git push -u origin main
```

## Step 2: Setup Unity License (Required for Game CI)

### Option A: Free License (Personal)
1. Go to GitHub repository → Settings → Secrets and variables → Actions
2. Add these secrets:
   - `UNITY_EMAIL` - Your Unity account email
   - `UNITY_PASSWORD` - Your Unity account password
   - `UNITY_LICENSE` - Your Unity license (obtain via Game CI activation)

### Get Unity License:
```bash
# Run this locally to get your license
 docker run --rm -it \
   -v $(pwd):/project \
   unityci/editor:ubuntu-2022.3.20f1-android-3 \
   unity-editor -batchmode -quit -logFile - \
   -username YOUR_EMAIL -password YOUR_PASSWORD
```

### Option B: Pro License
Contact Unity for professional licensing options.

## Step 3: Setup Android Keystore

Generate a keystore for signing your APK:

```bash
# Generate keystore
keytool -genkey -v \
  -keystore quest3vr.keystore \
  -alias quest3vr \
  -keyalg RSA \
  -keysize 2048 \
  -validity 10000

# Convert to base64 for GitHub Secrets
base64 -i quest3vr.keystore -o keystore.base64
```

Add these GitHub Secrets:
- `ANDROID_KEYSTORE_BASE64` - Content of keystore.base64
- `ANDROID_KEYSTORE_PASS` - Your keystore password
- `ANDROID_KEY_ALIAS` - "quest3vr"
- `ANDROID_KEY_PASS` - Your key password

## Step 4: Configure Build Settings

The workflow file `.github/workflows/quest3-build.yml` is already configured with:

- **Build on push** to main/develop branches
- **Build on PR** to main
- **Manual trigger** for debug/release builds
- **Artifact upload** for APK download
- **Test runner** for automated testing

## Step 5: Build Your Project

### Automatic Build (on push)
```bash
git add .
git commit -m "Update VR interactions"
git push origin main
```

GitHub Actions will automatically build and upload the APK as an artifact.

### Manual Build
1. Go to GitHub → Actions → "Build and Deploy to Quest 3"
2. Click "Run workflow"
3. Select build type (debug/release)
4. Click "Run workflow"

### Download APK
1. Go to GitHub → Actions → Select your workflow run
2. Scroll to "Artifacts" section
3. Download `Quest3VR_Prototype-Android`

## Step 6: Deploy to Quest 3

### Option A: Manual ADB Install
```bash
# Enable Developer Mode on Quest 3
# Settings → System → Developer → USB Debugging

# Connect Quest 3 via USB
adb devices

# Install APK
adb install -r Quest3VR_Prototype.apk

# Launch app
adb shell am start -n com.quest3vr.prototype/com.unity3d.player.UnityPlayerActivity
```

### Option B: SideQuest
1. Install [SideQuest](https://sidequestvr.com/)
2. Connect Quest 3
3. Drag and drop APK to SideQuest

### Option C: GitHub Actions Auto-Deploy
Enable the deploy job in the workflow (requires self-hosted runner or connected device):

```yaml
# In .github/workflows/quest3-build.yml
# Uncomment the deploy-to-sidequest job
```

## Step 7: Oculus Store Deployment (Optional)

### Setup Oculus Credentials
Add GitHub Secrets:
- `OCULUS_APP_ID` - Your Oculus app ID
- `OCULUS_TOKEN` - Oculus organization token

### Upload to Oculus
The workflow includes a commented section for Oculus upload. Uncomment and configure:

```yaml
- name: Upload to Oculus Store
  run: |
    wget https://www.oculus.com/download_app/?id=1076686279105243 -O ovr-platform-util
    chmod +x ovr-platform-util
    ./ovr-platform-util upload-quest-build \
      --app-id ${{ secrets.OCULUS_APP_ID }} \
      --token ${{ secrets.OCULUS_TOKEN }} \
      --apk build/Android/Quest3VR_Prototype.apk \
      --channel alpha
```

## GitHub Secrets Summary

| Secret | Description | Required |
|--------|-------------|----------|
| `UNITY_EMAIL` | Unity account email | Yes |
| `UNITY_PASSWORD` | Unity account password | Yes |
| `UNITY_LICENSE` | Unity license content | Yes |
| `ANDROID_KEYSTORE_BASE64` | Base64 encoded keystore | For signed builds |
| `ANDROID_KEYSTORE_PASS` | Keystore password | For signed builds |
| `ANDROID_KEY_ALIAS` | Key alias name | For signed builds |
| `ANDROID_KEY_PASS` | Key password | For signed builds |
| `OCULUS_APP_ID` | Oculus application ID | For Store upload |
| `OCULUS_TOKEN` | Oculus API token | For Store upload |

## Local Development

### Build from Unity Editor
```
Build → Build Quest 3 APK
```

### Deploy from Unity Editor
```
Build → Deploy to Connected Device
```

### Configure Settings
```
Build → Configure Quest 3 Settings
```

## Troubleshooting

### Build Fails: License Not Found
- Ensure UNITY_LICENSE secret is set correctly
- Activate license using Game CI activation workflow

### Build Fails: No Scenes Found
- Run `Build → Setup Build Scenes` in Unity
- Or manually add VRStarterScene to Build Settings

### APK Install Fails
- Enable Developer Mode on Quest 3
- Check USB connection: `adb devices`
- Uninstall previous version: `adb uninstall com.quest3vr.prototype`

### Performance Issues
- Check Quality Settings: `ProjectSettings/QualitySettings.asset`
- Verify target frame rate is 72 FPS
- Enable Oculus metrics overlay for debugging

## Workflow File Structure

```
.github/workflows/
└── quest3-build.yml      # Main CI/CD workflow

Assets/Editor/
├── BuildScript.cs        # Build automation
└── Quest3VR.Editor.asmdef
```

## Additional Resources

- [Game CI Documentation](https://game.ci/docs/)
- [Oculus Developer Portal](https://developer.oculus.com/)
- [Quest 3 Development Guide](https://developer.oculus.com/documentation/unity/unity-gsg/)
- [GitHub Actions Documentation](https://docs.github.com/en/actions)

## Testing Your Build

1. **In Unity Editor**: Use XR Device Simulator
2. **On Quest 3**: Install APK and test all features
3. **Check Performance**: Enable Oculus Debug Tool overlay

### Performance Checklist
- [ ] 72 FPS maintained
- [ ] No dropped frames during interactions
- [ ] Haptics feel responsive
- [ ] Teleportation is smooth
- [ ] UI dashboard follows correctly
- [ ] Grab and throw physics work

## Next Steps

1. Set up automated testing
2. Add crash reporting (Firebase, Sentry)
3. Implement analytics
4. Configure App Lab submission
5. Add multiplayer support
