using System.IO;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// Loads a GLB character from StreamingAssets/Models at runtime via
    /// glTFast and swaps it in for the placeholder visual. The GLB is
    /// parsed once and instantiated per runner (shared meshes/materials).
    /// Drop in any AI-generated or open-source GLB with the same file name
    /// to replace the character without code changes.
    /// </summary>
    public class GlbCharacter : MonoBehaviour
    {
        public string fileName = "yellow_dragon.glb";
        public float targetHeight = 1.85f;

        static Task<GltfImport> sharedLoad;
        static readonly System.Threading.SemaphoreSlim instantiateLock = new System.Threading.SemaphoreSlim(1, 1);
        static string sharedFile;

        async void Start()
        {
            try
            {
                if (sharedLoad == null || sharedFile != fileName)
                {
                    sharedFile = fileName;
                    sharedLoad = LoadAsync(fileName);
                }
                var gltf = await sharedLoad;
                if (gltf == null || this == null) return;

                var holder = new GameObject("GlbModel");
                holder.transform.SetParent(transform, false);
                bool ok;
                await instantiateLock.WaitAsync();
                try { ok = await gltf.InstantiateMainSceneAsync(holder.transform); }
                finally { instantiateLock.Release(); }
                Debug.Log($"[GlbCharacter] instantiate ok={ok}");
                if (!ok || this == null) { Destroy(holder); return; }

                // Normalize height and ground the model.
                var bounds = new Bounds();
                bool first = true;
                foreach (var r in holder.GetComponentsInChildren<Renderer>())
                {
                    if (first) { bounds = r.bounds; first = false; }
                    else bounds.Encapsulate(r.bounds);
                }
                if (!first && bounds.size.y > 0.01f)
                {
                    float s = targetHeight / bounds.size.y;
                    holder.transform.localScale = Vector3.one * s;
                    holder.transform.localPosition = new Vector3(
                        -bounds.center.x * s,
                        -bounds.min.y * s - 0.95f,
                        -bounds.center.z * s);
                }

                // Hide placeholder renderers, keep the Santa hat.
                foreach (var r in GetComponentsInChildren<Renderer>())
                {
                    if (r.transform.IsChildOf(holder.transform)) continue;
                    if (r.gameObject.name.StartsWith("Hat")) continue;
                    r.enabled = false;
                }
                PlayClip(holder, "Run");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[GlbCharacter] {fileName} load failed, placeholder kept: {e}");
            }
        }

        static async Task<GltfImport> LoadAsync(string file)
        {
            string path = Path.Combine(Application.streamingAssetsPath, "Models", file);
            Debug.Log($"[GlbCharacter] loading {path} exists={File.Exists(path)}");
            var gltf = new GltfImport();
            bool ok = await gltf.LoadGltfBinary(File.ReadAllBytes(path));
            Debug.Log($"[GlbCharacter] load ok={ok}");
            return ok ? gltf : null;
        }

        static void PlayClip(GameObject holder, string keyword)
        {
            var anim = holder.GetComponentInChildren<Animation>();
            if (anim == null) return;
            foreach (AnimationState state in anim)
            {
                if (state.name.IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    state.wrapMode = WrapMode.Loop;
                    anim.Play(state.name);
                    return;
                }
            }
        }
    }
}
