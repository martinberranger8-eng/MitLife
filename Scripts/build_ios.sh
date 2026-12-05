#!/bin/bash
# Script de build Xcode et export IPA pour MitLife
# Exécuté après le build Unity iOS sur macOS dans GitHub Actions

set -e

echo "=== Build Xcode & Export IPA ==="

ROOT_DIR="$(pwd)"
BUILD_DIR="$ROOT_DIR/Build"
XCODE_PROJECT="$BUILD_DIR/XcodeProject"
XCARCHIVE_PATH="$BUILD_DIR/MitLife.xcarchive"
EXPORT_DIR="$BUILD_DIR/Export"
IPA_PATH="$BUILD_DIR/MitLife.ipa"

echo "Build dir: $BUILD_DIR"
echo "Xcode project: $XCODE_PROJECT"
echo "Xcarchive: $XCARCHIVE_PATH"
echo "Export dir: $EXPORT_DIR"

# Vérifier que le projet Xcode existe
if [ ! -d "$XCODE_PROJECT" ]; then
    echo "ERREUR: Projet Xcode introuvable à $XCODE_PROJECT"
    exit 1
fi

# Trouver le .xcworkspace
XCWORKSPACE=$(find "$XCODE_PROJECT" -name "*.xcworkspace" -maxdepth 2 | head -1)
if [ -z "$XCWORKSPACE" ]; then
    echo "ERREUR: .xcworkspace introuvable dans $XCODE_PROJECT"
    exit 1
fi

echo "Workspace: $XCWORKSPACE"

# Trouver le scheme
SCHEME=$(xcodebuild -list -project "$XCODE_PROJECT"/*.xcodeproj 2>/dev/null | grep -E "^\s*[^ ]" | head -1 | sed 's/^[[:space:]]*//')
if [ -z "$SCHEME" ]; then
    # Essayer avec workspace
    SCHEME=$(xcodebuild -list -workspace "$XCWORKSPACE" 2>/dev/null | grep -E "^\s*[^ ]" | head -1 | sed 's/^[[:space:]]*//')
fi

if [ -z "$SCHEME" ]; then
    echo "ERREUR: Scheme Xcode introuvable"
    exit 1
fi

echo "Scheme: $SCHEME"

# Configuration du code signing
# Si les secrets sont fournis (GitHub Actions secrets), utilise-les
if [ -n "$DEVELOPMENT_CERTIFICATE_BASE64" ] && [ -n "$PROVISIONING_PROFILE_BASE64" ]; then
    echo "Code signing: certificates fournis via secrets"

    # Décompresser le certificat
    CERT_DIR="$BUILD_DIR/certs"
    mkdir -p "$CERT_DIR"
    echo "$DEVELOPMENT_CERTIFICATE_BASE64" | base64 -d > "$CERT_DIR/cert.p12"

    # Créer le keychain temporaire
    KEYCHAIN="$BUILD_DIR/temp.keychain"
    security create-keychain -p "" "$KEYCHAIN"
    security unlock-keychain -p "" "$KEYCHAIN"
    security set-keychain-settings -t 3600 -u "$KEYCHAIN"

    # Importer le certificat
    security import "$CERT_DIR/cert.p12" -P "" -k "$KEYCHAIN" -T /usr/bin/codesign

    # Décompresser le profil de provisioning
    echo "$PROVISIONING_PROFILE_BASE64" | base64 -d > "$CERT_DIR/profile.mobileprovision"

    # Copier le profil dans le projet Xcode
    mkdir -p "$XCODE_PROJECT/MitLife_PROVISIONING"
    cp "$CERT_DIR/profile.mobileprovision" "$XCODE_PROJECT/MitLife_PROVISIONING/"

    # Activer le code signing automatique avec les profils
    CODE_SIGN_STYLE="Automatic"
    PROVISIONING_PROFILE_SPECIFIER=""
else
    echo "Code signing: PAS de certificats fournis — build non-signé (pour test)"
    CODE_SIGN_STYLE="Manual"
fi

# Build l'archive XCArchive
echo "=== Build XCArchive ==="
xcodebuild \
    -workspace "$XCWORKSPACE" \
    -scheme "$SCHEME" \
    -configuration Release \
    -destination "generic/platform=iOS" \
    -archivePath "$XCARCHIVE_PATH" \
    -allowProvisioningUpdate \
    archive \
    CODE_SIGN_STYLE="$CODE_SIGN_STYLE" \
    DEVELOPMENT_TEAM="${DEVELOPMENT_TEAM:-}" \
    2>&1 | tee "$BUILD_DIR/xcode_archive.log"

if [ ! -d "$XCARCHIVE_PATH" ]; then
    echo "ERREUR: XCArchive non généré"
    exit 1
fi

echo "XCArchive généré: $XCARCHIVE_PATH"

# Export en IPA
echo "=== Export IPA ==="
mkdir -p "$EXPORT_DIR"

# Créer ExportOptions.plist si il n'existe pas
EXPORT_OPTIONS="$EXPORT_DIR/ExportOptions.plist"
if [ ! -f "$EXPORT_OPTIONS" ]; then
    cat > "$EXPORT_OPTIONS" << 'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>method</key>
    <string>app-store</string>
    <key>uploadSymbols</key>
    <true/>
    <key>signingStyle</key>
    <string>automatic</string>
    <key>teamID</key>
    <string>${DEVELOPMENT_TEAM}</string>
</dict>
</plist>
PLIST
    # Remplacer la variable
    sed -i "s|\${DEVELOPMENT_TEAM}|${DEVELOPMENT_TEAM:-}|" "$EXPORT_OPTIONS"
fi

xcodebuild \
    -exportArchive \
    -archivePath "$XCARCHIVE_PATH" \
    -exportPath "$EXPORT_DIR" \
    -exportOptionsPlist "$EXPORT_OPTIONS" \
    2>&1 | tee "$BUILD_DIR/xcode_export.log"

# Trouver l'IPA généré
IPA_FILE=$(find "$EXPORT_DIR" -name "*.ipa" | head -1)
if [ -z "$IPA_FILE" ]; then
    echo "ERREUR: IPA non généré"
    exit 1
fi

# Copier l'IPA à la racine du build
cp "$IPA_FILE" "$IPA_PATH"

echo "=== IPA GÉNÉRÉ ==="
echo "IPA path: $IPA_PATH"
ls -la "$IPA_PATH"

echo "=== Build Xcode & Export IPA terminé avec succès ==="
