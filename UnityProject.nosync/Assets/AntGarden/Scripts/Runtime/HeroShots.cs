using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using AntGarden.Core;
using UnityEngine;

namespace AntGarden
{
    /// <summary>
    /// Capture only (-heroshots &lt;dir&gt;, 11-06): hero stills of the current particle nest for the portfolio's world-opener
    /// pages, framed as page 39 (the blue forest halfway): taken in the game, no screen words, the player's ant and its ring
    /// left out; on the guiding light about halfway along it, the camera a little above an ant's eye, the light running
    /// from near the lens deep into the picture, a large thing of this nest by the way to one side as the foreground subject.
    /// Rendered at 3848×2722 whatever the window (the camera draws into a texture of that size for the whole run; the Mac's
    /// screen holds no such window), 50° high as the eye shots (SceneShots.AntEye), so the frame is page 39's.
    /// Several candidates per nest: the large things beside the way in its middle stretch, each from near and low, from
    /// a little further and higher, and from further and higher still looking a little down; and one calibration frame,
    /// the eye shot SceneShots takes halfway (page 37/39's pose in the blue forest). Every pose goes into poses.json, so any
    /// candidate can be rendered again: -heroposes &lt;poses.json&gt; renders those poses (of this nest) instead.
    /// -herosize WxH another size (quick looks). Nothing here runs in play.
    /// </summary>
    public static class HeroShots
    {
        const float EyeHeight = 0.38f;     // an ant's eye above its feet (SceneShots.AntEye)
        const float Fov = 50f;             // the eye shots' lens, high (page 39's frame is theirs, cropped to √2)
        const float ShotMoment = 31.5f;    // the moment every still is taken at (SceneShots, NestClock)
        // models made on 11-05 not yet checked in the game (their colours may come out patchy): last as subjects
        static readonly HashSet<string> Unchecked = new HashSet<string>
            { "ash_debris", "fire_moss", "gallery_stump", "larch_sapling", "slippery_jack", "resin_stump" };
        // a nest's own things lying flat on its floor (SceneShots.LookDown): not a subject standing beside the way
        static readonly HashSet<string> Flat = new HashSet<string> { "BittenLeaf", "LeafBits", "AshDrift", "PineNeedles", "StarMoss", "SlateSlabs" };

        class Pose
        {
            public string name, subject = "", side = "";
            public Vector2 subjectAt, ant;
            public float subjectH, subjectW, along, height, pitch, yaw, fov = Fov, dist, antHeading;
            public Vector3 cam;
            public bool cal;   // the calibration frame: the ant walks in first, as SceneShots does
        }

        class Subject
        {
            public string kind;
            public Vector2 pos;
            public float h, w, along, off, score;
            public int k, side;   // nearest track point; +1 right of the way (looking along it), -1 left
            public bool landmark;
        }

        public static IEnumerator Run(Game game, string dir)
        {
            Directory.CreateDirectory(dir);
            int W = 3848, H = 2722;
            string size = Game.Arg("-herosize");
            if (size != null)
            {
                string[] wh = size.ToLowerInvariant().Split('x');
                if (wh.Length == 2 && int.TryParse(wh[0], out int w) && int.TryParse(wh[1], out int h) && w > 63 && h > 63) { W = w; H = h; }
            }
            string world = Nest();
            game.demo = true;
            game.demoKeys = null;
            game.hud.SetStatsVisible(false);
            game.hud.SetHelpVisible(false);
            if (game.LabNest != null) game.LabNest.Hold = true;   // (no chapter card)
            List<Vector2> track = game.LabNest?.Track;
            if (track == null || track.Count < 8)
            {
                File.WriteAllText(Path.Combine(dir, "done.txt"), "no glowing way in " + world + "\n");
                Debug.LogWarning("[AntGarden] heroshots: no glowing way here");
                Application.Quit();
                yield break;
            }
            yield return new WaitForSeconds(3f);   // shaders compile, the NPCs spread out

            // the camera draws into the still's own size from now on (so whatever sizes itself by the camera's pixels, the
            // threads, the lamps, the points' least size, does it for the still)
            Camera cam = game.cam;
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "HeroShots", antiAliasing = 1 };
            rt.Create();
            var read = new Texture2D(W, H, TextureFormat.RGB24, false);
            float fov0 = cam.fieldOfView;
            cam.targetTexture = rt;
            cam.ResetAspect();
            game.hud.canvas.enabled = false;
            // (the story spots' golden rings are the game's markers, not the nest's: out of the stills too)
            foreach (StorySlot sl in game.world.slots) if (sl.marker != null) sl.marker.SetActive(false);

