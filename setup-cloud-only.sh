#!/bin/bash
# ============================================================
# ☁️ CLOUD-ONLY SETUP SCRIPT
# No Unity installation needed!
# ============================================================

echo ""
echo "=========================================="
echo "☁️  Quest 3 VR - Cloud Setup"
echo "=========================================="
echo ""
echo "This script sets up cloud-only building."
echo "NO Unity installation required!"
echo ""
echo "Storage needed: ~50 MB (project files only)"
echo ""
echo "=========================================="
echo ""

# Check if git is available
if ! command -v git &> /dev/null; then
    echo "⚠️  Git not found. Install from: https://git-scm.com/downloads"
    echo "   Or use GitHub Desktop: https://desktop.github.com/"
    echo ""
fi

# Get GitHub username
echo "Enter your GitHub username:"
read GITHUB_USERNAME

if [ -z "$GITHUB_USERNAME" ]; then
    echo "❌ Username required!"
    exit 1
fi

# Get repository name
echo ""
echo "Enter repository name (default: Quest3VR_Prototype):"
read REPO_NAME
REPO_NAME=${REPO_NAME:-Quest3VR_Prototype}

echo ""
echo "=========================================="
echo "Setting up cloud build..."
echo "=========================================="
echo ""

# Initialize git
git init 2>/dev/null || true

# Add all files
git add . 2>/dev/null || true

# Commit
git commit -m "Initial commit: Quest 3 VR Prototype" 2>/dev/null || true

echo ""
echo "=========================================="
echo "✅ Local setup complete!"
echo "=========================================="
echo ""
echo "NEXT STEPS:"
echo ""
echo "1. 🌐 Create GitHub repository:"
echo "   https://github.com/new"
echo "   Name: $REPO_NAME"
echo "   Visibility: Public (or Private)"
echo ""
echo "2. 📤 Push to GitHub:"
echo "   git remote add origin https://github.com/$GITHUB_USERNAME/$REPO_NAME.git"
echo "   git branch -M main"
echo "   git push -u origin main"
echo ""
echo "3. 🔑 Get Unity License (FREE):"
echo "   a) Go to: https://github.com/$GITHUB_USERNAME/$REPO_NAME/actions"
echo "   b) Click 'Acquire Unity License' workflow"
echo "   c) Click 'Run workflow'"
echo "   d) Download the .alf file when done"
echo "   e) Upload to: https://license.unity3d.com/manual"
echo "   f) Download .ulf file"
echo "   g) Copy ALL content from .ulf file"
echo ""
echo "4. 🔐 Add GitHub Secrets:"
echo "   Go to: https://github.com/$GITHUB_USERNAME/$REPO_NAME/settings/secrets/actions"
echo "   Add these secrets:"
echo "   - UNITY_EMAIL: your Unity account email"
echo "   - UNITY_PASSWORD: your Unity account password"
echo "   - UNITY_LICENSE: content from .ulf file"
echo ""
echo "5. 🚀 Trigger Build:"
echo "   Go to: https://github.com/$GITHUB_USERNAME/$REPO_NAME/actions"
echo "   Click '☁️ Cloud Build Only' → 'Run workflow'"
echo ""
echo "6. 📥 Download APK:"
echo "   Wait for build to complete (~10-15 min first time)"
echo "   Download from: Actions → Your run → Artifacts"
echo ""
echo "7. 🥽 Install to Quest 3:"
echo "   - Enable Developer Mode on Quest 3"
echo "   - Connect USB"
echo "   - adb install -r Quest3VR_Prototype.apk"
echo "   - Or use SideQuest"
echo ""
echo "=========================================="
echo "📚 Documentation:"
echo "=========================================="
echo ""
echo "   CLOUD_ONLY_BUILD.md - Detailed cloud build guide"
echo "   FREE_BUILD_OPTIONS.md - All free build methods"
echo "   QUICKSTART.md - Quick start guide"
echo ""
echo "=========================================="
echo "💰 Cost: $0.00 (Everything is FREE!)"
echo "=========================================="
echo ""
echo "Happy VR Development! 🥽"
echo ""
