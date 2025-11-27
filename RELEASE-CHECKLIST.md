# Release Checklist

Quick reference for creating and publishing a new release.

## Pre-Release

- [ ] All tests passing
- [ ] Documentation updated
- [ ] Version number decided (e.g., `1.0.0`)
- [ ] RELEASE-NOTES.md updated with changes

## Create Release Package

```powershell
# Run the release script
.\create-release.ps1 -Version "1.0.0"

# This creates:
# - release/ folder with all files
# - SystemNotifications-v1.0.0.zip
```

## Test Release Package

```powershell
# Extract to a test location
Expand-Archive -Path SystemNotifications-v1.0.0.zip -DestinationPath C:\temp\test-release

# Test it
cd C:\temp\test-release
.\test-single-method.ps1

# Try different methods by editing line 11
# Verify all methods work correctly
```

## Commit and Tag

```bash
# Commit the release preparation changes
git add .
git commit -m "Prepare release v1.0.0"
git push

# Create and push tag
git tag -a v1.0.0 -m "Release v1.0.0"
git push origin v1.0.0
```

## Publish on GitHub

### Using GitHub CLI (Recommended)

```bash
gh release create v1.0.0 SystemNotifications-v1.0.0.zip \
  --title "System Notifications v1.0.0" \
  --notes-file RELEASE-NOTES.md
```

### Using Web Interface

1. Go to: https://github.com/[your-username]/system-notifications/releases/new
2. Select tag: `v1.0.0`
3. Release title: `System Notifications v1.0.0`
4. Description: Copy from RELEASE-NOTES.md
5. Upload: `SystemNotifications-v1.0.0.zip`
6. Click "Publish release"

## Post-Release

- [ ] Verify release appears on GitHub
- [ ] Test download link
- [ ] Update README.md with latest release link (if needed)
- [ ] Announce in discussions/social media (if applicable)

## File Checklist

Make sure these files are up to date before release:

- [ ] RELEASE-NOTES.md
- [ ] README.md
- [ ] COMMANDS-REFERENCE.md
- [ ] Version number in create-release.ps1 (parameter default if needed)

## Common Issues

**Build fails:**
- Run `dotnet clean` first
- Kill any running NotificationHelper.exe processes
- Try `dotnet build --no-incremental`

**Zip is too large:**
- Make sure you're building in Release mode (not Debug)
- Check that only necessary files are included

**Scripts don't find executable:**
- Verify SystemNotifier.exe is in release/ folder
- Check the portable path logic in test scripts

## Version Numbering

Use [Semantic Versioning](https://semver.org/):
- **Major.Minor.Patch** (e.g., 1.0.0)
- Major: Breaking changes
- Minor: New features (backwards compatible)
- Patch: Bug fixes

Examples:
- `1.0.0` - Initial release
- `1.1.0` - Added new notification method
- `1.1.1` - Fixed WPF button spacing bug
- `2.0.0` - Changed command-line arguments (breaking change)
