using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace InvokyrSkinSDK.Editor
{
    /// <summary>First open: Linear colour space + a URP asset (the game is URP 17.3 on Unity 6000.3.14f1).</summary>
    [InitializeOnLoad]
    static class IVProjectSetup
    {
        static IVProjectSetup() => EditorApplication.delayCall += Run;

        static void Run()
        {
            if (SessionState.GetBool("IVSetupDone", false)) return;
            SessionState.SetBool("IVSetupDone", true);
            if (Application.unityVersion != "6000.3.14f1")
                Debug.LogWarning($"[InvokyrSkins] This editor is {Application.unityVersion}; Invokyr was built with 6000.3.14f1. Bundles from another version may not load.");
            if (PlayerSettings.colorSpace != ColorSpace.Linear) { PlayerSettings.colorSpace = ColorSpace.Linear; Debug.Log("[InvokyrSkins] Colour space → Linear"); }
            if (GraphicsSettings.defaultRenderPipeline == null)
            {
                const string p = IVRigDatabase.Root + "/IV_URP.asset";
                var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(p);
                if (!asset)
                {
                    var data = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(data, IVRigDatabase.Root + "/IV_URP_Renderer.asset");
                    asset = UniversalRenderPipelineAsset.Create(data);
                    AssetDatabase.CreateAsset(asset, p);
                }
                GraphicsSettings.defaultRenderPipeline = asset;
                QualitySettings.renderPipeline = asset;
                Debug.Log("[InvokyrSkins] URP asset assigned. If this failed, create a 'Universal 3D' project and copy Assets/InvokyrSkinSDK into it.");
            }
        }
    }
}
