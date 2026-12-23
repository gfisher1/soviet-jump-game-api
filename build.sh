#!/usr/bin/env bash
# Builds SjgApi.dll with Mono's C# compiler (mcs).
#
# Usage: ./build.sh [/path/to/game] [output-dir]
set -euo pipefail
here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
repo="$here"
game_dir="${1:-${SJG_GAME_DIR:-/project/Soviet Jump Game}}"
out_dir="${2:-$repo/dist}"

managed="$game_dir/SovietJumpGame_Data/Managed"
bepinex="$game_dir/BepInEx/core"

[[ -d "$managed" ]] || { echo "error: no '$managed' (pass the game dir)" >&2; exit 1; }
[[ -f "$bepinex/BepInEx.dll" ]] || { echo "error: BepInEx not installed in '$game_dir'" >&2; exit 1; }

mkdir -p "$out_dir"
refs=(
  "$bepinex/BepInEx.dll" "$bepinex/0Harmony.dll"
  "$managed/UnityEngine.dll" "$managed/UnityEngine.CoreModule.dll"
  "$managed/UnityEngine.AssetBundleModule.dll"
  "$managed/Scripts.dll" "$managed/bolt.dll" "$managed/bolt.user.dll"
  "$managed/udpkit.common.dll" "$managed/PlayFab.dll" "$managed/netstandard.dll"
  "$managed/Facepunch.Steamworks.Win64.dll" "$managed/Newtonsoft.Json.dll"
  "$managed/Sirenix.Serialization.dll" "$managed/Sirenix.Utilities.dll"
  "$managed/Sirenix.OdinInspector.Attributes.dll"
)
ref_args=(); for r in "${refs[@]}"; do ref_args+=("-r:$r"); done

echo "Compiling SjgApi -> $out_dir/SjgApi.dll"
mcs -target:library -optimize+ -out:"$out_dir/SjgApi.dll" "${ref_args[@]}" "$here/src/"*.cs
echo "Done."
