#!/bin/bash
# Setup script for GitHub repository

echo "=================================="
echo "Quest 3 VR - GitHub Setup Script"
echo "=================================="
echo ""

# Check if git is installed
if ! command -v git &> /dev/null; then
    echo "❌ Git is not installed. Please install Git first."
    exit 1
fi

# Get GitHub username
echo "Enter your GitHub username:"
read GITHUB_USERNAME

# Get repository name
echo "Enter repository name (default: Quest3VR_Prototype):"
read REPO_NAME
REPO_NAME=${REPO_NAME:-Quest3VR_Prototype}

echo ""
echo "Setting up GitHub repository..."
echo ""

# Initialize git if not already
git init

# Add all files
git add .

# Initial commit
git commit -m "Initial commit: Quest 3 VR Prototype with GitHub Actions"

# Add remote
git remote add origin "https://github.com/$GITHUB_USERNAME/$REPO_NAME.git"

# Rename branch to main
git branch -M main

echo ""
echo "=================================="
echo "Repository configured!"
echo "=================================="
echo ""
echo "Next steps:"
echo "1. Create repository on GitHub: https://github.com/new"
echo "   Name: $REPO_NAME"
echo "   Visibility: Public or Private"
echo ""
echo "2. Push to GitHub:"
echo "   git push -u origin main"
echo ""
echo "3. Setup GitHub Secrets (see GITHUB_SETUP.md):"
echo "   - UNITY_EMAIL"
echo "   - UNITY_PASSWORD"
echo "   - UNITY_LICENSE"
echo "   - ANDROID_KEYSTORE_BASE64"
echo "   - ANDROID_KEYSTORE_PASS"
echo "   - ANDROID_KEY_ALIAS"
echo "   - ANDROID_KEY_PASS"
echo ""
echo "4. Trigger your first build:"
echo "   Go to GitHub → Actions → 'Build and Deploy to Quest 3'"
echo "   Click 'Run workflow'"
echo ""
echo "For detailed instructions, see GITHUB_SETUP.md"
