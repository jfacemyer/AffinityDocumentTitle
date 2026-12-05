#!/bin/bash
# Build Affinity Document Title and package it for release.
#
#   ./build.sh       build into dist/ and make dist/aol-document-title-<version>.tar.xz
#
# Needs the .NET SDK. Builds against a published Affinity on Linux loader,
# fetched once into lib/ and checked against its SHA-256. The output is
# reproducible: paths are mapped, timestamps and owners fixed.
set -euo pipefail

ROOT=$(dirname "$(readlink -f "$0")")
cd "$ROOT"
VERSION=$(grep -oP '<Version>\K[^<]+' AolDocumentTitle.csproj | head -1)
EPOCH=$(git log -1 --format=%ct 2>/dev/null || echo 0)

# The loader to build against: the API used here is the same from 1.0.2 on.
LOADER_URL=https://github.com/jfacemyer/AffinityOnLinuxLoader/releases/download/v1.0.2/aol-loader-1.0.2.tar.xz
LOADER_SHA=9d226a1b3f651a9a791d9cde3ba485c0d42df3aeda9c28c7a4b154addd7d7ea8
if [ ! -f lib/aol-loader.dll ] || [ ! -f lib/0Harmony.dll ]; then
    mkdir -p lib
    curl -fsSL -o lib/loader.tar.xz "$LOADER_URL"
    echo "$LOADER_SHA  lib/loader.tar.xz" | sha256sum -c --quiet
    tar -xJf lib/loader.tar.xz -C lib --strip-components=1 aol-loader/aol-loader.dll aol-loader/0Harmony.dll
    rm lib/loader.tar.xz
fi

OUT="$ROOT/dist/aol-document-title"
rm -rf "$ROOT/dist"
mkdir -p "$OUT/aol/plugins"

dotnet build AolDocumentTitle.csproj -c Release -nologo \
    -p:Deterministic=true -p:ContinuousIntegrationBuild=true \
    -p:PathMap="$ROOT=/src" -o "$ROOT/dist/bin"

cp "$ROOT/dist/bin/aol-document-title.dll" "$OUT/aol/plugins/"
cp LICENSE "$OUT/aol/plugins/LICENSE-aol-document-title.txt"

tar --sort=name --mtime="@$EPOCH" --owner=0 --group=0 --numeric-owner --mode=u+rw,go+r,go-w \
    -C "$ROOT/dist" -cf - aol-document-title | xz -9e -T1 > "$ROOT/dist/aol-document-title-$VERSION.tar.xz"
cd "$ROOT/dist"
sha256sum "aol-document-title-$VERSION.tar.xz"
