#!/bin/bash
# Regenerates docs/Public-Api-Reference.md from the compiled assembly + XML docs.
# Run from the repository root after building the library:
#   dotnet build -c Release TextComposerLib/TextComposerLib.csproj
#   bash scripts/ApiDocGen/run.sh
set -e
dotnet run --project scripts/ApiDocGen -- \
    TextComposerLib/bin/Release/net10.0/TextComposerLib.dll \
    TextComposerLib/bin/Release/net10.0/TextComposerLib.xml \
    docs/Public-Api-Reference.md
