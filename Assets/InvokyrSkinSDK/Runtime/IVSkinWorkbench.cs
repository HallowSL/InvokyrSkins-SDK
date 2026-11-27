using System.Collections.Generic;
using UnityEngine;

namespace InvokyrSkinSDK
{
    /// <summary>Preview rig in the Workbench scene: a rebuilt game skeleton (from Data/character_rigs.json),
    /// the skin under it, a portrait camera, and the Pose Test (scrub a Humanoid clip on the game rig;
    /// follow-rig skins are driven by the same solver as in game).</summary>
    [ExecuteAlways]
    public class IVSkinWorkbench : MonoBehaviour
    {
        public IVSkinDefinition skin;
        public Transform gameRig;            // rebuilt WR_Player.* skeleton
        public Animator gameAnimator;        // Humanoid Animator on gameRig (Avatar built by the SDK)
        public GameObject skinInstance;
        public Camera portraitCamera;
        [Header("Pose Test")]
        public AnimationClip poseClip;
        [Range(0, 1)] public float poseTime;
        public bool showGameSkeleton = true;
        public bool armIK = true, jiggle = true;

        IVFollowSolver _solver;
        float _lastT = -1;

        public void SetSolver(IVFollowSolver s) => _solver = s;

        void LateUpdate()
        {
            if (poseClip && gameAnimator && !Mathf.Approximately(_lastT, poseTime))
            {
                poseClip.SampleAnimation(gameAnimator.gameObject, poseTime * poseClip.length);
                _lastT = poseTime;
            }
            if (_solver != null) { _solver.ArmIK = armIK; _solver.Jiggle = jiggle; _solver.Drive(Application.isPlaying ? Time.deltaTime : 1f / 60f); }
        }

        void OnDrawGizmos()
        {
            if (!showGameSkeleton || !gameRig) return;
            Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.8f);
            foreach (var t in gameRig.GetComponentsInChildren<Transform>())
                if (t.parent && t.parent != gameRig && !t.name.Contains("dupli") && !t.name.StartsWith("c_")) Gizmos.DrawLine(t.parent.position, t.position);
        }
    }
}
