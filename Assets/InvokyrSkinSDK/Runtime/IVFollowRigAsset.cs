using System;
using System.Collections.Generic;
using UnityEngine;

namespace InvokyrSkinSDK
{
    /// <summary>Follow-rig data written by the Humanoid retargeter. Exported to the bundle as a TextAsset
    /// (JSON, same field names as the plugin's FollowRigData) because an IL2CPP game can't load custom
    /// ScriptableObject types from a bundle.</summary>
    [CreateAssetMenu(menuName = "Invokyr/Follow Rig Data", fileName = "NewFollowRig")]
    public class IVFollowRigAsset : ScriptableObject
    {
        public IVFollowRigData data = new();
        public string ToJson() => JsonUtility.ToJson(data, true);
    }

    [Serializable]
    public class IVFollowRigData
    {
        public int formatVersion = 1;
        public string hips;
        public string gameHips = "root.x";
        public float[] hipsOffset = { 0, 0, 0 };
        public List<IVBoneLinkData> links = new();
        public List<IVAnchorData> topLevel = new();
        public List<IVBoneLinkData> extraLinks = new();
        public List<IVArmData> arms = new();
        public List<IVJiggleData> jiggle = new();
    }

    [Serializable] public class IVBoneLinkData { public string bone; public string game; public float[] offset = { 0, 0, 0, 1 }; public bool position; }
    [Serializable] public class IVAnchorData { public string bone; public float[] position = { 0, 0, 0 }; public float[] rotation = { 0, 0, 0, 1 }; }
    [Serializable] public class IVArmData { public string side; public string upper; public string lower; public string hand; public string gameHand; public string gameChest = "spine_05.x"; }
    [Serializable] public class IVJiggleData { public string root; public bool children = true; public float stiffness = 0.15f; public float damping = 0.2f; public float gravity; }

    public static class IVArr
    {
        public static float[] Q(Quaternion q) => new[] { q.x, q.y, q.z, q.w };
        public static float[] V(Vector3 v) => new[] { v.x, v.y, v.z };
        public static Quaternion Q(float[] a) => a != null && a.Length >= 4 ? new Quaternion(a[0], a[1], a[2], a[3]).normalized : Quaternion.identity;
        public static Vector3 V(float[] a) => a != null && a.Length >= 3 ? new Vector3(a[0], a[1], a[2]) : Vector3.zero;
    }
}