            List<Pose> poses;
            string posesFile = Game.Arg("-heroposes");
            if (!string.IsNullOrEmpty(posesFile)) poses = ReadPoses(game, posesFile, world);
            else poses = Plan(game, world, cam.aspect);
            Debug.Log($"[AntGarden] heroshots: {poses.Count} poses in {world} at {W}x{H}");

            var json = new StringBuilder();
            int n = 0;
            foreach (Pose p in poses)
            {
                if (p.cal) yield return WalkIn(game);
                else
                {
                    game.rig.manual = true;
                    game.player.Place(p.ant.x, p.ant.y, p.antHeading);
                }
                game.rig.manual = true;
                game.player.SetVisible(false);
                game.SetRingVisible(false);
                game.hud.canvas.enabled = false;
                if (p.cal) EyePose(game, p);
                cam.fieldOfView = p.fov;
                Quaternion rot = Quaternion.Euler(-p.pitch, p.yaw, 0f);
                cam.transform.SetPositionAndRotation(p.cam, rot);
                // a moment for the afterglow, the pulses and the ants to take the new place
                for (float t = 0; t < 1.2f; t += Time.unscaledDeltaTime)
                {
                    cam.transform.SetPositionAndRotation(p.cam, rot);
                    HideAnts(game, p.cam, rot * Vector3.forward);
                    yield return null;
                }
                yield return SceneShots.ShellSettles();   // the plants' fine splats made for this view
                NestClock.Fix(ShotMoment);
                game.SettleSpores(ShotMoment);
                cam.transform.SetPositionAndRotation(p.cam, rot);
                HideAnts(game, p.cam, rot * Vector3.forward);
                yield return null;   // a frame for what moves on the CPU to take the moment
                HideAnts(game, p.cam, rot * Vector3.forward);
                yield return new WaitForEndOfFrame();
                RenderTexture before = RenderTexture.active;
                RenderTexture.active = rt;
                read.ReadPixels(new Rect(0, 0, W, H), 0, 0, false);
                read.Apply(false);
                RenderTexture.active = before;
                string file = p.name + ".png";
                File.WriteAllBytes(Path.Combine(dir, file), read.EncodeToPNG());
                NestClock.Release();
                game.ResumeSpores();
                json.Append(n++ == 0 ? "" : ",\n").Append(Json(p, world, file));
                File.WriteAllText(Path.Combine(dir, "poses.json"), Head(world, W, H, track) + json + "\n  ]\n}\n");
                Debug.Log($"[AntGarden] heroshots: {file} · {p.subject} {p.side} · {p.along:P0} along · {p.dist:F1} away · camera {p.height:F2} up, pitch {p.pitch:F0}°");
            }
            cam.targetTexture = null;
            cam.ResetAspect();
            cam.fieldOfView = fov0;
            rt.Release();
            File.WriteAllText(Path.Combine(dir, "done.txt"), $"{world} {n} stills\n");
            Debug.Log("[AntGarden] heroshots done");
            Application.Quit();
        }

        // ---------------------------------------------------------------- where to stand

