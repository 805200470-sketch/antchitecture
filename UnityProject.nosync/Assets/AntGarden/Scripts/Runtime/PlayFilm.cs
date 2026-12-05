using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace AntGarden
{
    /// <summary>
    /// Film only (-playfilm &lt;dir&gt; -playplan &lt;plan.json&gt;, 11-19): the game as played, for the exhibition video's cuts
    /// from a filmed screen to the game itself. Each take starts where the filmed screen left off and goes on from there:
    /// through the ant's own eyes as in the headset (eye: VRPlayer's eyes, 0.34 above the feet, the body hidden), as in play
    /// (play), turning on the spot (turn) or with the camera circling a point (orbit). On the way the ant may greet another
    /// (greetAt: an ant that has something to say comes up, antennae touch, its line shows), read a visitor's thing (readAt,
    /// or a take made for one thing: its card opens with the visitor's own words) and climb a bank (climbAt). Of the
    /// screen's words only the minimap, the prompt, an ant's line and a visitor's card or story slot, the prompts worded for
    /// the pad. Frame-exact at 30 a second, 1920×1080, into &lt;dir&gt;/&lt;take&gt;/f00000.jpg (Tools/frames_to_video.sh).
    /// A take with probe poses (or a sweep along the glowing ways) takes one still per pose instead (&lt;dir&gt;/&lt;take&gt;/p000.jpg)
    /// and writes probe.json: each pose and where the minimap's arrow stood, to find the spot a filmed screen shows; with
    /// the visitors' things (their numbers, feet and ways) and the glowing ways. Nothing here runs in play.
    /// </summary>
    public static class PlayFilm
    {
        const int Fps = DemoMode.Fps;
        static readonly WaitForEndOfFrame end = new WaitForEndOfFrame();
        static readonly string[] Words = { "Minimap", "Prompt", "Line", "VisitorCard", "SlotPanel" };

        [Serializable] public class Plan { public Take[] takes; }

        [Serializable]
        public class Take
        {
            public string name = "take";
            public string cam = "eye";          // eye | play | turn | orbit
            public float[] at;                  // where the ant stands: x, z (world); else along the main way
            public float yaw;                   // degrees, the way it faces (0 along +z, 90 along +x)
            public float along;                 // (no at) this far along the main way, facing along it (back: facing back)
            public float alongFrac = -1f;       // or this share of the main way's length (0..1)
            public bool back;
            public int thing = -1;              // a visitor's thing (its number): the take starts approach units before it on
            public float approach = 7f;         // its way, facing it, and it is read once the ant is there
            public float seconds = 12f;
            public string walk = "way";         // way: on along the nearest glowing way, the way it faces; ahead: on along
                                                // the canyon; path: through path's points; none
            public float[] path;                // x0, z0, x1, z1, ...
            public float pace = 1f;             // of the walking speed
            public float startWalk = 0.3f;      // seconds standing before it walks off
            public float pitch = 4f;            // eye, turn: the eyes this many degrees up
            public float pitchFrom = 999f;      // eye, turn: looking this far up at the start (a filmed headset looking up), easing
            public float pitchEase = 3f;        // to pitch over this many seconds
            public float turnRate = 2.4f;       // eye: how quickly the head turns and tilts to where it looks (per second)
            public float tail = -1f;            // after a greeting or a reading is done, this many seconds more, then the take ends
            public float readGap = 1f;          // the card opens this far beyond the thing's reach
            public bool noLines;                // no ant's or memory plant's line in this take (a card's take)
            public float climbSlant = 0.5f;     // up the bank: this much sideways, the rest forward
            public bool climbStop;              // after the climb it stays on top (else it walks on)
            public float approachSide = 1f;     // a thing's take: come along its way from before it (+1) or after it (-1)
            public float fov = 62f;             // vertical: eye, turn, orbit
            public float eyeHeight = 0.34f;     // above the feet (VRPlayer)
            public float sway = 0.8f;           // eye: the head's small drift, degrees
            public float distance = -1f;        // play: the camera's distance (else as in play)
            public float camPitch = 999f;       // play: its pitch (else as in play)
            public float camYaw;                // play: the camera this far round from behind the ant (degrees; - : the ant faces right
                                                // in frame), as a player's drag; it eases back behind once the ant walks on
            public float friendAt = -1f;        // greeting: the ant greeted brought this far ahead (else the nearest ahead, or one 3.6 ahead)
            public bool camHold;                // play: the camera kept where it looks from while the ant greets or reads (else it eases
                                                // round behind the ant walking up, and the ant greeted is hidden behind it)
            public float greetAt = -1f;         // seconds: an ant that has something to say greeted
            public float greetHold = 5f;
            public float greetReach = 1.15f;    // how close the two come (heads about an antenna apart)
            public float readAt = -1f;          // seconds: the nearest visitor's thing ahead read
            public float readHold = 8f;
            public float climbAt = -1f;         // seconds: up the bank beside it (as far as the ant may climb)
            public float climbSeconds = 4f;
            public float climbSide;             // +1 its right, -1 its left, 0 the nearer wall
            public float[] center;              // orbit: x, z (else the thing, else where the ant stands)
            public float radius = 5f, height = 1.4f, lookUp = 0.6f, turns = 1f, startDeg;
            public float turnDeg = 360f;        // turn: how far round
            public float[] probe;               // stills: x, z, yaw, x, z, yaw, ...
            public float sweep;                 // stills along every glowing way, every this many units, both ways
            public bool ui = true;
        }

        public static IEnumerator Run(Game game, string dir)
        {
            Directory.CreateDirectory(dir);
            while (!game.Ready) yield return null;
            string planFile = Game.Arg("-playplan");
            Plan plan = null;
            try { if (planFile != null && File.Exists(planFile)) plan = JsonUtility.FromJson<Plan>(File.ReadAllText(planFile)); }
            catch (Exception e) { Debug.LogError("[AntGarden] play film: plan unreadable: " + e.Message); }
            if (plan == null || plan.takes == null || plan.takes.Length == 0)
            {
                Debug.LogError("[AntGarden] play film: no takes (-playplan <plan.json>)");
                Time.captureFramerate = 0;
                Application.Quit(3);
                yield break;
            }
            StoryFilm.Begin(game);
            Pad.FilmWords();
            Camera cam = game.cam;
            float fov0 = cam.fieldOfView, near0 = cam.nearClipPlane;
            yield return StoryFilm.Settle(4f);   // shaders compile, the ants spread out, the minimap is drawn
            foreach (Take t in plan.takes)
            {
                Debug.Log($"[AntGarden] play film: {t.name} ({t.cam}) in {Game.Selection}");
                string sub = Path.Combine(dir, t.name);
                Directory.CreateDirectory(sub);
                if ((t.probe != null && t.probe.Length >= 3) || t.sweep > 0f) yield return Probe(game, sub, t);
                else yield return Shoot(game, sub, t);
                cam.fieldOfView = fov0;
                cam.nearClipPlane = near0;
                game.rig.manual = false;
                game.player.SetVisible(true);
                game.SetRingVisible(true);
                game.demoMove = Vector2.zero;
                game.demoFast = false;
                LensBack();
            }
            File.WriteAllText(Path.Combine(dir, "done.txt"), "ok\n");
            Debug.Log("[AntGarden] play film: done");
            Time.captureFramerate = 0;
            Application.Quit();
        }

        // ---------------------------------------------------------------- one take

        static IEnumerator Shoot(Game game, string sub, Take t)
        {
            Camera cam = game.cam;
            AntController ant = game.player;
            Uploads up = game.Visitors;
            int thing = t.thing >= 0 && up != null ? up.IndexOf(t.thing) : -1;
            if (t.thing >= 0 && thing < 0) Debug.LogWarning($"[AntGarden] play film: no visitor's thing #{t.thing} here");
            (Vector2 at, float heading) = Start(game, t, up, thing);
            bool eye = t.cam == "eye" || t.cam == "turn", orbit = t.cam == "orbit", turn = t.cam == "turn";
            game.rig.manual = eye || orbit;
            Place(game, at, heading);
            if (!game.rig.manual)
            {
                DemoMode.Shot(game, t.distance > 0f ? t.distance : game.cfg.camera.distance, t.camPitch < 900f ? t.camPitch : game.cfg.camera.pitch);
                if (Mathf.Abs(t.camYaw) > 0.01f) game.rig.Nudge(t.camYaw * Mathf.Deg2Rad);
            }
            ant.SetVisible(!eye);
            game.SetRingVisible(!eye);   // (the ring round its feet: an arc along the frame's foot from inside it)
            if (eye || orbit) { cam.fieldOfView = t.fov; cam.nearClipPlane = eye ? 0.02f : 0.05f; }
            Vector2 centre = t.center != null && t.center.Length >= 2 ? new Vector2(t.center[0], t.center[1])
                : thing >= 0 && orbit ? Flat(up.FootOf(thing)) : at;
            float centreY = game.world.Height(centre.x, centre.y);
            // orbit: the camera's height round the whole circle, made once and eased (11-20: held to the ground under it
            // frame by frame, it jolted up and down over every bank, "镜头太卡顿"): the highest ground within 20° either
            // side, eased over 8°, never below the ground itself
            float[] ring = null;
            const int RingN = 720;
            if (orbit)
            {
                var raw = new float[RingN];
                for (int i = 0; i < RingN; i++)
                {
                    float a = i * Mathf.PI * 2f / RingN;
                    Vector2 c = centre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * t.radius;
                    raw[i] = Mathf.Max(game.world.Height(c.x, c.y), centreY);
                }
                int reach = RingN * 20 / 360;
                var high = new float[RingN];
                for (int i = 0; i < RingN; i++)
                {
                    float m = float.MinValue;
                    for (int j = -reach; j <= reach; j++) m = Mathf.Max(m, raw[(i + j + RingN) % RingN]);
                    high[i] = m;
                }
                ring = new float[RingN];
                float sigma = RingN * 8f / 360f;
                int span = Mathf.CeilToInt(sigma * 3f);
                for (int i = 0; i < RingN; i++)
                {
                    float sum = 0f, ws = 0f;
                    for (int j = -span; j <= span; j++)
                    {
                        float w = Mathf.Exp(-0.5f * j * j / (sigma * sigma));
                        sum += high[(i + j + RingN) % RingN] * w;
                        ws += w;
                    }
                    ring[i] = Mathf.Max(sum / ws, raw[i]);
                }
                // (for checks: the ground round the circle and the camera's eased height over it, ring.json)
                var rj = new StringBuilder("{\"centreY\": ");
                rj.Append(centreY.ToString("F3", CultureInfo.InvariantCulture)).Append(", \"raw\": [");
                for (int i = 0; i < RingN; i++) rj.Append(i > 0 ? "," : "").Append(raw[i].ToString("F3", CultureInfo.InvariantCulture));
                rj.Append("], \"ring\": [");
                for (int i = 0; i < RingN; i++) rj.Append(i > 0 ? "," : "").Append(ring[i].ToString("F3", CultureInfo.InvariantCulture));
                rj.Append("]}");
                File.WriteAllText(Path.Combine(sub, "ring.json"), rj.ToString());
            }
            float RingY(float a)
            {
                float f = Mathf.Repeat(a / (Mathf.PI * 2f), 1f) * RingN;
                int i0 = Mathf.FloorToInt(f) % RingN;
                return Mathf.Lerp(ring[i0], ring[(i0 + 1) % RingN], f - Mathf.Floor(f));
            }
            float eyeY = 0f, yawDeg = heading * Mathf.Rad2Deg, pitchNow = t.pitchFrom < 900f ? t.pitchFrom : t.pitch;
            void Words() { if (t.ui) FilmScreen.OnlyWords(game, PlayFilm.Words); else FilmScreen.Ui(game, false); }
            void Frame(float time, bool snap, Vector3? lookAt, int k, int n)
            {
                if (orbit)
                {
                    float a = (t.startDeg + 360f * t.turns * Edges(k / (float)Mathf.Max(1, n - 1))) * Mathf.Deg2Rad;
                    Vector2 c = centre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * t.radius;
                    float y = RingY(a) + t.height;
                    var p = new Vector3(c.x, y, c.y);
                    cam.transform.SetPositionAndRotation(p, Quaternion.LookRotation(new Vector3(centre.x, centreY + t.lookUp, centre.y) - p));
                    return;
                }
                if (!eye) return;
                float want = turn ? heading * Mathf.Rad2Deg + t.turnDeg * Edges(time / Mathf.Max(0.1f, t.seconds))
                    : lookAt.HasValue ? Mathf.Atan2(lookAt.Value.x - ant.Position.x, lookAt.Value.z - ant.Position.z) * Mathf.Rad2Deg
                    : ant.heading * Mathf.Rad2Deg;
                float pitch = t.pitchFrom < 900f ? Mathf.Lerp(t.pitchFrom, t.pitch, Mathf.SmoothStep(0f, 1f, time / Mathf.Max(0.1f, t.pitchEase))) : t.pitch;
                if (lookAt.HasValue)
                {
                    Vector3 d = lookAt.Value - (ant.Position + Vector3.up * t.eyeHeight);
                    pitch = Mathf.Clamp(Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -12f, 28f);
                }
                if (turn) { yawDeg = want; ant.heading = want * Mathf.Deg2Rad; }
                pitchNow = snap ? pitch : Mathf.Lerp(pitchNow, pitch, 1f - Mathf.Exp(-t.turnRate / Fps));
                Eye(game, t, ref eyeY, ref yawDeg, want, pitchNow, time, snap);
            }
            FilmScreen.Ui(game, true);   // (the words a probe put away come back: OnlyWords leaves hidden ones hidden)
            game.hud.HideLine();         // (and nothing left over from the take before: an ant's line, a visitor's card)
            up?.CloseCard();
            Words();
            Frame(0f, true, null, 0, 1);
            yield return StoryFilm.Settle(1.2f);
            yield return SceneShots.ShellSettles();
            yield return StoryFilm.Settle(0.3f);
            Place(game, at, heading);   // (it may have slid while the shell settled)
            Frame(0f, true, null, 0, 1);

            List<Vector2> way = WayOn(game, at, heading);
            int wi = 0;
            Vector2 dir = new Vector2(Mathf.Sin(heading), Mathf.Cos(heading));
            var path = new List<Vector2>();
            if (t.path != null) for (int i = 0; i + 1 < t.path.Length; i += 2) path.Add(new Vector2(t.path[i], t.path[i + 1]));
            int pi = 0;
            NpcAnt friend = null;
            // (a thing to circle or turn by is only looked at; read when readAt says so)
            int greet = t.greetAt >= 0f ? 0 : 3, read = t.readAt >= 0f || (thing >= 0 && !orbit && !turn) ? 0 : 3;
            float greetT = 0f, readT = 0f, climbT = 0f;
            float readFrom = thing >= 0 && t.readAt < 0f ? 0f : t.readAt;
            Vector2 climbDir = Vector2.zero;
            int n = Mathf.RoundToInt(t.seconds * Fps);
            var log = new StringBuilder();
            for (int k = 0; k < n; k++)
            {
                float time = k / (float)Fps;
                Application.targetFrameRate = -1;
                Pad.FilmWords();
                Vector2 pos = DemoMode.Pos(game);
                Vector2 move = Vector2.zero;
                Vector3? lookAt = null;
                bool busy = false;
                // the greeting: walk up to an ant that has something to say, touch antennae, its line shows
                if (greet == 0 && time >= t.greetAt)
                {
                    friend = Friend(game, pos, new Vector2(Mathf.Sin(ant.heading), Mathf.Cos(ant.heading)), t.friendAt);
                    greet = friend != null ? 1 : 3;
                    log.Append(friend != null ? $"{k} greet: an ant at {Flat(friend.ant.Position)}\n" : $"{k} greet: no ant with a line\n");
                }
                if (greet == 1)
                {
                    busy = true;
                    Vector2 d = Flat(friend.ant.Position) - pos;
                    lookAt = friend.ant.Position + Vector3.up * 0.2f;
                    if (d.magnitude <= t.greetReach) { up?.CloseCard(); Greet(game, friend); greet = 2; log.Append($"{k} greet: antennae touch at {d.magnitude:F2}\n"); }
                    else { move = d.normalized * (d.magnitude > 2.6f ? 1f : 0.55f); if (k % 15 == 0) friend.Greet(ant); }   // (it waits there, facing the player)
                }
                else if (greet == 2)
                {
                    busy = true;
                    lookAt = friend.ant.Position + Vector3.up * 0.2f;
                    if ((greetT += 1f / Fps) >= t.greetHold) { greet = 3; log.Append($"{k} greet: done\n"); if (t.tail >= 0f) n = Mathf.Min(n, k + 1 + Mathf.RoundToInt(t.tail * Fps)); }
                }
                // the reading: walk up to a visitor's thing, touch it, its card opens
                if (!busy && read == 0 && time >= readFrom)
                {
                    if (thing < 0 && up != null) thing = ThingAhead(up, pos, new Vector2(Mathf.Sin(ant.heading), Mathf.Cos(ant.heading)));
                    read = thing >= 0 ? 1 : 3;
                    log.Append(thing >= 0 ? $"{k} read: #{up.NumberOf(thing)}\n" : $"{k} read: no visitor's thing near\n");
                }
                if (!busy && read == 1)
                {
                    busy = true;
                    Vector3 foot = up.FootOf(thing);
                    Vector2 d = Flat(foot) - pos;
                    lookAt = foot + Vector3.up * Mathf.Max(0.3f, up.TopOf(thing) * 0.45f);
                    if (d.magnitude - up.ReachOf(thing) <= t.readGap)
                    {
                        ant.PlayTalk();
                        ant.talkTimer = Mathf.Max(ant.talkTimer, 1.2f);
                        game.hud.HideLine();   // (a memory plant's story under the card: two boxes in one place)
                        up.Read(thing, game.hud);
                        read = 2;
                        log.Append($"{k} read: card open\n");
                    }
                    else move = d.normalized * (d.magnitude - up.ReachOf(thing) < 2f ? 0.5f : 1f);
                }
                else if (!busy && read == 2)
                {
                    busy = true;
                    Vector3 foot = up.FootOf(thing);
                    lookAt = foot + Vector3.up * Mathf.Max(0.3f, up.TopOf(thing) * 0.45f);
                    if (game.hud.LineShowing) game.hud.HideLine();
                    if ((readT += 1f / Fps) >= t.readHold) { read = 3; log.Append($"{k} read: done\n"); if (t.tail >= 0f) n = Mathf.Min(n, k + 1 + Mathf.RoundToInt(t.tail * Fps)); }
                }
                // walking on, or up the bank
                if (!busy && time >= t.startWalk && !turn && !orbit)
                {
                    if (t.climbAt >= 0f && time >= t.climbAt && climbT < t.climbSeconds)
                    {
                        if (climbT == 0f) { climbDir = Bank(game, pos, ant.heading, t.climbSide, t.climbSlant); log.Append($"{k} climb: toward {climbDir}\n"); }
                        climbT += 1f / Fps;
                        move = climbDir * t.pace;
                    }
                    else if (t.climbAt >= 0f && climbT >= t.climbSeconds && t.climbStop) move = Vector2.zero;   // (on top: it stays and looks)
                    else if (t.climbAt >= 0f && climbT >= t.climbSeconds) move = Ahead(game, pos, ref dir) * t.pace;   // (and walks on along the slope)
                    else if (t.walk == "way" && way.Count > 0)
                    {
                        StoryFilm.Steer(game, way, ref wi, t.pace);
                        move = game.demoMove;
                    }
                    else if (t.walk == "ahead") move = Ahead(game, pos, ref dir) * t.pace;
                    else if (t.walk == "path" && pi < path.Count)
                    {
                        while (pi < path.Count - 1 && (path[pi] - pos).sqrMagnitude < 1.5f * 1.5f) pi++;
                        Vector2 d = path[pi] - pos;
                        move = d.sqrMagnitude < 0.25f ? Vector2.zero : d.normalized * t.pace;
                    }
                }
                if (t.noLines && greet != 2 && game.hud.LineShowing) game.hud.HideLine();
                if (t.camHold && !game.rig.manual && (greet == 1 || greet == 2 || read == 1 || read == 2)) game.rig.Nudge(0f);   // (as a hand on the stick)
                game.demoMove = move;
                Frame(time, false, lookAt, k, n);
                Words();
                Lens(game, friend);
                if (k % 45 == 0 || (greet == 2 && greetT < 1.5f / Fps) || (read == 2 && readT < 1.5f / Fps)) log.Append($"{k} words: {WordsState(game)}\n");
                yield return end;
                FilmScreen.Save(Path.Combine(sub, $"f{k:00000}.jpg"));
                yield return null;
            }
            game.demoMove = Vector2.zero;
            File.WriteAllText(Path.Combine(sub, "take.txt"),
                $"{t.name} {t.cam} {n} frames, from ({at.x:F2}, {at.y:F2}) facing {heading * Mathf.Rad2Deg:F1}°, ended at {DemoMode.Pos(game)}\n" + log);
            Debug.Log($"[AntGarden] play film: {t.name} {n} frames");
        }

        /// <summary>Where a take starts: its own x, z and yaw; else approach units before its thing on its way, facing it;
        /// else this far along the main way, facing along it (or back).</summary>
        static (Vector2 at, float heading) Start(Game game, Take t, Uploads up, int thing)
        {
            if (t.at != null && t.at.Length >= 2) return (new Vector2(t.at[0], t.at[1]), t.yaw * Mathf.Deg2Rad);
            List<Vector2> w = game.LabNest.Track;
            if (thing >= 0)
            {
                Vector2 foot = Flat(up.FootOf(thing)), beside = up.BesideOf(thing);
                List<Vector2> way = Nearest(game, beside, out int i);
                // back along its way (the way one comes along it from the start of the main way: the lower index)
                // (approachSide -1: from after it, coming back along the way: what stood behind it is then in front)
                int j = i;
                if (t.approachSide >= 0f) for (float run = 0f; j > 0 && run < t.approach; j--) run += (way[j] - way[j - 1]).magnitude;
                else for (float run = 0f; j < way.Count - 1 && run < t.approach; j++) run += (way[j + 1] - way[j]).magnitude;
                Vector2 from = way[j];
                Vector2 d = foot - from;
                return (from, Mathf.Atan2(d.x, d.y));
            }
            float along = t.alongFrac >= 0f ? t.alongFrac * Length(w) : t.along;
            int a = StoryFilm.PointAlong(w, along), b = StoryFilm.PointAlong(w, along + 3f);
            if (b <= a) b = Mathf.Min(w.Count - 1, a + 1);
            Vector2 dd = w[b] - w[a];
            if (t.back) dd = -dd;
            return (w[a], Mathf.Atan2(dd.x, dd.y));
        }

        static void Place(Game game, Vector2 at, float heading)
        {
            if (!game.world.SnapToWalkable(at.x, at.y, 0.9f, out Vector2 p)) p = at;
            game.player.Place(p.x, p.y, heading);
        }

        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);

        static float Length(List<Vector2> pts)
        {
            float l = 0f;
            for (int i = 1; i < pts.Count; i++) l += (pts[i] - pts[i - 1]).magnitude;
            return l;
        }

        /// <summary>Slow in, slow out: a turn or a circle that starts and ends at rest, even in its middle.</summary>
        static float Edges(float u)
        {
            u = Mathf.Clamp01(u);
            const float e = 0.15f;   // the first and last 15 % ease
            float area = 1f - e;      // (the speed's integral: two half-ramps and the flat middle)
            float s;
            if (u < e) s = 0.5f * u * u / e;
            else if (u > 1f - e) { float v = 1f - u; s = area - 0.5f * v * v / e; }
            else s = 0.5f * e + (u - e);
            return s / area;
        }

        /// <summary>The headset's view: the eyes over the ant, its height eased (a bump must not jolt the view), turning
        /// after the way it goes, with the small drift of a head.</summary>
        static void Eye(Game game, Take t, ref float eyeY, ref float yawDeg, float wantYaw, float pitch, float time, bool snap)
        {
            Vector3 p = game.player.Position;
            float y = p.y + t.eyeHeight;
            eyeY = snap ? y : Mathf.Lerp(eyeY, y, 1f - Mathf.Exp(-6f / Fps));
            yawDeg = snap ? wantYaw : Mathf.LerpAngle(yawDeg, wantYaw, 1f - Mathf.Exp(-t.turnRate / Fps));
            float sy = t.sway * (0.6f * Mathf.Sin(time * 1.95f + 1.3f) + 0.4f * Mathf.Sin(time * 1.07f));
            float sp = t.sway * 0.5f * Mathf.Sin(time * 1.44f + 0.7f);
            game.cam.transform.SetPositionAndRotation(new Vector3(p.x, eyeY, p.z), Quaternion.Euler(-(pitch + sp), yawDeg + sy, 0f));
        }

        // ---------------------------------------------------------------- ways

        /// <summary>The glowing way nearest p, and the index of its point nearest p.</summary>
        static List<Vector2> Nearest(Game game, Vector2 p, out int at)
        {
            var ways = new List<List<Vector2>>();
            if (game.LabNest.Track != null) ways.Add(game.LabNest.Track);
            ways.AddRange(game.LabNest.Tracks);
            List<Vector2> best = null;
            float bd = float.MaxValue;
            at = 0;
            foreach (List<Vector2> w in ways)
                for (int i = 0; i < w.Count; i++)
                {
                    float d = (w[i] - p).sqrMagnitude;
                    if (d < bd) { bd = d; best = w; at = i; }
                }
            return best;
        }

        /// <summary>The glowing way nearest p, running the way heading faces, from its point nearest p on.</summary>
        static List<Vector2> WayOn(Game game, Vector2 p, float heading)
        {
            var f = new Vector2(Mathf.Sin(heading), Mathf.Cos(heading));
            List<Vector2> w = Nearest(game, p, out int i);
            var way = new List<Vector2>();
            if (w == null) return way;
            Vector2 along = w[Mathf.Min(w.Count - 1, i + 2)] - w[Mathf.Max(0, i - 2)];
            if (Vector2.Dot(along, f) >= 0f) for (int j = i; j < w.Count; j++) way.Add(w[j]);
            else for (int j = i; j >= 0; j--) way.Add(w[j]);
            return way;
        }

        /// <summary>On along the canyon as one walks it: of the ways a little left and right of the one it goes, the one
        /// with most floor ahead, turned to gently.</summary>
        static Vector2 Ahead(Game game, Vector2 pos, ref Vector2 dir)
        {
            float best = float.MinValue;
            Vector2 pick = dir;
            foreach (float a in new[] { 0f, 12f, -12f, 25f, -25f, 40f, -40f, 60f, -60f })
            {
                Vector2 d = Rotate(dir, a);
                float free = 0f;
                for (float s = 0.8f; s <= 6f; s += 0.6f) { if (!game.LabNest.OnFloor(pos + d * s, 0.7f)) break; free = s; }
                float score = free - Mathf.Abs(a) * 0.03f;
                if (score > best) { best = score; pick = d; }
            }
            dir = Vector2.Lerp(dir, pick, 0.06f).normalized;
            return dir;
        }

        static Vector2 Rotate(Vector2 v, float deg)
        {
            float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
            return new Vector2(v.x * c + v.y * s, -v.x * s + v.y * c);
        }

        /// <summary>Toward the bank beside the ant (its right +1, left -1, or the nearer wall): up the slope.</summary>
        static Vector2 Bank(Game game, Vector2 pos, float heading, float side, float slant)
        {
            var f = new Vector2(Mathf.Sin(heading), Mathf.Cos(heading));
            var right = new Vector2(f.y, -f.x);
            if (side == 0f)
            {
                Vector2 g = game.world.GradDist(pos.x, pos.y);   // (toward the walls)
                side = Vector2.Dot(g, right) >= 0f ? 1f : -1f;
            }
            // a little forward too: climbing at a slant, as an ant takes a bank
            return (right * side * slant + f * Mathf.Sqrt(Mathf.Max(0f, 1f - slant * slant))).normalized;
        }

        // ---------------------------------------------------------------- ants and things

        /// <summary>The ant ahead that has something to say, nearest; none within reach: the nearest that has, brought a few
        /// steps ahead on the floor, facing the player.</summary>
        static NpcAnt Friend(Game game, Vector2 pos, Vector2 facing, float bringTo = -1f)
        {
            NpcAnt best = null, any = null;
            float bd = float.MaxValue, ad = float.MaxValue;
            foreach (NpcAnt n in game.npcs)
            {
                if (n.voice == null || n.ant.altitude > 0.3f || !n.ant.gameObject.activeInHierarchy) continue;
                Vector2 d = Flat(n.ant.Position) - pos;
                float dist = d.magnitude;
                if (dist < ad) { ad = dist; any = n; }
                if (dist > 12f || dist < 1e-3f || Vector2.Dot(d / dist, facing) < 0.35f) continue;
                if (dist < bd) { bd = dist; best = n; }
            }
            if (best != null && bringTo <= 0f) { best.Greet(game.player); return best; }
            if (best != null) any = best;
            if (any == null) return null;
            Vector2 at = pos + facing * (bringTo > 0f ? bringTo : 3.6f);
            if (!game.world.SnapToWalkable(at.x, at.y, 0.6f, out Vector2 p)) p = at;
            Vector2 back = pos - p;
            any.ant.Place(p.x, p.y, Mathf.Atan2(back.x, back.y));
            any.Greet(game.player);
            return any;
        }

        /// <summary>As E does with an ant in front (Game.Interact): it stops and faces the player, antennae touch, and if it
        /// has something to say its line shows.</summary>
        static void Greet(Game game, NpcAnt n)
        {
            n.Greet(game.player);
            game.player.PlayTalk();
            Sfx.Touch(n.ant.Position);
            var said = NpcLines.Say(n.voice, game.hud.LineShowing);
            if (said.HasValue)
            {
                var who = NpcLines.Speaker;
                game.hud.ShowLine(who.zh, who.en, said.Value.zh, said.Value.en);
                Voices.Chime(n.ant.Position + Vector3.up * 0.5f, 1.6f, 0.3f);
            }
            else Debug.LogWarning("[AntGarden] play film: the ant had nothing to say");
        }

        /// <summary>The visitor's thing ahead, nearest (within 20 units), else -1.</summary>
        static int ThingAhead(Uploads up, Vector2 pos, Vector2 facing)
        {
            int best = -1;
            float bd = float.MaxValue;
            for (int i = 0; i < up.Count; i++)
            {
                Vector2 d = Flat(up.FootOf(i)) - pos;
                float dist = d.magnitude;
                if (dist > 20f) continue;
                float score = dist * (dist > 1e-3f && Vector2.Dot(d / dist, facing) < 0.2f ? 3f : 1f);
                if (score < bd) { bd = score; best = i; }
            }
            return best;
        }

        /// <summary>The card, an ant's line and the prompt: shown or not, how opaque, on which layer (for take.txt).</summary>
        static string WordsState(Game game)
        {
            var sb = new StringBuilder();
            Transform canvas = game.hud.canvas.transform;
            foreach (string n in new[] { "VisitorCard", "Line", "Prompt", "Minimap" })
            {
                Transform c = canvas.Find(n);
                if (c == null) { sb.Append(n).Append(": none; "); continue; }
                CanvasGroup g = c.GetComponent<CanvasGroup>();
                sb.Append($"{n}: {(c.gameObject.activeInHierarchy ? "on" : "off")} a{(g != null ? g.alpha : 1f):F2} L{c.gameObject.layer}; ");
            }
            return sb.ToString();
        }

        static readonly List<GameObject> offLens = new List<GameObject>();

        /// <summary>Other ants right at the lens step out of the picture (the one greeted stays), back once clear.</summary>
        static void Lens(Game game, NpcAnt keep)
        {
            Vector3 c = game.cam.transform.position;
            foreach (NpcAnt n in game.npcs)
            {
                if (n == keep) continue;
                GameObject go = n.ant.gameObject;
                float d = Vector3.Distance(n.ant.Position + Vector3.up * 0.15f, c);
                if (go.activeSelf && d < 0.75f) { go.SetActive(false); offLens.Add(go); }
                else if (!go.activeSelf && d > 1.4f && offLens.Remove(go)) go.SetActive(true);
            }
        }

        static void LensBack()
        {
            foreach (GameObject go in offLens) if (go != null) go.SetActive(true);
            offLens.Clear();
        }

        // ---------------------------------------------------------------- finding the spot

        /// <summary>One still per pose through the ant's eyes (the minimap shown), and probe.json: the poses, where the
        /// minimap's arrow stood (its reference pixels from the minimap's middle), the visitors' things and the ways.</summary>
        static IEnumerator Probe(Game game, string sub, Take t)
        {
            var poses = new List<Vector3>();   // x, z, heading (radians)
            if (t.probe != null) for (int i = 0; i + 2 < t.probe.Length; i += 3) poses.Add(new Vector3(t.probe[i], t.probe[i + 1], t.probe[i + 2] * Mathf.Deg2Rad));
            var ways = new List<List<Vector2>>();
            if (game.LabNest.Track != null) ways.Add(game.LabNest.Track);
            ways.AddRange(game.LabNest.Tracks);
            if (t.sweep > 0f)
                for (int w = 0; w < ways.Count; w++)
                {
                    List<Vector2> pts = ways[w];
                    float run = 0f, next = 0f;
                    for (int i = 1; i < pts.Count; i++)
                    {
                        run += (pts[i] - pts[i - 1]).magnitude;
                        if (run < next) continue;
                        next = run + t.sweep;
                        Vector2 d = pts[Mathf.Min(pts.Count - 1, i + 3)] - pts[Mathf.Max(0, i - 3)];
                        float h = Mathf.Atan2(d.x, d.y);
                        poses.Add(new Vector3(pts[i].x, pts[i].y, h));
                        poses.Add(new Vector3(pts[i].x, pts[i].y, h + Mathf.PI));
                    }
                }
            Camera cam = game.cam;
            game.rig.manual = true;
            game.player.SetVisible(false);
            game.SetRingVisible(false);
            cam.fieldOfView = t.fov;
            cam.nearClipPlane = 0.02f;
            var json = new StringBuilder("{\n\"poses\": [\n");
            CultureInfo inv = CultureInfo.InvariantCulture;
            for (int i = 0; i < poses.Count; i++)
            {
                Place(game, new Vector2(poses[i].x, poses[i].y), poses[i].z);
                float eyeY = 0f, yaw = poses[i].z * Mathf.Rad2Deg;
                Eye(game, t, ref eyeY, ref yaw, yaw, t.pitch, 0f, true);
                FilmScreen.OnlyWords(game, "Minimap");
                yield return null;
                yield return SceneShots.ShellSettles();
                Place(game, new Vector2(poses[i].x, poses[i].y), poses[i].z);
                Eye(game, t, ref eyeY, ref yaw, yaw, t.pitch, 0f, true);
                FilmScreen.OnlyWords(game, "Minimap");
                yield return null;
                Eye(game, t, ref eyeY, ref yaw, yaw, t.pitch, 0f, true);
                FilmScreen.OnlyWords(game, "Minimap");
                yield return end;
                FilmScreen.Save(Path.Combine(sub, $"p{i:000}.jpg"));
                Vector2 arrow = Arrow(game);
                Vector3 p = game.player.Position;
                json.Append(string.Format(inv, "  {{\"i\": {0}, \"x\": {1:F2}, \"z\": {2:F2}, \"y\": {3:F2}, \"yaw\": {4:F1}, \"mx\": {5:F1}, \"my\": {6:F1} }}{7}\n",
                    i, p.x, p.z, p.y, poses[i].z * Mathf.Rad2Deg, arrow.x, arrow.y, i < poses.Count - 1 ? "," : ""));
                yield return null;
            }
            json.Append("],\n\"things\": [\n");
            Uploads up = game.Visitors;
            if (up != null)
                for (int i = 0; i < up.Count; i++)
                {
                    Vector3 f = up.FootOf(i);
                    Vector2 b = up.BesideOf(i);
                    json.Append(string.Format(inv, "  {{\"number\": {0}, \"x\": {1:F2}, \"z\": {2:F2}, \"y\": {3:F2}, \"top\": {4:F2}, \"reach\": {5:F2}, \"wayx\": {6:F2}, \"wayz\": {7:F2} }}{8}\n",
                        up.NumberOf(i), f.x, f.z, f.y, up.TopOf(i), up.ReachOf(i), b.x, b.y, i < up.Count - 1 ? "," : ""));
                }
            json.Append("],\n\"ways\": [\n");
            for (int w = 0; w < ways.Count; w++)
            {
                json.Append("  [");
                for (int i = 0; i < ways[w].Count; i += 2) json.Append(string.Format(inv, "{0}[{1:F1},{2:F1}]", i > 0 ? "," : "", ways[w][i].x, ways[w][i].y));
                json.Append(w < ways.Count - 1 ? "],\n" : "]\n");
            }
            json.Append("]\n}\n");
            File.WriteAllText(Path.Combine(sub, "probe.json"), json.ToString());
            Debug.Log($"[AntGarden] play film: {poses.Count} probe stills");
        }

        /// <summary>Where the minimap's arrow stands, in reference pixels from the minimap's middle (y up).</summary>
        static Vector2 Arrow(Game game)
        {
            Transform canvas = game.hud.canvas.transform;
            Transform map = canvas.Find("Minimap");
            if (map == null) return new Vector2(float.NaN, float.NaN);
            foreach (RectTransform r in map.GetComponentsInChildren<RectTransform>(true))
                if (r.name == "Player")
                {
                    Vector3 local = map.InverseTransformPoint(r.position);
                    return new Vector2(local.x, local.y);
                }
            return new Vector2(float.NaN, float.NaN);
        }
    }

    public partial class Uploads
    {
        // (film only, PlayFilm: the things by their place in the list)
        internal int IndexOf(int number) => things.FindIndex(x => x.index == number);
        internal int NumberOf(int i) => things[i].index;
        internal Vector3 FootOf(int i) => things[i].pos;
        internal Vector2 BesideOf(int i) => things[i].from;
        internal float ReachOf(int i) => things[i].reach;
        internal float TopOf(int i) => things[i].top;
        internal void CloseCard() { shown = -1; cardFor = 0f; if (cardGroup != null) cardGroup.alpha = 0f; }
    }
}
