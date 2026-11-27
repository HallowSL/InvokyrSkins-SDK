using System.Collections.Generic;
using UnityEngine;

namespace InvokyrSkinSDK
{
    /// <summary>Editor copy of the plugin's FollowRigRuntime (same maths) so the Workbench preview and the
    /// Pose Test show what the game will do. Keep the two in sync.</summary>
    public class IVFollowSolver
    {
        struct Link { public Transform M, G; public Quaternion Off; public bool Pos; }
        struct Anchor { public Transform M; public Vector3 P; public Quaternion R; }
        class Arm { public Transform U, L, H, GHand, GChest; public Quaternion HandOff; public bool HasOff; }
        class Jig { public Transform B, C; public Quaternion Rest; public Vector3 CL; public float Len; public Vector3 P, Prev; public float S, D, G; public bool Init; }

        readonly List<Link> _links = new(), _extra = new();
        readonly List<Anchor> _top = new();
        readonly List<Arm> _arms = new();
        readonly List<Jig> _jig = new();
        readonly Transform _root, _hips, _gHips;
        readonly Vector3 _hipsOff;
        float _acc;
        public bool ArmIK = true, Jiggle = true;
        public float IKStart = 0.10f, IKEnd = 0.25f;

        public IVFollowSolver(Transform modelRoot, Dictionary<string, Transform> game, IVFollowRigData d)
        {
            _root = modelRoot;
            Transform M(string p) => string.IsNullOrEmpty(p) ? null : modelRoot.Find(p);
            Transform G(string n) { if (string.IsNullOrEmpty(n)) return null; game.TryGetValue(n, out var t); return t; }
            _hips = M(d.hips); _gHips = G(d.gameHips); _hipsOff = IVArr.V(d.hipsOffset);
            var linked = new HashSet<Transform>();
            foreach (var l in d.links) { var m = M(l.bone); var g = G(l.game); if (m && g) { _links.Add(new Link { M = m, G = g, Off = IVArr.Q(l.offset) }); linked.Add(m); } }
            foreach (var l in d.extraLinks) { var m = M(l.bone); var g = G(l.game); if (m && g) { _extra.Add(new Link { M = m, G = g, Off = IVArr.Q(l.offset), Pos = l.position }); linked.Add(m); } }
            foreach (var a in d.topLevel) { var m = M(a.bone); if (m) _top.Add(new Anchor { M = m, P = IVArr.V(a.position), R = IVArr.Q(a.rotation) }); }
            foreach (var a in d.arms)
            {
                var arm = new Arm { U = M(a.upper), L = M(a.lower), H = M(a.hand), GHand = G(a.gameHand), GChest = G(a.gameChest) };
                if (!arm.U || !arm.L || !arm.H || !arm.GHand) continue;
                foreach (var l in _links) if (l.M == arm.H) { arm.HandOff = l.Off; arm.HasOff = true; }
                _arms.Add(arm);
            }
            foreach (var j in d.jiggle)
            {
                var r = M(j.root); if (!r) continue;
                var list = new List<Transform> { r };
                if (j.children) foreach (var t in r.GetComponentsInChildren<Transform>(true)) if (t != r) list.Add(t);
                foreach (var b in list)
                {
                    if (linked.Contains(b) || b.childCount == 0) continue;
                    var c = b.GetChild(0);
                    _jig.Add(new Jig { B = b, C = c, Rest = b.localRotation, CL = c.localPosition, Len = (c.position - b.position).magnitude, S = j.stiffness, D = j.damping, G = j.gravity });
                }
            }
        }

        public void Drive(float dt)
        {
            if (!_gHips) return;
            foreach (var a in _top) { a.M.position = _gHips.TransformPoint(a.P); a.M.rotation = _gHips.rotation * a.R; }
            if (_hips) _hips.position = _gHips.TransformPoint(_hipsOff);
            foreach (var l in _links) l.M.rotation = l.G.rotation * l.Off;
            foreach (var l in _extra) { l.M.rotation = l.G.rotation * l.Off; if (l.Pos) l.M.position = l.G.position; }
            if (ArmIK) foreach (var a in _arms) SolveArm(a);
            if (Jiggle && _jig.Count > 0) DoJiggle(dt);
        }

        void SolveArm(Arm a)
        {
            if (!a.GChest) return;
            float fwd = Vector3.Dot(a.GHand.position - a.GChest.position, _root.forward);
            float w = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(IKStart, Mathf.Max(IKStart + 0.01f, IKEnd), fwd));
            if (w <= 0.001f) return;
            var hand = a.HasOff ? a.GHand.rotation * a.HandOff : a.H.rotation;
            var u0 = a.U.rotation; var l0 = a.L.rotation;
            TwoBone(a.U, a.L, a.H, a.GHand.position);
            a.U.rotation = Quaternion.Slerp(u0, a.U.rotation, w); a.L.rotation = Quaternion.Slerp(l0, a.L.rotation, w);
            a.H.rotation = hand;
        }

        public static void TwoBone(Transform u, Transform l, Transform h, Vector3 t)
        {
            Vector3 a = u.position, b = l.position, c = h.position;
            float lab = (b - a).magnitude, lcb = (c - b).magnitude;
            if (lab < 1e-4f || lcb < 1e-4f) return;
            float lat = Mathf.Clamp((t - a).magnitude, 1e-3f, lab + lcb - 1e-3f);
            float ac_ab0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot((c - a).normalized, (b - a).normalized), -1, 1));
            float ba_bc0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot((a - b).normalized, (c - b).normalized), -1, 1));
            float ac_ab1 = Mathf.Acos(Mathf.Clamp((lcb * lcb - lab * lab - lat * lat) / (-2 * lab * lat), -1, 1));
            float ba_bc1 = Mathf.Acos(Mathf.Clamp((lat * lat - lab * lab - lcb * lcb) / (-2 * lab * lcb), -1, 1));
            var axis0 = Vector3.Cross(c - a, b - a); if (axis0.sqrMagnitude < 1e-10f) axis0 = Vector3.Cross(c - a, u.up);
            u.rotation = Quaternion.AngleAxis((ac_ab1 - ac_ab0) * Mathf.Rad2Deg, axis0) * u.rotation;
            l.rotation = Quaternion.AngleAxis((ba_bc1 - ba_bc0) * Mathf.Rad2Deg, axis0) * l.rotation;
            u.rotation = Quaternion.FromToRotation(h.position - u.position, t - u.position) * u.rotation;
        }

        void DoJiggle(float dt)
        {
            const float step = 1f / 60f;
            _acc = Mathf.Min(_acc + dt, step * 4);
            foreach (var j in _jig) { j.B.localRotation = j.Rest; var tg = j.B.TransformPoint(j.CL); if (!j.Init) { j.P = j.Prev = tg; j.Init = true; } }
            while (_acc >= step)
            {
                _acc -= step;
                foreach (var j in _jig)
                {
                    var tg = j.B.TransformPoint(j.CL);
                    var v = (j.P - j.Prev) * (1 - j.D); j.Prev = j.P;
                    var p = j.P + v; p += (tg - p) * j.S; p.y -= j.G * step * step * 9.81f;
                    j.P = j.B.position + (p - j.B.position).normalized * j.Len;
                }
            }
            foreach (var j in _jig) { var tg = j.B.TransformPoint(j.CL); j.B.rotation = Quaternion.FromToRotation(tg - j.B.position, j.P - j.B.position) * j.B.rotation; }
        }

        public void ResetJiggle() { foreach (var j in _jig) j.Init = false; }
    }
}