        /// <summary>The candidates: the large things by the way in its middle stretch, each from four places on the way
        /// before it: the light running ahead from the lens, the thing to one side, its top just under the frame's top
        /// third (low and looking up as page 39, a little higher, higher still looking a little down), and once near, cut
        /// by the frame's side as page 39's spire.</summary>
        static List<Pose> Plan(Game game, string world, float aspect)
        {
            List<Vector2> t = game.LabNest.Track;
            var cum = new float[t.Count];
            for (int i = 1; i < t.Count; i++) cum[i] = cum[i - 1] + (t[i] - t[i - 1]).magnitude;
            float length = cum[t.Count - 1];
            // page 37 and 39 (the blue forest): the eye shot halfway, the ant set at the middle point and walked on; what
            // it sees (to some 16 ahead) is not taken again
            int m = t.Count / 2;
            float seenFrom = cum[m] - 4f, seenTo = cum[m] + 12f;
            bool blue = world == "blue";
            float lo = blue ? 0.2f : 0.28f, hi = blue ? 0.84f : 0.74f;
            // -heroalong 0.3-0.8: another stretch of the way; -herokinds a,b,c: only these kinds, the first first
            string[] range = (Game.Arg("-heroalong") ?? "").Split('-');
            if (range.Length == 2 && float.TryParse(range[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float lo2)
                && float.TryParse(range[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float hi2) && hi2 > lo2) { lo = lo2; hi = hi2; }
            var only = new List<string>();
            foreach (string k in (Game.Arg("-herokinds") ?? "").Split(',')) if (k.Trim().Length > 0) only.Add(k.Trim());

            var subjects = new List<Subject>();
            var landmarks = new List<Vector2>();
            foreach (var (_, at, _) in game.LabNest.Objects) landmarks.Add(at);
            void Consider(string kind, Vector2 pos, float h, float w)
            {
                int rank = only.IndexOf(kind);
                if (only.Count > 0 && rank < 0) return;
                if ((h < (only.Count > 0 ? 0.4f : 0.8f) && !(w >= 2.4f && h >= 0.45f)) || h > 7f || Flat.Contains(kind)) return;
                Nearest(t, cum, pos, out int k, out float along, out float off, out int side);
                if (along < length * lo || along > length * hi) return;
                if (off > 7.5f || off - w * 0.45f < 0.25f) return;   // (far from the way, or on it)
                if (blue && along > seenFrom && along < seenTo) return;
                var s = new Subject { kind = kind, pos = pos, h = h, w = w, along = along, off = off, side = side, k = k };
                foreach (Vector2 l in landmarks) s.landmark |= (l - pos).sqrMagnitude < 0.36f;
                // (a thing 1.2 to 3 high stands beside the way best as a subject: page 39's mushroom; the nest's landmarks
                // are its own)
                float fit = h < 1.2f ? h / 1.2f : h > 3f ? 3f / h : 1f;
                s.score = fit * 3f + Mathf.Min(w, 5f) * 0.2f + (s.landmark ? 2f : 0f)
                    - Mathf.Abs(along / length - 0.5f) * 4f - Mathf.Max(0f, off - 3.5f) * 0.5f - (Unchecked.Contains(kind) ? 6f : 0f)
                    - (rank > 0 ? rank * 0.8f : 0f);
                subjects.Add(s);
            }
            foreach (PlantInstance pi in game.world.plantInstances)
            {
                if (pi.t == null || pi.plant == null || pi.far || pi.exhibit) continue;
                float h = pi.t.lossyScale.y;   // (a plant's prefab stands 1 high: RuntimeRefs.PlantRef)
                Consider(pi.plant.name, new Vector2(pi.t.position.x, pi.t.position.z), h, h * Mathf.Max(pi.plant.size.x, pi.plant.size.z));
            }
            foreach (var (kind, pos, height) in SolidThings.Owned) Consider(kind, pos, height, height);
            subjects.Sort((a, b) => b.score.CompareTo(a.score));
            // the best few, each at its own place along the way (4.5 apart at least), no more than two of a kind
            var chosen = new List<Subject>();
            var kinds = new Dictionary<string, int>();
            int want = int.TryParse(Game.Arg("-heromax"), out int most) ? most : blue ? 7 : 5;
            foreach (Subject s in subjects)
            {
                bool near = false;
                foreach (Subject c in chosen) near |= Mathf.Abs(c.along - s.along) < 4.5f;
                kinds.TryGetValue(s.kind, out int same);
                if (near || same >= 2) continue;
                kinds[s.kind] = same + 1;
                chosen.Add(s);
                if (chosen.Count >= want) break;
            }
            chosen.Sort((a, b) => a.along.CompareTo(b.along));
            var log = new StringBuilder($"[AntGarden] heroshots: {subjects.Count} large things by the way in {world} ({length:F0} long); chosen:");
            foreach (Subject s in chosen) log.Append($" {s.kind} {s.h:F1}h {s.w:F1}w {s.along / length:P0} {(s.side > 0 ? "R" : "L")} {s.off:F1} off{(s.landmark ? " landmark" : "")};");
            Debug.Log(log.ToString());
            var all = new StringBuilder("[AntGarden] heroshots: the best large things:");
            for (int a = 0; a < Mathf.Min(30, subjects.Count); a++)
                all.Append($" {subjects[a].kind} {subjects[a].h:F1}h {subjects[a].along / length:P0} {(subjects[a].side > 0 ? "R" : "L")} {subjects[a].off:F1}off {subjects[a].score:F1};");
            Debug.Log(all.ToString());

            var poses = new List<Pose>();
            // the calibration frame: SceneShots' halfway eye shot (page 37/39 in the blue forest)
            poses.Add(new Pose { name = "cal_eye_halfway", cal = true, subject = "(SceneShots halfway eye)", along = cum[m] / length });
            float tanV = Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad), tanH = tanV * aspect;
            float topAt = Mathf.Atan(0.26f * tanV) * Mathf.Rad2Deg;   // the thing's top this far above the frame's middle (page 39: 0.22 of the half frame)
            int si = 0;
            foreach (Subject s in chosen)
            {
                si++;
                float sGround = game.world.Height(s.pos.x, s.pos.y), wayGround = game.world.WalkHeight(t[s.k].x, t[s.k].y);
                var variants = new (string tag, float height, float pitch, float x, bool edge)[]
                {
                    ("low", 1.35f, 7f, 0.55f, false),
                    ("mid", 1.8f, 4f, 0.52f, false),
                    ("down", 2.5f, -3f, 0.5f, false),
                    ("edge", 1.5f, 6f, 0.74f, true),
                };
                foreach (var v in variants)
                {
                    float up = EyeHeight * v.height;
                    float rise = Mathf.Max(0.2f, sGround + s.h - wayGround - up);
                    float dist = v.edge ? Mathf.Max(1.6f * s.h, s.off * 1.35f, 2.4f) : rise / Mathf.Tan((v.pitch + topAt) * Mathf.Deg2Rad);
                    dist = Mathf.Clamp(dist, 2.4f, 12f);
                    // the camera on the way before the thing, so it stands ahead, within 45° of the way's line
                    float ahead = Mathf.Max(Mathf.Sqrt(Mathf.Max(0f, dist * dist - s.off * s.off)), s.off * 1.05f, 1.5f);
                    int i0 = PointAlong(cum, s.along - ahead), i = i0;
                    // (nothing standing, nor a bank, between the lens and the thing: else a step or two along the way)
                    foreach (int di in new[] { 0, -1, 1, -2, 2, -3 })
                    {
                        int j = Mathf.Clamp(i0 + di, 0, t.Count - 1);
                        float eyeY = game.world.WalkHeight(t[j].x, t[j].y) + up;
                        if (InSight(game, t[j], eyeY, s.pos, sGround + s.h * 0.5f)) { i = j; break; }
                    }
                    Vector2 c = t[i];
                    if (cum[i] >= s.along - 0.5f) continue;   // (the way's start: no room before it)
                    if (blue && cum[i] > cum[m] - 10f && cum[i] < cum[m] + 10f) continue;   // (standing where page 39 stood)
                    // looking along the way (to its point 12 ahead), turned so the thing stands at x of the half frame
                    Vector2 aheadPt = t[PointAlong(cum, cum[i] + 12f)] - c;
                    if (aheadPt.sqrMagnitude < 1f) continue;
                    float yawWay = Mathf.Atan2(aheadPt.x, aheadPt.y) * Mathf.Rad2Deg;
                    Vector2 toS = s.pos - c;
                    float bearing = Mathf.DeltaAngle(yawWay, Mathf.Atan2(toS.x, toS.y) * Mathf.Rad2Deg);
                    float onScreen = Mathf.Atan(v.x * tanH) * Mathf.Rad2Deg * Mathf.Sign(bearing == 0 ? s.side : bearing);
                    float turn = Mathf.Clamp(bearing - onScreen, v.edge ? -20f : -15f, v.edge ? 20f : 15f);
                    float yaw = yawWay + turn;
                    float ground = game.world.WalkHeight(c.x, c.y);
                    var fwd = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
                    Vector2 ant = c - fwd * 0.45f;   // (the ant under and just behind the lens, as in the eye shots)
                    if (!game.world.SnapToWalkable(ant.x, ant.y, 0.9f, out Vector2 snapped)) snapped = ant;
                    poses.Add(new Pose
                    {
                        name = $"h{si:00}_{v.tag}_{Clean(s.kind)}",
                        subject = s.kind, subjectAt = s.pos, subjectH = s.h, subjectW = s.w,
                        side = Mathf.Sign(bearing - turn) > 0 ? "right" : "left",
                        along = cum[i] / length, height = up, pitch = v.pitch, yaw = yaw, dist = toS.magnitude,
                        cam = new Vector3(c.x, ground + up, c.y), ant = snapped, antHeading = Mathf.Atan2(fwd.x, fwd.y),
                    });
                }
            }
            return poses;
        }

        /// <summary>True when no plant standing up, nor the ground rising, is between a lens at from (eyeY high) and the
        /// thing at to (its middle toY high).</summary>
        static bool InSight(Game game, Vector2 from, float eyeY, Vector2 to, float toY)
        {
            Vector2 d = to - from;
            float len = d.magnitude;
            if (len < 1e-3f) return true;
            d /= len;
            for (float u = 0.08f; u < 0.92f; u += 0.04f)
            {
                Vector2 q = from + d * (len * u);
                if (game.world.Height(q.x, q.y) > Mathf.Lerp(eyeY, toY, u) + 0.05f) return false;
            }
            foreach (Placement pl in game.world.placements)
            {
                if (pl.height < 0.6f) continue;
                var p = new Vector2(pl.x, pl.z);
                if ((p - to).sqrMagnitude < 0.09f) continue;   // the thing itself
                float along = Vector2.Dot(p - from, d);
                if (along < 0.3f || along > len - 0.6f) continue;
                if (Mathf.Abs(d.x * (p.y - from.y) - d.y * (p.x - from.x)) < Mathf.Max(0.35f, pl.height * 0.3f)) return false;
            }
            return true;
        }

        /// <summary>The ant set at the way's middle point and walked on for 1.3 s, the camera behind it as in play
        /// (SceneShots: the halfway spot).</summary>
        static IEnumerator WalkIn(Game game)
        {
            List<Vector2> t = game.LabNest.Track;
            int m = t.Count / 2;
            game.rig.manual = false;
            DemoMode.PlaceFacing(game, t[m], t[Mathf.Min(t.Count - 1, m + 6)]);
            DemoMode.Shot(game, game.cfg.camera.distance, game.cfg.camera.pitch);
            game.demoKeys = new Vector2(0, 1f);
            for (float s = 0; s < 1.3f; s += Time.deltaTime) yield return null;
            game.demoKeys = Vector2.zero;
            yield return SceneShots.ShellSettles();
            game.demoKeys = null;
        }

        /// <summary>The eye shot's pose from where the ant now stands (SceneShots.AntEye): just above its head, looking a
        /// little up, turned toward whichever way near ahead is clearest.</summary>
        static void EyePose(Game game, Pose p)
        {
            AntController ant = game.player;
            float bestYaw = ant.heading, bestClear = -1;
            for (int k = 0; k < 9; k++)
            {
                float yaw = ant.heading + (k % 2 == 0 ? 1 : -1) * ((k + 1) / 2) * 0.3f;
                float clear = Clearance(game, ant.Position, yaw);
                if (clear > bestClear + 0.5f) { bestClear = clear; bestYaw = yaw; }
            }
            Vector3 fwd = new Vector3(Mathf.Sin(bestYaw), 0, Mathf.Cos(bestYaw));
            p.cam = ant.Position + fwd * 0.45f + Vector3.up * EyeHeight;
            p.yaw = bestYaw * Mathf.Rad2Deg;
            p.pitch = Mathf.Atan(0.14f) * Mathf.Rad2Deg;
            p.height = EyeHeight;
            p.ant = new Vector2(ant.Position.x, ant.Position.z);
            p.antHeading = ant.heading;
        }

        /// <summary>How far the view runs along a direction before a plant, a rock or the ground fills it (SceneShots).</summary>
        static float Clearance(Game game, Vector3 from, float yaw)
        {
            var dir = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw));
            float y0 = from.y + 0.38f;
            for (float d = 0.6f; d < 8f; d += 0.3f)
            {
                Vector2 q = new Vector2(from.x, from.z) + dir * d;
                if (game.world.Height(q.x, q.y) > y0 + d * 0.14f - 0.1f) return d;
                foreach (Placement pl in game.world.placements)
                {
                    if (pl.height < 0.3f) continue;
                    float dx = pl.x - q.x, dz = pl.z - q.y, r = Mathf.Max(0.5f, pl.height * 0.35f);
                    if (dx * dx + dz * dz < r * r) return d;
                }
            }
            return 8f;
        }

        /// <summary>Ants near the lens or in the picture step out of it (every frame: an NPC shows itself again as it walks).</summary>
        static void HideAnts(Game game, Vector3 eye, Vector3 fwd)
        {
            game.player.SetVisible(false);
            foreach (NpcAnt n in game.npcs)
            {
                Vector3 d = n.ant.Position - eye;
                if (d.magnitude < 2.5f || (d.magnitude < 18f && Vector3.Dot(d, fwd) > 0f)) n.ant.SetVisible(false);
            }
        }

        // ---------------------------------------------------------------- the way

        static void Nearest(List<Vector2> t, float[] cum, Vector2 p, out int k, out float along, out float off, out int side)
        {
            k = 0; along = 0; off = float.MaxValue; side = 1;
            for (int i = 0; i + 1 < t.Count; i++)
            {
                Vector2 a = t[i], ab = t[i + 1] - a;
                float u = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
                float d = (a + ab * u - p).magnitude;
                if (d >= off) continue;
                off = d; k = u < 0.5f ? i : i + 1; along = cum[i] + (cum[i + 1] - cum[i]) * u;
                side = ab.x * (p.y - a.y) - ab.y * (p.x - a.x) < 0 ? 1 : -1;   // (x right of z: a negative cross is the right)
            }
        }

        static int PointAlong(float[] cum, float dist)
        {
            for (int i = 1; i < cum.Length; i++) if (cum[i] >= dist) return i;
            return cum.Length - 1;
        }

        static string Nest()
        {
            string s = Game.Selection ?? "";
            return s.Contains("@") ? s.Substring(s.LastIndexOf('@') + 1).Split('#')[0] : s.Replace(":", "_");
        }

        static string Clean(string s)
        {
            var b = new StringBuilder();
            foreach (char ch in s) b.Append(char.IsLetterOrDigit(ch) ? char.ToLowerInvariant(ch) : '_');
            return b.ToString();
        }

        // ---------------------------------------------------------------- poses.json

        static string F(float v) => v.ToString("0.####", CultureInfo.InvariantCulture);

        static string Head(string world, int w, int h, List<Vector2> track) =>
            "{\n  \"world\": \"" + world + "\",\n  \"selection\": \"" + (Game.Selection ?? "") + "\",\n  \"size\": [" + w + ", " + h + "],\n"
            + "  \"fov\": " + F(Fov) + ",\n  \"eye_height\": " + F(EyeHeight) + ",\n  \"poses\": [\n";

        static string Json(Pose p, string world, string file) =>
            "    { \"name\": \"" + p.name + "\", \"world\": \"" + world + "\", \"file\": \"" + file + "\", \"subject\": \"" + p.subject + "\", \"side\": \"" + p.side + "\",\n"
            + "      \"subject_xz\": [" + F(p.subjectAt.x) + ", " + F(p.subjectAt.y) + "], \"subject_h\": " + F(p.subjectH) + ", \"subject_w\": " + F(p.subjectW)
            + ", \"along\": " + F(p.along) + ", \"dist\": " + F(p.dist) + ",\n"
            + "      \"cam\": [" + F(p.cam.x) + ", " + F(p.cam.y) + ", " + F(p.cam.z) + "], \"height\": " + F(p.height) + ", \"yaw\": " + F(p.yaw)
            + ", \"pitch\": " + F(p.pitch) + ", \"fov\": " + F(p.fov) + ",\n"
            + "      \"ant\": [" + F(p.ant.x) + ", " + F(p.ant.y) + ", " + F(p.antHeading) + "] }";

        /// <summary>The poses of this nest in a poses.json (a run's, or edited: name, cam, yaw, pitch, fov, ant).</summary>
        static List<Pose> ReadPoses(Game game, string path, string world)
        {
            var poses = new List<Pose>();
            if (!(MiniJson.Parse(File.ReadAllText(path)) is Dictionary<string, object> root) || !(root.TryGetValue("poses", out object list) && list is List<object> items))
            {
                Debug.LogWarning("[AntGarden] heroshots: no poses in " + path);
                return poses;
            }
            string fileWorld = root.TryGetValue("world", out object fw) ? fw as string : null;
            float Num(object o) => o is double d ? (float)d : 0f;
            foreach (object o in items)
            {
                if (!(o is Dictionary<string, object> e)) continue;
                string w = e.TryGetValue("world", out object ew) ? ew as string : fileWorld;
                if (w != null && w != world) continue;
                if (!(e.TryGetValue("cam", out object co) && co is List<object> c && c.Count == 3)) continue;
                var p = new Pose
                {
                    name = e.TryGetValue("name", out object nm) ? nm as string : "pose" + poses.Count,
                    subject = e.TryGetValue("subject", out object sj) ? sj as string ?? "" : "",
                    side = e.TryGetValue("side", out object sd) ? sd as string ?? "" : "",
                    cam = new Vector3(Num(c[0]), Num(c[1]), Num(c[2])),
                    yaw = e.TryGetValue("yaw", out object y) ? Num(y) : 0f,
                    pitch = e.TryGetValue("pitch", out object pt) ? Num(pt) : 0f,
                    fov = e.TryGetValue("fov", out object fv) ? Num(fv) : Fov,
                    height = e.TryGetValue("height", out object hg) ? Num(hg) : 0f,
                    along = e.TryGetValue("along", out object al) ? Num(al) : 0f,
                    dist = e.TryGetValue("dist", out object di) ? Num(di) : 0f,
                };
                if (e.TryGetValue("subject_xz", out object sx) && sx is List<object> sxl && sxl.Count == 2) p.subjectAt = new Vector2(Num(sxl[0]), Num(sxl[1]));
                p.subjectH = e.TryGetValue("subject_h", out object sh) ? Num(sh) : 0f;
                p.subjectW = e.TryGetValue("subject_w", out object sw) ? Num(sw) : 0f;
                if (e.TryGetValue("ant", out object an) && an is List<object> a && a.Count == 3) { p.ant = new Vector2(Num(a[0]), Num(a[1])); p.antHeading = Num(a[2]); }
                else
                {
                    // (none given: under the lens, facing as it looks)
                    float yr = p.yaw * Mathf.Deg2Rad;
                    p.ant = new Vector2(p.cam.x - Mathf.Sin(yr) * 0.45f, p.cam.z - Mathf.Cos(yr) * 0.45f);
                    if (game.world.SnapToWalkable(p.ant.x, p.ant.y, 0.9f, out Vector2 snapped)) p.ant = snapped;
                    p.antHeading = yr;
                }
                // ("rebase": true, a pose moved by hand: the lens its height above the floor under it)
                if (e.TryGetValue("rebase", out object rb) && rb is bool again && again) p.cam.y = game.world.WalkHeight(p.cam.x, p.cam.z) + p.height;
                if (p.fov < 5f) p.fov = Fov;
                poses.Add(p);
            }
            return poses;
        }
    }
}
