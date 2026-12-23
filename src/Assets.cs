using System.Collections.Generic;
using UnityEngine;

namespace Sjg.Api
{
    /// <summary>
    /// A loaded AssetBundle plus convenience accessors. Held by the API so the
    /// bundle is not garbage-collected while a mod is still using it.
    /// </summary>
    public sealed class AssetBundleHandle
    {
        public readonly AssetBundle Bundle;

        public AssetBundleHandle(AssetBundle bundle)
        {
            Bundle = bundle;
        }

        public T LoadAsset<T>(string name) where T : Object
            => Bundle == null ? null : Bundle.LoadAsset<T>(name);

        public T[] LoadAll<T>() where T : Object
            => Bundle == null ? new T[0] : Bundle.LoadAllAssets<T>();

        public void Unload(bool unloadAllLoadedObjects = false)
            => Bundle?.Unload(unloadAllLoadedObjects);
    }

    /// <summary>
    /// AssetBundle loading for mods. Bundles must be built for the game's Unity
    /// version (2019.4.10f1) or they will not load.
    /// </summary>
    public class AssetApi
    {
        private readonly List<AssetBundleHandle> _handles = new List<AssetBundleHandle>();

        /// <summary>Load an AssetBundle from a file path. Returns null on failure.</summary>
        public AssetBundleHandle Load(string path)
        {
            var bundle = AssetBundle.LoadFromFile(path);
            if (bundle == null)
            {
                SjgApi.Error($"Failed to load AssetBundle '{path}'.");
                return null;
            }
            var handle = new AssetBundleHandle(bundle);
            _handles.Add(handle);
            SjgApi.Info($"Loaded AssetBundle '{path}'.");
            return handle;
        }

        /// <summary>Unload every bundle this API has loaded.</summary>
        public void UnloadAll(bool unloadAllLoadedObjects = false)
        {
            foreach (var handle in _handles)
                handle.Unload(unloadAllLoadedObjects);
            _handles.Clear();
        }
    }
}
