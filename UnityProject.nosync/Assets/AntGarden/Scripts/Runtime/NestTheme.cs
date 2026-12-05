using UnityEngine;

namespace AntGarden
{
    /// <summary>
    /// The particle nest's colours for one segment of the installation's colour wheel. The lights in the room are
    /// set on a hue wheel cut into twelve 30° segments, and each segment has one nest of its own, in its own tones
    /// (02_Concepts/Particle_Styles_v1/mapping.md): cyan (180°) is the blue fungal forest, orange (30°) the warm amber
    /// nest, red (0°) the ancient temple, azure (210°) the giant's relics. Everything the particle look draws takes
    /// its colours from here: the plants' bodies and glows, the floor and walls, the mist and sky, the guiding light,
    /// the vines, the small life, the dark under the ants. A nest is drawn in the theme of its region's biome
    /// (For); the shapes, the motion and every interaction are the same in every one. What grows and lies in it is
    /// its own as well: which of the world's plants grow there (scatterPlants), which of the particle nest's own
    /// (labPlants), the things only it has (things: NestThingsThemed), which plants glow a little there (glowParts),
    /// what stands beside its way (objects) and what is at its heart (heart).
    /// </summary>
    public sealed class NestTheme
    {
        /// <summary>A part of a plant that glows a little in this nest only (the plant's own material does not glow):
        /// from..to of its height (0..1), where its texture is at least lumMin of its plant's mean brightness; or, red
        /// above 0, where its texture is that red (its red above its green and blue, as a share of its red), the redder
        /// the more, at hot: the embers in a charred log's cracks (the kiln's; 0 elsewhere); with red, lumMin and amount
        /// light only its warm pale parts (the log's carved wood, not its charcoal's grey sheen).</summary>
        public struct GlowPart { public string plant; public float from, to, lumMin, amount, red, hot, grey, burnt; }   // (grey: with red, how far its warm pale parts weather toward a cool silver grey; burnt: how far they char to a dark warm grey-brown)

        /// <summary>One of the nest's own things, and how often it is picked among them.</summary>
        public struct Thing { public string kind; public float weight; }

        public string id;
        public float hue;                       // the segment's centre on the wheel (degrees)
        public string segmentZh, segmentEn;     // its name on the wheel
        public string nameZh, nameEn;           // the nest's name (chapter cards, the map)

        // plants: their bodies in one family of near colours (0-5) with two muted accents (6, 7); their glows mostly
        // in the segment's own light (0, 1, 2, 6), now and then an accent (3, 4, 5, 7)
        public Color[] body, glow;
        public float bodyAccent = 0.05f, glowAccent = 0.06f;
        public Color scan;                      // one pale colour every plant starts from

        // the ground (floor, walls, plateau, the walls' top edge) and the air
        public Color ground, floor, bank, plateau, edge;
        public Color fog, skyTop, skyHorizon, motes;

        // light: the guiding threads and beams, their pools, the floor's glowing grains, the glass bulbs' light, the
        // player's ring, the specks on the floor
        public Color threadCore, threadHalo, beacon, grainGlow, lampCore, ring, trail;
        // (11-14, added for the moss forest's accent; acts only where a theme sets it) its glass-bulbed plants' lamps in
        // this colour, each as bright as its plant's glow would have made it (ParticleLook, GlassLamps); alpha 0, unset:
        // their plant's glow, as before
        public Color lampTint;

        // the solid splats' lighting (moon, fill, the thin rim, glints), dew, the vines' dark and their leaves
        public Color moon, fill, rim, glint, dew, vineDark, vineLeaf;

        public Color glowDeep;                  // what a plant's glowing part leans toward (the light, deep and saturated)
        public Color[] microLife;               // the small life's colours (8)
        public Color antBody;                   // the dark under the ants' points
        public Color antTint;                   // every ant's colours lean to this (a: how far), keeping their light and dark
        public Color antRim, antPale;           // the ants' rim light, and the pale their points lean to
        public float exposureLift;              // stops added to the particle nest's darker night (a darker palette needs more)
        public float temperature = -8;          // the colour grading's white balance (the profile's -8 cools; a warm nest wants it neutral)
        public float saturation = 6;            // and its saturation (the profile's +6; a vivid palette went neon with it)
        public Color bloomTint = new Color(0.85f, 1f, 0.97f);   // what the glow's bloom is tinted (the profile's mint turns gold green)
        public string[] labPlants;              // which of the particle nest's own plants grow here (Game.LabPlants)
        public string[] glassKinds;             // plants whose glowing head is glass: a broken shell round a light of its own
        public string[] headGlowKinds;          // and plants whose head alone glows, solid (with how far up it starts)
        public float[] headGlowFrom;
        public string[] sunkKinds = new string[0];   // plants standing on a lump of soil of their own (a saucer at ant scale),
        public float[] sunkBy = new float[0];        // sunk this far (of their height) so it is under the floor (ParticleLook)
        public string[] sparserKinds = new string[0];   // world plants it has fewer of: their spacing (Game) times these
        public float[] sparserBy = new float[0];
        // its own plants grown otherwise than in the other nests (Game.LabPlants): plant -> more in each tuft (x), how far
        // from the way at least (y) and at most (z), their height times w (y, z, w 0: as the rule has it)
        public System.Collections.Generic.Dictionary<string, Vector4> labTweaks;
        public System.Collections.Generic.Dictionary<string, float> kindSat;   // plants whose own colour it mutes: their saturation times this (ParticleLook)
        public System.Collections.Generic.Dictionary<string, float> kindFoot;  // finely made plants darker at their foot: its shade, of their upper part's (ParticleLook.fineFoot otherwise)
        public System.Collections.Generic.Dictionary<string, float> kindGain;  // plants it has darker: their lightness times this (ParticleLook; their glow as it was)
        public System.Collections.Generic.Dictionary<string, int[]> thingTints;   // the palette's tints for a kind of floor thing, or "Root", not SolidThings' table's
        public Color rootColour;                // its roots' tint, linear, instead of the palette's (SolidThings.Roots; clear: the palette's)
        public System.Collections.Generic.Dictionary<string, Color> thingColours;   // a kind of floor thing's tint, linear, instead of the palette's (SolidThings.Make)
        public bool noJunctionTree;             // no fan tree in its junction chamber (Scatter.Landmarks): its own landmarks stand beside its way
        public float heartLampGain = 1f;        // the lights in its puffballs' hearts (ParticleLook.heartLamps): how bright, and a little how wide
        public float crystalPale = 0.5f;        // how far its crystals' faces go from its plants' tints toward white (ParticleLook)
        public float microGain = 1f;            // how bright its small life is, the seed fluff and midges (MicroLife)
        public Color midgeTint = new Color(0.5f, 0.85f, 0.85f, 0.5f);   // its midges' bodies: the palette colour drawn toward this, by a (MicroLife.shader; the default is v15's cyan, which was fixed in the shader for every nest until 11-04, so warm nests had pale blue-white midges)
        public Color midgeWing = new Color(0.4f, 0.46f, 0.46f);           // its midges' faint wings (the same; set warm in warm nests)
        public Vector4 groundSatByDistance;     // its terrain's saturation near the camera (x) and far off (y), of its biome's, from z to w units away (y 0: the same everywhere; TerrainCore.cginc)
        public string junctionTree;             // or one of its own plants there instead of its biome's (null: its biome's)
        public Vector2 junctionTreeHeight;      // and how tall (zero: the rule's, 9 to 13)
        public float rootWidth = 1f;            // and how thick they are, of the rule's (0: none)
        public string[] scatterPlants;         // the world's plants that grow in this nest (null: all of them)
        public ScatterRule[] extraRules;       // and rules of its own for them, after the world's (Game; null: none): a kind at another scale or further up its banks (11-04)
        public GlowPart[] glowParts = new GlowPart[0];
        public Thing[] things = new Thing[0];   // the things only this nest has (SolidThings, NestThingsThemed)
        public float ownShare;                  // how many of the floor's things are its own
        public float dampScale = 1f;            // how much of the damp green growth (moss, clover...) a dry nest keeps
        public string objects = "relics";       // what stands beside the way (LabNest.PlaceObjects): relics, temple, none
        public string heart;                    // what is at the heart (SolidThings.Heart): null, shards, shrine, dew, pool, watch, garden, honeypots, button (none in any nest now: Game clears it, "不要用心脏的概念了"; -heart <kind> for checks)
        public string[] noKinds = new string[0];   // the floor's things it does not have (pink petals in a warm nest)
        public Color[] leafColours;             // its fallen leaves' colours, linear (NestThingsLitter.LeafColour; null: the litter's own five)
        public float vineGlow = 1f;             // how much the vines' veins, pores and tips glow (a saturated light needs less)
        public Color vineLight;                 // and in what colour, where a nest sets one (a > 0; else its palette's cool glows)
        public float vineDarken = 0.5f;         // how far the vines' stems go from the plants' tints toward vineDark (at least)
        public float vineCurl = 1f;             // how often the vines' tips curl into hooks (GuideThreads; of 1)
        public float farDim = 1f;               // the huge trees beyond the walls (Scatter.Surroundings): how bright, muted (1: as the plants)
        public float farFog;                    // and how much of the fog's colour they take instead of their own (0: none)
        public Vector4 farDark;                 // its far off darker, as v15's falls into the night: from x to y units from the camera down to z of itself (w 1: on; Game: _NestFar, the points', solid splats' and terrain's shaders)
        public Vector4 farSat;                  // and calmer: its glowing points' saturation from x to y units from the camera down to z of itself (w 1: on; Game: _NestFarSat, ParticleLook.shader; 11-04, the granary's "中景的粒子有点太艳")
        public string surroundings;            // and which kinds they are, where its biome's are shared with the world outside the lab (null: its biome's)
        public float surroundingsTall = 1f;     // and how tall, of the usual 26-48 (Scatter.Surroundings; 1: as usual)
        public bool clearExitView;              // no giant where the way's end looks out through a gate (Scatter.InExitView; off: as before, 11-04)
        public float skyGain = 1f;              // its sky this much lighter than the other nests' (NestPalette.Recipe.skyGain)
        public float gateGain = 1f;             // the light gates to the other nests (a saturated light made them glare behind a heart)
        // how much brighter what is right round the ant is, and what it walks past lights up (a vivid palette glared
        // with the blue forest's: the vines beside the ant went neon)
        public float nearLift = 0.9f, walkGain = 1f;
        public float touchGain = 1f;            // and how strongly an antenna's touch lights a plant, of the usual (GlowPlants.Flares; 1: as everywhere)
        public Color archColour;                // its gates' arches' points in this colour (sRGB; alpha 0: threadHalo's, as everywhere): the kiln's, its loudest thing in view (11-14)
        public float flareWhite;                // and how much warm white a touch adds with the plant's own colour, of its light (ParticleSolid _FlareWhite; 0: none, as everywhere): a red world's touch is red light, which the tone mapping holds near lightness 0.75 however strong (the kiln, 11-13)
        public float rigidGain = 1f, rigidTint; // the props' and relics' own colours: how bright, how far toward body[0]
        public System.Collections.Generic.Dictionary<string, float> kindRigidTint;   // a relic kind's own rigidTint (null or not listed: rigidTint): the kiln's standing dead trunks, a model made for the blue forest, toward its palette (ParticleLook)
        public bool kindsSpareFar;              // kindSat, kindGain and kindRigidTint leave the giants beyond the walls as they are (the kiln's trunks, of their kind, darkened in its canyon, its far giants black, k19b-k19d)
        public System.Collections.Generic.Dictionary<string, float> kindHue;   // a kind's own colour set to this hue (HSV degrees) after its region's turn and before its band (null or not listed: as it is; ParticleLook): the kiln's borrowed plants, turned 172° by its biome, landed gold wherever their textures sent them (k20)
        public System.Collections.Generic.Dictionary<string, float> kindGlow;  // a kind's own light times this (its glowing parts' glowGain; null or not listed: as it is; ParticleLook): the kiln's small mushrooms' caps, lit whole, burnt out to a pale gold (k20d)
        // a kind's own colour pulled toward a colour, `by` of the way (0-1), as a lerp of colours (null or not listed: as it is;
        // ParticleLook). `to` is sRGB, as the palette's; only its hue and chroma count: it is taken at the plant's own mean
        // lightness, so how light the kind is stays (kindGain sets that), and its light and dark are evened as far as it is
        // pulled. A white or grey kind, which kindHue cannot colour, is coloured too. After its region's turn, kindHue and its
        // band. Its glowing parts' colour is pulled as far, how brightly they glow kept (kindGlow sets that); its spots and
        // markings as they were (kindMark); not relics (kindRigidTint).
        // Example: t.kindTint ??= new(); t.kindTint["puff_a_stalked"] = (new Color(0.5f, 0.2f, 0.1f), 0.8f);
        // The kiln's borrowed puffballs and corals, grey-white and spotted, made its ember red-brown (k21)
        public System.Collections.Generic.Dictionary<string, (Color to, float by)> kindTint;
        public string[] touchParts = new string[0];   // which of glowParts' plants an antenna can light (not every grass tuft)
        public Vector2 ownBand;                  // the plants' own colours kept within this hue band (centre, half-width; 0: any)
        public Vector2 tintBand;                 // and their tints from its palette (as ownBand; 0: any)
        public bool ownBandKeepsSat;             // its plants' own colours turned into ownBand as vivid as they were (false: half as vivid)
        public bool coverInBand = true;          // (11-13, hub) the floor's moss cushions and lichen crusts folded into ownBand as its plants are (NestThingsGrowth.InBand); false: their old fixed greens. No band (the blue forest): as they were
        public bool buildingsGlowInParts;       // the props (and own clay buildings) light only in their glowing parts, not whole
        public Color relicGlow;                 // its relics' glow colour, linear (ParticleLook; clear: white, a little toward glowDeep)
        public Color relicCore;                 // and their embers' hottest middles, where the texture is lightest (a: how far; clear: none)
        public float relicKeep;                 // its relics' share of their fine splats kept however far off (ParticleLook.SolidShell, the solid shader; 0: the plants' floor)
        public string wayThing;                 // one of things that also lines the way, close enough to touch (SolidThings)
        public float wayEvery = 5f;             // about how far apart along the way
        public float wayNear = 1f;              // and how close to the way's line they may stand (units; nearer where the floor beside it is narrow)
        // natural colours (a nest's tone from its light, its things in their own colours): how much of their own
        // colours the floor's things and the plants keep under the palette, how much of the ground textures' own
        // colour the ground keeps, and how far the floor's patches swing in hue
        public float thingKeep = 0.3f;
        public Vector2 plantKeep = new Vector2(0.5f, 0.8f);   // (at random between)
        public float groundTexMix = 0.3f;
        public float floorVary = 22f;           // degrees
        public Color floorPatchA, floorPatchB;   // patches of other materials on its floor (a: how much; clear: none)
        public Color floorWash, wallWash;       // brighter patches over its floor and its walls: the whole of a point's colour, its texture's and its tint's, times rgb (linear; a: how much; clear: none)
        public string groundSet;                // its own ground textures (Art/Ground/<id>) where its biome's are shared with the world outside the lab (null: its biome's)
        public float groundHue, groundSat = -1f;   // and turned this many degrees more, and as saturated, in the lab (Game: the terrain's _HueShift and _Saturation, which its points and carpet read; -1: its biome's)
        // made by NestPalette (the four-layer recipe from v15): which segment, the terrain textures' tints (clear: its
        // biome's), how much brighter its ground's points are, how far a plant's tint wanders from its palette colour
        public int segment = -1;
        public Color floorTexTint, bankTexTint, plateauTexTint;
        public float groundGain = 1f, tintJitter = 1f;
        public float wallGain = 1f;             // the walls round the ant (opaque splats, ParticleLook.WallShell): how light, of the usual
        public Color sporeA, sporeB;            // the floating spores' colours, between these (clear: the atmosphere's own)
        // its own plants' markings where they are not the other nests' (ParticleLook: a kind's BioTable pattern, its
        // SpotTable spots); and the motes circling its finely made plants, how big and how bright (of the usual)
        public System.Collections.Generic.Dictionary<string, Vector4> bio;
        public System.Collections.Generic.Dictionary<string, Vector4[]> spots;
        public float moteSize = 1f, moteGain = 1f;
        // its plants' markings: how strongly they glow (of ParticleLook.bioStrong), how deep their colour (toward the glow's
        // deep colour; the others' 0.55), and its finely made plants' own light (under 0: ParticleLook.fineOwnLight)
        public float markGain = 1f, markDeep = 0.55f, fineLight = -1f;
        public Color markColor;                  // and their colour (a over 0: this, not the glow's; the palette's glows are pale)
        public System.Collections.Generic.Dictionary<string, Color> kindMark;   // a kind's own markings' colour, linear (null or not listed: as above)
        public float faintGain = 1f;             // its plants' faint light in their palest parts (of ParticleLook's)
        // its featured things standing beside its way as landmarks, now that no nest has a heart (SolidThings.Landmarks):
        // which ("seedcup"), and where along the way (shares of its length)
        public string landmark;
        public float[] landmarkAt;
        // the dust floating in its air: how much of the usual, and the colour it leans to (a: how far; clear: v15's pale
        // mist); and how strongly the floor's few glowing grains glow, of the usual
        public float dustGain = 1f;
        public Color dustTint;
        public float grainGain = 1f;
        public float groundGrain = 1f;           // how much its ground textures' light and dark dim and thin its points (ParticleLook.grain; 1: the halftone, pale grains up to 3x)
        // its ground lit as one, by the scene's moon (off in every other nest): at least this share of its ground points'
        // light given to the surface behind them (Game; 0: the shared rule's), its ground points on the sides turned from
        // the moon as dim as the surface there (ParticleLook.pointShade, of 1), and the walls' opaque splats round the ant
        // lit from the moon's side as the terrain behind them is, not from above (SolidThings, the solid shader)
        public float toSurface, pointShade;
        public bool groundMoon;
        // and its walls' own light where they are turned from the moon, of its biome's (off in every other nest, 1): the
        // atmosphere's light from the sides on the terrain (AtmosphereController.equatorGain) and the walls' opaque splats'
        // fill round the ant (the solid shader); and round the ant, where its walls are those splats, the terrain behind
        // them sunk to this of itself, so between them it reads as their shadow, not as a lighter wall (TerrainCore)
        public float wallAmbient = 1f, groundNearKeep = 1f;
        public float wallAmbientGrey;           // and how far that light from the sides turns to a grey as light (0: the biome's colour)
        // the moss forest's (off in every other nest): its moss cushions dark in body with their pale yellow-green at the
        // frond tips only, their sporophytes' capsules lit at the mouth, their markings small gold specks
        // (NestThingsGrowth.MossCushion, SolidThings.Bio); and plants whose tips keep their body's palette colour rather
        // than a paler neighbour's (ParticleLook: a mushroom's cap is its tip, and a pale one hid its spots)
        public bool darkCushions;
        public string[] plainTips = new string[0];

        /// <summary>The theme of the particle nest now being played (set by Game before its parts start).</summary>
        public static NestTheme Current;

        /// <summary>How much of its light a self-lit thing (an ant, a mote, a speck of the guiding trail) keeps in this
        /// nest. Game lifts a particle nest's night by its exposureLift, and that brightens everything on screen; but the
        /// lights were made for v15's lift (0.3), so in a nest lifted two stops more they burnt white (the user, 10-29:
        /// "蚂蚁…太发光、太白了…有点过曝了", "白光…太亮了，已经分不清楚引导的光线了"). share 1: as bright on screen as in v15;
        /// 0: lifted with the rest. Outside the particle nests, 1.</summary>
        public static float LightComp(float share) => !Game.Lab || Current == null ? 1f : Mathf.Pow(2f, -share * Mathf.Max(0f, Current.exposureLift - 0.3f));

        /// <summary>The theme for a region's biome (the blue forest's for any it does not know).</summary>
        public static NestTheme For(string biome)
        {
            bool before = Game.Arg("-palette") == "before";   // (checks: the colours before the palette recipe)
            // (trying the granary's or the garden's colours without a build: -recipe "hueNudge=18,exposure=1")
            if (!before && (biome == "honey" || biome == "leafcut") && Game.Arg("-recipe") is string tried)
                return biome == "honey"   // (each its own: one shared cache handed the granary's theme to the garden whenever a gate, the map or a
                                          // name asked for the other first, 11-04, a leafcut trial drawn in the granary's colours)
                    ? trial ??= Granary(NestPalette.Apply(YellowBasic(), NestPalette.For(2, HoneyRecipe.With(tried))))
                    : leafTrial ??= Garden(NestPalette.Apply(ChartreuseBasic(), NestPalette.For(3, LeafRecipe.With(tried))));
            // (the moss forest's the same way)
            if (!before && biome == "moss" && Game.Arg("-recipe") is string mossTried)
                return mossTrial ??= Mossy(NestPalette.Apply(GreenBasic(), NestPalette.For(4, MossRecipe.With(mossTried))));
            // (and the kiln temple's)
            if (!before && biome == "kiln" && Game.Arg("-recipe") is string kilnTried)
                return kilnTrial ??= KilnTuned(NestPalette.Apply(RedBasic(), NestPalette.For(0, KilnRecipe.With(kilnTried))));
            // (and the amber nest's)
            if (!before && biome == "amber" && Game.Arg("-recipe") is string amberTried)
                return amberTrial ??= Amber(AmberRecipe.With(amberTried));
            return biome == "amber" ? (before ? OrangeBefore : Orange) : biome == "kiln" ? (before ? RedBefore : Red)
                : biome == "honey" ? (before ? YellowBefore : Yellow) : biome == "leafcut" ? (before ? ChartreuseBefore : Chartreuse)
                : biome == "moss" ? (before ? GreenBefore : Green) : biome == "verdigris" ? SpringGreen : biome == "azure" ? Azure : biome == "cistern" ? Blue : BlueForest;
        }

        /// <summary>
        /// A nest built from its effect images (02_Concepts/Particle_Styles_v1, v2): its plant and glow palettes, floor
        /// and fog taken from them (the k-means of their lit surfaces and glows), with two accent colours in each palette
        /// as the blue nest has (a scene leans to its segment's hue; it is not all one colour); the plants of our own whose
        /// colours fall in it (labPlants), and those of the world's that suit it (scatter). Its other colours are worked
        /// out from those, as the built themes relate theirs.
        /// </summary>
        static NestTheme Basic(string id, float hue, string seg, string segEn, string zh, string en, Color[] body6, Color[] bodyAccents,
            Color[] glow4, Color[] glowAccents, Color floor, Color fog, string[] lab, string[] scatter, Thing[] things = null, float ownShare = 0.3f,
            string objects = "none", float exposureLift = 0.3f, float vineGlow = 1f, float fillGain = 1.45f, string wayThing = null, string heart = null)
        {
            Color Mul(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k);
            Color g = glow4[0];
            var body = new Color[8];
            for (int i = 0; i < 6; i++) body[i] = Color.Lerp(Grey(body6[i]), body6[i], 0.7f);   // (muted: as tints the effect images' vivid colours made whole canopies glare)
            body[6] = bodyAccents[0];
            body[7] = bodyAccents[1];
            var glow = new Color[8];
            for (int i = 0; i < 4; i++) glow[i] = glow4[i];
            glow[4] = glowAccents[0];
            glow[5] = Color.Lerp(glow4[1], Color.white, 0.35f);
            glow[6] = Color.Lerp(glow4[2], Color.white, 0.35f);
            glow[7] = glowAccents[1];
            var micro = new Color[8];
            for (int i = 0; i < 8; i++) micro[i] = Mul(body[i], 0.85f);
            Color.RGBToHSV(g, out float gh, out _, out _);
            return new NestTheme
            {
                id = id, hue = hue, segmentZh = seg, segmentEn = segEn, nameZh = zh, nameEn = en,
                body = body, glow = glow, scan = Color.Lerp(body[5], Color.white, 0.5f), bodyAccent = 0.1f, glowAccent = 0.16f,
                ground = floor, floor = floor, bank = Color.Lerp(floor, body[3], 0.3f), plateau = Mul(floor, 0.8f), edge = Color.Lerp(floor, Color.white, 0.6f),
                fog = fog, skyTop = Mul(fog, 0.18f), skyHorizon = Mul(fog, 0.85f),
                motes = Color.Lerp(new Color(1.6f, 1.6f, 1.6f), Mul(g, 1.7f), 0.4f),
                threadCore = Color.Lerp(g, Color.white, 0.75f), threadHalo = g, beacon = Color.Lerp(g, Color.white, 0.15f),
                // (the ring at the heart and the trail: as bright as the blue nest's cyan reads, however light this hue is)
                grainGlow = Mul(g, 0.9f), lampCore = Color.Lerp(g, Color.white, 0.85f), ring = Mul(g, 0.62f / Mathf.Max(0.62f, Lum(g))),
                trail = Mul(Color.Lerp(g, Color.white, 0.3f), 0.7f / Mathf.Max(0.7f, Lum(g))),
                moon = Color.Lerp(new Color(0.76f, 0.76f, 0.74f), g, 0.12f), fill = Mul(fog, fillGain), rim = Mul(fog, 0.5f),
                glint = Mul(body[4], 0.75f), dew = Mul(Color.Lerp(body[4], Color.white, 0.2f), 0.85f),
                // (the vines' stems dark and muted, as the blue forest's are: a saturated palette would make them bright)
                vineDark = Mul(Color.Lerp(Grey(body[1]), body[1], 0.5f), 0.2f), vineLeaf = Mul(Color.Lerp(body[2], body[6], 0.3f), 0.6f),
                microLife = micro,
                antBody = Mul(fog, 0.3f), antTint = new Color(g.r, g.g, g.b, 0.7f), antRim = Color.Lerp(g, Color.white, 0.3f),
                antPale = Color.Lerp(body[4], Color.white, 0.4f), glowDeep = Color.HSVToRGB(gh, 0.82f, 0.85f),
                temperature = 0, saturation = -12, bloomTint = Color.Lerp(Color.white, g, 0.12f), exposureLift = exposureLift,
                glassKinds = new string[0], headGlowKinds = new string[0], headGlowFrom = new float[0],
                labPlants = lab, scatterPlants = scatter, objects = objects, things = things ?? new Thing[0], ownShare = ownShare,
                // (the huge trees beyond the walls in a vivid palette glared green through the hearts: dark shapes in the fog)
                noKinds = new[] { "Petal", "Blossom" }, vineGlow = vineGlow, vineDarken = 0.7f, farDim = 0.3f, gateGain = 0.28f, nearLift = 0.45f, walkGain = 0.55f, wayThing = wayThing, wayEvery = 4f, heart = heart,
            };
        }

        static float Lum(Color c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;
        static Color Grey(Color c) { float l = Lum(c); return new Color(l, l, l); }


        /// <summary>Cyan, 180°: the blue fungal forest (the first particle nest, v15).</summary>
        public static readonly NestTheme Cyan = new NestTheme
        {
            id = "cyan", hue = 180, segmentZh = "青", segmentEn = "Cyan", nameZh = "蓝色真菌林", nameEn = "Blue Fungal Forest",
            // the colour card (07_Outputs/particle_nest/palette_card.jpg): sage, moss, teal-green, silver-blue and bone
            // for the bodies; glows mostly cyan breath and bone, a few muted coral, violet or straw
            body = new[]
            {
                new Color(0.72f, 0.80f, 0.64f), new Color(0.66f, 0.78f, 0.50f), new Color(0.56f, 0.78f, 0.72f), new Color(0.64f, 0.76f, 0.78f),
                new Color(0.76f, 0.80f, 0.72f), new Color(0.54f, 0.70f, 0.64f), new Color(0.78f, 0.88f, 0.56f), new Color(0.84f, 0.78f, 0.60f),
            },
            glow = new[]
            {
                new Color(0.55f, 0.95f, 0.98f), new Color(0.70f, 0.96f, 0.90f), new Color(0.78f, 0.95f, 0.70f), new Color(0.88f, 0.72f, 0.74f),
                new Color(0.78f, 0.74f, 0.90f), new Color(0.88f, 0.84f, 0.68f), new Color(0.85f, 0.92f, 0.92f), new Color(0.88f, 0.76f, 0.74f),
            },
            scan = new Color(0.90f, 0.94f, 0.88f),
            ground = new Color(0.5f, 0.66f, 0.62f), floor = new Color(0.45f, 0.68f, 0.62f), bank = new Color(0.55f, 0.68f, 0.62f),
            plateau = new Color(0.40f, 0.55f, 0.55f), edge = new Color(0.80f, 0.86f, 0.82f),
            fog = new Color(0.075f, 0.13f, 0.13f), skyTop = new Color(0.012f, 0.025f, 0.027f), skyHorizon = new Color(0.06f, 0.11f, 0.11f),
            motes = new Color(1.5f, 1.65f, 1.5f),
            threadCore = new Color(0.92f, 0.95f, 0.9f), threadHalo = new Color(0.55f, 0.9f, 0.95f), beacon = new Color(0.62f, 0.86f, 0.84f),
            grainGlow = new Color(0.42f, 0.86f, 0.84f), lampCore = new Color(0.95f, 0.98f, 0.96f), ring = new Color(0.5f, 0.9f, 0.95f),
            trail = new Color(0.72f, 0.92f, 0.88f),
            moon = new Color(0.66f, 0.72f, 0.72f), fill = new Color(0.13f, 0.18f, 0.18f), rim = new Color(0.05f, 0.065f, 0.065f),
            glint = new Color(0.55f, 0.62f, 0.6f), dew = new Color(0.62f, 0.7f, 0.7f), vineDark = new Color(0.1f, 0.16f, 0.15f),
            vineLeaf = new Color(0.3f, 0.42f, 0.26f),
            microLife = new[]
            {
                // silver-blue, bone, sage, dusty violet, ochre straw, teal-green, moss, coral
                new Color(0.62f, 0.70f, 0.72f), new Color(0.80f, 0.80f, 0.74f), new Color(0.48f, 0.53f, 0.42f), new Color(0.49f, 0.43f, 0.59f),
                new Color(0.71f, 0.60f, 0.35f), new Color(0.30f, 0.45f, 0.42f), new Color(0.45f, 0.51f, 0.31f), new Color(0.70f, 0.46f, 0.48f),
            },
            antBody = new Color(0.02f, 0.05f, 0.06f), antTint = Color.clear, antRim = new Color(0.6f, 0.85f, 1.0f), antPale = new Color(0.80f, 0.90f, 0.86f),
            glowDeep = new Color(0.22f, 0.78f, 0.82f),
            glassKinds = new[] { "spore_stalk" }, headGlowKinds = new string[0], headGlowFrom = new float[0],
            labPlants = new[] { "curl_a_crozier", "curl_b_double", "curl_c_hook", "curl_d_cluster", "puff_b_lantern", "coral_b_branching", "frond_a_feather", "curl_e_corkscrew", "puff_a_stalked" },
        };

        /// <summary>The blue fungal forest as it is played: v15 with its plants' greens turned toward blue. Cyan itself
        /// stays v15's, the palette every other nest is turned from (NestPalette).</summary>
        public static readonly NestTheme BlueForest = Bluer(Cyan);

        static NestTheme Bluer(NestTheme v15)
        {
            var t = (NestTheme)v15.MemberwiseClone();
            // the user, 10-29: "蓝色那版场景中的植物有点太绿了，可以调一下它们的颜色，稍微偏向蓝一点": its sage and yellow-greens
            // turned 60° toward teal and a little less vivid, its teals 10° toward blue; its straw and bone, and its glows'
            // coral and violet, as they were
            t.body = new[]
            {
                new Color(0.68f, 0.80f, 0.74f), new Color(0.56f, 0.78f, 0.66f), new Color(0.56f, 0.78f, 0.76f), new Color(0.64f, 0.74f, 0.78f),
                new Color(0.74f, 0.80f, 0.77f), new Color(0.54f, 0.70f, 0.67f), new Color(0.63f, 0.88f, 0.71f), new Color(0.84f, 0.78f, 0.60f),
            };
            t.glow = new[]
            {
                new Color(0.55f, 0.88f, 0.98f), new Color(0.70f, 0.96f, 0.94f), new Color(0.76f, 0.95f, 0.89f), new Color(0.88f, 0.72f, 0.74f),
                new Color(0.78f, 0.74f, 0.90f), new Color(0.88f, 0.84f, 0.68f), new Color(0.85f, 0.91f, 0.92f), new Color(0.88f, 0.76f, 0.74f),
            };
            return t;
        }

        // first versions of the scenes that had only their effect images: palettes from those images; the new plants
        // (Tripo v3.1) placed by the hue of their bodies (curl_d 47°, curl_a 51°, puff_a 62°; curl_e 78°, frond 84°;
        // curl_b 107°, curl_c 112°; coral_b 134°; puff_b 28° is the amber nest's)
        // the honey granary and the leafcut garden: v15's palette turned to their segments (NestPalette), tuned here
        // (spread 0.65: v15's 80° spans one and a half segments round cyan, more where yellow to spring green crowd;
        // both spread toward green: gold, yellow and olive in the granary, yellow-green to teal-green in the garden,
        // not toward salmon and orange). The garden a third of a stop brighter than the granary, its ground lighter (at
        // 0.35 stops it read too dark overall: "绿色的场景整体太暗")
        // (2026-10-27 review: the granary still too dark, its gold light pools and threads too vivid and its family too
        // narrow; the garden's family narrow and its base a little vivid)
        // (second review: still dark, its gold light pools vivid, its walls and sky too near the amber nest's orange)
        // (11th round: the way now led to its way out, its views measured 0.083, near the 0.076 the user found too dark in the
        // garden: 0.15 stops more)
        // (12th round: the amber nest, its colours turned toward yellow, came within 16° of it, its ground and walls nearly the
        // same, its walls caramel orange: 6° more toward yellow, its base less vivid, its family wider; -recipe hueNudge=8 and
        // =16 captured beside it for the user to pick)
        // (the fifteenth: its floor the largest and brightest surface in it, a middling khaki (L 0.41), "土、暗沉", and its
        // lights near white (C 0.025): its ground lifted and dyed less, back toward a dark surface, the whole a third of a
        // stop brighter so the light lands on its walls, plants and lights; its base a little less vivid; its lights honey-gold)
        // (the sixteenth: a third of a stop brighter its floor rose with the rest, L 0.45: its ground's points and carpet
        // dimmed instead, the whole brighter again so its walls, plants and lights carry the light)
        // (the eighteenth: its floor down to L 0.38 but the whole too dark, 0.088, and one gold from walls to plants, its family
        // 12°: brighter again with its floor and walls lifted no more, its plants' tints wandering further and more accents;
        // its lights a little honey)
        // (11-13, the hub for the user, the granary and the garden toward the blue forest: "环境丰富度，环境亮度和素材交互亮度，本身
        // 发光都参考蓝色版本…注意颜色，颜色不要混乱…黄绿和绿色的颜色要有一点区分". Granary and Garden, at their ends, say what; here their
        // nights darker. -honey1113 0, -leaf1113 0: each as it was)
        static readonly bool Honey1113 = Game.Arg("-honey1113") != "0", Leaf1113 = Game.Arg("-leaf1113") != "0";
        // (11-13: its stills 0.084 to v15's 0.053: 1.85 to 1.4, its floor's points a little darker, -0.5 to -0.6; round one, its floor
        // darker too (Granary), 0.046 at 1.3 and 0.052 at 1.45)
        public static readonly NestPalette.Recipe HoneyRecipe = new NestPalette.Recipe { spread = 1.15f, spreadSide = 1f, exposure = Honey1113 ? 1.4f : 1.85f, highChroma = 0.85f, hueNudge = 12f, groundLift = 0f, groundGain = Honey1113 ? -0.6f : -0.5f, baseChroma = 0.25f, jitter = 2f, midChroma = 1.05f, accentShare = 2.8f, accentChroma = 1.3f, skyGain = 0.5f };   // (11-04, the second trial's blind colour review, 9 % of it loud, its family 9°: its family wider (0.8 to 0.95, and 1.15 after the fourth's 8°), its base and middle a quarter calmer (0.32 to 0.25, 1.35 to 1.05); its lights whiter (highChroma 1.1 to 0.85: its beams pale gold over its gold walls, the fourth)   // (11-04, the user: "黄色这个场景也是可以稍微压暗一些，如果光束看不出来的话", "如果光束不够显眼，压低场景的亮度，根据v15蓝色的效果为基准": 2.2 to 2.0, then 1.85, its stills 0.113 -> 0.095 at 2.0 and its beams still lost against its glittering walls, 0.088 at 1.9 with its walls calmer, 0.079 at 1.75, its glowing things kept at their light, NestTheme.LightComp, so its beams read; -recipe exposure=2.2, as it was)   // (11-03, the user: "整体亮度可以稍微往下降一点点": exposure 2.35 to 2.2)   // (10-30: its floor's points at -0.4 with its new floor's own colours at 0.7, the 51st, 0.098 and 4.3 % over the line: -0.5)   // (the 40th: its plants grey sage, its family 10°: its middle more vivid; its floor still dark and dull, its stills 0.076: its floor's points and carpet a little less dark, the 41st's -0.4 trial 0.089)   // (the 21st: its sky a khaki haze, L 0.23, one with its walls: darker; its base less vivid)   // (10-29, the user: "有点过亮，稍微暗一点点，纯度稍微高一点点": a little darker, its floor's and walls' textures purer, no more exposure for light: its own lights take the exposure back off)   // (the 36th: all else passing, its family 9°: its plants' tints wandering further, its middle a fifth more vivid, more accents)   // (the 34th: still one gold, 9°: its family shorter, 0.7, so its plants reach olive and straw, not mint; more accents; its floor's texture darker, a little more light)   // (the 31st: one gold all over, its family 9°, its lights near white: more accents, its lights a little honey; its family wider, 1.3, and its plants' tints wandering further turned its plants teal and mint, its palette's family running on past olive)   // (the 24th: its base still a little gold, C 0.029: a fifth less; the 25th, its far trees and pale stones darker, 0.079: a quarter stop brighter, its floor held; the 26th, still 0.083, its sky black: its sky a dark warm brown)   // (gain 0.4: its floor 5 % bright and dyed)
        // (the garden at 0.65 stops, its brightness 0.11, still read too dark: "绿色这个还是太暗了")
        // (at 1.2 stops with its ground gain 0.7 its floor glowed, 17 % of it bright and dyed)
        // (its hue 15° toward leaf green, the user's pick of four tried: at 113° it read olive and murky, "太暗沉")
        // (the eleventh review: its base still a little vivid (C 0.029), half its way too dark, the light before its way
        // out yellow-green on the floor: base chroma down, 0.15 stops brighter with its ground gain down a little, its
        // lights paler; its family spread wider: without the lilac sponge mounds it spread 15°)
        // (the fourteenth: its floor lit all over, L 0.47 against v15's 0.26, read as a lawn, not a dark surface; lemon
        // green at the ant's feet and before the gate: its ground lifted less and the whole a little brighter, so its
        // light moves from the floor to its plants and lights; base, middle and light chroma down a little more)
        // (the fifteenth: its floor at its limit (L 0.47) but the whole only 8 % over the 0.11 still "too dark", half its
        // way 0.06: a third of a stop brighter with its ground's gain cut to match, so the light lands on its walls,
        // plants and lights, not its floor; its lights near white, lemon green on the floor at the gate. The sixteenth:
        // still a little dark, 0.14, half its way 0.07: its walls lifted (Garden: bank), its lit floor held where it was.
        // The twentieth: its base still a little vivid (C 0.031), the floor by the light pools a deep green: base and light
        // chroma down again)
        // (the twenty-ninth: its stills' hue 114°, the user's pick, tried at +15°, 123°: with its base chroma down its
        // floor texture's own olive (105°) showed through, its walls and leaves had warmed, its teal lights gone: 18°, and
        // those cooled in Garden, back toward the pick)
        // (the forty-third: its floor the user's pick A4, dark humus with patches of cut leaves: the whole 0.127, its hue
        // 116°, its colour calmer (M 8.1): a fifth of a stop brighter, 4° more toward leaf green, its middle as vivid
        // as the palette's)
        // (11-13: its stills 0.096 to v15's 0.053: 1.6 to 0.8, -recipe exposure=0.9 alone 0.056; its palette's hue 12° back toward
        // yellow, 26 to 14, away from the moss forest's green (its stills' hue is its ground textures', Garden: groundHue))
        public static readonly NestPalette.Recipe LeafRecipe = new NestPalette.Recipe { spread = 1.4f, spreadSide = 1f, exposure = Leaf1113 ? 0.8f : 1.6f, groundLift = 0.07f, groundGain = 0f, baseChroma = Leaf1113 ? 0.5f : 0.35f, midChroma = Leaf1113 ? 1.55f : 1.15f, highChroma = 0.4f, skyGain = 0.85f, hueNudge = Leaf1113 ? 14f : 26f, accentShare = 2f };   // (spread 0.95 to 1.1, then 1.4, midChroma 1 to 1.15, accents twice: 11-04, its family 15° then 11°, grey, the second and fourth trials' blind colour reviews)   // (11-04, the user: "如果光束不够显眼，压低场景的亮度，根据v15蓝色的效果为基准": 1.95 to 1.8, then 1.6 (its stills 0.134, four times v15's, its beams lost against its bright olive slopes; 0.093 at 1.65, 0.082 at 1.5), its glowing things kept at their light; -recipe exposure=1.95, as it was)   // (its floor at gain 0.45: 7 % bright and dyed)
        /// <summary>The recipe a segment is made with (its own where it has one; v15's spread round cyan, two thirds of
        /// it elsewhere).</summary>
        public static NestPalette.Recipe RecipeFor(int segment) => segment == 0 ? KilnRecipe : segment == 1 ? AmberRecipe : segment == 2 ? HoneyRecipe : segment == 3 ? LeafRecipe : segment == 4 ? MossRecipe
            : new NestPalette.Recipe { spread = segment == 6 ? 1f : 0.65f };
        static NestTheme YellowBasic() => Basic("yellow", 60, "黄", "Yellow", "蜜罐粮仓", "The Honeypot Granary",
            new[] { new Color(0.62f, 0.42f, 0.12f), new Color(0.58f, 0.42f, 0.16f), new Color(0.66f, 0.50f, 0.14f), new Color(0.62f, 0.48f, 0.26f), new Color(0.74f, 0.60f, 0.16f), new Color(0.84f, 0.70f, 0.30f) },
            new[] { new Color(0.40f, 0.24f, 0.62f), new Color(0.86f, 0.80f, 0.62f) },   // stored berries' deep violet, pearl husks
            new[] { new Color(1.00f, 0.92f, 0.20f), new Color(1.00f, 0.95f, 0.30f), new Color(1.00f, 0.90f, 0.42f), new Color(0.98f, 0.96f, 0.55f) },
            new[] { new Color(0.78f, 0.95f, 0.80f), new Color(0.95f, 0.72f, 0.60f) },   // a pale mint, a soft coral
            new Color(0.62f, 0.42f, 0.20f), new Color(0.15f, 0.10f, 0.04f),
            new[] { "curl_d_cluster", "curl_a_crozier", "puff_a_stalked", "crystal_b_fan" },   // (no mixed crystals either: two thin prisms, in the game view two white leaves)   // (no spray crystals: their green patches, in its palette, a big teal tuft by its way in, "最跳的一大片饱和色")
            new string[0],   // (no seed piles, the palette's sage turning them into a big teal tuft by its way in; no mint mushrooms or green leaves: at the ant's eye they were all it saw, not its honey; no big husks, tinted mint, a great leaf by its way: its own husks are its things; no pebble clusters, their big pale stone by its way an ant's egg, "像蚁卵")
            // (honey in its natural forms: drops, strings, crystallised lumps, pollen pellets; no insects, comb or pots; and
            // what the foragers drop beside the way, husks, bits of grass, honey stains)
            // (the gold ball-stalks are the amber nest's own, not the granary's)
            new[] { new Thing { kind = "HoneyDrops", weight = 13 }, new Thing { kind = "SugarCrystals", weight = 10 },   // (weights as they were; more honey, 11-04: Granary)
                new Thing { kind = "PollenPellets", weight = 30 }, new Thing { kind = "HoneyDrip", weight = 14 },   // (pollen 14 to the 50th; the drips 22 to the 51st, and none the 52nd, left in this comment by a slip: lining the way, with pollen now, they are fewer here)   // (its gleanings left out: by the way they read as one yellow stick, "读不出来"; husks lie round its landmarks and its drips' roots)
                new Thing { kind = "Gleanings", weight = 4 } },   // (8 to the 41st: its honey stains' dark ovals here and there, "好几处深黑椭圆")   // (no sand patches: pale under its moonlight, "白纸", "和结晶蜜分不开")   // (patches of dry sand: the floor's own patches did not show; and a few of the husks, grass and honey stains the foragers drop, "路边留少量种壳、碎草、蜜渍")
            0.5f, "none", 0.22f, 0.6f, wayThing: "HoneyDrip", heart: "honeypots");   // (more of its honey: at 0.3 its ferns and puffballs were the scene; at 0.62 the whole set of them all along its way, "像陈列")
        public static readonly NestTheme Yellow = Granary(NestPalette.Apply(YellowBasic(), NestPalette.For(2, HoneyRecipe)));

        /// <summary>Colours (a palette's glows, its small life) turned into an OKLCH hue range (lo..hi degrees), their lightness
        /// and chroma kept; the granary's and the garden's (11-13): their palettes' cool glows, v15's teal turned, lit their
        /// plants' tips mint and blue, and a glass lamp takes its plant's glow.</summary>
        static void HuesInto(Color[] cols, float lo, float hi)
        {
            float mid = (lo + hi) * 0.5f, half = (hi - lo) * 0.5f;
            for (int i = 0; i < cols.Length; i++)
            {
                Color c = cols[i];
                float sc = Mathf.Max(1f, Mathf.Max(c.r, Mathf.Max(c.g, c.b)));
                Vector3 lch = NestPalette.Oklch(c / sc);
                float d = Mathf.DeltaAngle(mid, lch.z);
                if (Mathf.Abs(d) <= half) continue;
                Color o = NestPalette.FromOklch(new Vector3(lch.x, lch.y, mid + Mathf.Sign(d) * half)) * sc;
                cols[i] = new Color(o.r, o.g, o.b, c.a);
            }
        }

        /// <summary>A body palette of eight, each (OKLCH lightness, chroma, hue): the granary's and the garden's own along their
        /// bands (11-13), in place of v15's turned, whose sage and teal ran past their bands and folded onto one edge.</summary>
        static Color[] Body8(params Vector3[] lch) => System.Array.ConvertAll(lch, NestPalette.FromOklch);

        /// <summary>The granary's own touches over its palette (after NestPalette.Apply, which resets some of them).</summary>
        static NestTheme Granary(NestTheme t)
        {
            // (11-13, the hub: its plants' tints along its band, amber, honey, gold, straw and olive (OKLCH 64-108°), not v15's sage
            // and teal turned, which the band folded onto its yellow-green edge, its family 8°; its glows in its gold, none in the
            // palette's accents (v15's coral, violet and straw turned: blue-violet, cyan and pink), its small life too. Below, at
            // its end, the rest. -honey1113 0: as it was)
            if (Honey1113)
            {
                t.body = Body8(new Vector3(0.82f, 0.06f, 88f), new Vector3(0.79f, 0.085f, 74f), new Vector3(0.79f, 0.06f, 102f), new Vector3(0.79f, 0.03f, 80f),
                    new Vector3(0.83f, 0.035f, 94f), new Vector3(0.73f, 0.05f, 108f), new Vector3(0.87f, 0.07f, 96f), new Vector3(0.83f, 0.06f, 64f));
                HuesInto(t.glow, 62f, 100f);
                HuesInto(t.microLife, 55f, 110f);
                t.glowAccent = 0f;
            }
            // its floor in patches of dark damp earth and pale dry sand among the brown (one brown all over read as one
            // colour; at 0.8 and 0.6 of browns near its own the patches were not seen: "看不出湿土、干沙的斑块")
            t.floorPatchA = new Color(0.8f, 0.42f, 0.17f, 0.7f);   // (10-29, the user, of its near floor pale beige and its far walls gold: "近处可以饱和度高，远处低，现在反了": its patches purer, an ochre rust and an olive straw; at 0.70, 0.52, 0.34 and 0.84, 0.80, 0.66, tan and near white)   // (near black, it read as pits; at 0.20 and 0.9, and at 0.30 and 0.6, still "深色斑块像坑": now ochre earth as light as the floor, its hue the change)
            t.floorPatchB = new Color(0.9f, 0.66f, 0.24f, 0.8f);   // (11-03, the user: "太绿了…更像蜂蜜": a light honey; an olive straw to the 53rd)   // (the 46th: 0.78, 0.47, 0.2 and 0.70, 0.64, 0.30, its family still 9°: further apart, rust and olive)   // (at 0.74 and 0.85, a pale gold near its floor's own, not seen: paler and greyer)
            // (trials: -patchspread N turns the two patches N° apart, the rust redder and the olive greener; -patchchroma N,
            // -patchalpha N their chroma and share times N)
            float pSpread = Check("-patchspread", Honey1113 ? 26f : 0f), pChroma = Check("-patchchroma", Honey1113 ? 1.3f : 1f), pAlpha = Check("-patchalpha", 1f);
            if (pSpread != 0f || pChroma != 1f || pAlpha != 1f)
            {
                Color TurnPatch(Color c, float deg)
                {
                    Vector3 lch = NestPalette.Oklch(c);
                    Color o = NestPalette.FromOklch(new Vector3(lch.x, lch.y * pChroma, lch.z + deg));
                    return new Color(Mathf.Clamp01(o.r), Mathf.Clamp01(o.g), Mathf.Clamp01(o.b), Mathf.Clamp01(c.a * pAlpha));
                }
                t.floorPatchA = TurnPatch(t.floorPatchA, -pSpread);
                t.floorPatchB = TurnPatch(t.floorPatchB, pSpread);
            }
            // (11-03, the user: "颜色有点太绿了，偏向更黄一些，更像蜂蜜那种质感，更加干净、有活力…地面…墙上…除了深棕色以外，也可以
            // 有些比较明亮的颜色…地面和墙面的差距不要做这么大，过渡可以自然一些": its ground textures no longer turned toward yellow
            // green (GameConfig's -13°, made for its first loess, turned its new floor's grey olive clods olive green), a little
            // purer; brighter honey patches over its floor and walls; its walls round the ant lighter. Checks: -groundturn N,
            // -groundsat N, -floorwash N, -wallwash N (how much), -washr N, -washg N, -washb N (the wash), -wallgain N)
            t.groundHue = Check("-groundturn", 3f);   // (10, the 54th's first: floor and walls an orange amber, toward the amber nest's)
            t.groundSat = Check("-groundsat", Honey1113 ? 0.9f : 0.58f);   // (11-13: 0.9 at its night 0.65 stops darker, its middle's chroma 0.054 to v15's 0.052, the probes)   // (11-04, the user: "黄色的饱和度有点太高了，稍微降一些，或者减少一些这些很黄色的部分": 0.85 to 0.78, 0.72, then 0.58 after the second trial's blind review, a fifth of its picture still very yellow)   // (0.8, the 54th's second: its near floor, under the guide's light, a grey tan beside its walls)
            float washR = Check("-washr", 2.2f), washG = Check("-washg", 2.0f), washB = Check("-washb", 0.8f);   // (2.4, 1.95, 0.75: orange)
            t.floorWash = new Color(washR, washG, washB, Check("-floorwash", 0.3f));   // (11-04, as groundSat: 0.6 to 0.3, its walls' 0.75 to 0.33: its very yellow patches fewer and quieter)
            t.wallWash = new Color(washR, washG * 0.98f, washB * 0.95f, Check("-wallwash", 0.33f));
            t.wallGain = Check("-wallgain", 1.0f);   // (11-04: 1.4 to 1.0, its walls round the ant behind its beams)   // (1.25, the 54th's second: at the way's end its walls still a dark brown beside its lit floor; 1.5 with chroma 0.95, its walls the most vivid thing by its way in)
            // its plants' own markings (the third review): the crozier's pale line up its stem a row of small bright dots
            // (alone it read as a grey line, "发灰、不亮"); the cluster's heads lit at their tips, small and clear, high and
            // low alike (its big spots read as white blots, and its heads' light, rising with their height, lit the high
            // ones and left the low ones dark: "像按高度分")
            t.bio = new System.Collections.Generic.Dictionary<string, Vector4>
                { { "curl_a_crozier", new Vector4(7, 4f, 0.04f, 0.8f) }, { "curl_d_cluster", new Vector4(7, 4f, 0.03f, 1f) } };   // (the crozier's at 1, the 52nd: its tallest coil's top near a white blob)   // (the 50th, its tips alone: pale gold flakes over it, "像斑驳的漆": as the crozier's, a row of small bright rings up its coils and their tips)   // (the 46th: 0.08 wide, messy bright flecks at its neck; the cluster's tips at 0.045, cream blotches, "像泼的漆")   // (the 41st: six rings thinner than its points, broken into scattered flecks, "像溅上去的光": four, wider; the cluster's tallest tip alone lit, its growth past 0.55: every tip, softly)   // (the 40th: its coil's tip alone, a blurred glint, nothing up its stem, "像普通蕨芽带反光": six thin rings, brighter toward its coil)   // (the 36th: its rings at one height on its stems still, "横切": its coils' tips alone, pattern 7's, which leaves the leaflets at the foot dark; pattern 8, every tip, lit its foot gold, the 37th)   // (the 34th: 5 rings, two at one height on its stems: one or two under its coil; the cluster's tips smaller)   // (the 24th: 9 rings 0.22 wide, bright, read as stripes, "像两盏灯"; the 26th, 12 at 0.05, scattered specks; the 31st, 10 at 0.1, level bands across the tuft, "一刀一刀切开": fewer, near its coil)   // (the 18th: 16 thin rings not seen, the cluster's tips flat yellow patches, "像地衣")   // (the cluster: its tips alone, soft: pattern 5's specks round them read as frost)
            // (the 11th round: still "像霜", pale specks on pale coils, ordinary fern buds: the markings stronger and a deeper
            // gold, fewer and larger dots, the crozier's coil lit at its tip, its fine plants' bodies a little darker)
            t.markGain = 2.2f;   // (at 1.6, a pale gold, the 15th: "不发光", like reflections)
            t.markDeep = 0.85f;
            t.fineLight = 0.08f;   // (at 0.16 the crozier's coil and top lit cream all over, "像糖霜")
            // (the 12th: its markings still read white, as frost: the palette's glows are pale; a true gold)
            t.markColor = new Color(1.0f, 0.80f, 0.42f, 1f);   // (a light gold: saturated, it lit the crozier's foot as a gold blob; paler, it did not show)
            t.faintGain = 0.3f;   // (the cluster's pale heads lit whole by their faint light: "身子暗、部位亮")
            // honey along all of the way (the 13th: half way along there was hardly any): its drip stalks closer
            t.wayEvery = 5f;   // (6 to the 52nd, its drips alone; at 3 a row of them read as street lamps; at 4 still three to a view, "像小路灯")
            // and its pollen heaps taking turns with them along it (the 52nd: its lively colours at its way in alone, 0.03 %
            // of its half way's view and 0.01 % of its end's, "中途和尽头几乎没有")
            t.wayNear = Check("-waynear", 1f);   // (a trial: by its last stretch the floor beside the way is all slope, nothing stood there)
            t.wayThing = "HoneyDrip,PollenPellets*1.6,PollenPellets*1.6";   // (a drip and a heap by turns, the 53rd: the view of its way's end without; heap, drip, heap, the 53rd's last trial: still none there, the floor by its last stretch all slope, and none half way)
            t.spots = new System.Collections.Generic.Dictionary<string, Vector4[]> { { "curl_d_cluster", new Vector4[0] },   // (the cluster lit at its coils' tips alone, its markings: its tips' spots read as gold patches here and there, "东一块西一块")
                { "puff_a_stalked", new[] { new Vector4(0, 0.62f, 0.5f, Check("-puffhub", 1.3f)), new Vector4(1, 0.62f, 1.02f, 0.1f) } },   // (its hub brighter, its balls a little: as bright, the 31st, "小球和中心差不多亮")
                { "curl_a_crozier", new[] { new Vector4(0, 0.68f, 0.25f, 0f) } } };   // (none, the 46th: its rings and coil its light)   // (the 40th: its coil's soft light a blur, "亮斑偏糊": less, its rings back)   // (the 37th: its coil not lit: twice the light)   // (its coil's light smaller and softer than the table's: the 18th, "像糖霜")
            t.headGlowKinds = new[] { "curl_d_cluster", "curl_a_crozier" };   // (the 21st: the crozier's head and the top of its stem lit near white from 0.6 of its height, "上白下绿两段": its light its rings and coil tip alone)
            t.headGlowFrom = new[] { -1f, -1f };
            // its croziers lower and a little back from the way (the 52nd: in their own game view their coils over its top
            // edge, two stalks and a few bright flecks, "看不出是卷头"): 1.8-3.8 high, now 1.3-2.7 (1.4-3.0, the 53rd: its tops still cut)
            t.labTweaks = new System.Collections.Generic.Dictionary<string, Vector4> { { "curl_a_crozier", new Vector4(0f, 0f, 0f, 0.7f) } };   // (from 0.5 off the way too, the 53rd's trial: behind the vines from the way, not seen)
            // the motes circling its plants smaller and softer (they read as hard white discs), the motes in its air
            // dimmer and in its own gold ("太多、太白")
            t.moteSize = 0.55f;
            t.moteGain = 0.6f;
            t.motes = Color.Lerp(t.motes, t.glow[1] * 1.3f, 0.7f) * 0.45f;   // (at 0.7 of white, still "多、白")
            // the scene's glints, on its honey's dense splats, a third as bright (white flakes all over its drops, "像面包");
            // the lamps in its puffballs' hearts gold and dimmer (near white, great white balls of light, "几团很大的白光")
            t.glint = t.glint * 0.35f;
            t.lampCore = Color.Lerp(new Color(1.0f, 0.74f, 0.36f), t.lampCore, 0.3f) * 0.8f;
            t.heartLampGain = 0.3f;   // (its core gold, their halo still a great white glow, the 33rd; at 0.5, the 34th, still)
            // the floor's crystal grains left out: the crystals growing by its way are its crystals
            t.noKinds = new[] { "Crystals", "Mushrooms", "Clover", "Fern", "Moss", "Seedling", "Feather", "Lichen", "Petal", "Blossom", "Seed", "Pebbles", "Shell" };   // (no pebbles or shells either: in its palette pale grey-green round lumps, eggs again, the 34th)   // (and none of the floor's own seeds: the palette's pearl and lilac made its nuts white and pink eggs, "像蚁卵"; its own husks and seeds lie round its landmarks and drips)
            // its vines' stems dark brown, their leaves dry olive (its palette's turn of v15's made them teal and mint, the
            // brightest things by its way, "灰绿藤"); their veins and tips still lit
            t.vineDark = new Color(0.045f, 0.032f, 0.014f);   // (linear, as dark as they read here: at 0.10, its night 1.9 stops brighter, pale grey-tan tubes)
            t.vineLeaf = new Color(0.12f, 0.095f, 0.045f);
            t.vineDarken = 1f;   // (0.9 to the 53rd: the tenth of its palette's yellow green left in them lit a vine olive green by its way in, "薄荷绿大颗粒卷环")
            // their veins, pores and tips in its honey's gold, softer (the 52nd: its palette's cool glows lit them mint, a
            // coarse mint loop by the cluster, "薄荷绿大颗粒卷环", and rows of white dots on dark stems, "像铁丝网")
            t.vineLight = new Color(0.8f, 0.66f, 0.38f, 1f);   // (at 0.85, 0.62, 0.28 and 0.7, the 53rd's trial: orange dashes, a warning tape)
            t.vineGlow = 0.55f;
            // its plants take more of its palette's family (keeping 0.5-0.8 of their own gold textures, the family never
            // reached them: walls, floor and plants all one gold, its family 12°; the 24th, at 0.38-0.68, still mostly gold;
            // the 31st, at 0.3-0.55, its family 9°)
            t.plantKeep = new Vector2(0.3f, 0.6f);   // (0.2-0.45 to the 46th; their own colours and tints folded into its band since the 41st and 47th)   // (at 0.15-0.4, its family 1.3 long, its croziers mint, its cluster and puffballs teal; its family 0.7 long now)
            // its crozier a little lighter (dark grey with its rings, close to, it read as a caterpillar, "像毛虫"), the
            // cluster's foot darker (a gold patch at it)
            t.kindGain = new System.Collections.Generic.Dictionary<string, float> { { "puff_a_stalked", Check("-puffgain", 0.85f) }, { "curl_a_crozier", 0.5f }, { "crystal_b_fan", 0.4f } };   // (its crystals darker too, the 40th: a neutral white, foot and point alike, among the brightest things in view)   // (its puffballs' balls a little darker, their hub as lit; the crozier's body darker under its rings: lighter, 1.15, and at 1, it read cream all over)
            t.kindFoot = new System.Collections.Generic.Dictionary<string, float> { { "curl_d_cluster", 0.55f }, { "curl_a_crozier", 0.5f } };
            // its croziers' own green muted (one in three kept enough of its texture to read teal, the 90° nest's colour,
            // the 40th), its crystals' faces more of its gold (near white, "整块中性白"), its seed fluff and midges dimmer
            // (a tuft of fluff by a puffball's foot whiter than its balls)
            t.kindSat = new System.Collections.Generic.Dictionary<string, float> { { "curl_a_crozier", Check("-croziersat", 0.6f) } };
            // and its plants' own colours folded into straw, olive and yellow-green (the 41st: one crozier still teal, the
            // cluster a vivid mid green, the puffballs' stems teal-grey, "跳出了蜜色"). Checks: -ownband N, its half-width
            t.ownBand = new Vector2(Check("-bandcentre", 58f), Check("-ownband", 30f));   // (24 to the fourth trial of 11-04, its family 8°, one gold)   // (65 ± 30 to the 48th)
            t.ownBandKeepsSat = true;   // (10-30, the user: "环境中增加一点有活力的颜色": its croziers and cluster grey sage, turned half as vivid: a fresh yellow green)
            t.tintBand = new Vector2(Check("-bandcentre", 58f), Check("-tintband", 30f));   // (the 46th: the same croziers and cluster still teal: their tints, its palette's family running on past olive)
            t.crystalPale = 0.1f;   // (0.25 and its gain 0.6, the 46th: an opaque grey-white, plaster)
            t.microGain = 0.55f;
            // the roots at its walls' feet dark brown and thinner (its palette's, greyed as its vines are, lay on its gold
            // floor as pale grey-blue lengths, "像一条灰色的虫")
            t.rootColour = new Color(0.12f, 0.075f, 0.025f);
            t.rootWidth = 0f;   // (none: dark brown and thinner, the 31st and the 34th, still "一节一节的深灰长条", a worm)
            // its fallen leaves and twigs dry straw and brown (the palette's sage and teal tinted a fallen leaf, several ants
            // long, into the biggest, most vivid thing by its way in, "入口的青绿尖叶丛")
            t.thingColours = new System.Collections.Generic.Dictionary<string, Color>
                { { "Leaf", new Color(0.17f, 0.11f, 0.04f) }, { "Twig", new Color(0.13f, 0.085f, 0.035f) } };
            // its floor's texture a little darker (the 19th: a third of a stop brighter, its floor rose to L 0.41 with the
            // rest; the recipe's ground gain reaches its points and carpet, not the terrain under them); no grass tufts, which
            // its palette turned teal by its way (its drips have their own)
            // its own floor texture (10-30, the user chose 甲 of three: clods of ochre, rust, grey olive and gold with chaff and
            // striped husks; the loess's dark violet seeds read as pits, "黑椭圆像洞", and its one gold held its family to 9°),
            // more of its own colours near the ant. Checks: -floortex N, its tint; -texmix N, its share in the floor's points
            t.groundSet = "honey2";
            t.groundTexMix = Check("-texmix", 0.7f);   // (0.5, the 50th: its clods' rust and gold not seen as colours of their own)
            float floorTex = Check("-floortex", Honey1113 ? 0.8f : 0.9f);   // (11-13: its floor L 0.33 to v15's 0.29 at its darker night: 0.8, L 0.30)
            t.floorTexTint = new Color(t.floorTexTint.r * floorTex, t.floorTexTint.g * floorTex, t.floorTexTint.b * floorTex, t.floorTexTint.a);   // (10-29, the user: its floor "太暗沉": less dark, purer; at 0.66; at 0.8, the 40th, still a dark olive ochre, its stills 0.076)   // (at 0.85, the 34th, L 0.41, the brightest flat thing in it; at 0.6 its clods' cracks deep and even, "像铺路石"; at 0.72, L 0.41 again)
            // (checks: -floorturn N turns its floor N degrees toward olive, away from its amber walls, without a build)
            float floorTurn = Game.Arg("-floorturn") is string ft && float.TryParse(ft, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float ftv) ? ftv : 0f;   // (-5, toward gold, the 48th to the 50th: its new floor's rust and gold clods one colour, the 50th)
            if (floorTurn != 0f)
            {
                Color Turned(Color c)
                {
                    float sc = Mathf.Max(1f, Mathf.Max(c.r, Mathf.Max(c.g, c.b)));
                    Vector3 lch = NestPalette.Oklch(c / sc);
                    Color o = NestPalette.FromOklch(new Vector3(lch.x, lch.y, lch.z + floorTurn)) * sc;
                    return new Color(o.r, o.g, o.b, c.a);
                }
                t.floorTexTint = Turned(t.floorTexTint);
                t.floor = Turned(t.floor);
            }
            // its walls a warmer brown than its floor and a little darker (the 21st: sky, walls and floor one dark khaki, "土";
            // turned past about 75° they would meet the amber nest's walls, 43-50°), its floor varying more in hue
            // (the 24th: on screen its walls still the floor's gold, both about 90°, "几乎全是同一种金黄", its family 12°:
            // its walls and their tops turned further toward amber brown, as light and no more vivid, its floor left gold.
            // Checks: -wallwarm N turns them N degrees, without a build)
            float turn = Game.Arg("-wallwarm") is string ww && float.TryParse(ww, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float wv) ? wv : Honey1113 ? 16f : 0f;   // (11-13: 16, its walls amber beside its gold floor, its family 8° to 13° with its patches below)   // (8, the 54th's first: with its textures turned back, an orange brown)   // (22 to the 53rd: a dark brown against its gold floor, "地面和墙面的差距不要做这么大"; its textures turned back toward their own ochre, 11-03, they need less)
            Color Warm(Color c)
            {
                float scale = Mathf.Max(1f, Mathf.Max(c.r, Mathf.Max(c.g, c.b)));
                Vector3 lch = NestPalette.Oklch(new Color(c.r * 0.8f, c.g * 0.7f, c.b * 0.55f) / scale);
                Color o = NestPalette.FromOklch(new Vector3(Mathf.Min(1f, lch.x * 1.2f), lch.y, lch.z - turn)) * scale;   // (and lighter: the near walls, solid now, lost their gold glints; at 1.1, its stills still 0.083)
                return new Color(o.r, o.g, o.b, c.a);
            }
            t.bankTexTint = Warm(t.bankTexTint);
            t.plateauTexTint = Warm(t.plateauTexTint);
            t.bank = Warm(t.bank);
            t.edge = Warm(t.edge);
            t.plateau = Warm(t.plateau);
            // its far plateaus less vivid (its floor lifted, the 41st's trial: lit gold far off, the most vivid things in its
            // views, 3-10 % of their middles over the line). Checks: -plateaucalm N, -bankcalm N: their chroma times N
            Color Calm(Color c, float k)
            {
                float sc = Mathf.Max(1f, Mathf.Max(c.r, Mathf.Max(c.g, c.b)));
                Vector3 lch = NestPalette.Oklch(c / sc);
                Color o = NestPalette.FromOklch(new Vector3(lch.x, lch.y * k, lch.z)) * sc;
                return new Color(Mathf.Max(0f, o.r), Mathf.Max(0f, o.g), Mathf.Max(0f, o.b), c.a);
            }
            float plateauCalm = Check("-plateaucalm", 0.5f), bankCalm = Check("-bankcalm", Honey1113 ? 0.85f : 0.52f);   // (11-04, the user's "很黄色的部分": its walls 0.85 to 0.52)   // (0.4 and 0.5 to the 53rd: its walls a dull dark brown, 11-03)   // (its walls at 0.4, the 53rd's trial: near hardly more vivid than far off, 1.13 to 1.11, its family 10° to 8°)   // (0.5 and 0.65, the 50th: far off as vivid as near, 0.054 to 0.062)   // (at 0.8 and 1, its far walls the most vivid gold in view, "远处低")
            t.plateauTexTint = Calm(t.plateauTexTint, plateauCalm);
            t.plateau = Calm(t.plateau, plateauCalm);
            t.bankTexTint = Calm(t.bankTexTint, bankCalm);
            t.bank = Calm(t.bank, bankCalm);
            // (11-03, the user: "远处的山、远处的景太亮了，需要压暗。可以参考一下V15…我只要前景这部分比较能看清就好了。现在整体亮度可以
            // 稍微往下降一点点，但不用降很多": far off falling into the night as v15's does, near the ant as it was: everything
            // further than 10 units darker, to 0.35 of itself by 40 (its fog would, but the build has none: thicker and darker,
            // the 55th, its far hills not a point darker), its plateaus darker. Checks: -farfrom N, -farto N, -farkeep N, -plateaudark N)
            t.farDark = new Vector4(Check("-farfrom", 7f), Check("-farto", 30f), Check("-farkeep", 0.28f), 1f);   // (11-04, the user: "远景的也可以弱化，饱和度和亮度…如果光束不够显眼，压低场景的亮度，根据v15蓝色的效果为基准": from 7, not 10, to 0.3 by 32, its middle distance darker behind its beams; 10, 40, 0.35 to now)
            float plateauDark = Check("-plateaudark", 0.7f);
            t.plateau = new Color(t.plateau.r * plateauDark, t.plateau.g * plateauDark, t.plateau.b * plateauDark, t.plateau.a);
            t.plateauTexTint = new Color(t.plateauTexTint.r * plateauDark, t.plateauTexTint.g * plateauDark, t.plateauTexTint.b * plateauDark, t.plateauTexTint.a);
            // its floor near the ant purer than further off (10-29, the user: "近处可以饱和度高，远处低，现在反了": near the
            // ant its floor is the carpet, seven parts its palette's floor colour, a third as vivid as v15's, pale beige;
            // further off its terrain in its own textures' colours, its most vivid gold). Checks: -floorchroma N, its floor
            // colour's chroma times N (and -terrainsat N, its textures' saturation, GameConfig)
            t.floor = Calm(t.floor, Check("-floorchroma", Honey1113 ? 2.8f : 2.0f));   // (11-04, the user: "黄色的饱和度有点太高了，稍微降一些": 2.7 to 2.4, then 2.0, its floor bright and dyed in 6.7 % of the second trial)   // (2.3 to the 53rd, 11-03: its near floor greyer than its walls)   // (2.4, the 46th: its near floor still khaki, "偏橄榄卡其、发闷")
            // (its floor near the ant is mostly its terrain too, the carpet only a few steps round it: its textures purer
            // near the camera and calmer far off. Checks: -satnear N, -satfar N)
            t.groundSatByDistance = new Vector4(Check("-satnear", Honey1113 ? 1.7f : 1.2f), Check("-satfar", 0.35f), 5f, 15f);   // (11-04, as floorchroma: its near 1.5 to 1.2)   // (0.6 by 26 units, the 46th: its far way and its plateaus' feet still its most vivid gold in three views of four)
            t.floorVary = Check("-floorvary", Honey1113 ? 64f : 32f);   // (44 to the 53rd: half its patches swung into olive green, "太绿了", 11-03)   // (its floor's hue drifting further: 34 to the 46th, its family 9°)
            // its moonlight whiter, its fill light turned from gold (the 29th: lit by a gold moon and a gold fill, everything
            // lit read as one gold, its family 9°, "几乎全是同一种金黄"; its plants', roots' and crystals' own colours under it).
            // Checks: -moonwhite N moves its moonlight N of the way to white, -fillturn N turns its fill N degrees, without a build
            float Check(string arg, float otherwise) => Game.Arg(arg) is string a && float.TryParse(a, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : otherwise;
            float white = Check("-moonwhite", 0.5f), fillTurn = Check("-fillturn", 0f);   // (the moon half way: it hardly moved the stills, 9°, but its lights read white)
            float moonMax = Mathf.Max(t.moon.r, Mathf.Max(t.moon.g, t.moon.b));
            t.moon = Color.Lerp(t.moon, new Color(moonMax, moonMax, moonMax, t.moon.a), white);
            if (fillTurn != 0f)
            {
                Vector3 fl = NestPalette.Oklch(t.fill);
                Color f2 = NestPalette.FromOklch(new Vector3(fl.x, Mathf.Max(fl.y, 0.02f), fl.z + fillTurn));
                t.fill = new Color(f2.r, f2.g, f2.b, t.fill.a);
            }
            // (and no damp green growth, its leaves dry straw and brown: mint mushrooms, teal and olive leaves and green
            // moss were what the ant saw near it, not its honey, "近处是薄荷色小蘑菇、青绿落叶")
            t.dampScale = 0.2f;
            t.leafColours = new[] { new Color(0.26f, 0.16f, 0.06f), new Color(0.32f, 0.21f, 0.08f), new Color(0.22f, 0.13f, 0.05f), new Color(0.30f, 0.20f, 0.09f), new Color(0.36f, 0.24f, 0.09f) };   // (dry ochre and tan; darker, flat on the floor they read as pits, "深色斑块像坑")
            // its landmarks beside the way (no nest has a heart now: "不要用心脏的概念了"; its own things beside the way):
            // its store, a seed husk split open and brimming with honey, a third and two thirds of the way along
            // the huge trees beyond its walls darker (its night 1.9 stops brighter than v15's lit their crowns as a big white
            // cloud over its walls, the brightest thing in it, "远景的大白团")
            // and no fan tree, the blue forest's, in its junction (a pale mint crown overhead and fronds by its way in, the
            // most vivid things in it: "大白团", "入口的青绿尖叶丛"); its landmarks are its seeds
            t.noJunctionTree = true;
            t.farDim = Check("-fardim", 0.24f);   // (darker with the rest far off, farDark)   // (at 0.1 black, its stills a fifth darker, 0.079; at 0.18, dark grey discs)
            t.landmark = "seedcup";
            t.landmarkAt = new[] { 0.33f, 0.62f };
            // (11-04, the user: "黄色这个场景现在有点太艳了，特别是可能近处还好，但是随着他走的这些发光的远，稍微中景的这样的粒子有点
            // 太艳了，可以稍微降一点点饱和度": near the ant as it was, its glowing points calmer from a few steps off, to three quarters
            // of their saturation by 13 units (groundSatByDistance calms the terrain's surface behind them, not the points; the
            // shared calm of the ground's points, ParticleLook.Calm, 11-04, works from 10 units on, its middle distance hardly).
            // Checks: -farsatfrom N, -farsatto N, -farsatkeep N, 1: off)
            float farSatKeep = Check("-farsatkeep", 0.5f);   // (0.7 from 5 to 13 in the second trial: its middle distance's walls still its most vivid gold, the blind review)
            if (farSatKeep < 1f) t.farSat = new Vector4(Check("-farsatfrom", 4f), Check("-farsatto", 11f), farSatKeep, 1f);
            // (and its walls less of a glitter: more of its ground points' light given to the surface behind them, as the kiln's
            // (0.6), and the points on the sides turned from the moon half as dim as the surface there; at the shared share,
            // about 0.5 at its exposure, its walls round its beams a sheet of bright gold flecks the beams were lost in, 11-04.
            // Checks: -tosurface N, -pointshade N)
            t.toSurface = Check("-tosurface", 0.7f);   // (0.6 in the third and fourth trials: its walls still flecked gold behind its beams)
            t.pointShade = Check("-pointshade", 0.5f);
            // (11-04, the user: "这几个场景的丰富度，我觉得可能还没有V15那个高，可以稍微再增加一些细节", "除了蓝色以外，这几个场景还是
            // 有些太空了。可以增加一些大的素材也好、小的素材也好": 171 plants grew inside its walls against the blue forest's 1526,
            // none up its banks or on its plateau, and its floor held its own things and a few leaves. Now the world's plants of
            // a dry granary, their own colours and tints folded into its band (ownBand, tintBand: the teal, mint and sage that took
            // them out between the 13th and the 34th rounds were its palette's tints before the band), darker and calmer than its
            // honey: dry grass in small tufts along its floor's edge and up its banks, and in tall clumps up them (silhouettes
            // in its middle distance, as v15's crowns and stalks), seed husks there too, heaps of seed by its floor's edge, a few
            // roots, sandstone boulders and gravel, dry leaves, dark porous trunks on its plateau; and its floor's own seeds and
            // pebbles back, brown and dark ("像蚁卵" was the palette's pearl and lilac on them). Checks: -honeyrich 0, as it was;
            // -honeyno a,b leaves those kinds out)
            if (Check("-honeyrich", 1f) > 0f)
            {
                var no = new System.Collections.Generic.HashSet<string>((Game.Arg("-honeyno") ?? "").Split(','));
                // (no pebbles, husks or heaps of seed: in the first trial, 11-04, the pebbles' and the heaps' pale ovals read as
                // eggs again, "像蚁卵", and the husk, a ribbed sage clam, as a great green leaf, its own texture's colour)
                // (nor porous trunks on its plateau: in the first trial's aerial a thin even scatter of dark sticks, hardly seen from
                // the ant's eye, the blind review)
                // (nor curled fallen leaves: pale sage-grey cups on its floor, broken eggshell, the second trial; its own leaves
                // are SolidThings', in dry straw and brown)
                t.scatterPlants = System.Array.FindAll(new[] { "dry_grass_tuft", "root_arch", "boulder_moss" }, k => !no.Contains(k));
                // (and more of its own finely made plants by its way: its croziers, their clusters and its puffballs)
                t.sparserKinds = new[] { "dry_grass_tuft", "root_arch", "fallen_leaf", "boulder_moss", "curl_d_cluster", "curl_a_crozier", "puff_a_stalked" };   // (fallen_leaf: none now)
                t.sparserBy = new[] { 1.6f, 1.1f, 1.1f, 1.3f, 0.8f, 0.85f, 0.9f };   // (its small grass tufts fewer: their few curled blades read as spiders by its way, the fourth trial; its tall clumps below)   // (its grass, roots and leaves as many as the blue forest's, its trunks fewer; 1.25, 1.3, 1.4 in the first trial, with the pebbles, husks and heaps)
                t.extraRules = System.Array.FindAll(new[]
                {
                    // tall clumps of dry grass along the tops of its banks, three to five ants tall, several blades' tufts from one
                    // crown leaning out over the way, their tips lit gold (a thin plant alone is flat: "做成一丛一丛"; up to 7 from
                    // the floor's edge and 2.4-4.4 tall in the first trial, the blind review still saw no forms in its middle distance)
                    new ScatterRule { plant = "dry_grass_tuft", dMin = 0f, dMax = 6f, spacing = 4.5f, height = new Vector2(3.4f, 6f), tilt = 0.15f, tintJitter = 0.1f, patchiness = 0.45f,   // (from the floor's edge: up the banks only, the second trial's review saw nothing taller than the ant by its way)
                        tuft = new Vector2Int(3, 5), tuftLean = 24f, tuftScale = new Vector2(0.6f, 1f) },
                }, r => !no.Contains(r.plant));
                t.noKinds = System.Array.FindAll(t.noKinds, k => k != "Seed");   // (its pebbles still out: a pale stone mottled grey, "camouflage", as the amber nest's 24th)
                t.thingColours["Seed"] = new Color(0.16f, 0.10f, 0.04f);   // (linear, as its leaves: its striped seeds and acorns brown)
                // (and its floor's things nearer the colours it gives them: at the usual 0.3 of their own, a striped seed's pale
                // stripes kept it a grey mottled oval, "像鹌鹑蛋", the first and second trials; its leaves and twigs are its
                // straw and brown already)
                t.thingKeep = 0.12f;
                foreach (var (k, g) in new[] { ("boulder_moss", 0.5f), ("root_arch", 0.6f), ("trunk_night", 0.45f), ("dry_grass_tuft", 0.62f), ("fallen_leaf", 0.7f) })   // (its grass at 0.85, a cream-white clump the brightest thing by the ant, the second trial)
                    t.kindGain[k] = g;
                // (its boulders' moss near grey: at 0.5 a pale mint lettuce up its banks, the band folding a sage that pale only
                // to a grey yellow-green)
                foreach (var (k, s) in new[] { ("boulder_moss", 0.15f), ("root_arch", 0.45f), ("trunk_night", 0.4f), ("fallen_leaf", 0.7f) })
                    t.kindSat[k] = s;
                // (its dry leaves with no light of their own: lit by their texture's pale parts, in the garden the brightest
                // white thing in view, its 33rd)
                t.headGlowKinds = new[] { "curl_d_cluster", "curl_a_crozier", "fallen_leaf" };
                t.headGlowFrom = new[] { -1f, -1f, -1f };
                t.bio["fallen_leaf"] = Vector4.zero;
                // its small life in its own gold, not v15's pale cyan (a midge's body was half that cyan in every nest until
                // 11-04: blue-white specks over its honey, a cool colour on a living thing), and a little more of it to see
                // (and more of its honey along the way, fewer of its crystallised flakes: in the first trial the blind review saw
                // pollen heaps by its way and hardly any honey, and a heap of pale gold flakes, "像一把金币")
                // (and its honey drops lining the way too, larger, between its drips and pollen: in the second trial the review
                // found one small drop of honey by its way in, "蜜只有入口一小滴")
                t.wayThing = "HoneyDrip*1.3,HoneyDrops*1.6,PollenPellets*1.4,HoneyDrip*1.3,PollenPellets*1.4";   // (its drops at 2.4 brown domes the size of its acorns, nuts more than honey, the fifth trial)   // (one drip in four, the fourth trial: its honey still seen once, by its way in)
                t.wayEvery = 4f;
                t.things = new[] { new Thing { kind = "HoneyDrops", weight = 18 }, new Thing { kind = "SugarCrystals", weight = 6 },
                    new Thing { kind = "PollenPellets", weight = 24 }, new Thing { kind = "HoneyDrip", weight = 18 }, new Thing { kind = "Gleanings", weight = 7 } };
                t.midgeTint = new Color(0.30f, 0.20f, 0.05f, 0.5f);   // (raw, linear, as the shader's: v15's 0.5, 0.85, 0.85)
                t.midgeWing = new Color(0.16f, 0.12f, 0.05f);
                t.microGain = 0.7f;   // (0.55 to now: its fluff and midges dim specks)
                // (11-05, the user: "对比一下其他颜色的版本和v15的素材数量，我现在感觉其他版本的场景不够丰富啊": 503 plants of 9 kinds
                // against the blue forest's 1534 of 38, and bare floor beside its way where v15 has big forms on both sides at every
                // turn. Now more of the shared library, folded into its band like the rest: beside its way, on both sides, forms one
                // and a half to three and a half ants tall (earthen chimneys, thorny desert succulents, pod stalks whose pods glow
                // faintly, more croziers, branching coral, small dry mushrooms); up its banks and on its plateau the same at their
                // full size; shelf fungi on its walls; and small things by its floor's edge (jelly and coral fungi, tiny mushrooms).
                // Its rules run last, the big ones first, so the small fill the gaps. Left out: what read as eggs (pebbles, seed
                // heaps), coins (cups), crystals or glass (spray and mixed crystals, glass bulbs, glass sponges), the green clam
                // husk, eggshell leaves, the amber nest's resin and lanterns, the garden's ferns, honeycomb-like sponges.
                // Checks: -honeyrich2 0, as on 11-04; -honeyno a,b leaves those kinds out)
                if (Check("-honeyrich2", 1f) > 0f)
                {
                    // (beside the way from half a unit onto its floor: from 0.9, the first trial, they took the floor its seed-cup
                    // landmark needs, "no room" a third of the way in)
                    // (from half a unit up its bank: at -0.5, the second trial, still no room for the cup; from the bank's foot, the
                    // fifth and sixth, a group's second member may stand half a unit out onto the floor, and with its new plants
                    // the cup had no room again)
                    ScatterRule Beside(string plant, float spacing, float lo, float hi, int c0 = 1, int c1 = 1) => new ScatterRule { plant = plant, dMin = 0.5f, dMax = 1.8f, spacing = spacing,
                        height = new Vector2(lo, hi), tilt = 0.12f, tintJitter = 0.1f, patchiness = 0.2f, cluster = new Vector2Int(c0, c1) };
                    var more = new System.Collections.Generic.List<ScatterRule>(t.extraRules ?? new ScatterRule[0]);
                    more.AddRange(System.Array.FindAll(new[]
                    {
                        // beside the way, both sides
                        Beside("soil_spire", 7f, 1.8f, 3.6f),
                        Beside("thorn_succulent", 6f, 1.6f, 2.8f, 1, 2),
                        // (no pod stalks: near the camera their pods were a row of pale glowing ovals, eggs again, the sixth trial)
                        Beside("curl_b_double", 10f, 2.0f, 3.4f),
                        Beside("coral_b_branching", 10f, 1.6f, 2.6f, 1, 2),
                        Beside("dry_mushroom", 12f, 1.8f, 3.2f),
                        // up its banks and on its plateau, larger
                        new ScatterRule { plant = "soil_spire", dMin = 2.5f, dMax = 14f, spacing = 9f, height = new Vector2(4f, 8f), tilt = 0.08f, tintJitter = 0.1f, patchiness = 0.4f },
                        new ScatterRule { plant = "dry_mushroom", dMin = 3.5f, dMax = 16f, spacing = 13f, height = new Vector2(5f, 9f), tilt = 0.06f, tintJitter = 0.08f, patchiness = 0.4f },
                        // dry grass in small clumps all up its banks (not by the way, where a few curled blades read as spiders)
                        new ScatterRule { plant = "dry_grass_tuft", dMin = 1f, dMax = 9f, spacing = 2.6f, height = new Vector2(0.9f, 1.8f), tilt = 0.4f, tintJitter = 0.12f, patchiness = 0.5f, noShadow = true,
                            tuft = new Vector2Int(2, 3), tuftLean = 18f, tuftScale = new Vector2(0.6f, 1f) },
                        // (no shelf fungi: a stack of pink-violet shelves up its wall, its palette's accent, the first trial)
                        new ScatterRule { plant = "thorn_succulent", dMin = 1.5f, dMax = 10f, spacing = 4.2f, height = new Vector2(1f, 2.2f), tilt = 0.3f, tintJitter = 0.1f, cluster = new Vector2Int(1, 2), patchiness = 0.5f },
                        new ScatterRule { plant = "curl_c_hook", dMin = 0.2f, dMax = 3f, spacing = 11f, height = new Vector2(2f, 3.6f), tilt = 0.2f, tintJitter = 0.08f, patchiness = 0.4f,
                            tuft = new Vector2Int(2, 3), tuftLean = 10f, tuftFace = -90f, tuftScale = new Vector2(0.7f, 1f) },
                        // small things at its floor's edge, from the bank's foot up (on the floor itself, the third trial, the
                        // seed cup a third of the way in still found no room)
                        new ScatterRule { plant = "jelly_fungus", dMin = 0f, dMax = 2.5f, spacing = 4.5f, height = new Vector2(0.6f, 1.2f), tilt = 0.5f, tintJitter = 0.08f, patchiness = 0.5f },
                        new ScatterRule { plant = "coral_fungus", dMin = 0.5f, dMax = 3f, spacing = 4.5f, height = new Vector2(0.8f, 1.6f), tilt = 0.3f, tintJitter = 0.1f, cluster = new Vector2Int(1, 3), patchiness = 0.5f },   // (its groups' members out onto the floor from 0)
                        new ScatterRule { plant = "tiny_mushrooms", dMin = 0f, dMax = 3f, spacing = 2.3f, height = new Vector2(0.3f, 0.7f), tilt = 0.7f, tintJitter = 0.1f, cluster = new Vector2Int(1, 2), noShadow = true, patchiness = 0.5f },
                    }, r => !no.Contains(r.plant)));
                    // its own new plants (11-05, the user: "我给Trello充过积分了，所以你就先干吧，好吧？": made for it in Tripo, high
                    // precision, from 02_Concepts/Richness_v1_蜜罐切叶): tall clumps of grain grass in seed, their ears drooping over
                    // the way, a little honey on a few; dried seed heads hanging their faces, honey seeping from one; dried teasel.
                    // Beside its way after its other big ones, and up its banks; in its band as its others, their grains darker than
                    // its ground's highlights (the hub: a pale oval reads as an ant egg, "像蚁卵"). A kind not built yet is left out
                    // (Scatter). Off with -honeytripo 0
                    if (Check("-honeytripo", 1f) > 0f)
                    {
                        more.InsertRange(more.FindIndex(r => r.plant == "dry_mushroom") + 1, System.Array.FindAll(new[]
                        {
                            Beside("seed_grass", 5f, 2.2f, 3.8f, 1, 2),
                            Beside("seedhead_drip", 8f, 1.8f, 3.0f),
                            Beside("teasel", 7f, 2.0f, 3.4f, 1, 2),
                            new ScatterRule { plant = "seed_grass", dMin = 1.5f, dMax = 10f, spacing = 4.2f, height = new Vector2(3.5f, 6.5f), tilt = 0.1f, tintJitter = 0.1f, patchiness = 0.45f },
                            new ScatterRule { plant = "seedhead_drip", dMin = 1.5f, dMax = 9f, spacing = 5.5f, height = new Vector2(2.6f, 4.6f), tilt = 0.08f, tintJitter = 0.1f, patchiness = 0.45f },
                            new ScatterRule { plant = "teasel", dMin = 2f, dMax = 12f, spacing = 5.5f, height = new Vector2(3f, 6f), tilt = 0.08f, tintJitter = 0.1f, patchiness = 0.45f },
                        }, r => !no.Contains(r.plant)));
                        // (its grass's ears golden brown: at 0.45 and 0.6 of their colour, the sixth trial, dark grey weed)
                        foreach (var (k, g) in new[] { ("seed_grass", 0.6f), ("seedhead_drip", 0.5f), ("teasel", 0.5f) })
                            t.kindGain[k] = g;
                        foreach (var (k, sat) in new[] { ("seed_grass", 0.85f), ("seedhead_drip", 0.6f), ("teasel", 0.5f) })
                            t.kindSat[k] = sat;
                        t.bio["seed_grass"] = new Vector4(5, 0.025f, 0, 0.5f);      // its ears' tips, faintly (not its palest parts: its grains)
                        t.bio["seedhead_drip"] = new Vector4(4, 0.02f, 0, 0.3f);    // its honey and its palest seeds (at 0.03 and 0.7, the sixth trial, its drip a bright gold tube; at 0.45, the seventh, still bright)
                        t.bio["teasel"] = new Vector4(5, 0.03f, 0, 0.6f);           // its spines' tips
                    }
                    t.extraRules = more.ToArray();
                    // and two large things on either side of the way where its pictures stand (LabNest.PlaceObjects: its
                    // chambers are wide, the way through their middle, its plants by its walls): living plants, folded into its
                    // band as its others are (relics are tinted toward body[0], its teal: a grey-green mushroom and agave and a
                    // dark teal boulder at 0.6-0.7, the second trial, teal ones at 1, the third)
                    t.objects = "honey";
                    // (its boulders up its banks denser too; its root arches as they were, 1.1: at 0.7 they and its new plants
                    // together left no room for its seed cup in its first chamber, the fourth trial's probes; -honeyarch f for others)
                    t.sparserBy[System.Array.IndexOf(t.sparserKinds, "root_arch")] = Check("-honeyarch", 1.1f);
                    t.sparserBy[System.Array.IndexOf(t.sparserKinds, "boulder_moss")] = 0.9f;
                    // their bodies darker and calmer than its honey, their markings their light (as its croziers'); its fungi lit at
                    // their markings alone (their whole caps lit read as crystals in the garden), its tiny mushrooms' lump of soil
                    // under the floor
                    // (the first trial: its branching coral a cream-white bush, its succulents pale rosettes, its pods' heads pale
                    // glowing balls, its dry mushrooms' caps pale discs overhead: darker and quieter, their pods' light a few points)
                    foreach (var (k, g) in new[] { ("soil_spire", 0.55f), ("thorn_succulent", 0.5f), ("curl_b_double", 0.5f), ("curl_c_hook", 0.5f), ("coral_b_branching", 0.4f),
                        ("dry_mushroom", 0.45f), ("jelly_fungus", 0.7f), ("coral_fungus", 0.55f), ("tiny_mushrooms", 0.6f) })
                        t.kindGain[k] = g;
                    // (its succulents at 0.35 a lime rosette by the way, the sixth trial: their grey-green leaves fold to its band's
                    // green edge)
                    foreach (var (k, sat) in new[] { ("soil_spire", 0.5f), ("thorn_succulent", 0.2f), ("curl_b_double", 0.6f), ("curl_c_hook", 0.6f), ("dry_mushroom", 0.4f), ("coral_b_branching", 0.4f),
                        ("jelly_fungus", 0.6f), ("coral_fungus", 0.4f), ("tiny_mushrooms", 0.5f) })
                        t.kindSat[k] = sat;
                    // (and their leaves turned gold before its band: at 0.2 still a lime rosette, the seventh trial, the band's edge)
                    t.kindHue ??= new System.Collections.Generic.Dictionary<string, float>();
                    t.kindHue["thorn_succulent"] = 42f;
                    // (its big mushrooms by the way, living plants since the fifth trial, with smaller, softer spots: at the shared
                    // 0.12 and 0.8 a leopard's cap of bright gold dots overhead)
                    t.bio["dry_mushroom"] = new Vector4(1, 0.07f, 0.3f, 0.5f);
                    t.kindFoot["curl_b_double"] = 0.5f;
                    t.kindFoot["curl_c_hook"] = 0.5f;
                    t.headGlowKinds = new[] { "curl_d_cluster", "curl_a_crozier", "fallen_leaf", "tiny_mushrooms", "coral_fungus", "jelly_fungus" };
                    t.headGlowFrom = new[] { -1f, -1f, -1f, -1f, -1f, -1f };
                    t.sunkKinds = new[] { "tiny_mushrooms" };
                    t.sunkBy = new[] { 0.28f };
                }
            }
            // (11-13, the hub for the user, beside v15 at the same three spots (cal_1113): its picture 0.084 to v15's 0.053, its
            // floor L 0.40 to 0.29, its family 8° to 23°, 21 kinds to 38, 80 lamps to 232, 702 motes circling its plants to 414, an
            // antenna's touch on its honey a faint brightening. Its night darker (HoneyRecipe), its ground as above; more of the
            // shared library, each borrowed kind pulled to a colour of its own along its band, amber to olive, darker than its honey;
            // spore stalks whose glass heads hold its honey, its lamps as v15's are; fewer croziers, so fewer motes; its glows in
            // its band; a touch's flare stronger; a few cool dark pebbles its one accent, on stone. -honey1113 0: as it was)
            if (Honey1113 && t.extraRules != null)
            {
                t.glassKinds = new[] { "spore_stalk" };
                var more = new System.Collections.Generic.List<ScatterRule>(t.extraRules);
                // (the middling ones before its small grass clumps up its banks, which took the room: spore stalks in twos to fours by
                // its floor's edge and up its banks; shelf fungi up its walls; lantern pods up its banks; seed husks by its floor's
                // edge. Placed after them and at these spacings' 1.4-2 times, round one: 28 stalks, 1 shelf, 2 pods, 1 husk. From a unit
                // up its bank: from its foot and from half a unit, rounds two and three, its seed cup a third of the way in found no room)
                int grass = more.FindIndex(r => r.plant == "dry_grass_tuft" && r.dMin >= 0.9f && r.spacing < 3f);
                if (grass >= 0) more[grass].spacing = Check("-honeygrass", 3f);   // (2.6 before: 496 tufts, its banks full; 3.4 in rounds two and three, 1113 plants in all)
                more.InsertRange(grass < 0 ? more.Count : grass, new[]
                {
                    new ScatterRule { plant = "spore_stalk", dMin = 1.1f, dMax = 4f, spacing = Check("-honeybulbs", 4.2f), height = new Vector2(1.0f, 2.2f), tilt = 0.25f, tintJitter = 0.08f, cluster = new Vector2Int(2, 4), patchiness = 0.4f },
                    new ScatterRule { plant = "bracket_shelf", dMin = 1.1f, dMax = 4.5f, spacing = 5.5f, height = new Vector2(1.2f, 2.4f), tilt = 0.35f, tintJitter = 0.1f, patchiness = 0.4f },
                    new ScatterRule { plant = "lantern_pods", dMin = 1.2f, dMax = 5f, spacing = 7f, height = new Vector2(2.2f, 3.8f), tilt = 0.12f, tintJitter = 0.08f, patchiness = 0.45f },
                    new ScatterRule { plant = "seed_husk", dMin = 1.1f, dMax = 3.5f, spacing = 8f, height = new Vector2(1.2f, 2.0f), tilt = 0.6f, tintJitter = 0.06f, patchiness = 0.4f },
                });
                // (and small cup and anemone fungi, dry curled leaves and gravel by its floor's edge, last, in the gaps)
                more.AddRange(new[]
                {
                    new ScatterRule { plant = "anemone_fungus", dMin = 0.9f, dMax = 3f, spacing = 5.5f, height = new Vector2(0.5f, 1.0f), tilt = 0.4f, tintJitter = 0.08f, cluster = new Vector2Int(1, 2), patchiness = 0.5f },
                    new ScatterRule { plant = "cup_fungus", dMin = 0.9f, dMax = 3.5f, spacing = 5.5f, height = new Vector2(0.5f, 1.0f), tilt = 0.4f, tintJitter = 0.1f, cluster = new Vector2Int(1, 2), patchiness = 0.5f },
                    new ScatterRule { plant = "fallen_leaf", dMin = 0.9f, dMax = 4f, spacing = 4f, height = new Vector2(0.5f, 1.0f), tilt = 1f, tintJitter = 0.12f, patchiness = 0.5f, noShadow = true },
                    new ScatterRule { plant = "pebble_cluster", dMin = 0.9f, dMax = 4.5f, spacing = 4f, height = new Vector2(0.25f, 0.55f), tilt = 0.9f, tintJitter = 0.12f, patchiness = 0.5f, noShadow = true },
                });
                t.extraRules = more.ToArray();
                // each pulled to a colour of its own along its band (HSV 30-65°: amber, honey, gold, straw, olive), its own colours'
                // light and dark kept, darker than its honey (kindGain); its own kinds a little apart too, not all one gold
                t.kindTint ??= new System.Collections.Generic.Dictionary<string, (Color to, float by)>();
                t.kindGlow ??= new System.Collections.Generic.Dictionary<string, float>();
                foreach (var (k, to, by, gain) in new[] {
                    ("spore_stalk", new Color(0.72f, 0.52f, 0.16f), 0.8f, 0.85f), ("bracket_shelf", new Color(0.52f, 0.38f, 0.18f), 0.85f, 0.55f),
                    ("lantern_pods", new Color(0.54f, 0.52f, 0.24f), 0.85f, 0.5f), ("seed_husk", new Color(0.62f, 0.54f, 0.30f), 0.8f, 0.55f),
                    ("anemone_fungus", new Color(0.64f, 0.40f, 0.14f), 0.85f, 0.55f), ("cup_fungus", new Color(0.60f, 0.50f, 0.16f), 0.85f, 0.5f),
                    ("fallen_leaf", new Color(0.52f, 0.40f, 0.20f), 0.85f, 0.6f), ("pebble_cluster", new Color(0.42f, 0.34f, 0.24f), 0.7f, 0.45f),
                    ("soil_spire", new Color(0.56f, 0.46f, 0.30f), 0.5f, 0.55f), ("jelly_fungus", new Color(0.68f, 0.42f, 0.10f), 0.8f, 0.7f),
                    ("coral_fungus", new Color(0.62f, 0.56f, 0.28f), 0.7f, 0.55f), ("tiny_mushrooms", new Color(0.56f, 0.44f, 0.26f), 0.7f, 0.6f),
                    ("dry_mushroom", new Color(0.52f, 0.48f, 0.26f), 0.6f, 0.45f), ("curl_c_hook", new Color(0.50f, 0.52f, 0.22f), 0.5f, 0.5f),
                    ("curl_b_double", new Color(0.50f, 0.52f, 0.22f), 0.5f, 0.5f), ("teasel", new Color(0.50f, 0.40f, 0.22f), 0.5f, 0.5f),
                    // (its dry grass, the most of its plants, a little toward olive straw; and its giants beyond the walls, whose v15 crowns
                    // glowed a teal haze between its plants halfway, dark umber and olive, round one)
                    ("dry_grass_tuft", new Color(0.56f, 0.55f, 0.26f), Check("-honeygrasstint", 0.45f), 0.62f), ("fan_tree", new Color(0.46f, 0.40f, 0.20f), 0.85f, 0.7f),
                    ("trunk_night", new Color(0.40f, 0.30f, 0.18f), 0.7f, 0.45f) })
                {
                    t.kindTint[k] = (to, by);
                    t.kindGain[k] = gain;
                }
                // (the spore stalks' heads lit more than the stalk, as the moss forest's k52: a dark shell round a small knot read as a
                // dark ball, and at gain 0.55, round two, as eyes, dark rims round white; lighter amber glass now. Their pods' light
                // low, a row of pale glowing ovals read as eggs in the sixth trial of 11-05)
                t.kindGlow["spore_stalk"] = Check("-honeybulbglow", 2f);
                t.kindGlow["lantern_pods"] = 0.6f;
                // (the dust in its air its pale gold, not v15's pale mist: stray cool specks by the ant, the colour review of round one)
                t.dustTint = new Color(t.glow[0].r * 0.8f, t.glow[0].g * 0.8f, t.glow[0].b * 0.8f, 0.8f);
                // (its new fungi lit at their markings alone, as its others: whole caps lit read as crystals; no markings on gravel)
                t.headGlowKinds = new[] { "curl_d_cluster", "curl_a_crozier", "fallen_leaf", "tiny_mushrooms", "coral_fungus", "jelly_fungus", "cup_fungus", "anemone_fungus" };
                t.headGlowFrom = new[] { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };
                t.bio["pebble_cluster"] = Vector4.zero;
                // fewer croziers, its loudest fine kind (103, three motes each): in twos to fours, sparser
                t.labTweaks["curl_a_crozier"] = new Vector4(-1f, 0f, 0f, 0.7f);
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "curl_a_crozier")] = Check("-honeycroziers", 1.3f);   // (1.5 in round one: 23 croziers, 354 motes; at 1.05, rounds two to four, 54 of them by its floor's edge took its seed cup's room a third of the way in; at 1.3, 34 and 531 motes, the cup in its first chamber again)
                // an antenna's touch as strong against its night as v15's (its things dark and small: their flare a faint brightening)
                t.touchGain = Check("-honeytouch", 2.5f);   // (touch_measure.py and the light where its flare lands, v15 0.06-0.09 of its picture's: at 1 a small honey drip's 0.01; a tall plant's 0.04-0.11 at 3.5 and 0.06-0.07 at 1.8, the drip's 0.02 at 1.8; its things small, its plants big: 2.5 between)
                // (its accent: a few of the floor's pebbles back, cool and dark, slate on its gold, a stone's colour; at its palette's
                // pale grey-green they read as eggs, 11-04)
                t.noKinds = System.Array.FindAll(t.noKinds, k => k != "Pebbles");
                t.thingColours["Pebbles"] = new Color(0.10f, 0.16f, 0.38f);   // (at 0.06, 0.10, 0.24 too dark to show, round one: no accent)
            }
            // its ants in its honey, as the amber nest's are in its amber (the 52nd: grey-blue, its one cool colour on a
            // living thing; leaning to the palette's turned colour, the ants' own teal still showed through)
            t.antTint = new Color(0.92f, 0.68f, 0.30f, 0.9f);   // (at 0.88, 0.72, 0.40 and 0.85, the 53rd's trial: a neutral grey)
            t.antRim = new Color(1.0f, 0.85f, 0.58f);
            return t;
        }
        static NestTheme ChartreuseBasic() => Basic("chartreuse", 90, "黄绿", "Chartreuse", "切叶蚁菌圃", "The Leafcutters' Garden",
            new[] { new Color(0.52f, 0.66f, 0.20f), new Color(0.58f, 0.62f, 0.42f), new Color(0.46f, 0.66f, 0.14f), new Color(0.60f, 0.64f, 0.46f), new Color(0.56f, 0.68f, 0.32f), new Color(0.78f, 0.88f, 0.56f) },
            new[] { new Color(0.76f, 0.28f, 0.18f), new Color(0.94f, 0.58f, 0.20f) },   // a red-veined leaf, orange petal pieces
            new[] { new Color(0.66f, 1.00f, 0.22f), new Color(0.78f, 1.00f, 0.40f), new Color(0.86f, 1.00f, 0.52f), new Color(0.72f, 1.00f, 0.30f) },
            new[] { new Color(0.96f, 0.95f, 0.82f), new Color(0.95f, 0.76f, 0.46f) },   // a pale cream, a muted amber
            new Color(0.56f, 0.52f, 0.24f), new Color(0.10f, 0.11f, 0.04f),
            new[] { "frond_a_feather", "curl_e_corkscrew", "crystal_a_spray", "crystal_b_fan", "crystal_c_mixed" },
            // (no lilac sponge mounds, on its slopes they read as nothing in particular; no fungus_garden, a brown-capped
            // white-stemmed mushroom that read as an ordinary one: its fungus is its own garden; no speckled pebbles,
            // pink-brown, read as eggs, and grey, as its fungus tufts)
            new[] { "tiny_mushrooms", "fallen_leaf", "boulder_moss", "coral_fungus" },
            // (the leafcutters' own: cut pieces standing like sails and lining the way, leaves with crescent bites, small
            // tufts of their fungus, drifts of the cut bits they dropped: its floor read as moss, the moss forest's)
            // (its drifts of dropped bits, LeafBits, left out: from the way they read as confetti, and its floor's own
            // texture is a litter of leaves)
            new[] { new Thing { kind = "LeafSail", weight = 22 }, new Thing { kind = "BittenLeaf", weight = 34 }, new Thing { kind = "FungusTuft", weight = 30 } },
            0.4f, "none", 0.4f, 0.32f, wayThing: "LeafSail", heart: "garden");
        public static readonly NestTheme Chartreuse = Garden(NestPalette.Apply(ChartreuseBasic(), NestPalette.For(3, LeafRecipe)));

        /// <summary>The garden's own touches over its palette (after NestPalette.Apply, which resets some of them).</summary>
        static NestTheme Garden(NestTheme t)
        {
            // (11-13, the hub: its plants' tints along its new band, yellow to chartreuse (OKLCH 108-129°, HSV about 62-88°), not
            // v15's sage and teal turned, which its band folded onto its green edge; its glows in its band, none in the palette's
            // accents (v15's coral, violet and straw turned: purple, blue and red), its small life too. At its end, the rest.
            // -leaf1113 0: as it was)
            if (Leaf1113)
            {
                t.body = Body8(new Vector3(0.82f, 0.065f, 122f), new Vector3(0.79f, 0.095f, 116f), new Vector3(0.79f, 0.065f, 129f), new Vector3(0.79f, 0.03f, 110f),
                    new Vector3(0.83f, 0.035f, 124f), new Vector3(0.73f, 0.055f, 114f), new Vector3(0.87f, 0.07f, 120f), new Vector3(0.83f, 0.055f, 108f));   // (4° greener than round two's, its stills 103°)
                HuesInto(t.glow, 102f, 122f);
                HuesInto(t.microLife, 98f, 128f);
                t.glowAccent = 0f;
                // (and its ground's tints, seven parts of its ground's points, yellow-olive and twice as vivid: v15's teal turned, a
                // grey green (OKLCH 150-180°, chroma 0.015-0.022) under its floor texture's own green leaves, they held its stills at
                // 119° whatever its palette's hue or its textures' turn, the probes; at 102° and its walls' textures turned 8°, round
                // one, its stills 99°, its floor ochre and mauve: 112°, its textures as they were; 103° there, 105° at 118°, round two: 120°)
                Color Olive(Color c, float k) { float sc = Mathf.Max(1f, Mathf.Max(c.r, Mathf.Max(c.g, c.b))); Vector3 l = NestPalette.Oklch(c / sc); Color o = NestPalette.FromOklch(new Vector3(l.x, l.y * k, LeafTry("-leafolive", 120f))) * sc; return new Color(o.r, o.g, o.b, c.a); }
                t.floor = Olive(t.floor, 2.8f); t.ground = Olive(t.ground, 2.8f); t.bank = Olive(t.bank, 2.4f); t.plateau = Olive(t.plateau, 2f); t.edge = Olive(t.edge, 1.5f);
            }
            // no snail shells, no crystal grains (the crystals growing by its way are its crystals), no big brown-capped
            // mushrooms on its floor (they read as an ordinary mushroom: its fungus is its garden)
            t.noKinds = new[] { "Shell", "Crystals", "Mushrooms", "Pebbles", "Seed", "Petal", "Blossom" };   // (round pebbles and seeds by its way read as eggs, its pale petals as coins)
            // its corals' pale tips lit over a long soft band up their growth, not from where their texture's glow starts
            // (that read as two halves, "上下两截"), the band starting higher and their tips' markings softer (at 0.62 the
            // upper half went near white with a halo); its tiny mushrooms' caps lit only toward their tops, and their lump
            // of soil under the floor (a hard-edged saucer): glowing whole they took the scene from its leaves and garden
            // (the eighteenth, at its brighter exposure: the corals' heads lit white over four tenths of a branch, two
            // halves again; now no head of light at all, only their branches' tips glowing, the texture's own pale tops
            // left as they are)
            // (the thirty-third: its curled fallen leaves, lit by their texture's glow flags and pale parts, the brightest
            // white thing in view: no light of their own)
            t.headGlowKinds = new[] { "coral_fungus", "tiny_mushrooms", "fallen_leaf" };
            t.headGlowFrom = new[] { -1f, -1f, -1f };
            // its tiny mushrooms fewer and only their spots lit (they filled the room the dropped plants left, 264 of them,
            // their mint caps glowing whole: from the way they read as crystals and took the scene from its leaves)
            // (its corals fewer too: blue among its leaves, they stood out more than the cut pieces)
            // (corals at 1.5: still the biggest, brightest thing in view; its crystals fewer, smaller and off the way: a cluster
            // three ants tall stood in the way in front of a cut leaf, more striking than the leaf)
            t.sparserKinds = new[] { "tiny_mushrooms", "coral_fungus", "crystal_a_spray", "crystal_b_fan", "crystal_c_mixed" };
            t.sparserBy = new[] { 1.8f, 2.8f, 1.15f, 1.15f, 1.15f };   // (corals at 2.1: a cyan clump still took the eye)   // (crystals at 1.5 and 0.7 off the way: one spray left of five, none)
            // its fern clumps fuller (three fronds alike read as thin), its corkscrews nearer the way (at a wall's foot, in
            // its dark, they read as hanging in the air)
            t.labTweaks = new System.Collections.Generic.Dictionary<string, Vector4>
            {
                { "frond_a_feather", new Vector4(2, 0, 0, 0) }, { "curl_e_corkscrew", new Vector4(0, 0, 2.2f, 0) },
                { "crystal_a_spray", new Vector4(0, 0.4f, 0, 0.65f) }, { "crystal_b_fan", new Vector4(0, 0.4f, 0, 0.8f) }, { "crystal_c_mixed", new Vector4(0, 0.4f, 0, 0.7f) },
            };
            // its fern's and corkscrew's tips stronger and a little smaller (the fourteenth review: in the right places,
            // following their growth, but so faint they read as frosted tips, not light); the corkscrew's smaller still and
            // brighter, its tips' spots too (the fifteenth: the back half of its leaves pale all over, soft, as frost)
            t.bio = new System.Collections.Generic.Dictionary<string, Vector4>
            {
                // (the thirty-third: the specks behind its tips (5) read as white flakes on it: its tips alone, as the fern's)
                { "coral_fungus", new Vector4(8, 0.05f, 0, 1f) },
                // (the twenty-ninth: the specks behind its tips (5) read as frost on its leaflets: its tips alone, a little
                // smaller; the thirty-third: still mint-white blobs, smaller again and in its own light colour, markColor;
                // the thirty-fifth: lime tips alone read as a real fern's new leaves, no pattern of its own: as its
                // corkscrew, which passed, a string of beads up its stems, its tips lit by its spots)
                // (beads at 14 and 0.05, at 18 and 0.035, read as scattered blotches or spots of light, not its own pattern:
                // its stems lit whole, its rachis and its leaflets' stalks a lit skeleton, as the reference's ferns' veins)
                { "frond_a_feather", new Vector4(2, 18, 1f, 1.1f) },
                { "fallen_leaf", Vector4.zero },
                // (the eighteenth: its tips alone, soft, read as an ordinary variegated vine: narrow rings up its stems only,
                // square to them as they twist, a beaded line following its spiral; its tips still lit by its spots below)
                // (the twenty-ninth: twenty wide rings read as broken white flecks, as snow: fewer and narrower, a string of
                // beads; its leaves' tips less, they went pale pink whole)
                { "curl_e_corkscrew", new Vector4(2, 11, 0.032f, 1.3f) },   // (narrower, on its stems: at 0.045 blotches)
            };
            t.spots = new System.Collections.Generic.Dictionary<string, Vector4[]> { { "curl_e_corkscrew", new[] { new Vector4(2, 0.86f, 0f, 0.4f) } }, { "frond_a_feather", new[] { new Vector4(2, 0.9f, 0f, 0.5f) } } };
            // its fern clumps darker at their foot (their lowest leaflets grey-white, standing on the floor, not in it)
            t.kindFoot = new System.Collections.Generic.Dictionary<string, float> { { "frond_a_feather", 0.58f } };
            t.sunkKinds = new[] { "tiny_mushrooms" };
            t.sunkBy = new[] { 0.28f };
            // the motes circling its plants smaller and softer, the motes in its air fewer to the eye, dimmer and in its
            // own yellow-green (the third and eleventh reviews: "太多、太白"); the huge trees beyond its walls a dim shape
            // in its night, neither a black hole in it nor a pale cloud over the way (1.4, and still at 1.15)
            t.moteSize = 0.4f;
            t.moteGain = 0.35f;   // (the fifteenth review: near the lens still white balls, not soft halos)
            t.motes = Color.Lerp(t.motes, t.glow[1], 0.7f) * 0.5f;
            t.farDim = 0.35f;   // (at 1, a big pale crown over its way; at 0.8, at 0.65 still a grey cloud above its walls: a dark shape)
            // its corals' own blue muted (saturated, they were the most striking thing in its greens and browns)
            t.kindSat = new System.Collections.Generic.Dictionary<string, float> { { "coral_fungus", 0.2f }, { "tiny_mushrooms", 0.35f }, { "trunk_night", 0.3f }, { "boulder_moss", 0.55f } };   // (and a fallen trunk's blue-teal scales across the way in, a cyan mossy boulder: the thirty-seventh, the most striking things in view)   // (coral 0.45, 0.32: still an icy blue among its olive and brown; the tiny mushrooms' blue caps, the thirty-seventh: brought from the blue forest)
            // its twigs and the roots at its walls' feet bark grey and olive, not the palette's mint (a big blue-teal
            // branch across the way was the most striking thing in view)
            // (and its fallen fern fronds sage and olive, not the palette's mintiest tints)
            t.thingTints = new System.Collections.Generic.Dictionary<string, int[]> { { "Twig", new[] { 3, 5 } }, { "Root", new[] { 3, 5 } }, { "Fern", new[] { 2, 5 } } };
            // (its vines olive, the forty-first: the big blue-teal scaly thing across the way in was not one of them, and
            // its family narrowed to 15°, its floor bright and dyed 3.3 %: the palette's)
            // its plants' markings in its own pale leaf-lime, stronger, their palest parts' faint light less: near white,
            // its fern's tips and its corkscrew's beads read as frost, one with the pale specks of its walls (the
            // twenty-ninth and thirty-third reviews)
            // (the thirty-seventh: in leaf-lime at 1.4 its markings read as moss spots, the colour of its floor, not as
            // light: paler and twice as strong, as the granary's gold went from "不发光" at 1.6 to light at 2.2)
            t.markColor = new Color(0.80f, 0.95f, 0.55f, 1f);
            // its corals and curled fallen leaves darker: pale and cold, the brightest plants on its green floor (the
            // thirty-third and thirty-fifth reviews)
            t.kindGain = new System.Collections.Generic.Dictionary<string, float> { { "coral_fungus", 0.5f }, { "fallen_leaf", 0.7f }, { "frond_a_feather", 0.85f }, { "curl_e_corkscrew", 0.9f } };   // (coral at 0.65, the fortieth: still half as light again as its floor)   // (its fern and corkscrew a little darker, so their markings read as light on them)
            t.markGain = 2.2f;
            t.faintGain = 0.5f;
            // its fallen leaves green, olive, tan and brown, no plum or rust (on its floor they read as painted patches)
            // (a tan one warmed its floor toward olive: a fresh green instead)
            t.leafColours = new[] { new Color(0.10f, 0.16f, 0.04f), new Color(0.16f, 0.18f, 0.05f), new Color(0.12f, 0.20f, 0.05f), new Color(0.14f, 0.10f, 0.05f), new Color(0.08f, 0.13f, 0.035f) };
            // its walls lighter than the palette's (and so its far floor's dark surface stays as it was): lifting the
            // ground's lightness for them lit its floor past its limit (L 0.54), and the walls still read dark and drab
            // (lifted more in red than blue they read olive, khaki halfway: as much, cooler; and its floor texture's own
            // olive, which shows through its pale tint, cooled a little)
            t.bank = Leaf1113 ? new Color(t.bank.r * 1.3f, t.bank.g * 1.3f, t.bank.b * 1.15f) : new Color(t.bank.r * 1.22f, t.bank.g * 1.32f, t.bank.b * 1.3f);   // (11-13: as light, not cooler: its walls yellow-olive, Garden's start)
            t.floorTexTint = Leaf1113 ? new Color(t.floorTexTint.r, t.floorTexTint.g, t.floorTexTint.b * 0.92f, t.floorTexTint.a) : new Color(t.floorTexTint.r * 0.88f, t.floorTexTint.g, t.floorTexTint.b * 1.04f, t.floorTexTint.a);   // (its floor A4, brown humus, 116°: a little olive in it)
            t.bankTexTint = Leaf1113 ? new Color(t.bankTexTint.r, t.bankTexTint.g, t.bankTexTint.b * 0.92f, t.bankTexTint.a) : new Color(t.bankTexTint.r * 0.94f, t.bankTexTint.g, t.bankTexTint.b * 1.05f, t.bankTexTint.a);   // (the thirtieth: halfway its walls still khaki)
            // the dust in its air and the glowing grains on its floor fewer and in its own light (pale specks everywhere
            // read as frost over its leaves)
            // (the twenty-ninth: in close-ups still dense pale specks, with the plants' markings read as snow: half again,
            // and more of its own colour)
            t.dustGain = 0.15f;
            t.dustTint = new Color(t.glow[1].r * 0.7f, t.glow[1].g * 0.7f, t.glow[1].b * 0.7f, 0.85f);
            t.grainGain = 0.12f;   // (at half, close up, still "like snow" over its leaves; at 0.3 the glowing grains on its walls, behind a close-up, still read as snow in the air)
            // its landmarks beside the way (no nest has a heart now: "不要用心脏的概念了"): its fungus garden, the heart
            // it had, at two places along the way (crowded with plants, at first one of them found no room; it now looks a
            // little before and after, and grows over what is low round it)
            t.landmark = "garden";
            t.landmarkAt = new[] { 0.28f, 0.66f };   // (three read as a repeated prop, not a landmark)
            // (11-04, the user: "这几个场景的丰富度，我觉得可能还没有V15那个高，可以稍微再增加一些细节", "除了蓝色以外，这几个场景还是
            // 有些太空了。可以增加一些大的素材也好、小的素材也好": 491 plants inside its walls against the blue forest's 1526, its
            // banks bare past its ferns. Now more of a garden's: roots through its chambers, shelf fungi up its walls, small cup
            // and jelly fungi by its floor's edge, more of its own ferns and corkscrews by its way, and its moss boulders, small
            // mushrooms and fallen leaves a little denser; the fungi near grey and lit only at their markings, as its small
            // mushrooms are (their whole caps lit read as crystals). Checks: -leafrich 0, as it was; -leafno a,b leaves those
            // kinds out)
            // (11-04, the user, of the granary's and the moss forest's yellow, for this nest too: "黄色的饱和度有点太高了，稍微降
            // 一些，或者减少一些这些很黄色的部分，然后像这种远景的也可以弱化，饱和度和亮度，然后自查如果光束不够显眼，压低场景的亮度，
            // 根据v15蓝色的效果为基准": its ground textures a little less saturated (its bright yellow-olive slopes), calmer and
            // darker far off as v15 falls into the night, its glowing points calmer from a few steps off, and the whole a little
            // darker (LeafRecipe) so its beams read. Checks: -leafgroundsat N (-1: as it was), -leafsatfar N (0: the same
            // everywhere), -leaffarfrom N, -leaffarto N, -leaffarkeep N (1: not darker), -leaffarsat N (1: off))
            float LeafTry(string arg, float otherwise) => Game.Arg(arg) is string la && float.TryParse(la, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float lv) ? lv : otherwise;
            t.groundSat = LeafTry("-leafgroundsat", Leaf1113 ? 1f : 0.8f);   // (11-13: 1, at its night 0.8 stops darker its picture's middle grey, chroma 0.042 to v15's 0.052)
            if (Leaf1113) t.groundHue = LeafTry("-leafgroundhue", 0f);   // (11-13: its walls' textures a little warmer; at 20 and 30, the probes, rust brown, autumn in a garden)
            float leafSatFar = LeafTry("-leafsatfar", 0.55f);
            if (leafSatFar > 0f) t.groundSatByDistance = new Vector4(LeafTry("-leafsatnear", Leaf1113 ? 1.5f : 1.3f), leafSatFar, 6f, 20f);   // (its near at 1, the second trial: greyish, 43 % less colourful than v15)
            float leafFarKeep = LeafTry("-leaffarkeep", 0.25f);   // (from 8 at 0.4 in the second trial, from 6 at 0.3 in the fourth: its middle distance's olive walls as bright as its near floor)
            if (leafFarKeep < 1f) t.farDark = new Vector4(LeafTry("-leaffarfrom", 4f), LeafTry("-leaffarto", 28f), leafFarKeep, 1f);
            // (and its walls round the ant a little darker, less of a glitter of white lines: as the granary's)
            t.wallGain = LeafTry("-leafwallgain", 0.85f);
            t.toSurface = LeafTry("-leaftosurface", 0.6f);
            float leafFarSat = LeafTry("-leaffarsat", 0.75f);
            if (leafFarSat < 1f) t.farSat = new Vector4(5f, 14f, leafFarSat, 1f);
            if (Game.Arg("-leafrich") != "0")
            {
                var no = new System.Collections.Generic.HashSet<string>((Game.Arg("-leafno") ?? "").Split(','));
                // (its living things in its own band, as the granary's are: in the first trial the blind review found cyan on
                // living things, its corkscrews' and vines' pale teal, its fungi's slate blue, "活物上有青色"; their own colours and
                // tints folded into yellow-green to green, half as vivid where they are turned)
                // (11-13, the user: "黄绿和绿色的颜色要有一点区分": 85 ± 25 to 75 ± 15, yellow to chartreuse, 60-90°; the moss forest's
                // from 105 ± 30 to 120 ± 18, 102-138, so the two no longer meet)
                t.ownBand = new Vector2(LeafTry("-leafbandcentre", Leaf1113 ? 75f : 85f), LeafTry("-leafband", Leaf1113 ? 15f : 25f));   // (95 ± 35 in the second trial: its shelf fungi still blue-grey, the band's green edge a cool green)
                t.tintBand = new Vector2(LeafTry("-leafbandcentre", Leaf1113 ? 75f : 85f), LeafTry("-leafband", Leaf1113 ? 15f : 25f));
                // (and its floor's own small growth, moss cushions with their stalks, seedlings, clover and lichen, in its leaf
                // colours, not the palette's tints: a cyan cushion with stalks by its way's end and cyan two-leaved seedlings by
                // its way in were the most vivid things in the second trial; no feathers, pale flakes)
                t.thingColours = new System.Collections.Generic.Dictionary<string, Color>
                    { { "Moss", new Color(0.08f, 0.09f, 0.03f) }, { "Seedling", new Color(0.12f, 0.17f, 0.04f) }, { "Clover", new Color(0.10f, 0.15f, 0.035f) }, { "Lichen", new Color(0.12f, 0.13f, 0.06f) } };   // (its moss olive brown: at 0.09, 0.13, 0.03 a bright green cushion, the moss forest's, the fourth trial)
                t.noKinds = new System.Collections.Generic.List<string>(t.noKinds) { "Feather", "Moss" }.ToArray();   // (and no moss cushions: green, with their stalks, the moss forest's, the fourth and fifth trials; its own floor's moss texture is enough, "青苔少一点")
                // (no spray crystals: a cyan sponge tuft by its way's end, the most vivid thing there, as in the granary)
                t.labPlants = System.Array.FindAll(t.labPlants, k => k != "crystal_a_spray");
                // (its vines dark olive stems, their veins and tips its pale lime, fewer hooks: pale teal-white tubes arched over
                // its way, "青白螺旋藤"; and no roots at its walls' feet: a big blue-grey scaly tube by its way in, "像蛇，又像根",
                // as the granary's and the moss forest's read as worms and beads)
                t.vineDark = new Color(0.035f, 0.042f, 0.015f);
                t.vineLeaf = new Color(0.08f, 0.11f, 0.03f);
                t.vineDarken = 0.95f;
                t.vineLight = new Color(0.72f, 0.9f, 0.45f, 1f);
                t.vineGlow = 0.6f;
                t.vineCurl = 0.4f;
                t.rootWidth = 0f;
                // (and no fan tree, the blue forest's, at its junction: its trunk the big scaly tube by its way in that every
                // review since the 37th found the most striking thing there, blue-grey, sage under its band; as in the granary,
                // its landmarks are its own, its fungus gardens)
                t.noJunctionTree = true;
                t.scatterPlants = System.Array.FindAll(new[] { "tiny_mushrooms", "fallen_leaf", "boulder_moss", "coral_fungus", "root_arch", "bracket_shelf", "cup_fungus", "jelly_fungus" }, k => !no.Contains(k));   // (no dry grass either: tan and orange tufts in its greens, the first trial)   // (no porous trunks: in a trial, 11-04, a big blue-teal scaly trunk by its way, its own texture's colour, the most striking thing in view, as the 37th review found one by its way in)
                // (and more of its own ferns and corkscrews by its way)
                t.sparserKinds = new[] { "tiny_mushrooms", "coral_fungus", "crystal_a_spray", "crystal_b_fan", "crystal_c_mixed", "boulder_moss", "fallen_leaf", "root_arch", "cup_fungus", "jelly_fungus", "frond_a_feather", "curl_e_corkscrew" };
                t.sparserBy = new[] { 1.8f, 2.8f, 1.15f, 1.3f, 1.3f, 1f, 0.8f, 1.3f, 1.4f, 1.6f, 0.8f, 0.8f };   // (its small mushrooms 1.3 in the first trial, white round caps in a heap, "有点像卵"; its boulders an even dot pattern from above at 0.8)
                // (its shelf and cup fungi near grey: at 0.5 and 0.35 the shelves a pale blue-teal stack, the cups slate blue, their
                // own textures' cool on living things, the first trial)
                foreach (var (k, s) in new[] { ("root_arch", 0.6f), ("bracket_shelf", 0.15f), ("cup_fungus", 0.15f), ("jelly_fungus", 0.2f) })
                    t.kindSat[k] = s;
                foreach (var (k, g) in new[] { ("root_arch", 0.7f), ("bracket_shelf", 0.6f), ("cup_fungus", 0.6f), ("jelly_fungus", 0.7f), ("crystal_b_fan", 0.6f), ("crystal_c_mixed", 0.6f), ("tiny_mushrooms", 0.75f) })
                    t.kindGain[k] = g;
                // big fallen leaves lying up its banks, a few ants long: the leaves its ants cut from, its own large forms
                t.extraRules = System.Array.FindAll(new[]
                {
                    new ScatterRule { plant = "fallen_leaf", dMin = 0.3f, dMax = 6f, spacing = 4.5f, height = new Vector2(0.6f, 1.2f), tilt = 1f, tintJitter = 0.12f, patchiness = 0.5f, noShadow = true },   // (6 apart up to 5 in the second trial: its gate's sides and half way's left bank still bare)
                }, r => !no.Contains(r.plant));
                t.headGlowKinds = new[] { "coral_fungus", "tiny_mushrooms", "fallen_leaf", "cup_fungus", "jelly_fungus" };
                t.headGlowFrom = new[] { -1f, -1f, -1f, -1f, -1f };
                // its small life in its own leaf colours, not v15's pale cyan (fixed in the shader for every nest until 11-04)
                t.midgeTint = new Color(0.17f, 0.24f, 0.05f, 0.5f);
                t.midgeWing = new Color(0.10f, 0.13f, 0.05f);
                // (11-05, the user: "对比一下其他颜色的版本和v15的素材数量，我现在感觉其他版本的场景不够丰富啊": 906 plants of 14 kinds
                // against the blue forest's 1534 of 38, and bare floor beside its way. Now more of the shared library, folded into
                // its band: beside its way, on both sides, forms one and a half to three and a half ants tall (spongy mounds as its
                // gardens are, stalked puffballs whose hearts glow faintly, pod stalks, hooked croziers, branching coral, the soil
                // turrets a leafcutter nest raises); up its banks and on its plateau big dry mushrooms, taller turrets, pods, more
                // sponges and croziers; and anemone fungi by its floor's edge. Its rules run last, the big ones first. Left out: what
                // read as eggs (pebbles, seed heaps), the dry grass (tan in its greens), porous trunks and the fan tree (a blue
                // scaly trunk), glass bulbs and sponges, the moss forest's and the amber nest's own. Checks: -leafrich2 0, as on
                // 11-04; -leafno a,b leaves those kinds out)
                if (Game.Arg("-leafrich2") != "0")
                {
                    // (from 0.3 onto its floor: from 0.9, the fourth trial, its garden found no room in its first chamber a little past
                    // a quarter of the way in, the probes; -leafbeside d for others)
                    float besideFrom = float.TryParse(Game.Arg("-leafbeside") ?? "", System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float lbf) ? lbf : -0.3f;
                    ScatterRule Beside(string plant, float spacing, float lo, float hi, int c0 = 1, int c1 = 1) => new ScatterRule { plant = plant, dMin = besideFrom, dMax = 1.3f, spacing = spacing,
                        height = new Vector2(lo, hi), tilt = 0.12f, tintJitter = 0.1f, patchiness = 0.2f, cluster = new Vector2Int(c0, c1) };
                    var more = new System.Collections.Generic.List<ScatterRule>(t.extraRules ?? new ScatterRule[0]);
                    more.AddRange(System.Array.FindAll(new[]
                    {
                        // beside the way, both sides
                        Beside("sponge_mound", 6f, 1.5f, 2.6f),
                        new ScatterRule { plant = "puff_a_stalked", dMin = -0.7f, dMax = 1.3f, spacing = 9f, height = new Vector2(1.8f, 3.2f), tilt = 0.15f, tintJitter = 0.08f, patchiness = 0.2f,
                            tuft = new Vector2Int(3, 5), tuftLean = 12f, tuftScale = new Vector2(0.55f, 1f) },
                        Beside("lantern_pods", 8f, 2.0f, 3.6f),
                        new ScatterRule { plant = "curl_c_hook", dMin = -0.5f, dMax = 1.5f, spacing = 10f, height = new Vector2(2f, 3.6f), tilt = 0.2f, tintJitter = 0.08f, patchiness = 0.2f,
                            tuft = new Vector2Int(2, 3), tuftLean = 10f, tuftFace = -90f, tuftScale = new Vector2(0.7f, 1f) },
                        Beside("coral_b_branching", 10f, 1.4f, 2.4f, 1, 2),
                        Beside("soil_spire", 9f, 1.8f, 3.4f),
                        // up its banks and on its plateau, larger
                        new ScatterRule { plant = "dry_mushroom", dMin = 3f, dMax = 15f, spacing = 12f, height = new Vector2(4f, 8f), tilt = 0.06f, tintJitter = 0.08f, patchiness = 0.4f },
                        new ScatterRule { plant = "soil_spire", dMin = 2.5f, dMax = 14f, spacing = 11f, height = new Vector2(3.5f, 7f), tilt = 0.08f, tintJitter = 0.1f, patchiness = 0.4f },
                        new ScatterRule { plant = "lantern_pods", dMin = 1.5f, dMax = 8f, spacing = 9f, height = new Vector2(2.6f, 4.6f), tilt = 0.12f, tintJitter = 0.08f, patchiness = 0.5f },
                        new ScatterRule { plant = "sponge_mound", dMin = 0.5f, dMax = 7f, spacing = 4f, height = new Vector2(1.2f, 2.6f), tilt = 0.7f, tintJitter = 0.15f, patchiness = 0.5f },
                        new ScatterRule { plant = "curl_b_double", dMin = 0.2f, dMax = 3.5f, spacing = 11f, height = new Vector2(2f, 3.6f), tilt = 0.2f, tintJitter = 0.08f, patchiness = 0.4f },
                        // small things by its floor's edge
                        new ScatterRule { plant = "anemone_fungus", dMin = -0.6f, dMax = 2.5f, spacing = 4.5f, height = new Vector2(0.8f, 1.5f), tilt = 0.4f, tintJitter = 0.08f, cluster = new Vector2Int(1, 2), patchiness = 0.5f },   // (from 1.2 onto its floor until the fourth trial)
                    }, r => !no.Contains(r.plant)));
                    // its own new plants (11-05, as the granary's, Tripo, 02_Concepts/Richness_v1_蜜罐切叶): big pieces of leaf the ants
                    // have cut, standing on their edges in twos and threes like sails; young saplings whose leaves they have been
                    // cutting, crescent bites in them; pillars of its fungus garden grown up a rootlet. Beside its way after its
                    // other big ones, and up its banks; in its band. A kind not built yet is left out (Scatter). Off with -leaftripo 0
                    if (Game.Arg("-leaftripo") != "0")
                    {
                        more.InsertRange(more.FindIndex(r => r.plant == "soil_spire") + 1, System.Array.FindAll(new[]
                        {
                            Beside("cut_leaf", 6f, 1.6f, 2.8f, 2, 3),
                            // (its saplings in groups of three to five from one root, mixed heights, one leafy mass: one thin stem alone
                            // is flat, the hub; the user: "做成一丛一丛")
                            new ScatterRule { plant = "bitten_sapling", dMin = besideFrom, dMax = 1.3f, spacing = 9f, height = new Vector2(2.6f, 4.2f), tilt = 0.1f, tintJitter = 0.1f, patchiness = 0.2f,
                                tuft = new Vector2Int(3, 5), tuftLean = 14f, tuftScale = new Vector2(0.55f, 1f) },
                            Beside("garden_pillar", 9f, 2.0f, 3.6f),
                            new ScatterRule { plant = "cut_leaf", dMin = 1f, dMax = 8f, spacing = 7f, height = new Vector2(2f, 3.5f), tilt = 0.25f, tintJitter = 0.1f, cluster = new Vector2Int(2, 3), patchiness = 0.45f },
                            new ScatterRule { plant = "bitten_sapling", dMin = 1.5f, dMax = 10f, spacing = 10f, height = new Vector2(3.5f, 6f), tilt = 0.08f, tintJitter = 0.1f, patchiness = 0.45f,
                                tuft = new Vector2Int(3, 5), tuftLean = 12f, tuftScale = new Vector2(0.55f, 1f) },
                            new ScatterRule { plant = "garden_pillar", dMin = 2f, dMax = 10f, spacing = 10f, height = new Vector2(3f, 5.5f), tilt = 0.06f, tintJitter = 0.08f, patchiness = 0.45f },
                        }, r => !no.Contains(r.plant)));
                        foreach (var (k, g) in new[] { ("cut_leaf", 0.6f), ("bitten_sapling", 0.6f), ("garden_pillar", 0.55f) })
                            t.kindGain[k] = g;
                        foreach (var (k, sat) in new[] { ("cut_leaf", 0.6f), ("bitten_sapling", 0.6f), ("garden_pillar", 0.4f) })
                            t.kindSat[k] = sat;
                        t.bio["cut_leaf"] = new Vector4(4, 0.04f, 0, 0.8f);          // its veins and cut rims
                        t.bio["bitten_sapling"] = new Vector4(5, 0.04f, 0, 0.8f);    // its shoots' tips
                        t.bio["garden_pillar"] = new Vector4(1, 0.08f, 0.34f, 0.9f); // spots, as its fungus garden's
                    }
                    t.extraRules = more.ToArray();
                    foreach (var (k, g) in new[] { ("sponge_mound", 0.7f), ("lantern_pods", 0.6f), ("curl_c_hook", 0.8f), ("curl_b_double", 0.8f), ("coral_b_branching", 0.6f), ("soil_spire", 0.6f),
                        ("dry_mushroom", 0.6f), ("anemone_fungus", 0.6f) })
                        t.kindGain[k] = g;
                    // and two large things on either side of the way where its pictures stand (LabNest.PlaceObjects), living plants
                    // in its band (as relics, toward body[0], teal sponges, blue-grey boulders and rust turrets at 0.4-0.6, the
                    // first trial, blue-teal ones at 1, the second); its small mushrooms and corals a little denser, its sponges and
                    // anemones too
                    t.objects = "leafcut";
                    t.sparserBy[System.Array.IndexOf(t.sparserKinds, "tiny_mushrooms")] = 1.4f;
                    t.sparserBy[System.Array.IndexOf(t.sparserKinds, "coral_fungus")] = 1.8f;
                    foreach (var (k, sat) in new[] { ("sponge_mound", 0.4f), ("soil_spire", 0.5f), ("dry_mushroom", 0.5f), ("anemone_fungus", 0.4f), ("coral_b_branching", 0.6f) })
                        t.kindSat[k] = sat;
                    t.headGlowKinds = new[] { "coral_fungus", "tiny_mushrooms", "fallen_leaf", "cup_fungus", "jelly_fungus", "anemone_fungus" };
                    t.headGlowFrom = new[] { -1f, -1f, -1f, -1f, -1f, -1f };
                    t.heartLampGain = 0.35f;   // (its puffballs' hearts a faint light, as the granary's 0.3: at 1 a great white glow)
                }
            }
            // (11-13, the hub for the user, beside v15 at the same three spots (cal_1113): its picture 0.096 to v15's 0.053, its
            // colourfulness 7.8 to 17 (grey: most of its borrowed kinds greyed to keep their own blues off it), its family 10° to 23°,
            // 26 kinds to 38, 32 lamps to 232, 981 motes circling its plants to 414 (223 fern fronds, three each), an antenna's touch
            // on a cut leaf a faint brightening. Its night darker (LeafRecipe), its ground yellower and purer (above); every kind
            // pulled to a colour of its own along its band instead of greyed; spore stalks whose glass heads hold a light, the
            // gongylidia its ants farm, its lamps as v15's are; four more of the shared library; fewer fronds, so fewer motes; a
            // touch's flare stronger; a few cool dark pebbles its one accent, on stone. -leaf1113 0: as it was)
            if (Leaf1113 && t.extraRules != null)
            {
                t.glassKinds = new[] { "spore_stalk" };
                var more = new System.Collections.Generic.List<ScatterRule>(t.extraRules);
                // (the middling ones before its small anemones: spore stalks in twos to fours by its floor's edge and up its banks;
                // grass the ants cut, in small clumps up its banks; a few seed husks by the way; fiddleheads among its ferns)
                int small = more.FindIndex(r => r.plant == "anemone_fungus");
                more.InsertRange(small < 0 ? more.Count : small, new[]
                {
                    new ScatterRule { plant = "spore_stalk", dMin = -0.2f, dMax = 2.5f, spacing = LeafTry("-leafbulbs", 4.2f), height = new Vector2(1.0f, 2.2f), tilt = 0.25f, tintJitter = 0.08f, cluster = new Vector2Int(2, 4), patchiness = 0.4f },
                    new ScatterRule { plant = "dry_grass_tuft", dMin = 1f, dMax = 8f, spacing = 3.4f, height = new Vector2(0.8f, 1.6f), tilt = 0.4f, tintJitter = 0.12f, patchiness = 0.5f, noShadow = true,
                        tuft = new Vector2Int(2, 3), tuftLean = 18f, tuftScale = new Vector2(0.6f, 1f) },
                    new ScatterRule { plant = "seed_husk", dMin = 0f, dMax = 3f, spacing = 9f, height = new Vector2(1.2f, 2.0f), tilt = 0.6f, tintJitter = 0.06f, patchiness = 0.4f },
                    new ScatterRule { plant = "curl_a_crozier", dMin = -0.3f, dMax = 3.6f, spacing = 14f, height = new Vector2(1.3f, 2.6f), tilt = 0.2f, tintJitter = 0.08f, patchiness = 0.3f,
                        tuft = new Vector2Int(2, 4), tuftLean = 12f, tuftFace = -90f, tuftScale = new Vector2(0.55f, 1f) },
                });
                t.extraRules = more.ToArray();
                // every kind pulled to a colour of its own along its band (HSV 61-84°: mustard, straw, lemon-olive, yellow-green,
                // chartreuse, olive), its own light and dark kept, instead of greyed (kindSat 0.15-0.5 before, its colourfulness half
                // v15's); the fungus garden's sponges its pale straw
                t.kindTint ??= new System.Collections.Generic.Dictionary<string, (Color to, float by)>();
                t.kindGlow ??= new System.Collections.Generic.Dictionary<string, float>();
                foreach (var (k, to, by, gain) in new[] {
                    ("spore_stalk", new Color(0.62f, 0.66f, 0.40f), 0.7f, 0.8f), ("dry_grass_tuft", new Color(0.52f, 0.60f, 0.20f), 0.8f, 0.6f),
                    ("seed_husk", new Color(0.62f, 0.63f, 0.34f), 0.8f, 0.55f), ("curl_a_crozier", new Color(0.56f, 0.64f, 0.22f), 0.6f, 0.7f),
                    ("bracket_shelf", new Color(0.60f, 0.61f, 0.18f), 0.85f, 0.6f), ("cup_fungus", new Color(0.62f, 0.63f, 0.34f), 0.85f, 0.6f),
                    ("jelly_fungus", new Color(0.64f, 0.65f, 0.16f), 0.85f, 0.7f), ("coral_fungus", new Color(0.56f, 0.66f, 0.30f), 0.8f, 0.5f),
                    ("tiny_mushrooms", new Color(0.60f, 0.62f, 0.30f), 0.8f, 0.75f), ("anemone_fungus", new Color(0.42f, 0.46f, 0.18f), 0.85f, 0.6f),
                    ("sponge_mound", new Color(0.66f, 0.66f, 0.42f), 0.7f, 0.7f), ("soil_spire", new Color(0.50f, 0.51f, 0.26f), 0.6f, 0.6f),
                    ("dry_mushroom", new Color(0.56f, 0.57f, 0.32f), 0.6f, 0.6f), ("lantern_pods", new Color(0.52f, 0.60f, 0.20f), 0.85f, 0.6f),
                    ("root_arch", new Color(0.42f, 0.44f, 0.20f), 0.6f, 0.7f), ("boulder_moss", new Color(0.36f, 0.42f, 0.16f), 0.6f, 0.8f),
                    ("coral_b_branching", new Color(0.56f, 0.66f, 0.30f), 0.7f, 0.6f), ("curl_c_hook", new Color(0.56f, 0.64f, 0.22f), 0.5f, 0.8f),
                    ("curl_b_double", new Color(0.56f, 0.64f, 0.22f), 0.5f, 0.8f), ("fallen_leaf", new Color(0.52f, 0.60f, 0.20f), 0.6f, 0.7f),
                    ("fan_tree", new Color(0.42f, 0.46f, 0.20f), 0.85f, 0.7f), ("trunk_night", new Color(0.40f, 0.38f, 0.22f), 0.7f, 0.6f) })
                {
                    t.kindTint[k] = (to, by);
                    t.kindGain[k] = gain;
                    t.kindSat.Remove(k);
                }
                // (its cut leaves and saplings a little more of their own green, still in its band)
                t.kindSat["cut_leaf"] = 0.85f;
                t.kindSat["bitten_sapling"] = 0.85f;
                t.kindGlow["spore_stalk"] = LeafTry("-leafbulbglow", 1.5f);   // (2 in round one: lime pompoms, the content review; paler glass and less light, as v15's heads)
                t.kindGlow["lantern_pods"] = 0.7f;
                // (no markings on its grass: lit at their tips by the shared table, a field of pale specks over its banks)
                t.bio["dry_grass_tuft"] = Vector4.zero;
                // fewer fern fronds and corkscrews, its loudest fine kinds (223 and 44 fronds, three motes each): its clumps of five
                // to eight fronds, not seven to ten, sparser along the way
                t.labTweaks["frond_a_feather"] = new Vector4(0, 0, 0, 0);
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "frond_a_feather")] = LeafTry("-leaffronds", 1.45f);   // (1.7 in round one: 60 fronds, the way in's right bank bare)
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "curl_e_corkscrew")] = LeafTry("-leafcorkscrews", 1.05f);
                // an antenna's touch as strong against its night as v15's (its cut leaves dark: their flare a faint brightening)
                t.touchGain = LeafTry("-leaftouch", 0.75f);   // (touch_measure.py, the net light a touch adds over its picture's, v15 0.07: at 1, 0.02 (its target a cut leaf); round two, its target a garden bush, -0.04 at 0, 0.35 at 4, a lime-white ball; round three 0.14 at 1.2)
                // (its accent: a few of the floor's pebbles back, cool and dark, slate among its greens, a stone's colour; at the
                // palette's pink-brown and grey they read as eggs and as its fungus tufts)
                t.noKinds = System.Array.FindAll(t.noKinds, k => k != "Pebbles");
                t.thingColours["Pebbles"] = new Color(0.10f, 0.16f, 0.38f);   // (at 0.06, 0.10, 0.24 too dark to show, round one: no accent)
            }
            return t;
        }

        static NestTheme trial, leafTrial;

        /// <summary>A nest without these of the floor's things (after NestPalette.Apply, which clears the list).</summary>
        static NestTheme Without(NestTheme t, params string[] kinds)
        {
            t.noKinds = kinds;
            return t;
        }

        static NestTheme Patched(NestTheme t, Color patchA, Color patchB)
        {
            t.floorPatchA = patchA;
            t.floorPatchB = patchB;
            return t;
        }

        /// <summary>The honey granary and the leafcut garden as they were before the palette recipe (2026-10-26: the
        /// effect images' colours, their things and plants keeping more of their own, the ground brighter, patches of other
        /// materials on it), for checks comparing the two at the same moment (-palette before).</summary>
        static NestTheme Before(NestTheme t, Color patchA, Color patchB)
        {
            t.floorPatchA = patchA;
            t.floorPatchB = patchB;
            t.thingKeep = 0.7f;
            t.plantKeep = new Vector2(0.78f, 0.92f);
            t.groundTexMix = 0.6f;
            t.floorVary = 40f;
            t.saturation = 0f;
            t.exposureLift += 0.45f;
            t.noKinds = new string[0];
            return t;
        }
        static readonly NestTheme YellowBefore = Before(YellowBasic(), new Color(0.30f, 0.20f, 0.11f, 0.85f), new Color(0.80f, 0.70f, 0.45f, 0.7f));
        static readonly NestTheme ChartreuseBefore = Before(ChartreuseBasic(), new Color(0.38f, 0.25f, 0.12f, 0.85f), new Color(0.72f, 0.74f, 0.66f, 0.6f));
        // the moss forest: v15's palette turned to segment 4 (NestPalette). Its hue turned toward blue-green and its
        // family spread toward the yellow-green of moss tips, away from the leafcut garden next to it (its world 128°,
        // its plants spread toward teal): an emerald world, not a leaf-green one. As bright as the garden ("颜色要够亮,
        // 不要暗沉、土"). (Variants tried with -recipe; see Docs/报告/2026-10-27_苔藓森林/: at full chroma, 11 % of the
        // picture loud, its floor the loudest; its family spread wider, 14° read as one green)
        // (review k2: at 1 stop 0.094 bright, too near the garden's "太暗" 0.076, and its family 13° wide)
        // (review k4: brighter, its floor round the ant dyed green: base chroma 0.6 -> 0.5; its family's width waits for
        // its own ground textures and its lichen and liverwort models, more spread toward gold brought the gold back)
        // (review k5: the floor round the ant still a bright green pool: ground gain 0.2 -> 0.17)
        // (review k7: at 1.35 stops 0.113, the 0.11 the garden was "还是太暗" at: 1.5, its floor's green taken down in its
        // ground textures' saturation instead, GameConfig)
        // (review k12: its own floor a lit green lawn, L 0.50: 0.2 stops more, the light on its plants and things rather
        // than its floor, as the leafcut garden's, its floor's gain down; base chroma 0.5 -> 0.45. The gain is 1 + this in
        // a warm world, and green counts warm: at 0.09 with the brighter exposure the floor stayed at L 0.49, k13; at -0.4
        // its floor about half as bright, as the granary's at -0.5)
        // (review k14: its floor L 0.44, its lower third still half as bright again as the rest, v15's level: -0.6, and a
        // tenth of a stop more for the rest)
        // (review k15: its lower third still 1.4 times the rest: -0.7, and the light near the ant halved, Mossy: nearLift;
        // the picture then 0.095, under the garden's "还是太暗" 0.11: 0.15 stops more, the guiding light's pool on its floor
        // dimmer instead, Mossy: beacon; at 1.95 stops still 0.091, its pools of light gone: 2.3 stops, as the granary's,
        // the floor held down apart, -0.85)
        // (review k23, after the game kept glowing things at v15's light however far a nest lifts its exposure: 0.082,
        // its walls near black under a lighter grey-green sky, 12 degrees greener than the garden: its walls and floor
        // lifted, not the exposure (Mossy: wallGain), its sky darker, 5 degrees greener)
        // (review k26, its floor 1.4 times the rest: its walls lifted more; k28, the walls' own colours lifted, its floor then
        // darker than the rest, 0.88, the whole still 0.080: its floor up again, -0.6)
        // (review k29 passed its colours; both it and the content review found it close to the leafcut garden, 13 degrees:
        // 4 degrees greener)
        // (11-03, the user, of k33 against its first version: "往第零版的颜色靠一靠，但是不要这么饱和，现在有点太不饱和了",
        // "亮度上也可以向第零版靠一靠，但是不要这么暗，现在有点太亮了，缺少一些神秘感": halfway to the first version's
        // darkness and saturation, 0.097 -> 0.068 against its 0.041 on the same four stills. 2.3 stops and a lift of 0.09
        // were a grey veil over its walls and floor: 1.85 and 0.04; its chroma up, the lights' only a little (at 1.8 the
        // ring and the gate turned turquoise, k34 trials; its floor and walls are their textures' colours, Mossy: groundSat)
        // (11-04, the user: "自查如果光束不够显眼，压低场景的亮度，根据v15 蓝色的效果为基准": round its guiding beams the
        // scene was half as light again as v15's, its beams 3.3 times their background against v15's 4.2; at 1.6 stops,
        // k35 and k36, 0.054, the colour review: "又回到了用户说的'这么暗'", its beams already standing further above
        // what is behind them than v15's, by lightness, 0.52 against 0.38. So 1.85 again, and its far off much darker,
        // Mossy: the light moved from its far walls to its near floor. Its hue family wider, 1.3: at 16 degrees half its
        // middle colours one green, k36. A tenth of a stop more with its slopes darker from 3 units, k38 (0.061 at k37,
        // the review's floor 0.058). -mossrich 0: as k34)
        // (k53, the hub for the user, 11-13, "环境亮度…参考蓝色版本": as light as the blue forest at the same places, 0.053,
        // 1.6 stops, its highlights 0.79 against 0.78; its middle chroma up, 1.5 and 1.25, 0.054 against blue's 0.052.
        // -mossk53 0: as k52)
        static readonly bool MossK53 = Game.Arg("-mossk53") != "0";
        public static readonly NestPalette.Recipe MossRecipe = new NestPalette.Recipe { spread = Game.Arg("-mossrich") != "0" ? 1.3f : 1.1f, spreadSide = -1f, exposure = Game.Arg("-mossrich") != "0" ? (MossK53 ? 1.6f : 1.95f) : 1.85f, groundLift = 0.04f, groundGain = -0.6f,
            baseChroma = 0.8f, midChroma = MossK53 ? 1.5f : 1.15f, highChroma = MossK53 ? 1.25f : 1.1f, hueNudge = 25f, jitter = 1.3f, skyGain = 0.6f };   // (sky 0.7, k26: the walls still darker than it)
        static NestTheme mossTrial;
        public static readonly NestTheme Green = Mossy(NestPalette.Apply(GreenBasic(), NestPalette.For(4, MossRecipe)));
        /// <summary>The moss forest after its palette: no petals, blossoms or white feathers on its floor (a moss forest;
        /// a feather at the way's end read as a sheet of white paper), its light gates as dim as its first version's (at
        /// v15's, the gate behind its heart stood as a bright disc beside the drop). Its boulders and cushions of moss take
        /// the family's calm green, the gold yellow left to small things (each plant kind takes one palette colour by its
        /// name, each floor thing one of a few: the boulders took the most vivid gold, and half the moss cushions v15's
        /// pale yellow-green accent turned to gold, then, paled, still twice as bright as the floor: now a darker green).
        /// None of the leafcut garden's sponge mounds, the blue forest's cup fungi or the pebble heaps (five of its six
        /// floor plants were the garden's; moss covers stones). Its walls dark surfaces, not a speckle of pale grey
        /// points, and its air less snowy; its small mushrooms with clear spots of their own (their pale bodies hid the
        /// shared pattern). Its palest middle colours darker: after its exposure was lifted, the moss cushions,
        /// mushrooms, stones and leaves that took them were the brightest patches, 1.6 to 2 times the floor, a scatter of
        /// pale confetti; its mushrooms' slot an olive brown, so their spots show; its plants keep less of their own pale
        /// textures; the huge trees beyond its walls dark shapes (a pale grey-green canopy stood out). No dew drops until
        /// it has its own (they are the azure nest's marbles too: their lamps were the brightest white balls in it).</summary>
        static NestTheme Mossy(NestTheme t)
        {
            Color Dim(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, c.a);
            // (no snail shells, seeds, pebbles, crystals or clover either: in its palette's colours they were spotted
            // brown and pink balls and blue-green leaf clumps nobody could name, review k20; nor the floor's lichen
            // crusts and fallen leaves, pale purple wrinkled clumps in the palette's lilac: keeping a third of their own
            // pale colours, under a grey-green or a dead leaf's brown of their own the crusts still read as white crumpled
            // paper, k22 and k23, and the leaves, which the kinds left out turn into, as large pale tan sheets, k24; its
            // moss, mushrooms, seedlings, ferns and twigs stay)
            // (nor the floor's twigs, seedlings and mushrooms: a grey-pink worm, a pale seedling taller than the parasols and a
            // spotted pink-brown dome before the lens, k26 content review; the scatter's small mushrooms stay)
            Without(t, "Petal", "Blossom", "Feather", "Shell", "Seed", "Pebbles", "Crystals", "Clover", "Lichen", "Leaf", "Twig", "Seedling", "Mushrooms");
            t.gateGain = 0.28f;
            (t.body[1], t.body[2]) = (t.body[2], t.body[1]);
            t.body[6] = Dim(Color.Lerp(t.body[1], t.body[5], 0.5f), 0.61f);
            t.body[1] = Dim(t.body[1], 0.61f);
            t.body[0] = Dim(t.body[0], 0.75f);
            t.body[4] = Dim(t.body[4], 0.75f);
            t.body[5] = Dim(Color.Lerp(t.body[5], t.body[7], 0.4f), 0.65f);
            t.plantKeep = new Vector2(0.3f, 0.55f);
            // the huge trees beyond its walls dark shapes in its fog's grey-green (a fan tree kept the blue forest's pale blue
            // cap over the capsule grove: the user, 10-27, "苔藓里压暗转灰绿")
            t.farDim = 0.3f;
            t.farFog = 0.85f;
            // its floor not one green: wider swings of hue, and patches of pale grey-green lichen (no brown: earthy, and
            // the leafcut garden's; darker than its floor colour, at half strength, they did not show; at 0.8 over its lit
            // floor, review k12: no lichen to be seen) (and wider, 42, with 11-04's changes: its hue family 15 degrees, half
            // its middle colours one green, colour reviews of k36 and k37; -mossrich 0: 34)
            t.floorVary = Game.Arg("-mossrich") != "0" ? 42f : 34f;
            t.floorPatchB = new Color(0.78f, 0.82f, 0.72f, 1f);
            // (checks: -mosstexmix N tries how much of its floor texture's own colour its floor keeps, with -groundtrial
            // for the lichen painted into it: at the palette's 0.3 the painted lichen, as light as the moss crowns, did
            // not show, k19)
            if (Game.Arg("-mosstexmix") is string tm && float.TryParse(tm, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float tmv))
                t.groundTexMix = tmv;
            // (nor the fallen leaves of the scatter: a cream curl beside the cushions read as eggshell, k26)
            t.scatterPlants = System.Array.FindAll(t.scatterPlants, k => k != "sponge_mound" && k != "cup_fungus" && k != "pebble_cluster" && k != "fallen_leaf");
            // and fuller (the user, 11-04, of the nests but the blue one: "还是有些太空了。可以增加一些大的素材也好、小的素材也好";
            // the richness review against v15, k34: its large things nearly all capsule groves, in seven stills of nine, its
            // way's end and the left of its way in empty, its far off a few dark crowns): the dark trunks of the trees it
            // grows under, between and beyond its walls, a few (darker and calmer below); its capsule groves fewer, about 60
            // of 106 (LabNest: its own plants' landmarks where it was empty). (Not the green-textured arching roots: green on
            // its green floor, a blurred green pipe; nor its small mushrooms or boulders evenly denser: 263 mushrooms and
            // none read, review k34.) Checks: -mossrich 0 (all of 11-04's changes off, as k34: these, its far off, its
            // yellows, its exposure, LabNest's landmarks)
            bool rich = Game.Arg("-mossrich") != "0";
            if (rich)
            {
                t.scatterPlants = new System.Collections.Generic.List<string>(t.scatterPlants) { "trunk_night" }.ToArray();
                t.sparserKinds = new[] { "moss_capsules", "trunk_night" };
                t.sparserBy = new[] { 1.35f, 3f };   // (trunks at 2, k35: 85 of them, 27 before)
            }
            // its walls a little lighter than the palette's, and the faces of its far walls lighter still (at 0.78, its walls
            // dark surfaces, not a speckle of pale points, k3; since the game keeps glowing things at v15's light, 0.08 overall
            // with its walls near black, reviews k23 and k26: lifted in their own colour, not by the exposure)
            t.bank = Dim(t.bank, 1.3f);
            // (1.05 and 1.4, k28: 0.080 still, its largest black 9% -> 4%; at 1.9 even, k29 to k32, its walls a pale grey stone,
            // the pale lichen lost against them, k32 reviews: as light, greener, moss-covered)
            // (with 11-04's changes a fifth darker and less green, 1.4, 1.6, 1.3: the slope beside its gate, terrain 3 to 8 units
            // off where the carpet ends and its walls' splats do not reach, lit lime green, the loudest of its pictures,
            // colour reviews of k37 to k39)
            t.bankTexTint = rich ? new Color(t.bankTexTint.r * 1.4f, t.bankTexTint.g * 1.6f, t.bankTexTint.b * 1.3f, t.bankTexTint.a)
                : new Color(t.bankTexTint.r * 1.7f, t.bankTexTint.g * 2.05f, t.bankTexTint.b * 1.55f, t.bankTexTint.a);
            t.edge = Dim(t.edge, 0.95f);
            // its ground textures, which its walls and floor take, as saturated as drawn (GameConfig's 0.75 dates from the
            // blue forest's borrowed textures, k7; with its own, the grey walls and floor of k33, "有点太不饱和", 11-03)
            t.groundSat = 1f;   // (1.2 in the k34 trials: as vivid as its first version, 6.7% loud)
            // but only close by: its far off calmer and a little darker (the user, 11-04: "远景还是有点太艳了。近的东西可以这样，
            // 但远的东西还是要稍微弱化一点", and a point vivid far off turned pale as the ant walked up to it, "这个逻辑反而是反的":
            // at 1 all the way, its far walls, the terrain's own colours, were the most saturated part of its pictures, the
            // points of its near walls and floor a palette grey-green; and of the far off in a screenshot, 02:15, "像这种远景的
            // 也可以弱化，饱和度和亮度": calmer and darker than first planned, 0.42 and 0.8; and darker still, behind its guiding
            // beams, which stand off down the way: "自查如果光束不够显眼，压低场景的亮度，根据v15 蓝色的效果为基准": at 0.65
            // from 10 to 36, k35, its beams 3.7 times their background, v15's 4.2, its brightness 0.055 against the 0.050
            // of its first version, "不要这么暗", 11-03: the far off darker, not the whole; and the colour review of k36: its
            // walls beyond the ant's splats still 3.6 times as light as its near floor, 21% of them over C 0.08 against 1.4%:
            // from 6 units on, by 16 calm, by 20 at 0.4; its near ground fuller, 0.85; and its review of k37: its truly far
            // walls quiet now, but the slopes 6 to 12 units off along the way and at its end the most vivid of it, 51-59% of
            // the way's end over C 0.08, two thirds of all its loud pixels: from 3 units on, 0.75 near, its far 0.35 of
            // itself; its terrain from 2 units 0.6, k40: what shows of it close by is the slopes beyond the carpet, its near
            // floor the carpet's). Checks: -mosssatnear, -mosssatfar (0: the same everywhere), -mosssatfrom, -mosssatto,
            // -mossfarkeep (1: not darker), -mossfarfrom, -mossfarto
            float Try(string arg, float otherwise) => Game.Arg(arg) is string s && float.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float val) ? val : otherwise;
            if (rich) t.groundSatByDistance = new Vector4(Try("-mosssatnear", 0.6f), Try("-mosssatfar", 0.2f), Try("-mosssatfrom", 2f), Try("-mosssatto", 10f));   // (to 16 in k38 to k40: the slope at its gate, 6 to 8 units off, still 22-27% over C 0.08, review k40)
            float farKeep = rich ? Try("-mossfarkeep", 0.35f) : 1f;
            if (farKeep < 1f) t.farDark = new Vector4(Try("-mossfarfrom", 3f), Try("-mossfarto", 20f), farKeep, 1f);
            // its motes fewer, smaller and in its own light, not white balls before the lens (review k14), as the garden's
            t.motes = Color.Lerp(t.motes, t.glow[1], 0.6f) * 0.5f;
            t.moteSize = 0.4f;
            t.moteGain = 0.25f;   // (at 0.5 and 0.4, k15: still a white ball before the lens in a close-up)
            // what is near the ant and what it walks past lit less (at v15's, the floor round the ant was the brightest third
            // of the picture, and the pale lichen, the parasols and the star moss flared into white pillars and walls of
            // light as it walked up, reviews k14 and k15; as the kiln's, the user's: subtle)
            // (0.45 both until k26: the cup lichen beside the ant still lit whole a pale green-white, and the floor round the
            // ant still half as bright again as the rest of the picture)
            t.nearLift = 0.24f;
            t.walkGain = 0.24f;   // (0.32 in k27 to k29: the cups beside the ant still white, k29 plant review)
            // an antenna's touch as subtle (at the usual, a parasol colony touched lit up whole in green and white, four times
            // its own light, k30, once its landmark was large enough for the ant to reach; at 0.35, k31, its marks still a
            // string of lights)
            t.touchGain = Try("-mosstouch", 0.2f);   // (-mosstouch N: tried against the blue forest's touch, Tools/palette/touch_measure.py, 11-13)
            // the pool of the guiding light on its floor dimmer (halfway, the floor before the ant three times as bright as
            // the rest of the picture, k16)
            t.beacon = Dim(t.beacon, 0.6f);
            // its ring round the ant, its guiding threads and its light gates (their halo) a little greener: the palette's
            // pale turquoise stood 20 degrees off its first version's green (the user, 11-03: its colours toward the first
            // version's; about halfway). Checks: -mossturn N turns them N degrees round the HSV wheel instead
            float turn = Game.Arg("-mossturn") is string mt && float.TryParse(mt, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float mtv) ? mtv : -12f;
            t.ring = HueTurn(t.ring, turn);
            t.threadCore = HueTurn(t.threadCore, turn);
            t.threadHalo = HueTurn(t.threadHalo, turn);
            // the vines across its way dark brown-green stems (pale, they read as bright ropes over it, review k14); its
            // roots down the walls too (in the vines' muted grey, a pale beaded root stood before the capsule grove, k20)
            t.vineDarken = 0.95f;   // (0.85 until k32: pale grey forked twigs and arches, k32 content review)
            t.rootColour = new Color(0.06f, 0.07f, 0.035f);
            t.rootWidth = 0f;   // (none: dark or not, they read as a row of beads, a string of stones, k26; as in the granary and the kiln)
            // its vines' tips not curled into hooks and rings, their glints fewer (grey-white curls filled the game's view
            // and hid the capsule groves, review k23); its walls lighter (near black, k23)
            t.vineCurl = 0f;
            t.vineGlow = 0.5f;
            t.wallGain = 2.3f;   // (1.35 in k24 to k26: still 0.082 overall, its floor 1.4 times the rest, review k26; 2 in k27 to k29, colour review k29 passed it at 0.094, its brightness at the lower bound)
            // (with 11-04's changes, 1.8: its slopes within 9 units of the ant, its walls' splats, which no distance reaches,
            // were left the most vivid of its pictures once its far off was calm, 44-53% of its way's end over C 0.08, colour
            // review of k38; high in the frame, they read as its far view, as in the user's screenshot of 02:15)
            if (rich) t.wallGain = 1.8f;
            // its small mushrooms' spots smaller and crisper (soft and large, review k14)
            t.bio = new System.Collections.Generic.Dictionary<string, Vector4> { { "tiny_mushrooms", new Vector4(1, 0.08f, 0.3f, 1.2f) } };
            t.things = System.Array.FindAll(t.things, th => th.kind != "DewDrop");
            // its moss cushions dark with lit tips, and its small mushrooms' caps their body's olive brown (the user's OK,
            // 10-27, for switches that act in this nest only); less dust in its air, a little green ("像下雪")
            t.darkCushions = true;
            t.plainTips = new[] { "tiny_mushrooms" };
            t.dustGain = 0.6f;
            t.dustTint = new Color(0.62f, 0.80f, 0.62f, 0.5f);
            // its own Tripo plants (the user's pick, 10-27: 02_Concepts/Moss_v1, liverwort b, lichen b, capsules a), along
            // the way and as its landmarks beside it (LabNest, objects "moss"); their markings at their growing ends,
            // following their growth maps: the parasols' ray tips and the thallus's notches, the cups' toothed rims and
            // the scarlet caps, the capsules at their mouths. Fewer of the drawn moss stalks: the capsule groves take over
            t.labPlants = new[] { "liverwort_parasols", "pixie_cup_lichen", "moss_capsules" };
            t.objects = "moss";
            // (review k12: the parasols ringed in saturated green, the cups a white pillar: their markings smaller and
            // weaker, near white with its green, not the palette's deep glow; the capsules unlit: their mouths' rings wider)
            t.bio["liverwort_parasols"] = new Vector4(5, 0.04f, 0, 1.3f);   // (at 0.03 and 0.7, review k14: no marks to be seen; at 0.045 and 0.9, k20 and k23: faint, an ordinary plant)
            t.bio["pixie_cup_lichen"] = new Vector4(5, 0.026f, 0, 0.9f);   // (at 0.75, k20 and k23: no lit ring at the cups' rims; at 1.15, k26 and k27: a pale green halo beside the ant)
            t.bio["moss_capsules"] = new Vector4(5, 0.05f, 0, 0.6f);   // (at 0.08, k13: whole white heads; at 0.06 and 0.8, k32: white patches halfway up their stalks)
            t.markColor = new Color(0.84f, 1f, 0.86f, 1f);
            // their own light over their bodies less (the lichen's pale cups lit whole by it still read as a white pillar,
            // k13), as the granary's and the garden's
            t.fineLight = 0.12f;
            t.faintGain = 0.5f;
            t.things = System.Array.ConvertAll(t.things, th => th.kind == "Sporophyte" ? new Thing { kind = th.kind, weight = 9 } : th);   // (12 until k29: its bunches the loudest colour of its pictures and in front of the parasols, k29 content review)
            // the fan trees at its walls dark as well, their caps grey-green (they keep part of the blue forest's colour:
            // one at a wall stood bright pale blue over the capsule grove); the lichen's pale cups and the parasols darker,
            // so an antenna's light or the ant walking past does not turn them into a white pillar and a green-ringed
            // glare (an antenna brightens a thing by its own lightness); the lichen's own colours fuller, its caps scarlet
            // (at the palette's tint they read pale pink)
            t.kindSat = new System.Collections.Generic.Dictionary<string, float> { { "fan_tree", 0.15f }, { "pixie_cup_lichen", 1.8f } };
            t.kindGain = new System.Collections.Generic.Dictionary<string, float> { { "fan_tree", 0.45f }, { "pixie_cup_lichen", 0.2f }, { "liverwort_parasols", 0.45f }, { "boulder_moss", 0.75f }, { "moss_capsules", 0.55f } };   // (the cups 0.35, the parasols 0.55: their bodies lit whole beside the ant, k23; the cups 0.27 still the brightest thing beside the ant, and one capsule grove pale all over, k29; at 0.75 still a pale column, k30)
            // the lichen's foot dark in the floor's shade (its foot lit pale, review k14), and its scarlet caps glowing in
            // their own red, the cups not (darkened with the cups, they were dark brick dots): its red parts its glow part
            t.kindFoot = new System.Collections.Generic.Dictionary<string, float> { { "pixie_cup_lichen", 0.45f } };
            t.glowParts = new[] { new GlowPart { plant = "pixie_cup_lichen", from = 0f, to = 1.1f, lumMin = 9f, amount = 2.2f, red = 0.35f } };   // (1.1 with its body at 0.27, k26: dark red caps, unlit; 1.8, k29: pink; its glow follows its body's darkening: 1.8 with 0.2, k32, dark red dots)
            // (its trunks dark shapes: -mossrich above; and its capsule groves' ochre calmer, the user, 11-04: "黄色的饱和度有点
            // 太高了，稍微降一些", as the capsule stalks', NestThingsThemed, of which fewer)
            if (rich)
            {
                t.kindSat["trunk_night"] = 0.3f;
                t.kindGain["trunk_night"] = 0.4f;   // (0.5 and 0.35, k35)
                t.kindSat["moss_capsules"] = 0.7f;
                t.things = System.Array.ConvertAll(t.things, th => th.kind == "Sporophyte" ? new Thing { kind = th.kind, weight = 6 } : th);
            }
            // (11-05, the hub for the user, "对比一下其他颜色的版本和v15的素材数量，我现在感觉其他版本的场景不够丰富啊": v15 had 1534
            // plants of 38 kinds and 232 glass lamps in its pictures' run, the moss forest 443 of 7 and none, its sides of the
            // way a flat green with a few capsule stalks) the library's plants that suit a moss forest at ant scale, in its
            // hues (each takes its palette's colour by its name and keeps less of its own; the yellower ones calmer): ferns,
            // puffballs and the branching coral fungus close beside the way, as its own plants are (their tufts the large
            // things at its sides); spore stalks whose glass heads hold a faint light (its lamps: knots of light in the bulbs,
            // GlassLamps, the ground not lit by them), sedge tufts, jelly and coral fungi, lantern pods and anemone fungi among
            // them; its trunks denser; and, with every plant's own colours folded into its green band (ownBand, half as vivid
            // beyond it: k42 without it, its borrowed coral clumps the blue forest's white and pale blue, the brightest
            // things beside its way, 0.064 -> 0.078 overall), the shelf fungi, small cup fungi, sponge mounds (the small ones
            // up its walls: moss cushions there, the richness review's "墙上什么都没长"), and a few arching roots, darkened (a
            // green pipe at their own colours, k35). Not what reviews found like eggs, coins or crystals (the hub's rule,
            // 11-05): fallen leaves, pebbles, seeds, crystals, relics; nor the amber nest's and the kiln's own. Its own
            // plants as many as before: with more own kinds each is sparser (Game), theirs denser by as much (the liverworts
            // halved in k42, crowded out by the ferns and puffballs placed first). Colour and light as they were (k34's,
            // the user's "就这样", with 11-04's far off): the pale borrowed kinds darker. Checks: -mossfull 0 (as k41)
            // (k45, the hub's look at k44: the borrowed corals and sponges "发白、成块成斑，像褪了色，不像长在这里的", the jelly
            // fungus an olive cream: out this round, its own plants denser in their place, until its own new models come.
            // Their textures: the branching coral 40% pale grey, the coral fungus and the anemone light and once vivid blue
            // and pink, half as vivid in its band a pale grey, the lantern pods white in a sixth, the sponges and the jelly
            // blotched grey and cream. kindRigidTint, which turned the kiln's trunks, acts on relics only, not on these)
            // (k46: and what was left of the hub's list was the blue forest's own fine plants: its fern tufts the big grey
            // blotch before the ant's eye halfway, its lantern puffballs the olive cream beside it, its stalked puffballs the
            // white starbursts by its way, close-ups k45. Out as well, its own denser still; the spore stalks' pale heads
            // darker, their glass lamps as they were)
            if (Game.Arg("-mossfull") != "0")
            {
                t.scatterPlants = new System.Collections.Generic.List<string>(t.scatterPlants) { "spore_stalk", "dry_grass_tuft", "bracket_shelf", "cup_fungus", "root_arch" }.ToArray();
                t.labPlants = new[] { "liverwort_parasols", "pixie_cup_lichen", "moss_capsules" };
                t.glassKinds = new[] { "spore_stalk" };
                t.ownBand = new Vector2(Try("-mossbandcentre", 105f), Try("-mossband", 30f));
                t.sparserKinds = new[] { "moss_capsules", "trunk_night", "liverwort_parasols", "pixie_cup_lichen", "spore_stalk", "dry_grass_tuft", "root_arch", "cup_fungus", "boulder_moss" };
                t.sparserBy = new[] { 1f, 1.5f, 0.33f, 0.38f, 0.9f, 0.9f, 1.5f, 1.2f, 0.55f };   // (k48, the hub: its own denser still while the borrowed kinds wait for their tint; 0.42, 0.5 and 0.7 to k47: 75 liverworts, 42 cups, 83 boulders; capsules as they were, its loudest kind already)
                // (and more of the floor's things its own, the star-moss colonies and capsule stalks: its green cushions at the
                // way's end the most moss-forest part of k46, the hub)
                t.ownShare = 0.48f;   // (0.36, GreenBasic)
                foreach (var (kind, sat) in new[] { ("dry_grass_tuft", 0.5f) })
                    t.kindSat[kind] = sat;
                // (the pale ones darker: white and pale grey are under the band's fold, so in k43 the puffballs stood white
                // beside its way, 0.064 -> 0.074 overall; the spore stalks' pale stems and heads, half of their texture, and
                // the many sedge tufts, its lightest texture, darker too; the stalks' glass lamps as they were)
                foreach (var (kind, gain) in new[] { ("cup_fungus", 0.6f), ("bracket_shelf", 0.6f), ("root_arch", 0.5f), ("dry_grass_tuft", 0.7f), ("spore_stalk", 0.42f) })
                    t.kindGain[kind] = gain;
                // (k49, its own second set from Tripo, the user's OK for three, 11-05: colonies of tree moss beside the way,
                // mossy stumps and fallen branches large and few, Game.LabPlants; and LabNest's landmarks. Placed after its
                // first three, so these keep their room; with six own kinds each is sparser by (6/3)^0.75 = 1.68 (Game), its
                // first three denser by as much, back to k47's counts: k48's denser liverworts and cups left the capsule groves,
                // placed after them, 44 of 108. Checks: -mossnew 0, without them, as k48)
                bool mossNew = Game.Arg("-mossnew") != "0", mossTint = Game.Arg("-mosstint") != "0";
                if (mossNew)
                {
                    t.labPlants = new[] { "liverwort_parasols", "pixie_cup_lichen", "moss_capsules", "tree_moss", "mossy_stump", "mossy_branch" };
                    // (k50: its stumps' and branches' moss an olive yellow beside its way in, k49 (the user, 11-04: "黄色的饱和度有点
                    // 太高了"): toward its own green, enough of their texture kept)
                    t.kindTint ??= new System.Collections.Generic.Dictionary<string, (Color to, float by)>();
                    t.kindTint["mossy_stump"] = (new Color(0.30f, 0.44f, 0.26f), 0.75f);   // (0.45 in k50: hardly greener)
                    t.kindTint["mossy_branch"] = (new Color(0.30f, 0.44f, 0.26f), 0.75f);
                }
                // (k49, the hub for the user, 11-05: "为什么会掉，我需要画面的丰富度": the borrowed kinds taken out in k45-k47, white,
                // grey and blotched there, back, their own colours pulled toward greens of its own, a little apart from each
                // other, and darker (NestTheme.kindTint, the kiln's: only hue and chroma; kindGain their lightness). Checks:
                // -mosstint 0, without them)
                if (mossTint)
                {
                    t.scatterPlants = new System.Collections.Generic.List<string>(t.scatterPlants) { "coral_fungus", "anemone_fungus", "lantern_pods", "sponge_mound", "jelly_fungus" }.ToArray();
                    t.labPlants = new System.Collections.Generic.List<string>(t.labPlants) { "frond_a_feather", "puff_a_stalked", "puff_b_lantern", "coral_b_branching" }.ToArray();
                    t.kindTint ??= new System.Collections.Generic.Dictionary<string, (Color to, float by)>();
                    // (k50: further, 0.85: at 0.6-0.75, k49, pale blue pompoms still stood at the edge of its halfway view; the
                    // ferns at 0.6, some of their pattern kept; and the borrowed cup fungi and shelf fungi, under the band only)
                    foreach (var (kind, to, by, gain) in new[] {
                        ("coral_fungus", new Color(0.30f, 0.45f, 0.28f), 0.85f, 0.5f), ("coral_b_branching", new Color(0.32f, 0.44f, 0.30f), 0.85f, 0.45f),
                        ("anemone_fungus", new Color(0.36f, 0.42f, 0.22f), 0.85f, 0.55f), ("lantern_pods", new Color(0.34f, 0.46f, 0.30f), 0.85f, 0.45f),
                        ("sponge_mound", new Color(0.26f, 0.40f, 0.24f), 0.85f, 0.6f), ("jelly_fungus", new Color(0.34f, 0.40f, 0.20f), 0.85f, 0.55f),
                        ("frond_a_feather", new Color(0.28f, 0.44f, 0.26f), 0.6f, 0.75f), ("puff_a_stalked", new Color(0.36f, 0.44f, 0.30f), 0.85f, 0.5f),
                        ("puff_b_lantern", new Color(0.38f, 0.46f, 0.30f), 0.85f, 0.45f), ("cup_fungus", new Color(0.30f, 0.42f, 0.26f), 0.85f, 0.6f),
                        ("bracket_shelf", new Color(0.36f, 0.40f, 0.24f), 0.7f, 0.6f),
                        // (k51: and its fan trees' caps, the pale blue pompoms at the edge of its halfway view in k49 and k50, the
                        // blue forest's colour kindSat only greyed)
                        ("fan_tree", new Color(0.30f, 0.42f, 0.28f), 0.8f, 0.45f) })
                    {
                        t.kindTint[kind] = (to, by);
                        t.kindGain[kind] = gain;
                    }
                }
                // its own lab kinds as many as in k47 whatever else grows beside the way: each lab kind is sparser by
                // (n/3)^0.75 with n own kinds (Game), its first three denser by as much; the new ones a little denser than that
                int nLab = t.labPlants.Length;
                float sparser = Mathf.Pow(Mathf.Max(1f, nLab / 3f), 0.75f);
                var kinds = new System.Collections.Generic.List<string>(t.sparserKinds);
                var by2 = new System.Collections.Generic.List<float>(t.sparserBy);
                void Net(string kind, float net) { int i = kinds.IndexOf(kind); if (i < 0) { kinds.Add(kind); by2.Add(net / sparser); } else by2[i] = net / sparser; }
                Net("moss_capsules", 1f); Net("liverwort_parasols", 0.42f); Net("pixie_cup_lichen", 0.5f);
                if (mossNew) { Net("tree_moss", 1.2f); Net("mossy_stump", 1.4f); Net("mossy_branch", 1.4f); }
                t.sparserKinds = kinds.ToArray();
                t.sparserBy = by2.ToArray();
                // (k52, the hub for the user, 11-13, two things left from k51:
                // - the pale-blue puffs at the edge of its halfway view are its own small mushrooms (a one-off check, each
                //   kind in a colour of its own, removed after), their
                //   caps lit whole in the palette's pale teal glow, never tinted: toward its band's olive green, the glow
                //   too (kindTint pulls a glowing part's light as far), and lit less;
                // - the dark balls by its deep view's gate are its spore stalks' glass heads: a shell darkened with the
                //   whole plant (kindGain 0.42, k46), their light a small knot inside: the heads' own light up (kindGlow,
                //   on their glowing parts only, the stalks left dark) and green glass, not grey.
                // Checks: -mossk52 0, as k51)
                if (Game.Arg("-mossk52") != "0")
                {
                    t.kindTint ??= new System.Collections.Generic.Dictionary<string, (Color to, float by)>();
                    t.kindGlow ??= new System.Collections.Generic.Dictionary<string, float>();
                    t.kindTint["tiny_mushrooms"] = (new Color(0.40f, 0.46f, 0.30f), 0.85f);
                    t.kindGlow["tiny_mushrooms"] = Try("-mossmushglow", 0.6f);
                    t.kindTint["spore_stalk"] = (new Color(0.40f, 0.58f, 0.42f), 0.8f);
                    t.kindGlow["spore_stalk"] = Try("-mossbulbglow", 2.5f);
                    t.kindGain["spore_stalk"] = Try("-mossbulbgain", 0.6f);
                }
                // (k53, the hub for the user, 11-13: "黄绿和绿色的颜色要有一点区分", and "环境丰富度、环境亮度、素材交互亮度、本身
                // 发光都参考蓝色版本": against the blue forest's stills at the same places (the hub's cal_1113), 23 kinds of its
                // 38, 0.069 of light against 0.053, colourfulness 9.8 against 17.0, no accents against 0.8%.
                // - Its band toward a plain green, 120 ± 18 (75-135 before, the leafcut garden's 85 ± 25 now 75 ± 15): what
                //   is beyond it is set at its edge (ParticleLook.Fold), its browns at 102 now, not 75; its tints moved from
                //   75-127 into 110-130, a few degrees apart and fuller; its sedge tufts and tree moss tinted too.
                // - Five more kinds, the blue forest's croziers (the shared library's, not another nest's own models, the
                //   hub's rule of 11-05): fern fiddleheads in its greens, set back from the way, smaller and few, so its own
                //   plants keep their room (the croziers are placed first, Game.LabPlants), every other lab kind as dense
                //   as before (each lab kind is sparser by (n/3)^0.75 with n of them: made up for).
                // - Its spore stalks' heads lit more: 4, k52's second trial. Its light and chroma: MossRecipe; its near
                //   ground fuller, 0.8; its floor's hue swings wider (its family 13 degrees against blue's 23).
                // - After the first trial: its capsule stalks, folded at the band's edge half as vivid, a pale grey (their
                //   red-brown was outside it): an olive green of the band, and as many groves as before (78; 40 with the
                //   croziers placed first); its liverworts' white marks, lit as before in a scene 1.6 stops darker, white
                //   blotches beside its deep view: weaker; its croziers denser and nearer the way (three of five kinds grew
                //   at all). (Its lamps' cores a cool blue for an accent did nothing: the lamp's colour is its plant's glow,
                //   green, times the core.)
                // Checks: -mossk53 0, as k52)
                if (Game.Arg("-mossk53") != "0")
                {
                    t.ownBand = new Vector2(Try("-mossbandcentre", 120f), Try("-mossband", 18f));
                    t.ownBandKeepsSat = Game.Arg("-mosskeepsat") == "1";
                    float tintSat = Try("-mosstintsat", 0.5f);
                    t.kindTint ??= new System.Collections.Generic.Dictionary<string, (Color to, float by)>();
                    t.kindGlow ??= new System.Collections.Generic.Dictionary<string, float>();
                    // (110-130 in the first trial, its family 13 degrees against blue's 23: across the band, 104-136, the
                    // hub, 11-14: "色带里能展开多少算多少", no hue outside it)
                    foreach (var (kind, hue) in new[] { ("bracket_shelf", 104f), ("jelly_fungus", 106f), ("anemone_fungus", 108f), ("tiny_mushrooms", 110f),
                        ("puff_b_lantern", 112f), ("puff_a_stalked", 114f), ("mossy_stump", 116f), ("coral_b_branching", 118f), ("mossy_branch", 120f),
                        ("lantern_pods", 122f), ("cup_fungus", 124f), ("coral_fungus", 126f), ("frond_a_feather", 128f), ("sponge_mound", 130f),
                        ("fan_tree", 132f), ("spore_stalk", 136f) })
                        if (t.kindTint.TryGetValue(kind, out var was))
                            t.kindTint[kind] = (Color.HSVToRGB(hue / 360f, tintSat, 0.5f), was.by);
                    t.kindTint["dry_grass_tuft"] = (Color.HSVToRGB(116f / 360f, tintSat, 0.5f), Try("-mosssedgetint", 0.7f));
                    t.kindTint["tree_moss"] = (Color.HSVToRGB(121f / 360f, tintSat, 0.5f), 0.7f);
                    t.kindGlow["spore_stalk"] = Try("-mossbulbglow", 4f);
                    // the croziers
                    string[] curls = { "curl_a_crozier", "curl_b_double", "curl_c_hook", "curl_d_cluster", "curl_e_corkscrew" };
                    string[] oldLab = t.labPlants;
                    float sOld = Mathf.Pow(Mathf.Max(1f, oldLab.Length / 3f), 0.75f);
                    var lab = new System.Collections.Generic.List<string>(oldLab);
                    lab.AddRange(curls);
                    t.labPlants = lab.ToArray();
                    float sNew = Mathf.Pow(Mathf.Max(1f, t.labPlants.Length / 3f), 0.75f);
                    var ks = new System.Collections.Generic.List<string>(t.sparserKinds);
                    var bs = new System.Collections.Generic.List<float>(t.sparserBy);
                    foreach (string k in oldLab) { int i = ks.IndexOf(k); if (i < 0) { ks.Add(k); bs.Add(sOld / sNew); } else bs[i] *= sOld / sNew; }
                    float curlNet = Try("-mosscurlnet", 2.5f);
                    t.labTweaks ??= new System.Collections.Generic.Dictionary<string, Vector4>();
                    for (int c = 0; c < curls.Length; c++)
                    {
                        ks.Add(curls[c]);
                        bs.Add(curlNet / sNew);
                        t.labTweaks[curls[c]] = new Vector4(0f, Try("-mosscurlfrom", 0.6f), 0f, Try("-mosscurlsize", 0.7f));
                        t.kindTint[curls[c]] = (Color.HSVToRGB((106f + 7f * c) / 360f, tintSat, 0.5f), 0.85f);   // (106-134: across the band)
                        t.kindGain[curls[c]] = Try("-mosscurlgain", 0.55f);
                    }
                    // its capsule groves as many as before, their stalks an olive green
                    int caps = ks.IndexOf("moss_capsules");
                    if (caps >= 0) bs[caps] *= Try("-mosscapsdense", 1.3f);   // (0.6: 212 of them, 0.95: 135, with the croziers denser; 1 in the first trial: 40)
                    t.kindTint["moss_capsules"] = (Color.HSVToRGB(106f / 360f, tintSat, 0.5f), Try("-mosscapstint", 0.7f));
                    t.sparserKinds = ks.ToArray();
                    t.sparserBy = bs.ToArray();
                    t.bio["liverwort_parasols"] = new Vector4(5, 0.04f, 0, Try("-mossliverbio", 0.9f));
                    if (rich) t.groundSatByDistance = new Vector4(Try("-mosssatnear", 0.8f), t.groundSatByDistance.y, t.groundSatByDistance.z, t.groundSatByDistance.w);
                    t.floorVary = Try("-mossfloorvary", 42f);   // (55 and 70 tried: its family spread unchanged, 13 degrees; as it was)
                    // its touch as every other nest's, 1 (0.2 since k31, "subtle" then; the hub, 11-14, against blue's: the
                    // net light a touch adds, touch_measure.py, 0.04 of the scene at 0.2, 0.05 at 1, blue 0.07)
                    t.touchGain = Try("-mosstouch", 1f);
                    // its accent (the hub, 11-14: a cool colour on what does not grow, its lamps, 0.5-1% of its pictures): its
                    // spore stalks' glass lamps a cool blue (NestTheme.lampTint), their green glass shells and the plants as
                    // they were
                    t.lampTint = new Color(Try("-mosslampr", 0.45f), Try("-mosslampg", 0.62f), Try("-mosslampb", 1f), 1f);
                }
            }
            return t;
        }
        static readonly NestTheme GreenBefore = GreenBasic();   // (checks: its first version's colours, -palette before)
        static NestTheme GreenBasic() => Basic("green", 120, "绿", "Green", "苔藓森林", "The Moss Forest",
            new[] { new Color(0.28f, 0.68f, 0.30f), new Color(0.44f, 0.62f, 0.36f), new Color(0.36f, 0.68f, 0.44f), new Color(0.26f, 0.64f, 0.32f), new Color(0.40f, 0.70f, 0.46f), new Color(0.56f, 0.86f, 0.62f) },
            new[] { new Color(0.58f, 0.36f, 0.26f), new Color(0.74f, 0.80f, 0.80f) },   // the moss stalks' red-brown, the dew's clear grey
            new[] { new Color(0.32f, 1.00f, 0.46f), new Color(0.46f, 1.00f, 0.58f), new Color(0.58f, 1.00f, 0.68f), new Color(0.40f, 1.00f, 0.54f) },
            new[] { new Color(0.70f, 0.95f, 0.92f), new Color(0.96f, 0.88f, 0.56f) },   // a pale water, a soft gold
            new Color(0.42f, 0.54f, 0.22f), new Color(0.05f, 0.11f, 0.05f),
            new string[0],   // (no curling plants: they are the blue forest's; its own are the moss stalks and star moss)
            new[] { "boulder_moss", "tiny_mushrooms", "fallen_leaf", "pebble_cluster", "cup_fungus", "sponge_mound" },
            new[] { new Thing { kind = "StarMoss", weight = 30 }, new Thing { kind = "Sporophyte", weight = 26 }, new Thing { kind = "DewDrop", weight = 18 } },
            0.36f, "none", 0.4f, 0.42f, heart: "dew");
        public static readonly NestTheme SpringGreen = Basic("springgreen", 150, "青绿", "Spring green", "铜绿机城", "The Verdigris City",
            new[] { new Color(0.34f, 0.66f, 0.52f), new Color(0.56f, 0.66f, 0.46f), new Color(0.32f, 0.66f, 0.54f), new Color(0.40f, 0.66f, 0.52f), new Color(0.56f, 0.66f, 0.50f), new Color(0.64f, 0.86f, 0.74f) },
            new[] { new Color(0.62f, 0.52f, 0.30f), new Color(0.64f, 0.42f, 0.30f) },   // dull brass, copper
            new[] { new Color(0.58f, 1.00f, 0.80f), new Color(0.56f, 1.00f, 0.70f), new Color(0.50f, 1.00f, 0.84f), new Color(0.60f, 1.00f, 0.90f) },
            new[] { new Color(0.96f, 0.88f, 0.56f), new Color(0.80f, 0.92f, 1.00f) },   // a pale gold, a blue-white
            new Color(0.30f, 0.56f, 0.48f), new Color(0.05f, 0.12f, 0.11f),
            new[] { "coral_b_branching" },
            new[] { "pebble_cluster", "boulder_moss", "fallen_leaf", "glass_sponge", "anemone_fungus", "jelly_fungus", "lantern_pods" },
            new[] { new Thing { kind = "Gear", weight = 26 }, new Thing { kind = "Wire", weight = 20 } }, 0.3f, "machine", 0.22f, 0.42f, 1.45f, "Wire", "watch");
        static readonly NestTheme AzureBasic = Basic("azure", 210, "天蓝", "Azure", "巨人遗物", "The Giant's Relics",
            // (turned 10-13° from the effect image's, toward 210°: the scene measured 197°, at the cyan nest's edge)
            new[] { new Color(0.20f, 0.40f, 0.78f), new Color(0.40f, 0.60f, 0.74f), new Color(0.22f, 0.44f, 0.80f), new Color(0.46f, 0.62f, 0.72f), new Color(0.30f, 0.54f, 0.80f), new Color(0.62f, 0.78f, 0.88f) },
            new[] { new Color(0.90f, 0.86f, 0.76f), new Color(0.64f, 0.42f, 0.30f) },   // porcelain cream, rust
            new[] { new Color(0.36f, 0.64f, 1.00f), new Color(0.48f, 0.75f, 1.00f), new Color(0.56f, 0.80f, 1.00f), new Color(0.64f, 0.84f, 1.00f) },
            new[] { new Color(0.96f, 0.92f, 0.78f), new Color(0.96f, 0.62f, 0.56f) },   // a warm cream, a faded thread red
            new Color(0.20f, 0.33f, 0.62f), new Color(0.030f, 0.062f, 0.140f),
            new string[0],
            new[] { "bracket_shelf", "trunk_night", "spore_stalk", "coral_fungus", "jelly_fungus", "cup_fungus", "pebble_cluster", "fallen_leaf" },
            new[] { new Thing { kind = "DewDrop", weight = 20 } }, 0.15f, "giant", 0.95f, 0.85f, 1.45f, "DewDrop", "button");   // (the dew drops: the giant's glass marbles)
        // (its relics dimmer: the white porcelain blew out once its exposure was lifted)
        public static readonly NestTheme Azure = AzureTuned();
        static NestTheme AzureTuned() { NestTheme t = AzureBasic; t.rigidGain = 0.55f; return t; }

        public static readonly NestTheme Blue = Basic("cobalt", 240, "蓝", "Blue", "雨水潭", "The Rain Cistern",
            new[] { new Color(0.28f, 0.34f, 0.80f), new Color(0.40f, 0.44f, 0.78f), new Color(0.30f, 0.36f, 0.84f), new Color(0.46f, 0.50f, 0.80f), new Color(0.36f, 0.42f, 0.86f), new Color(0.58f, 0.62f, 0.90f) },
            new[] { new Color(0.74f, 0.72f, 0.66f), new Color(0.44f, 0.34f, 0.28f) },   // pale pebbles, root brown
            new[] { new Color(0.40f, 0.46f, 1.00f), new Color(0.52f, 0.60f, 1.00f), new Color(0.62f, 0.68f, 1.00f), new Color(0.36f, 0.42f, 1.00f) },
            new[] { new Color(0.86f, 0.90f, 1.00f), new Color(0.74f, 0.66f, 0.96f) },   // a pale silver, a faint violet
            new Color(0.24f, 0.28f, 0.62f), new Color(0.03f, 0.04f, 0.12f),
            new string[0],
            new[] { "root_arch", "pebble_cluster", "trunk_night", "boulder_moss", "fallen_leaf", "glass_sponge", "jelly_fungus" },
            new[] { new Thing { kind = "Puddle", weight = 30 } }, 0.3f, "none", 1.5f, 0.9f, 3.4f, "Puddle", "pool");



        /// <summary>
        /// Orange, 30°: the warm amber nest (02_Concepts/Particle_Styles_v1/amber_*_v2.png). Red-brown clay walls and
        /// floor; ochre, terracotta, umber and bone bodies with a muted sage now and then; amber-gold, honey and ember
        /// glows (a dusty teal the rare contrast); a warm brown night, gold light. Its colours as they were hand tuned,
        /// before the palette recipe (OrangeBefore, -palette before); its content (plants, things, heart) is the recipe
        /// nest's too (Amber).
        /// </summary>
        static NestTheme OrangeHand() => new NestTheme
        {
            id = "orange", hue = 30, segmentZh = "橙", segmentEn = "Orange", nameZh = "暖琥珀蚁穴", nameEn = "The Amber Nest",
            body = new[]
            {
                new Color(0.80f, 0.60f, 0.40f), new Color(0.58f, 0.52f, 0.30f), new Color(0.74f, 0.44f, 0.32f), new Color(0.66f, 0.54f, 0.48f),
                new Color(0.88f, 0.78f, 0.62f), new Color(0.52f, 0.32f, 0.24f), new Color(0.54f, 0.62f, 0.50f), new Color(0.84f, 0.70f, 0.44f),
            },
            // (accents, as the blue forest has its coral and violet: a pale teal, a soft violet and a sage among the golds;
            // the scene measured all one colour without them)
            glow = new[]
            {
                new Color(1.00f, 0.72f, 0.32f), new Color(1.00f, 0.82f, 0.48f), new Color(1.00f, 0.58f, 0.28f), new Color(0.78f, 0.70f, 0.94f),
                new Color(0.55f, 0.86f, 0.80f), new Color(0.95f, 0.86f, 0.55f), new Color(1.00f, 0.88f, 0.66f), new Color(0.66f, 0.88f, 0.70f),
            },
            bodyAccent = 0.12f, glowAccent = 0.26f,
            scan = new Color(0.95f, 0.88f, 0.78f),
            ground = new Color(0.78f, 0.54f, 0.42f), floor = new Color(0.80f, 0.54f, 0.40f), bank = new Color(0.78f, 0.56f, 0.44f),
            plateau = new Color(0.62f, 0.45f, 0.38f), edge = new Color(0.92f, 0.80f, 0.66f),
            fog = new Color(0.16f, 0.095f, 0.075f), skyTop = new Color(0.03f, 0.016f, 0.013f), skyHorizon = new Color(0.13f, 0.075f, 0.055f),
            motes = new Color(1.7f, 1.4f, 1.05f),
            threadCore = new Color(1.0f, 0.94f, 0.82f), threadHalo = new Color(1.0f, 0.70f, 0.38f), beacon = new Color(0.95f, 0.72f, 0.42f),
            grainGlow = new Color(0.95f, 0.62f, 0.30f), lampCore = new Color(1.0f, 0.94f, 0.84f), ring = new Color(1.0f, 0.74f, 0.42f),
            trail = new Color(0.98f, 0.78f, 0.50f),
            moon = new Color(0.80f, 0.70f, 0.60f), fill = new Color(0.20f, 0.14f, 0.11f), rim = new Color(0.07f, 0.05f, 0.04f),
            glint = new Color(0.66f, 0.56f, 0.46f), dew = new Color(0.80f, 0.70f, 0.58f), vineDark = new Color(0.16f, 0.10f, 0.07f),
            vineLeaf = new Color(0.42f, 0.40f, 0.24f),
            microLife = new[]
            {
                new Color(0.86f, 0.76f, 0.60f), new Color(0.84f, 0.80f, 0.70f), new Color(0.62f, 0.52f, 0.36f), new Color(0.66f, 0.46f, 0.42f),
                new Color(0.80f, 0.62f, 0.36f), new Color(0.56f, 0.44f, 0.32f), new Color(0.58f, 0.54f, 0.34f), new Color(0.76f, 0.50f, 0.44f),
            },
            // the ants in amber and honey (a turn of hue would make the teal-green ones dusty pink)
            antBody = new Color(0.06f, 0.035f, 0.03f), antTint = new Color(0.95f, 0.55f, 0.22f, 0.9f), exposureLift = 0.2f, temperature = 2,
            bloomTint = new Color(1f, 0.93f, 0.84f),
            antRim = new Color(1.0f, 0.78f, 0.52f), antPale = new Color(0.95f, 0.86f, 0.72f),
            glowDeep = new Color(0.98f, 0.56f, 0.16f),
            glassKinds = new string[0], headGlowKinds = new string[0], headGlowFrom = new float[0],
            // its own: the clay nest's plants (resin, dry mushrooms, soil spires, thorny succulents, dry grass, seeds)
            // and the paper lanterns; none of the blue forest's glass bulbs, lollipop curls, croziers or corals
            scatterPlants = new[] { "amber_resin", "dry_mushroom", "soil_spire", "thorn_succulent", "fungus_garden", "dry_grass_tuft", "seed_pile",
                "seed_husk", "pebble_cluster", "fallen_leaf", "trunk_night", "root_arch" },
            labPlants = new[] { "puff_b_lantern" },
            // a faint gold in the dry mushrooms' gills, the succulents' spines and the grass's seed heads
            glowParts = new[]
            {
                new GlowPart { plant = "dry_mushroom", from = 0.62f, to = 0.84f, lumMin = 1.0f, amount = 0.35f },
                new GlowPart { plant = "thorn_succulent", from = 0.55f, to = 1.05f, lumMin = 1.1f, amount = 0.45f },
                new GlowPart { plant = "dry_grass_tuft", from = 0.65f, to = 1.05f, lumMin = 1.0f, amount = 0.4f },
            },
            // only here: gold ball-stalks lining the way, beads of resin lit from within, wax comb brimming with honey,
            // amber shards; and a big cluster of them at the heart. Little damp green growth on the dry clay
            things = new[]
            {
                new Thing { kind = "GoldBalls", weight = 34 }, new Thing { kind = "ResinDrops", weight = 22 },
                new Thing { kind = "WaxComb", weight = 16 }, new Thing { kind = "AmberShards", weight = 12 },
            },
            ownShare = 0.42f, dampScale = 0.3f, objects = "none", heart = "shards",
            noKinds = new[] { "Petal", "Blossom", "Clover" }, touchParts = new[] { "dry_mushroom", "thorn_succulent" }, ownBand = new Vector2(30, 40),
        };
        // the amber nest: v15's palette turned to its segment (NestPalette), tuned here (2026-10-27). Its hue 12° toward
        // amber: the kiln's red moved 12° toward orange (KilnRecipe), so at 0 the two were 16° apart and the honey granary
        // 43°; at 12 it sits halfway between them. Its family spreads toward gold (orange, amber, gold; toward red it
        // would meet the kiln), a little over half as far as v15's (further, its sage plants turned the granary's gold).
        // Its ground lifted by the warm-world knobs, which count its hue 0.4 warm: lift 0.06, its points 1.2 as bright
        // (first review: a family of 10°, "like an old sepia photo": spread a little wider, half as many accents again,
        // the cool ones v15's coral, straw and violet turn into: blue, teal, violet. Its hue kept: the kiln since moved
        // to 47° measured, the granary 80°, the amber nest 64° between them)
        // (still 10-11° after that and its floor's patches: its plants' tints wander further in hue, and twice v15's
        // accents; they keep a little less of their own colours below, the palette's family more)
        // (fifth review: half way between the kiln and the granary by hue, it looked much nearer the granary, the kiln
        // standing apart by its darkness: 4° back toward red; its base a little less vivid (its rust walls); more of its
        // cool accents; and no further toward gold, the granary's way)
        public static readonly NestPalette.Recipe AmberRecipe = new NestPalette.Recipe { spread = 1.4f, spreadSide = 1f, exposure = 1.3f, midChroma = 1.25f, highChroma = 1.6f, hueNudge = 24f, groundLift = 0.07f, groundGain = 0.38f, accentShare = 1f, jitter = 2f, baseChroma = 0.16f, accentChroma = 1.2f, warmth = 2f, skyGain = 0.75f };   // (baseChroma 0.19 to k25: of three oranges still the most earthen, its sand and cliffs too brown, k25 colour review)   // (accents at 2.5: whole lanterns glowing a cold cyan-white, a glow's accent taking any plant however big; seventh review: its base still vivid, its accents grey; ninth: the granary moved on to 91°, and at +8 the nest read as the kiln's, its floor and walls the same rust clay: back to +12, its base calmer, its family a little wider; its exposure up a fifth of a stop, from 0.078 back clear of 0.076, the leafcut garden's "too dark"; thirteenth, on its own ground: still earthy, an old sepia photo, its highlights near white, its floor on the kiln's hue in the game view: +16, highlights more vivid, its family wider, its base calmer; sixteenth: still flat, its three layers alike in chroma, its floor by the way in still the kiln's: its highlights 1.6 times as vivid, its base calmer and lower so its light reads as light, a tenth of a stop up (a fifth: its floor bright and dyed in 2.3% of it), its family wider again; twentieth: still a brown old photo, its middle layer as dull as its base, a fifth of its plants near grey, no cool note at all, its floor by the way in near the kiln's: its white balance half as warm (the kiln's, its own and the granary's all leaned warm to the cap alike), its middle layer a quarter more vivid, half as many accents again, its family wider, 4° on toward gold; its highlight chroma and ground lift left as they were: at orange the gamut clips a pale colour's chroma, and the lift is times warm, 0.12 here; and a fifth of a stop up: its white balance cooler, its picture fell from 0.100 to 0.080, k21; its ground's points a little less bright: at 0.5 with that stop 2.7% of its floor bright and dyed, k22; twenty-third: still a brown photo, its base too vivid (C 0.032) for its middle to rise off it, no cool note, its sky a grey-brown fog: its sky darker, its base calmer, its family wider, 4° on toward gold; and its accents back to v15's, which the palette deals to plants as well, its cool notes on stones alone, dark and small (the user, 10-29: every plant leans to its world's colour, cool accents only on what is not alive); its sky at 0.75, not the review's 0.6: at 0.6 its picture fell to 0.077, its walls' gain and textures did not lift it, k24c-k24e; twenty-fourth: its base still 0.033, its near sand's: its base a quarter calmer again)
        static NestTheme amberTrial;
        static readonly NestTheme OrangeBefore = OrangeHand();
        public static readonly NestTheme Orange = Amber(AmberRecipe);

        /// <summary>The amber nest in a recipe's colours: its own plants and things (OrangeHand), no pink petals or
        /// clover, its light gates half as bright (one stands right behind its heart and outshone it).</summary>
        /// <summary>A colour turned this many degrees round the HSV wheel, its alpha kept.</summary>
        static Color HueTurn(Color c, float degrees)
        {
            Color.RGBToHSV(c, out float h, out float sat, out float v);
            Color o = Color.HSVToRGB(Mathf.Repeat(h + degrees / 360f, 1f), sat, v, true);
            o.a = c.a;
            return o;
        }

        static NestTheme Amber(NestPalette.Recipe r)
        {
            // (k30, the user, 11-13: "环境丰富度、环境亮度、素材交互亮度、本身发光都参考蓝色版本", "颜色不要混乱". Measured
            // beside v15 (the hub's cal_1113): its picture 0.078 to v15's 0.053, its vivid share 2.9% to 1.0%, its family 10°
            // to 23°: two thirds of a stop darker, its family a little wider (spread 1.8). Below, at its end, the rest.
            // -amberk29c: as it was frozen on 11-05)
            // (k30b: at exposure 0.65 its picture 0.040, darker than v15's 0.053, and dull: 0.95)
            bool k30 = Game.Arg("-amberk29c") == null && Game.Arg("-amberk28") == null && Game.Arg("-amberk27h") == null;
            // (k30c: its floor still the light of its picture, L 0.33 to v15's 0.29, and its plants dark against it, v15's
            // light on them: its ground darker (below, at its end), a sixth of a stop up, its warm floor's lift less.
            // -amberrecipe "knob=value,...": tried over these without a build)
            // (at 1.1 its picture 0.048, its floor 0.29; at 1.2, 0.051 and 0.30, v15's 0.053 and 0.29, k30c)
            if (k30) r = r.With("exposure=1.2,spread=1.8,groundLift=0.04").With(Game.Arg("-amberrecipe"));
            NestTheme t = Without(NestPalette.Apply(OrangeHand(), NestPalette.For(1, r)), "Petal", "Blossom", "Clover");
            t.gateGain = 0.5f;
            // none of its plants glowing in an accent: v15's accent glows turned with it, its violet to a teal green, and
            // the six in a hundred plants that drew one glowed bright green where they glow, a dry grass tuft's seed heads, a
            // leaf (k27b-k27d: 1000 plants in it, not 200, the k27b reviews' "four bright green clusters"; tints are held in its
            // band, glows were not). Its cool notes are on what is not alive (the user, 10-29)
            t.glowAccent = 0f;
            // its own things in amber's and resin's natural forms (the first review: the gold ball-stalks read as flowers
            // and were everywhere; the amber prisms as gold crystal, jewels; the resin drops as a white glowing mound; the
            // wax comb, bees' comb brimming with honey, is the granary's world): resin running from a wound in fallen bark,
            // old amber weathering out of the floor, broken open, lit from within. Its featured thing a boulder of that
            // amber beside the way (no heart: "不要用心脏的概念了"). (Fifth review: the amber read at once, the resin runs
            // less, as yellow jelly fungus on a branch, so fewer of them; the ball-stalks, few as they were, still read as
            // flowers: left out)
            // (and the conifers' needles, in pairs, lying by its way: its ground texture's needle ends read as dark smudges
            // from the game's view, as gold confetti close by, k20; more of its floor's things its own, so its amber and
            // resin keep their share)
            t.things = new[]
            {
                new Thing { kind = "AmberNodules", weight = 30 }, new Thing { kind = "ResinRun", weight = 14 }, new Thing { kind = "PineNeedles", weight = 30 },
                // (and slabs of slate in its sand, a cool blue grey: its few cool notes, on stone, dark and small, to open its
                // family toward 18° (the user, 11-02: "hold 18°"; at 12° with none to be measured, k24; the kiln's slabs, dark
                // for its red floor, a neutral grey here, k25)
                // (k26: three to five in the whole nest, none on its way, dark and grey: at 40 they were "blue tiles,
                // cushions", the most striking thing in every view, k25 content review; dark, they are never counted in its
                // family, which counts only the lighter half of a view: its family is its plants')
                new Thing { kind = "SlateSlabs", weight = 2 },   // (18 in k25f: 0.3% of its views cool, a quarter of what 18° needs; 40, 0.5%, 16°, k25g; at 55 and 75 no more of them fit its floor, its nodules and needles fewer, k25h-k25i)
            };
            t.ownShare = 0.68f;   // (k27: a little more of the floor's own litter between its nodules and needles, its twigs, leaves, seeds and lichen; 0.75 to k26)   // (0.6 to k25: with its slate slabs among them, their share of the floor's things capped by its floor, k25h-k25i)
            t.heart = null;
            // amber nodules lining its way too, close enough to touch (seventh review: from the way in and half way there
            // was hardly any amber to see)
            t.wayThing = "AmberNodules,PineNeedles*1.6";   // (k26: its needles by the way's lights, where they can be read from the game's view, k25 content review, at their floor size (a way thing is drawn at half); to k25 slate slabs by turns, two to a nodule: scattered at random they fell in its views by chance, its family 13-17°, k25f-k25l; one to a nodule, 15°, k25m)
            t.wayEvery = 3.2f;   // (at 7 the way in and half way still showed hardly any; 5 to k25m; 4 to k27g: the foreground floor in all three of its game views still bare sand, k27g content review)
            // its landmarks now its own Tripo models (the user's pick, 10-27: 02_Concepts/Amber_v1_候选 A, B, C): a fallen
            // pine cone beside the way, giant to an ant, beads and tears of resin on its scales (LabNest.PlaceObjects; its
            // props lit only where they glow); little frankincense trees in its junction chambers and along the way, tears of
            // resin in rows down their bark; gumweed in clumps by the way, a bead of milky resin in each bud, in place of the
            // paper lanterns. (The amber boulder they replace read as a copper bowl, an egg, in the thirteenth review; the
            // junction's giant dry mushroom, its stalk a cream-white glow, in every review.)
            t.objects = "amber";
            // (its cones in their own colours, lit a little more: lit as buildings, only where they glow, a building's few
            // random embers flecked them white, "a shrub with snow on it")
            t.rigidGain = 1.5f;   // (at 1, in the night, its brown read as a dark mound of earth)
            t.junctionTree = "tear_tree";
            t.junctionTreeHeight = new Vector2(4.2f, 5.2f);   // (at the rule's 9-13 its points were coarse, a dark mass: no trunk, no tears; at 5-6.5 the game's view saw only its trunk)
            // and beyond its walls only the dark trunks of the conifers its resin comes from (its biome's giants, shared with
            // the world outside the lab, were a third dry mushrooms: grey-blue caps by the way in, one filling the view half
            // way there, sixteenth and twentieth reviews; the user's word, 10-29)
            t.surroundings = "trunk_night";
            t.surroundingsTall = 1.7f;   // (at 26-48, from the way their flat hollow tops showed, "chimneys, stumps", twenty-third review)
            // its markings in amber, as the granary's are in gold (in the palette's pale glows they read white: the gumweed's
            // buds as white puffs, cotton; and the gumweed keeping more of its own yellow)
            t.markColor = new Color(1.0f, 0.70f, 0.34f, 1f);
            // its plants' faint light in their palest parts weaker: the thorny succulents' pale blotches lit gold all over
            // them, however muted and darkened, k24-k24h (their markings and glowing parts as they were)
            t.faintGain = 0.5f;
            // (and the green seedling muted: its own green stood out of the amber, sixteenth review; the fallen leaves, muted
            // too, still flat pale green cards on the floor in the twentieth: left out, below)
            // (k26: its little trees and gumweed in their own colours now, no longer turned as a blue plant is (GameConfig
            // nativePlants): the trees' orange bark a little muted, the gumweed as it is)
            t.kindSat = new System.Collections.Generic.Dictionary<string, float> { { "seed_husk", 0.4f }, { "thorn_succulent", 0.1f }, { "tear_tree", 0.85f } };   // (k24: its little trees' bark a pinkish grey, grey-purple on its amber floor; the gumweed's heads near white, lilac against its walls; a green arching root by a junction)   // (the succulents' gold specks their texture's own: with no glow part they stayed, k24; at 0.55 still gold blotches, k24c)
            // its plants' tints from the palette folded into its own warm band, as their own colours are (ownBand): the
            // gumweed's smaller tuft members took a lilac (the user, 10-29: every plant leans to its world's colour)
            // (k26: and both kept between amber and bronze: native, in its own colours, the gumweed read an olive green
            // against its walls, OKLCH 85-115, the little trees' leaf tufts a dark olive. Its own colours folded at 28-36
            // changed little; its tints gave it, its palette's family spread on toward olive and kept to 66 (38 ± 28 to
            // k26). Tried with -ambertint and -amberband)
            float ArgOr(string arg, float otherwise) => Game.Arg(arg) is string a && float.TryParse(a, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : otherwise;
            float tintTop = ArgOr("-ambertint", 34f), bandTop = ArgOr("-amberband", 32f);
            t.tintBand = new Vector2((10f + tintTop) * 0.5f, (tintTop - 10f) * 0.5f);
            t.ownBand = new Vector2((6f + bandTop) * 0.5f, (bandTop - 6f) * 0.5f);
            // (k27e: and its glows held in that band as its tints are: v15's glows turned with it spread on past olive into a
            // green, as its tints had, and a little tree's leaf canopy near the camera, glowing faintly in its palest parts,
            // read lilac grey in an accent's blue, a bright green parasol in its own kind's glow, k27c-k27e. Its plants
            // glow amber to gold; its threads and lamps take theirs from their own colours)
            for (int i = 0; i < t.glow.Length; i++)
            {
                Color.RGBToHSV(t.glow[i].linear, out float gh, out float gs, out float gv);
                float d = Mathf.DeltaAngle(t.tintBand.x, gh * 360f);
                if (Mathf.Abs(d) <= t.tintBand.y || gs < 0.08f) continue;
                Color folded = Color.HSVToRGB(Mathf.Repeat((t.tintBand.x + Mathf.Sign(d) * t.tintBand.y) / 360f, 1f), gs, gv, true).gamma;
                folded.a = t.glow[i].a;
                t.glow[i] = folded;
            }
            // (its thorny succulents a little darker, and its pebble clusters darker and fewer: one took the palette's cool
            // accent pale, a lilac striped stone, "an Easter egg", the heaps of them clutter by its way in, twenty-third review)
            t.kindGain = new System.Collections.Generic.Dictionary<string, float> { { "thorn_succulent", 0.6f }, { "pebble_cluster", 0.6f }, { "gumweed", 0.7f }, { "tear_tree", 0.7f } };   // (k26: its trees darker than its floor, so their tears show, k25 plant review)   // (the gumweed's pale heads the brightest thing in view, k24)
            t.sparserKinds = new[] { "pebble_cluster", "gumweed", "tear_tree", "thorn_succulent", "dry_grass_tuft", "fallen_leaf" };   // (k27: its own plants and succulents denser, its grass, pebbles and leaves back: below. In k26 it grew 218 plants inside its walls, the blue forest about 1350; 804 in k27, its floor by the way still bare sand: there its pebbles denser, k27b, 969; its way in and its way's end still bare close by, k27b reviews: its gumweed and trees denser again, k27c, 1099; 1063 in k27g, its way in, half way's right and its gate still bare close by, k27g reviews: grass and gumweed denser, fallen leaves on its floor)
            t.sparserBy = new[] { 0.9f, 0.5f, 0.55f, 0.8f, 0.6f, 1f };
            t.plainTips = new[] { "tear_tree", "gumweed" };   // (their tips taking the palette's next colour, the cool accent: lavender gumweed, a violet-grey tree)
            t.labPlants = new[] { "tear_tree", "gumweed" };
            // the amber resin plant left out to k26: under this palette every plant starts from one pale colour, and its lumps
            // read as pale pink blobs, not resin (the resin running from bark and the amber nodules are its resin now; back,
            // few, in k27: lemon-gold fingers, a yellow coral, the brightest thing half way; out again, k27b)
            // and the sponge fungus garden left out too: it is the leafcutters' (fifth review); and the snail shells, which
            // lying mouth up read as clay pots
            t.scatterPlants = System.Array.FindAll(t.scatterPlants, k => k != "amber_resin" && k != "fungus_garden" && k != "dry_mushroom" && k != "seed_pile" && k != "root_arch" && k != "seed_husk");   // (k26: and the arching root, still green whatever its saturation, k25)   // (and the dry mushrooms: its little trees in their place; the seedlings, still a lime clump by its way in, twenty-third; the seed heaps, pale lumps by it, "popcorn", k24; the dry grass, a few curled blades, no body, and the pebble heaps, a pale stone spotted black, "camouflage", twenty-fourth review)
            // (k27, more in it (the user, 11-04, through the hub: "除了蓝色以外，这几个场景还是有些太空了。可以增加一些大的素材也好、
            // 小的素材也好", "丰富度…还没有V15那个高"): the floor beside its way bare sand where v15's is lined with plants of
            // twenty kinds; it had kept three of the world's. Back, dark and muted: its resin plant, seed husks, dry grass, pebble
            // clusters and arching roots, and the world's mossy boulders, big stones off its way. Their tints now held in its
            // warm band (tintBand: the arching root's green, k25, was a tint the band let through to 66); the root's and the
            // boulders' moss, turned as a blue plant's is, toward pink, muted near grey so its tint colours them)
            // (k27b: the roots at 0.15 and 0.7 pale grey-beige curls, bleached; the pebbles at 0.6 a pale grey heap by the way
            // in: both darker. Its fallen leaves back too, dark: pale blue-white in their own texture, "flat pale green
            // cards" in the twentieth review, when its tints reached 66)
            // (k27c, the k27b reviews: the arching root still a bright green tube, its bark turned as a blue plant's is (its
            // green pixels 25 times k26's), and dark a "fire salamander", gold specks all over: out again. The boulders a
            // black sphere and the pebbles smooth ovals, gold-spotted, "eggs", "leopard print": half sunk, no markings, a
            // little warmer; the succulents charcoal at 0.1: warmer; the gumweed olive-mustard in shade: lighter)
            // (k27d: its green pixels as many in k27c without the root, bright green blades and curls by its way: its fallen
            // leaves out again, flat cards as in the twentieth review. The green was its glows', k27e-k27f: above, where they
            // are held in its band now)
            // (k27g: its seed husks out: one by its way's end a parasol glowing whole in its pale inside, lilac grey, then
            // green, then gold as its glows were changed, k27c-k27f; a dead husk does not glow, and four in the nest)
            // (k27h, the k27g reviews: its fallen leaves back on its bare floor, dark, no markings, now its glows are its
            // own; its boulders and pebbles a little lighter, unseen dark lumps; its little trees a cream lump, L 0.70: darker)
            t.scatterPlants = new System.Collections.Generic.List<string>(t.scatterPlants) { "boulder_moss" }.ToArray();
            foreach (var (kind, sat, gain) in new[] { ("boulder_moss", 0.45f, 0.65f), ("pebble_cluster", 0.3f, 0.45f), ("thorn_succulent", 0.35f, 0.6f),
                ("dry_grass_tuft", 0.6f, 0.75f), ("fallen_leaf", 0.3f, 0.35f) })
            {
                t.kindSat[kind] = sat;
                t.kindGain[kind] = gain;
            }
            t.kindGain["gumweed"] = 0.8f;
            t.kindGain["tear_tree"] = 0.55f;
            t.sunkKinds = new[] { "boulder_moss", "pebble_cluster" };
            t.sunkBy = new[] { 0.35f, 0.4f };
            // (k28, the user, 11-05, through the hub: "对比一下其他颜色的版本和v15的素材数量，我现在感觉其他版本的场景不够丰富啊": as
            // many plants as v15 in k27h, but ten kinds, most of them small (grass, pebbles, leaves), v15's 38; by its way in,
            // half way and its way's end its sides open sand where v15's stand plants 1.5 to 4.6 tall. Borrowed from the
            // world's plants, turned into its band as a blue plant is (their textures blue and olive), for a resinous conifer
            // floor: its big ones bracken fronds, stalked puffballs, corkscrew fiddleheads by its way, shelf fungi, fan trees on
            // its banks; its small ones cup fungi and little mushrooms (their tops faintly lit, below), coral and jelly fungi,
            // sponge mounds, star fungi. Its grass, pebbles and leaves thinner, so its plants stay about as many. -amberk27h:
            // as it was in k27h, to compare)
            if (Game.Arg("-amberk27h") == null)
            {
                t.labPlants = new[] { "tear_tree", "gumweed", "frond_a_feather", "puff_a_stalked", "curl_e_corkscrew" };
                // (no coral fungus: darkened, still mustard-yellow finger tips by its way's end, the yellow coral of k27 again, k28b)
                t.scatterPlants = new System.Collections.Generic.List<string>(t.scatterPlants)
                    { "bracket_shelf", "fan_tree", "cup_fungus", "tiny_mushrooms", "jelly_fungus", "sponge_mound", "anemone_fungus" }.ToArray();
                // (its own two as dense as they were: with five kinds of finely made plants Game makes each of them half as
                // sparse again, (5/3)^0.75)
                t.sparserKinds = new[] { "pebble_cluster", "gumweed", "tear_tree", "thorn_succulent", "dry_grass_tuft", "fallen_leaf", "tiny_mushrooms", "sponge_mound", "frond_a_feather" };
                t.sparserBy = new[] { 1.3f, 0.34f, 0.38f, 0.8f, 1f, 1.4f, 1.3f, 1.6f, 0.8f };
                // (the paler of them darker and calmer, as its little trees are: turned, their pale blue went to its band's gold
                // end, lemon coral fingers, lemon mushrooms and cream-white puffballs, the brightest things by its way, k28:
                // its picture 0.080 to 0.089, its vivid share 2% to 5%; 0.092 with its big things by the way, k28b: darker again)
                foreach (var (kind, sat, gain) in new[] { ("tiny_mushrooms", 0.5f, 0.5f), ("puff_a_stalked", 0.6f, 0.45f),
                    ("anemone_fungus", 0.6f, 0.5f), ("cup_fungus", 1f, 0.65f), ("fan_tree", 0.7f, 0.5f), ("sponge_mound", 0.7f, 0.6f) })
                {
                    t.kindSat[kind] = sat;
                    t.kindGain[kind] = gain;
                }
                // (and its big things by the way, placed as relics, LabNest: in its colours, its trees' bark less orange; its
                // mushrooms in their own tan and darker: a relic leans to its palette's first body colour, here a sage, and at
                // 0.7 they stood pale sage green by its way, k28c)
                t.kindRigidTint = new System.Collections.Generic.Dictionary<string, float> { { "tear_tree", 0.3f }, { "soil_spire", 0.3f }, { "dry_mushroom", 0f } };
                t.kindGain["dry_mushroom"] = 0.5f;
            }
            // (k29, its own Tripo plants again (02_Concepts/Amber_v2_丰富度; the user, 11-05: "可以，做三件"): golden larch
            // seedlings in groves, tall resinous pine stumps leaning, slippery jacks, so it leans less on the world's. -amberk28:
            // as in k28d)
            // (k29b: and the stalked puffballs and corkscrew fiddleheads kept beside them, not dropped for a cleaner picture
            // (the user, 11-05: "我需要画面的丰富度"; k29 left them out, 21 kinds and its 57 lit puffball heads gone). Eight
            // finely made kinds: Game makes each (8/3)^0.75 sparser, 2.09: its own as dense as in k28, its new ones denser,
            // 22 larch groves and 10 clumps of slippery jacks in k29)
            if (Game.Arg("-amberk27h") == null && Game.Arg("-amberk28") == null)
            {
                t.labPlants = new[] { "tear_tree", "gumweed", "frond_a_feather", "puff_a_stalked", "curl_e_corkscrew", "larch_sapling", "resin_stump", "slippery_jack" };
                t.sparserKinds = new[] { "pebble_cluster", "gumweed", "tear_tree", "thorn_succulent", "dry_grass_tuft", "fallen_leaf", "tiny_mushrooms", "sponge_mound", "frond_a_feather",
                    "puff_a_stalked", "curl_e_corkscrew", "larch_sapling", "slippery_jack" };
                t.sparserBy = new[] { 1.3f, 0.24f, 0.27f, 0.8f, 1f, 1.4f, 1.3f, 1.6f, 0.56f, 0.7f, 0.7f, 0.45f, 0.4f };
                t.kindGain["resin_stump"] = 0.65f;   // (its stumps by the way are relics too, LabNest: in their own colours)
                t.kindRigidTint["resin_stump"] = 0f;
                // (k29c: its borrowed plants that stayed white, grey or cream after their turn coloured into its amber and
                // bronze, a little apart from each other (NestTheme.kindTint, the kiln's, 11-05): its puffballs' cream-white
                // heads, its fan trees' grey fans, its fiddleheads' grey stalks, the pale shelf and star fungi, and the lemon
                // little mushrooms deeper; not its stones, its cool notes, nor its own plants)
                t.kindTint ??= new System.Collections.Generic.Dictionary<string, (Color to, float by)>();
                foreach (var (kind, to, by) in new[] {
                    ("puff_a_stalked", new Color(0.62f, 0.40f, 0.20f), 0.6f), ("fan_tree", new Color(0.58f, 0.40f, 0.24f), 0.5f),
                    ("curl_e_corkscrew", new Color(0.56f, 0.34f, 0.18f), 0.5f), ("bracket_shelf", new Color(0.64f, 0.40f, 0.18f), 0.45f),
                    ("anemone_fungus", new Color(0.62f, 0.34f, 0.18f), 0.45f), ("frond_a_feather", new Color(0.56f, 0.40f, 0.22f), 0.35f),
                    ("sponge_mound", new Color(0.60f, 0.42f, 0.22f), 0.35f), ("jelly_fungus", new Color(0.66f, 0.40f, 0.16f), 0.35f),
                    ("tiny_mushrooms", new Color(0.64f, 0.36f, 0.14f), 0.35f) })
                    t.kindTint[kind] = (to, by);
            }
            // (no moss cushions either: by its way out one lay lemon green, twice as light as the floor, "from another nest",
            // twentieth review)
            t.noKinds = new[] { "Petal", "Blossom", "Clover", "Shell", "Moss", "Seedling", "Mushrooms", "Crystals", "Feather" };   // (and crystal grit: pale crumbs by its way in, k24c; amber is no crystal; and feathers, a pale cyan-white flake by it, k24h)   // (the floor's seedlings too: a stem and one flat leaf, no body, twenty-third plant review; and its little mushrooms, bone white with mint spots, one nearly two ants tall by its way in, k24)
            // its fallen twigs, leaves and fern fronds dry browns, its few seedlings a dark olive, its lichen a muted grey-green
            // (the palette's greens made its seedlings lemon green, twentieth review, and lay lime patches on its banks,
            // twenty-first and second)
            t.thingColours = new System.Collections.Generic.Dictionary<string, Color>
                { { "Twig", new Color(0.066f, 0.133f, 0.233f) },   // (old fallen wood weathered a silver blue grey, its cool notes with its stones, OKLCH 0.50/0.06/250: at 0.026 chroma the nest's warm light left them grey, k25)
                   { "Leaf", new Color(0.13f, 0.07f, 0.026f) }, { "Fern", new Color(0.15f, 0.075f, 0.028f) }, { "Seedling", new Color(0.07f, 0.075f, 0.02f) },
                  { "Lichen", new Color(0.09f, 0.075f, 0.035f) },   // (a dark warm olive: grey-green, it read pale cyan by its way in, k23-k24)
                  // and its floor's stones a dark slate blue, its few cool notes (in the palette's bone, pale lumps by its way
                  // in, "popcorn", twenty-third review), its seeds a dry tan
                  // (lighter and bluer since, OKLCH 0.54/0.075/245: at 0.045-0.075, under the middle layer's lightness, k24; at
                  // 0.12-0.19, chroma 0.027, grey on the screen, no cool pixel, k25)
                  // (k26: dark and grey, as its slate slabs: OKLCH 0.30/0.024/245, never counted in its family)
                  { "Pebbles", new Color(0.0175f, 0.0287f, 0.0412f) }, { "Seed", new Color(0.14f, 0.09f, 0.045f) } };
            // and no roots at its walls' feet: in the palette's grey-green they lay across its floor jointed and thick, "a
            // caterpillar" (twentieth review, which took them for twigs); dark brown and thinner, the granary's still read as
            // a worm
            t.rootWidth = 0f;
            // the few glowing grains in its floor fainter (gold flecks all over it, "confetti", twentieth review)
            t.grainGain = 0.4f;
            // the motes in its air fewer to the eye, smaller, dimmer and in its own gold ("like snow" in the fifth review)
            // (the dew beads on its leaves and fronds a dim resin: cream and lit, two or three white dots in a cluster by its
            // way in, k24)
            t.dew = new Color(0.18f, 0.08f, 0.025f);
            // (its drifting dust a little cool: light, not alive, one of its cool notes)
            t.dustTint = new Color(0.6f, 0.68f, 0.82f, 0.6f);
            t.moteSize = 0.3f;   // (and smaller and dimmer again: in threes and fours over its walls, "white paper discs", twenty-third review; at 0.45 and 0.35 white balls in threes and fours by its way in, "pearls, popcorn", a mote for each of a gumweed tuft's members, k25)
            t.moteGain = 0f;   // (k26: none: at 0.15 and 0.3 still white balls in threes by its way in and over its walls, k26p)
            t.microGain = 0.35f;   // (k26: its midges' swarms and seed fluff, in the palette's pale colours, were the white balls in threes and fours by its way in, "pearls, popcorn", and snow in the ant's eye; the motes above did not take them)   // (k27: at 0.5 pale blue-white balls in threes again: a midge's body was half v15's cyan in MicroLife.shader whatever its palette; its own since 11-04, midgeTint below. At 0.5 with it its seed fluff big and white, k27b reviews: back to 0.35)
            // (k27: and its small life in its own warm darks, not the palette's pale colours: dark gold, bronze, rust, resin;
            // the user, 11-04, "可以增加…小的素材", small life among them; its midges dark amber specks, their wings bronze)
            t.microLife = new[]
            {
                new Color(0.62f, 0.40f, 0.20f), new Color(0.55f, 0.36f, 0.20f), new Color(0.70f, 0.48f, 0.24f), new Color(0.48f, 0.30f, 0.16f),
                new Color(0.66f, 0.44f, 0.18f), new Color(0.52f, 0.34f, 0.22f), new Color(0.58f, 0.42f, 0.26f), new Color(0.64f, 0.38f, 0.22f),
            };
            t.midgeTint = new Color(0.30f, 0.14f, 0.04f, 0.5f);   // (raw, linear, as the shader's: v15's 0.5, 0.85, 0.85)
            t.midgeWing = new Color(0.16f, 0.10f, 0.05f);
            t.motes = Color.Lerp(t.motes, t.glow[1] * 1.3f, 0.5f) * 0.7f;
            // what is right round the ant lit less, and what it walks past (with v15's lift the pale stones and seeds by
            // the ant read as white blots in this lighter, warmer nest)
            t.nearLift = 0.45f;
            t.walkGain = 0.6f;
            // its creeping vines dark brown with brown leaves, their pores lit less (in the palette's grey-green, one lying
            // on its floor with white dots along it read as "a green caterpillar", twenty-third review)
            // (k26: wholly its dark brown, its pores and vein in amber: at 0.85 a sixth of the palette's green stem was left,
            // its veins and pores in the palette's cool glows, "a green vine" by the gate, k25)
            t.vineDarken = 1f;
            t.vineLight = new Color(1.0f, 0.62f, 0.26f, 1f);
            t.vineDark = new Color(0.035f, 0.022f, 0.01f);
            t.vineLeaf = new Color(0.13f, 0.085f, 0.035f);
            t.vineGlow = 0.3f;   // (0.4 to k25)
            // its plants' own markings (the glow references: light in parts, the bodies dark): the dry mushrooms lit only
            // in their gills (glowParts; their spots, the other nests', speckled cap and stem alike); the lanterns lit
            // through their paper, the ribs dark (their pale panels: at a sixth of them they stayed cold grey-white, at a
            // few specks they read as nothing)
            t.bio = new System.Collections.Generic.Dictionary<string, Vector4>
                { { "dry_mushroom", Vector4.zero }, { "tear_tree", new Vector4(4, 0.014f, 0f, 0.7f) }, { "gumweed", new Vector4(4, 0.015f, 0f, 1f) },   // (k27h: 0.85, still bright gold leaves on dark crowns near the camera, 223 small bright specks on dark bodies against v15's 165, k27g colour review)   // (k26: at 0.03 big beads under the leaf tufts; the gumweed's whole head a yellow cap from above, k25 plant review)   // (k27c: the trees' tears at 0.02, more trees now and nearer, big gold discs before the camera, "a heap of coins", k27b reviews)
                  { "boulder_moss", Vector4.zero }, { "pebble_cluster", Vector4.zero }, { "seed_husk", Vector4.zero }, { "fallen_leaf", Vector4.zero },   // (k27c: stones and dead husks with no markings: the kinds' own gold spots made its boulders and pebbles "leopard print", "eggs")
                  { "thorn_succulent", new Vector4(8, 0.012f, 0f, 0.3f) },   // (k27d: at 1, three times as many of them now, "gold specks all over", k27b reviews; at 0.6 a dark disc with gold rings, "leopard print", k27g)   // (0.025 to k25: still gold blotches, k25 plant review) { "dry_grass_tuft", new Vector4(8, 0.05f, 0f, 1f) },   // (the succulents' spines are tips all over its leaves: at 0.06 gold blotches across them, k24)
                  { "resin_cone", new Vector4(4, 0.015f, 0f, 1.2f) } };
            // (its cones' beads of resin, their palest 1.5%, lit as its little trees' tears are, the cone otherwise in its own
            // brown, rigid (ParticleLook: a relic its nest marks): "no bead of resin to be seen on it, no light of its own",
            // twenty-third review; its dry grass marked at its seed heads' tips, which had none of its own)
            // (its little trees' tears marked in amber in their palest 3%, as the gumweed's beads are: its texture's tears are
            // cream, as pale as its peeling bark, no orange in them, so no glow part could pick them out, and a glowing part
            // keeps a finely made plant's own colour, its pale bark lit pinkish white, k22; its leaf tufts' faint tips gone)
            // (the lanterns since left out: its little trees' leaf tufts at their tips, faintly; the gumweed in its palest,
            // the beads of resin in its buds; the thorny succulents' spine tips, softly, without the specks behind them that
            // read as a few white dots, twentieth review: its gold flecks, fewer, no longer read at all)
            // its floor not one orange (a family of 10°, "like an old sepia photo"): its patches swinging further in hue,
            // and patches of other materials, dark earth soaked with resin and a cool blue-grey (grey-green lichen leaned
            // to the granary's olive)
            t.floorVary = 28f;   // (at 34 a grey rose-brown by the way out, the kiln's side, twenty-third colour review; "dark pink" in the game's view, content)
            t.floorPatchA = new Color(0.14f, 0.10f, 0.06f, 0.9f);   // (deep amber-brown: rust read as the kiln's)
            t.floorPatchB = Color.clear;   // (none: its cool blue-grey, mixed with its sand's orange, came out a mauve, a pinkish floor by the way, 1-3.5% of its game views, and never a cool; bluer, a pink floor toward the kiln's hues, k25b-k25f)
            t.plantKeep = new Vector2(0.38f, 0.68f);   // (v15's 0.5-0.8: its plants' own textures all orange-brown)
            // its own ground textures (v12, amber2: packed sandy earth under resinous conifers; the walls in bands of tan,
            // ochre and umber, needle ends and roots in them): on its biome's set, the kiln's clay too, it read as the kiln
            // (ninth review). On its own, the ground keeps v15's share of their colour again (on the kiln's clay, half of it:
            // a third of each ground point was that rust)
            t.groundSet = "amber2";
            // its floor by the ant keeps more of its own sandy ground (its picture, rid of the pale mushroom, seed heaps and
            // crystal grit that had lit it, fell to 0.077, k24c-k24f; its walls' gain, textures and sky did not lift it)
            t.groundTexMix = 0.37f;   // (at 0.45, 0.087 but 6% of its floor bright and dyed, k24g)
            // its far walls and plateaus calmer than its floor by the ant (the user, 10-29, on the granary: "近处可以饱和度高，
            // 远处低"): its brown photo look and its base's chroma were most its terrain's own browns, which its palette's
            // base does not reach, k23-k24 colour reviews
            t.groundSatByDistance = new Vector4(1f, 0.6f, 6f, 22f);
            // and its walls and plateaus a little lighter in their textures (the environment lit, not the exposure, shared rule
            // 10-29): with its sky darker and its far terrain calmer its picture fell to 0.077, k24c
            t.bankTexTint = new Color(t.bankTexTint.r * 1.2f, t.bankTexTint.g * 1.2f, t.bankTexTint.b * 1.2f, t.bankTexTint.a);
            t.wallGain = 1.2f;   // (and the walls round the ant: the textures' tint alone left it at 0.077, k24d)
            // its far cliffs' tint 6° on toward amber: the kiln's same layered cliffs, as light, only 15-20° from its own, k24
            t.bankTexTint = HueTurn(t.bankTexTint, 6f);
            t.plateauTexTint = HueTurn(t.plateauTexTint, 6f);
            t.plateauTexTint = new Color(t.plateauTexTint.r * 1.2f, t.plateauTexTint.g * 1.2f, t.plateauTexTint.b * 1.2f, t.plateauTexTint.a);
            t.glowParts = new[]
            {
                new GlowPart { plant = "dry_mushroom", from = 0.62f, to = 0.84f, lumMin = 1.0f, amount = 0.5f },
                // (no glow part for the thorny succulents: at 1.5 and 0.25 its leaves still all gold specks, twenty-third review,
                // at 1.1 and 0.45 sequins; its spine tips marked instead, bio)
                new GlowPart { plant = "dry_grass_tuft", from = 0.65f, to = 1.05f, lumMin = 1.0f, amount = 0.25f },   // (k27: back in it, its seed heads lit less; 0.4 when it was last here, k24)
                // its own: the beads in the gumweed's buds, by how much lighter they are than the rest. (The tears of resin on
                // the little trees are marked instead, bio: by how orange they were, at lumMin 9, over the 3.2 a texel can
                // reach, they never lit; lit by hot, its brown bark, as red as tears in linear light, glowed pale pink all
                // over, k21; by its pale warm parts, its bark's pale ridges too, pinkish white, k22)
                new GlowPart { plant = "gumweed", from = 0.55f, to = 1.05f, lumMin = 2.2f, amount = 0.3f },   // (1.7 to k25)   // (at 1.35 and 0.5, and its markings 8% of it, its whole head lit, no bead to be read, k24)
            };
            if (Game.Arg("-amberk27h") == null)
            {
                // (k28: its borrowed plants without their kinds' markings, no gold dots over dark bodies ("leopard print", k27);
                // its few new glowing points the little mushrooms' caps and the cup fungi's rims, faintly, the floor dark)
                foreach (string k in new[] { "bracket_shelf", "fan_tree", "coral_fungus", "jelly_fungus", "sponge_mound", "anemone_fungus", "frond_a_feather", "puff_a_stalked", "curl_e_corkscrew", "tiny_mushrooms", "cup_fungus" })
                    t.bio[k] = Vector4.zero;
                t.glowParts = new System.Collections.Generic.List<GlowPart>(t.glowParts)
                {
                    new GlowPart { plant = "tiny_mushrooms", from = 0.55f, to = 1.05f, lumMin = 1.0f, amount = 0.2f },   // (0.35 in k28: lemon caps)
                    new GlowPart { plant = "cup_fungus", from = 0.6f, to = 1.05f, lumMin = 1.0f, amount = 0.3f },
                }.ToArray();
            }
            if (Game.Arg("-amberk27h") == null && Game.Arg("-amberk28") == null)
            {
                // (k29: its new plants' markings: none on the larch and the slippery jacks (their own colours carry them);
                // the stumps' resin, their palest share, lit as its little trees' tears are)
                t.bio["larch_sapling"] = Vector4.zero;
                t.bio["slippery_jack"] = Vector4.zero;
                t.bio["resin_stump"] = new Vector4(4, 0.02f, 0f, 0.8f);
            }
            if (k30)
            {
                // (k30, the rest (above, at its start, its exposure and spread). Its floor darker than the rest of it: L 0.41 to
                // v15's 0.29, the "土" of k26: its points and carpet dimmer, less of its texture's own pale sand)
                t.groundGain *= 0.5f;   // (0.8 in k30b: its floor L 0.33, its picture 0.052)
                t.groundTexMix = 0.3f;
                // (its colours calmer, its vivid share 2.9% to about 1.5%: its grading less saturated; at -8 with its darker
                // night 0.7% and its colourfulness 11 to v15's 17, dull, k30)
                t.saturation -= 5f;
                // (its family a little wider, 10° to about 15°, within its band, never off it: its tints' and own colours'
                // bands opened a few degrees at both ends, still rust to gold)
                t.tintBand = new Vector2(23f, 17f);
                t.ownBand = new Vector2(21f, 17f);
                // (what the ant brushes past lit as v15's are, now its light is two thirds of a stop nearer v15's: 0.45 and
                // 0.6 were for its brighter night)
                t.nearLift = 0.7f;
                t.walkGain = 0.85f;
                // (an antenna's touch as v15's: at its usual it added 0.23 of its picture's own light to v15's 0.19 (the hub's
                // touch_measure, 11-13); its night darker by its camera alone dims its touch alike, but its floor darker and
                // what it brushes past lighter lift it, about a fifth. -ambertouch N: tried against v15's)
                // (k30c, measured: 0.16, 0.24, 0.30, 0.34 at 0, 0.35, 0.7 and 1, and what they add net of the two stills'
                // flicker 0.04, 0.13, 0.19, 0.24 to v15's 0.07; its touched clump far larger than v15's, and at 0.13, v15's
                // number, hardly seen to light: 0.2, about 0.21 and 0.09)
                t.touchGain = Game.Arg("-ambertouch") is string aTouchArg && float.TryParse(aTouchArg, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float aTouch) ? aTouch : 0.2f;
                // (more lights, toward v15's 232: its puffballs, whose hearts are its lamps, about twice as many, 71 to about
                // 150; and five more of the world's kinds, 23 to 28, coloured into its band and without their kinds' markings:
                // coral fungi, resin lumps, dry mushrooms up its banks, lantern pods, croziers)
                t.labPlants = new[] { "tear_tree", "gumweed", "frond_a_feather", "puff_a_stalked", "curl_e_corkscrew", "curl_a_crozier", "larch_sapling", "resin_stump", "slippery_jack" };
                t.sparserBy = new[] { 1.3f, 0.22f, 0.25f, 0.8f, 1f, 1.4f, 1.3f, 1.6f, 0.52f, 0.38f, 0.65f, 0.28f, 0.37f };   // (sparserKinds as in k29b; its puffballs 0.5 and larches 0.42 in k30: 89 lamps, 14 larch groves)
                t.scatterPlants = new System.Collections.Generic.List<string>(t.scatterPlants) { "coral_fungus", "amber_resin", "dry_mushroom", "lantern_pods" }.ToArray();
                foreach (var (kind, to, by, sat, gain) in new[] {
                    ("coral_fungus", new Color(0.58f, 0.34f, 0.16f), 0.6f, 0.4f, 0.45f), ("amber_resin", new Color(0.62f, 0.36f, 0.14f), 0.5f, 0.6f, 0.55f),
                    ("dry_mushroom", new Color(0.60f, 0.40f, 0.22f), 0.5f, 0.6f, 0.5f), ("lantern_pods", new Color(0.60f, 0.38f, 0.20f), 0.5f, 0.6f, 0.55f),
                    ("curl_a_crozier", new Color(0.56f, 0.38f, 0.20f), 0.4f, 0.8f, 0.8f) })
                {
                    t.kindTint[kind] = (to, by);
                    t.kindSat[kind] = sat;
                    t.kindGain[kind] = gain;
                    t.bio[kind] = Vector4.zero;
                }
            }
            // the ants in amber and honey, as v15's are in its own teal (leaning to the palette's turned colour, the
            // ants' own teal still showed through: grey-blue ants in a warm nest)
            t.antTint = new Color(0.95f, 0.62f, 0.30f, 0.85f);
            return t;
        }

        /// <summary>
        /// Red, 0°: the ancient temple, its kiln, redesigned 2026-10-27 (the user's pick, "C 火后古木"): a forest floor long
        /// after an old fire, its temple a cluster of charred stumps, burnt logs, cup fungi and morels (below).
        /// Its colours are v15's palette turned to segment 0 (NestPalette), as the granary's and the garden's: its family
        /// spreads only a little toward the fired clay's ochre (further, its bodies took the amber nest's gold), its light
        /// nudged a little from the segment's crimson toward pure red (the user's ~0-8°). (k1: at hueNudge 12 with v15's
        /// highlight chroma its light read pale pink and its picture dull, colourfulness 8.7 against v15's 14, its glows
        /// orange, from its things' own colours, the cups' outsides and the embers: highlights as vivid as v15's measure;
        /// the hue kept, the amber nest's is set halfway between this and the granary's.) Its first, hand-made colours
        /// below are RedBefore's (-palette before).
        /// </summary>
        // (its accents at v15's chroma: at 1.3 its pebbles' lilac read as things from elsewhere, k1 content review; a few
        // more of them, small and cool, to open its family: 8° in k1. Its hue 6, not 12: k1 measured its three layers at
        // 9-12°, 14-16° and 18-19° on the wheel, all on the orange side of the user's 0-8°, k1 colour review. Its family
        // spread 0.75: at 0.55 it measured 8-11° in k3, one colour; toward rust and dull ochre, the burnt wood's and clay's.
        // k3 colour review, of its three hues 6 reads most as red, 0 raspberry, 12 vermilion; its highlights back toward
        // white, 1.3 (its red now in the deepened lights, KilnTuned), its base a little calmer, more of its small accents.
        // k6: its family 12°, still short of 18°: wider, 1.0, toward rust, grey ochre and charcoal; its walls' dark C 0.030,
        // calmer, 0.55. k8: its vines charred near black, its picture a little darker than v15's, 0.030: a tenth of a stop
        // up, 0.7)
        // (k22, 11-13: toward the blue forest's brightness and family, the hub's calibration: brightness 0.037 against its
        // 0.053, highlights 0.65 against 0.78, chroma over 0.10 4.8% against 1.0%, family spread 7° against 23°: more exposure,
        // its colours spread further, its middle and highlights less vivid. -kilnk22 0: k21e's)
        public static readonly NestPalette.Recipe KilnRecipe = Game.Arg("-kilnk22") != "0"
            ? new NestPalette.Recipe { spread = 1.4f, exposure = 1.0f, hueNudge = 6f, highChroma = 1.0f, midChroma = 0.85f, baseChroma = 0.55f, accentShare = 1.8f }
            : new NestPalette.Recipe { spread = 1f, exposure = 0.7f, hueNudge = 6f, highChroma = 1.3f, baseChroma = 0.55f, accentShare = 1.8f };   // (0.8: its dust halved in k9, 0.031; 1.0: its floor redder and darker in k12, 0.028; k15: 0.7, its ground brighter instead (KilnTuned's groundGain; the recipe's groundGain and groundLift act on warm worlds only, yellow to green, nothing here, k15b): the user, 10-29, "我要提亮环境，是指整个环境提亮，而不是把远处的点提亮")
        static NestTheme kilnTrial;
        // (no fresh green on burnt ground, no petals, no snail shells, no pink toadstools, feathers or crystal grit (k2: the
        // floor's small mushrooms took the palette's pale pink), no fallen leaves or seeds (k1 content review: big pink-
        // violet leaves and striped seeds in front read as things from another nest), no lichen (k3: a lilac-grey patch at
        // the way in), no pebbles (heaps of big round stones: lilac-blue and a pale pink one in k6, dark slate boulders in
        // k7c; its own small slate stones instead, AshStones); what it leaves out is left bare (SolidThings); before Red,
        // which reads it)
        static readonly string[] KilnNoKinds = { "Petal", "Blossom", "Clover", "Moss", "Fern", "Seedling", "Shell", "Mushrooms", "Feather", "Crystals", "Leaf", "Seed", "Lichen", "Pebbles" };
        public static readonly NestTheme Red = KilnTuned(NestPalette.Apply(RedBasic(), NestPalette.For(0, KilnRecipe)));

        /// <summary>The kiln after its palette (NestPalette.Apply sets v15's ways): its own plants keep their own colours
        /// (k1: at v15's 0.5-0.8 the red cup fungi turned clay-brown bowls), its vines charred dark (at v15's 0.5 they read
        /// pale pink and took the foreground), its way out's gate seen but not glaring (a pale pink arc filled the way's end),
        /// its charcoal not frosted with white (rigidGain: lit at 1, the charcoal's silver sheen read as white specks). And
        /// its light an ember red: v15's highlights turned to red are pale, and a pale red is pink (k1, k2: "淡粉", its
        /// highlights at chroma 0.035-0.043 against v15's 0.066; the sRGB gamut keeps a light red from going deeper), so the
        /// thread's halo, the beams, the floor's glowing grains, the specks and what glowing parts lean to are made deeper
        /// and fuller, as the references' small glowing parts are; the thread's core and the lamps stay near white.</summary>
        static NestTheme KilnTuned(NestTheme t)
        {
            t.noKinds = KilnNoKinds;
            t.plantKeep = new Vector2(0.75f, 0.92f);
            // its vines charred roots, not living pink tubes (k3 content review): darker, their veins and tips lit less
            // (Apply had given them v15's 1), their leaves charred too; their own dark charred near black (darkened toward
            // the palette's, a pinkish brown, they stayed one, k6-k7: 124/92/79), their tips seldom curled into hooks
            // (k7 content review: loops at the way in and at the way out)
            t.vineDarken = 0.92f;
            t.vineGlow = 0.08f;   // (0.4 to k15: white dots along its charred vines, k12-k15 content reviews; 0.15 in k16, pale pink-white dots still on those before the log's end, k16)
            t.vineDark = new Color(0.04f, 0.03f, 0.027f);
            t.vineLeaf = new Color(0.07f, 0.055f, 0.045f);
            t.vineCurl = 0f;   // (0.15 in k8: one still curled whole against the sky, k8 content review)
            // its plants' own colours kept within 20 ± 28° (16 ± 20° folded the morels' brown, 52°, to a pink, 28°, k3 plant
            // review; the band was for the old kiln's plants, some of which fell to pink)
            t.ownBand = new Vector2(20f, 28f);
            t.gateGain = 0.15f;   // (0.25 in k3, a deep pink-red arc filling the way's end)
            t.rigidGain = 0.7f;
            // its plants' markings toward the deep ember red, not a pale red (k3: the morels' marked caps pink)
            t.markDeep = 0.8f;
            // its ground keeps more of its own textures' colours, the grey of its ash and the black of its charcoal (at
            // v15's 0.3 the palette dyed them one dark red-brown, k1 content review); the motes round its plants and in
            // its air smaller, dimmer, in its light (k1 plant review: white balls near the lens)
            // (0.6 in k3: its ash still a little pink, k3 content review; 0.75 in k6: its walls' own rust red back, C 0.030;
            // 0.65 to k11. k12, the user, 10-29: "这个地面包括环境可以稍微再偏红一些些，现在这个地面有点太灰了…有一点分不清楚":
            // more of its palette's red-brown, its grey ash and what lies on it told apart)
            t.groundTexMix = 0.3f;   // (k14: 0.45 in k12-k13, its floor still a mauve brown, C 0.03 at 17-21°: more of its now redder palette floor)
            // the roots at its walls' feet charred (in the palette's they read pale pink, k6 content review), as dark as its
            // vines and thinner (k8: lighter than the charred vines, unburnt; a thick one across the foreground, twice)
            t.rootColour = new Color(0.035f, 0.026f, 0.022f);
            t.rootWidth = 0f;   // (none: at 0.6 still a thick one across the log's foreground, k9; its charred vines are its roots)
            // its floor in patches of what follows a fire, its family wider (9-10° since k7, the colour reviews' one point
            // left): fire moss, the first thing to come back, a dark wine red, and cold ash, a bluish grey, both about as
            // light as its floor (dark patches read as pits elsewhere); its floor's patches swinging further in hue, as
            // the amber nest's, 34°
            // (vivid as patch colours go: its floor keeps 0.65 of its textures' own, so at C 0.06 and 0.02, k9, they were
            // not seen, its family 10°; mixed in, a wine red and a blue grey)
            t.floorPatchA = new Color(0.43f, 0.2f, 0.19f, 0f);   // (off since k16: red leopard spots on the slopes, k15; its family no wider for them)   // (k14: a wine red, about 3° on the wheel; 0.47, 0.16, 0.23 leaned plum, 346°, the nursery's, k10 colour review)
            t.floorPatchB = new Color(0.25f, 0.405f, 0.56f, 0f);   // (off since k12: its floor to lean red, the user's; its cold ash came out grey anyway, k10)
            t.floorVary = 16f;   // (k16: at 34 its floor's patches swung to 4-17°, a lilac pink under the ant, the nursery's, k13-k15 colour review)
            // its dust a little and grey, not gold (golden-orange specks over its walls, k6-k8: the glowing grains were
            // only a tenth of them)
            t.dustGain = 0.5f;
            t.dustTint = new Color(0.5f, 0.48f, 0.47f, 0.7f);
            t.moteSize = 0.45f;
            t.moteGain = 0.4f;
            // its floor's few glowing grains, on its walls too, dimmer (golden-orange specks over the walls, k6-k7 colour)
            t.grainGain = 0.45f;
            // its ground's halftone softer, 0.6: at 1 its walls' grey-white ash layer was a glitter of pale points over a dark wall,
            // each pale grain three times as bright; now a lit wall with grain on it (the user, 10-29: "再往远处看，这些点太亮了…我要
            // 提亮环境，是指整个环境提亮，而不是把远处的点提亮"; its ground brighter instead, KilnRecipe.groundGain)
            t.groundGrain = 0.35f;   // (0.6 in k15: its lit walls a lit wall, its shaded walls still a glitter, 16-19% pale points)
            // and its ground itself brighter, its surface and its points, instead of its exposure (0.7 from 1.0): the recipe's
            // groundGain lifts warm worlds only, so its own (at 1, with the softer grain, 0.020 against v15's 0.033, k15-k15b)
            t.groundGain = 2f;   // (1.7 to k16)
            // and lit as one (k17): its shaded walls were still a glitter, 18% pale points, and its walls no lighter, the
            // third time (k14-k16 colour and content reviews), as its ground points are unlit, as bright on a wall turned
            // from the moon as on a lit one, and the surface behind them sinks most there (its ambient light by the dim
            // twice: albedo and occlusion); and round the ant its walls' opaque splats, lit from above, were near black on
            // a slope the moon lit, the lit terrain between them flat orange-red patches, a leopard's (k15-k16)
            t.toSurface = 0.6f;
            t.pointShade = 1f;
            t.groundMoon = true;
            // (k17b: and its shaded walls' own light five times: with their points dimmed, k17, they read as dark masses,
            // their surface at OKLab L 0.10-0.12 against the user's screenshot's 0.25; and round the ant the terrain behind
            // its walls' splats sunk, between them still lighter orange patches on a slope, k17)
            t.wallAmbient = 4.5f;   // (k18: 3.5 in k17c-d, its shaded walls' surface still OKLab L 0.18-0.21 against the user's screenshot's 0.24-0.29, k17 content review)
            t.groundNearKeep = 0.6f;
            // (k17c: 3.5 and toward grey: at 5 in its biome's rust its lit walls blew out a loud red, OKLCH C 0.11-0.13,
            // 17% of the frame over 0.10, and the whole 0.048 against v15's 0.033, k17b; and its far terrain calmer, the
            // user's 10-29 "近处可以饱和度高，远处低")
            t.wallAmbientGrey = 0.85f;   // (0.75 in k17c-d)
            t.groundSatByDistance = new Vector4(0.72f, 0.43f, 5f, 24f);   // (k17d: at 0.7 from 8 to 30 its lit walls still 8.7% over C 0.10, against k16's 3.1%, k17c; k18b: its terrain's own red, the textures', not their tint, k18: at 0.78 near, a trial 4.2% for 7.5%, 4.8% in k18b; 0.72 in k18c; its floor near the ant the carpet's)
            // (at an ember's own hue, about 5° on the wheel, the user's 0-8°: at the palette's, which v15's light carries 8°
            // to the crimson side of the world's hue, the gate's arc and the thread read raspberry pink, k3-k4)
            const float EmberHue = 27f;   // (OKLCH)
            Color Ember(Color c, float l, float chroma)
            {
                float scale = Mathf.Max(1f, Mathf.Max(c.r, Mathf.Max(c.g, c.b)));
                Color o = NestPalette.FromOklch(new Vector3(l, chroma, EmberHue)) * scale;
                o.a = c.a;
                return o;
            }
            t.threadHalo = Ember(t.threadHalo, 0.72f, 0.15f);
            t.beacon = Ember(t.beacon, 0.74f, 0.13f);
            t.grainGlow = Ember(t.grainGlow, 0.68f, 0.15f);
            t.trail = Ember(t.trail, 0.64f, 0.15f);   // (0.76, 0.11 in k3: the glow round the ant's feet still pale pink)
            t.glowDeep = Ember(t.glowDeep, 0.62f, 0.18f);
            // its temple's and logs' embers, and their carved wood's warm light, in an ember red (a relic's glow was white,
            // a little toward glowDeep: the embers came out milky, its temple's split side a white speckled column, k6), at
            // the ember hue and deep: bright, a red turns on the screen (at 31°, L 0.58 they read orange, 18-21° on the
            // wheel, their brightest the amber nest's 34°, k7 colour review; at 22° a rose, -8°, toward the nursery's pink,
            // k8; at 27°, L 0.62 made bright, a salmon pink, k7b)
            // (k18: deeper and a little toward orange, a charcoal fire's red-orange, with a hotter, lighter orange in their
            // lightest middles: at 0.5, 27° the wide red patches on its temple's main column read a flat coral pink, k15-k17)
            t.relicGlow = NestPalette.FromOklch(new Vector3(0.44f, 0.17f, 29f));
            t.relicGlow.a = 1f;
            t.relicCore = NestPalette.FromOklch(new Vector3(0.58f, 0.15f, 40f));
            t.relicCore.a = 1f;
            // and its relics kept denser further off, two fifths of their splats (at the plants' tenth its temple's cracks
            // and galleries could not show, k6-k7 plant reviews)
            t.relicKeep = 0.4f;
            // the thin light along every form's outline a cool moonlit silver, against its warm embers: its cool notes
            // spread over everything, small and dark, not one blue thing (the user, 10-29: keep its family at 18°; the
            // palette's rim, its fog's dark red, gave none; cool things bright enough to count read as snow and moss, k11b)
            t.rim = new Color(0.023f, 0.036f, 0.057f);   // (k14: 0.035, 0.055, 0.088, between k12's cool 0.03, 0.055, 0.1, the log's bark violet up close, and k13's near neutral; k17 two thirds: its thin twigs near the ant, all rim, read pale grey-blue glass tubes, k16 content review)
            // its floor, and a little its walls, redder (the user, 10-29: "这个地面包括环境可以稍微再偏红一些些，现在这个地面有点太灰了"):
            // more of its palette in its ground did little, k12, its palette's floor itself a near-grey brown; so its floor's
            // chroma about doubled, toward rust, its lightness kept; its walls a little, staying darker than its floor
            Vector3 fl = NestPalette.Oklch(t.floor);
            t.floor = NestPalette.FromOklch(new Vector3(fl.x + 0.06f, fl.y * 2f + 0.03f, 32f));   // (k14; 1.8, +0.02, 30° in k13; k14b: a little lighter, its floor darker with more of its palette, 0.029)
            // and its moon a little warmer, toward orange, from its palette's pinkish grey: its floor read a mauve brown under it,
            // 17-21° on the screen whatever its own colour (k13-k14)
            t.moon = Color.Lerp(t.moon, new Color(1f, 0.8f, 0.58f) * Mathf.Max(t.moon.r, Mathf.Max(t.moon.g, t.moon.b)), 0.15f);
            Vector3 bk = NestPalette.Oklch(t.bank);
            t.bank = NestPalette.FromOklch(new Vector3(bk.x + 0.05f, bk.y * 0.8f, Mathf.LerpAngle(bk.z, 30f, 0.5f)));   // (k15c: a little lighter, its walls lit as a whole; k15d: calmer, at 1.2x their lit faces a vivid rust, 3.7% of its pixels over C 0.10; k18: 0.8 from 0.9)
            // and its walls' terrain calmer, its lightness kept (k18: its lit walls brighter since k17, their surface 27% over
            // C 0.10, 7.1% of the frame, k17 colour review; its floor near the ant is the carpet's, not this); its walls' pale
            // top edge toward its walls (a narrow strip of pale points along its ridges, k17 content review)
            Color Calmer(Color c, float k)
            {
                float scale = Mathf.Max(1f, Mathf.Max(c.r, Mathf.Max(c.g, c.b)));
                Vector3 o = NestPalette.Oklch(c * (1f / scale));
                Color r = NestPalette.FromOklch(new Vector3(o.x, o.y * k, o.z)) * scale;
                r.a = c.a;
                return r;
            }
            t.bankTexTint = Calmer(t.bankTexTint, 0.8f);
            t.edge = Color.Lerp(t.edge, t.bank, 0.4f);
            // and its fire morels' tips a warm near white, softly lit, as its cups' rims (in the palette's pale glow their
            // tips and ridges read as frost, grey-pink, k6-k7; in glowDeep, bright, a salmon pink, k7b)
            t.kindMark = new System.Collections.Generic.Dictionary<string, Color> { { "fire_morel", new Color(1f, 0.55f, 0.3f) } };   // (k19g: an ember orange; at 1, 0.8, 0.6 with their brighter tips of k19, white-hot, the k19f plant review)
            t.motes = Color.Lerp(t.motes, t.threadHalo, 0.3f) * 0.55f;
            // its midges, living things, in its own warm light: a speck of ember orange drifting like a spark, faint warm
            // grey wings (v15's cyan, fixed in the shader for every nest until 11-04, made them pale blue-white here)
            t.midgeTint = new Color(0.8f, 0.27f, 0.09f, 0.6f);
            t.midgeWing = new Color(0.16f, 0.13f, 0.11f);   // (0.42, 0.36, 0.32 in k19-k19g: their two wings paired cream dots by the floor, "eyes in the dark", the k19f plant review)
            // k19, fuller (the user, 11-04, through the hub: "这几个场景的丰富度…还没有V15那个高，可以稍微再增加一些细节" and
            // "除了蓝色以外，这几个场景还是有些太空了。可以增加一些大的素材也好、小的素材也好"): it grew 77 plants of 4 kinds against
            // v15's 1534 of 38, its floor bare between its twigs and stones. The world's plants that belong after a fire grow
            // here too, charred: dead trunks standing up its banks, burnt-out roots arching from its walls' feet, cinnabar shelf
            // fungi, small fire mushrooms, burnt grass and curled black leaves on its floor; their own colours folded to its
            // band as its own plants' are (ownBand), the burnt ones darker (kindGain). Its morels in clusters, about 40 (5 at
            // its walls' feet), a little larger and their tips a little more lit; its cups a fifth more; its charred twigs
            // about twice as many (its floor's own share), and a few ember cracks in its floor, dim and broken. (LabNest's
            // "ember" plan: dead trunks in groups and more log pieces along the way.) From the self-check's content and plant
            // reviews against v15 (07_Outputs/scene_reviews/2026-10-27_kiln/k19): no jelly fungi (resin, honey), corals,
            // stinkhorns (flowers), mossy boulders (stone eggs, or a sponge), pebble heaps. Checks: -kilnrich 0
            if (Game.Arg("-kilnrich") != "0")
            {
                t.scatterPlants = new[] { "trunk_night", "root_arch", "dry_grass_tuft" };   // (no fallen leaves since k19f: gold leaves by its way whatever their saturation or lightness, k19e, lit as the shelves and mushrooms were)   // (and no shelf fungi since k19e: gold blobs on its trunks and at their feet whatever their saturation, glowing as the mushrooms did, k19d)   // (no small mushrooms since k19d: their glowing caps a mustard gold whatever their own colour's saturation or lightness, k19b-k19c, which leave a glow as it is)
                // (k19b: k19 grew 186 grass tufts, 92 trunks up its banks, two behind its gate's arch from the way out, and 19
                // roots; 22 morels: fewer of those, more of these)
                t.sparserKinds = new[] { "trunk_night", "root_arch", "bracket_shelf", "tiny_mushrooms", "dry_grass_tuft", "fallen_leaf", "fire_morel", "ember_cups" };
                t.sparserBy = new[] { 3.2f, 1.8f, 1.3f, 1.55f, 2.6f, 1.3f, 0.2f, 0.65f };   // (k19g: fewer trunks spread on its plateau, more cups, the k19f content review)   // (the morels 0.27 to k19e: 32 at 1.6 times their size)
                t.kindGain = t.kindGain != null ? new System.Collections.Generic.Dictionary<string, float>(t.kindGain) : new System.Collections.Generic.Dictionary<string, float>();
                t.kindGain["trunk_night"] = 1.5f;      // (k19g: at 1 near-black columns in its canyon, OKLab L 0.15-0.18 against a dark rust surface's 0.22-0.26, the k19f colour review; k19e: 0.7 in k19d still black towers against the night; relics are darker here anyway, rigidGain; charcoal, as its log's 0.65 and its temple's 0.7; at 0.5 in k19b flat black cut-outs, holes in its slopes, the k19b plant and colour reviews)
                t.kindGain["root_arch"] = 0.4f;        // (in its own colours an orange sponge by the temple, k2: burnt out, near black)
                t.kindGain["dry_grass_tuft"] = 0.35f;  // (burnt stubble; 0.45 to k19f with its colour at 0.2: a silver-grey grass, the whitest plant by its way out, the k19f plant review)
                t.kindGain["fallen_leaf"] = 0.35f;     // (curled, charred; its palette's pale leaves read as another nest's, k1)
                t.kindGain["bracket_shelf"] = 0.85f;
                t.kindGain["tiny_mushrooms"] = 0.5f;   // (0.6 and their colour at 0.3 in k19b: still mustard yellow, a cluster by the way at halfway)
                // and their own colours muted: folded to its band's warm end their yellows came out lemon and gold, the honey
                // granary's (the small mushrooms a bright yellow cluster in front of its way out; the shelves and grass olive-gold
                // on its slopes, k19), the trunks' teal a navy grey; toward ochre, tan and charcoal
                t.kindSat = new System.Collections.Generic.Dictionary<string, float> { { "tiny_mushrooms", 0.12f }, { "dry_grass_tuft", 0.28f }, { "fallen_leaf", 0.4f }, { "bracket_shelf", 0.35f }, { "root_arch", 0.5f }, { "trunk_night", 0.25f } };   // (k19d: the shelves at 0.6 and the grass at 0.35 still khaki and olive gold by its way out, the k19b colour review)
                // the dead trunks standing along its way are relics, their model's own colours kept (the blue forest's dark teal: navy
                // columns, k19): toward its palette's base, as its log's and temple's own charcoal is not
                t.kindsSpareFar = true;   // (its far giants are trunks too: left as they were, k19e; black masses behind its way out in k19b-k19d)
                t.clearExitView = true;   // (and none standing where its way's end looks out through a gate: one filled its way out's arch, k19b; the hub, 11-04)
                t.kindRigidTint = new System.Collections.Generic.Dictionary<string, float> { { "trunk_night", 1f } };   // (0.85 in k19b: neutral charcoal; all the way, its base's rust brown, a dark side and not a hole)
                t.labTweaks = new System.Collections.Generic.Dictionary<string, Vector4> { { "fire_morel", new Vector4(1f, 0f, 0f, 1.6f) } };
                t.bio = t.bio != null ? new System.Collections.Generic.Dictionary<string, Vector4>(t.bio) : new System.Collections.Generic.Dictionary<string, Vector4>();
                t.bio["fire_morel"] = new Vector4(8, 0.03f, 0, 0.9f);   // (k19g: 0.036 and 1.4 in k19-k19f, their tips white-hot and a cold white light at their feet, 2.2% of the ant's view near white, the k19f plant review; and their mark an ember orange, kindMark)   // (a dark brown morel with no light of its own, the self-check's plant review: between k10's whole white caps, 0.045 and 1.5, and k11's 0.03 and 1.3)
                t.ownShare = 0.55f;
                t.things = new[] { new Thing { kind = "CharTwigs", weight = 40 }, new Thing { kind = "AshStones", weight = 16 }, new Thing { kind = "EmberCracks", weight = 3 } };   // (its stones about as many as before: its cool notes, the family; a crack in about 20 things)
            }
            // k20, as full as v15 (the hub, 11-05, the user: "对比一下其他颜色的版本和v15的素材数量，我现在感觉其他版本的场景不够丰富啊";
            // k19g grew 312 plants of 7 kinds against v15's 1534 of 38, its way's sides mostly bare floor and canyon wall): about
            // 1200 of 21 kinds, from the shared ones what belongs after a fire, its colours and light left as they are. Checks:
            // -kilnrich 1 (k19g, as it was), 0 (k18)
            if (Game.Arg("-kilnrich") != "0" && Game.Arg("-kilnrich") != "1")
            {
                // its plants' tints from its palette and its glows folded into its band, as its own colours are (ownBand): a glow
                // of the palette's gold turned its small mushrooms, its shelves and its leaves mustard whatever their own colour,
                // k19b-k19e (the amber nest's lesson, its k27e: it is the glow palette, not the plants); its accent glows none
                t.tintBand = new Vector2(16f, 22f);
                // (its glows into an ember band, 4-24°, narrower than its tints': a plant's glow is its palette glow made 1.9
                // times as vivid, ParticleLook, so one at 30-38°, inside the tints' band, burnt gold: k20's small mushrooms,
                // cup fungi and shelves, 1-4.6% of each view yellow against k19g's 0.02-0.23%)
                // (k20c: to 12 ± 3°, from 14 ± 10 in k20b: each plant turns its glow a further ±15° at random,
                // ParticleLook, and at 30-39° its small mushrooms, its fronds' spots and its dry mushrooms' spots glowed gold)
                Vector2 glowBand = new Vector2(8f, 3f);   // (k20g: 12 in k20c-k20f; a bright red-orange light turns yellow on the screen, so its glows a little redder)
                for (int i = 0; i < t.glow.Length; i++)
                {
                    Color.RGBToHSV(t.glow[i].linear, out float gh, out float gs, out float gv);
                    float d = Mathf.DeltaAngle(glowBand.x, gh * 360f);
                    if (Mathf.Abs(d) <= glowBand.y || gs < 0.08f) continue;
                    Color folded = Color.HSVToRGB(Mathf.Repeat((glowBand.x + Mathf.Sign(d) * glowBand.y) / 360f, 1f), gs, gv, true).gamma;
                    folded.a = t.glow[i].a;
                    t.glow[i] = folded;
                }
                t.glowAccent = 0f;
                // the world's plants that follow a fire: back, now that their glow is its own, its small mushrooms on the
                // charcoal, shelves on dead wood, curled leaves; and cup fungi, dry mushrooms up its banks, jelly and coral
                // fungi a few, red stinkhorns fewer, spore stalks and lantern pods, their heads its faint lights; and of the
                // finely made ones bracken (the first fern after a fire), stalked puffballs, a branching coral. All the blue
                // forest's, made teal: its plant hue (Biome kiln, 172) turns them red, then its band. (Not the moss forest's
                // liverworts, pixie cups and capsules: green turned 172 is violet, folded a crimson; scarlet caps turn cyan,
                // folded gold. Not again: pebble heaps (eggs, k6), seed heaps, crystals, relics, sponges, mossy boulders (eggs,
                // k19 self-check), fan trees)
                t.scatterPlants = new[] { "trunk_night", "root_arch", "dry_grass_tuft", "tiny_mushrooms", "bracket_shelf", "fallen_leaf", "cup_fungus", "dry_mushroom", "jelly_fungus", "coral_fungus", "spore_stalk", "anemone_fungus", "lantern_pods" };
                t.labPlants = new[] { "ember_cups", "fire_morel", "frond_a_feather", "puff_a_stalked", "coral_b_branching" };
                // (five of its own make each sparser, (5/3)^0.75 = 1.47 times their spacing, Game: its cups and morels kept
                // as many as in k19g; the branching coral few)
                t.sparserKinds = new[] { "trunk_night", "root_arch", "bracket_shelf", "tiny_mushrooms", "dry_grass_tuft", "fallen_leaf", "fire_morel", "ember_cups", "coral_fungus", "jelly_fungus", "anemone_fungus", "spore_stalk", "lantern_pods", "coral_b_branching" };
                t.sparserBy = new[] { 3.2f, 1.8f, 1f, 0.8f, 2f, 0.8f, 0.14f, 0.44f, 1.6f, 1.3f, 2f, 1.2f, 1.3f, 1.8f };
                t.kindGain["coral_fungus"] = 0.8f;
                t.kindGain["jelly_fungus"] = 0.8f;
                t.kindGain["spore_stalk"] = 0.8f;
                // (k20b: the stalked puffballs' heads a pale spoon, the branching corals lilac grey, the palest things in their
                // views: darker; the borrowed kinds' own colours a little muted, toward its rust; its standing trunks lighter
                // again, at the way in 8-10% near black in k20)
                t.kindGain["puff_a_stalked"] = 0.45f;   // (k20c, the palest kinds toward ash grey: spore stalks' bulbs a pale spoon, puffballs silver, corals cream and pinkish white, k20b)
                t.kindGain["coral_b_branching"] = 0.45f;
                t.kindGain["spore_stalk"] = 0.5f;
                t.kindGain["coral_fungus"] = 0.5f;
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "tiny_mushrooms")] = 1.6f;   // (245 in k20b, 158 at 1 in k20c-k20g: their lit caps and their bases' ember crumbs still amber by its way out, 0.7% of the view, k20g; fewer, so seldom by a camera)
                // (and more of what measured clean in their place: spore stalks, cup fungi, burnt grass)
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "spore_stalk")] = 0.9f;
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "dry_grass_tuft")] = 1.5f;
                t.sparserKinds = new System.Collections.Generic.List<string>(t.sparserKinds) { "cup_fungus" }.ToArray();
                t.sparserBy = new System.Collections.Generic.List<float>(t.sparserBy) { 0.75f }.ToArray();
                t.kindGain["trunk_night"] = 1.7f;   // (2 in k20b-k20g: the pale speckles low on its trunks amber)
                // k20i (the hub, 11-05, of k20h: its borrowed puffballs and corals grey-white spotted lumps, as the moss forest's
                // were, its own ember cups by the way at halfway, its best thing, gone from view, and the floor by the way bare
                // in all three views): no puffballs or corals, more of its own cups and morels (three of its own now, each as
                // dense as its rule: (3/3)^0.75 = 1), and its way lined twice as closely, charred twigs and dim ember cracks
                // (k20j: and none of the other borrowed kinds that came out pale or spotted either, k20i: the spore stalks' grey-pink
                // bulbs, the bracken's silver fronds with pink tips, its 168 glowing gold by its way out, the shelves' lilac
                // spots, the dry mushrooms' gold spots, a white fingered jelly; its own cups and morels the more, its leaves,
                // grass and cup fungi a little more. Twelve kinds, every one measured in its band)
                t.labPlants = new[] { "ember_cups", "fire_morel" };
                t.scatterPlants = System.Array.FindAll(t.scatterPlants, k => k != "coral_fungus" && k != "spore_stalk" && k != "jelly_fungus" && k != "bracket_shelf" && k != "dry_mushroom" && k != "anemone_fungus");   // (k20k: and no red stinkhorns, an orange star on the floor at halfway, a flower, k20j; the k19 self-check's prediction)
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "ember_cups")] = 0.4f;   // (0.44 × 1.47 in k20h, 115; 0.5 in k20i, 146)
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "fire_morel")] = 0.12f;   // (0.14 × 1.47, 40; 0.17 in k20i, 32)
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "dry_grass_tuft")] = 1.3f;
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "fallen_leaf")] = 0.7f;
                t.sparserBy[System.Array.IndexOf(t.sparserKinds, "cup_fungus")] = 0.6f;
                t.wayThing = "CharTwigs";   // (k20l: its ember cracks by the way, small and close, read as orange stars, k20i-k20k; they lie on its floor among its other things)
                t.wayEvery = 2.4f;
                foreach (var ks in new (string, float)[] { ("cup_fungus", 0.3f), ("coral_fungus", 0.5f), ("jelly_fungus", 0.5f), ("lantern_pods", 0.6f), ("frond_a_feather", 0.7f), ("puff_a_stalked", 0.5f), ("coral_b_branching", 0.5f), ("dry_mushroom", 0.6f), ("spore_stalk", 0.6f) })
                    t.kindSat[ks.Item1] = ks.Item2;
                // (k20d: and each borrowed kind's own colour at a hue of its own in its band, ember to rust, its saturation enough
                // to carry it: turned by its biome's 172°, their textures landed where they would, its small mushrooms, curled
                // leaves and finger corals gold or olive whatever their saturation, 0.4-2.3% of a view in k20c, its corals and
                // puffballs pinkish white and silver)
                t.kindHue = new System.Collections.Generic.Dictionary<string, float>
                {
                    { "tiny_mushrooms", 4f }, { "fallen_leaf", 18f }, { "coral_fungus", 10f }, { "cup_fungus", 8f }, { "dry_mushroom", 20f },
                    { "jelly_fungus", 12f }, { "bracket_shelf", 16f }, { "lantern_pods", 14f }, { "spore_stalk", 16f }, { "coral_b_branching", 12f },
                    { "puff_a_stalked", 16f }, { "frond_a_feather", 18f }, { "dry_grass_tuft", 22f }, { "anemone_fungus", 6f },
                };
                foreach (var ks in new (string, float)[] { ("tiny_mushrooms", 0.7f), ("fallen_leaf", 0.6f), ("cup_fungus", 0.8f), ("coral_fungus", 1.3f), ("coral_b_branching", 1.5f), ("puff_a_stalked", 1.4f), ("spore_stalk", 1.3f) })
                    t.kindSat[ks.Item1] = ks.Item2;
                // (k20e: and their own light faint, its faint points (the hub, 11-05): the small mushrooms' caps, lit whole, burnt
                // out to a pale gold-white at its way out, 2.4% of the view in k20d whatever their hue; the leaves' and shelves'
                // pale parts too)
                // (k20f: the small mushrooms' at 0.1 and their caps darker: at 0.25 amber gold, a bright red light turns yellow on
                // the screen, k20e, 1.6% of the way out's view)
                t.kindGlow = new System.Collections.Generic.Dictionary<string, float> { { "tiny_mushrooms", 0.05f }, { "dry_mushroom", 0.3f }, { "fallen_leaf", 0.3f }, { "bracket_shelf", 0.3f }, { "lantern_pods", 0.5f }, { "spore_stalk", 0.5f } };
                t.kindGain["tiny_mushrooms"] = 0.35f;
                // k21 (the hub, 11-05, of k20l, the user: 「为什么会掉，我需要画面的丰富度」: its kinds are not to drop). Its
                // borrowed kinds back, as in k20h, and coloured: each pulled into its ember red-brown (NestTheme.kindTint, which
                // colours the white and grey ones kindHue could not and evens their pale spots), darker as before (kindGain),
                // their spots and markings in a deep ember and dimmer (kindMark, bio: the dry mushrooms' gold spots, the
                // shelves' lilac ones, the bracken's pink tips, k20h-k20i). Its own cups by the way at halfway and its twigs
                // along its way kept. Checks: -kilnrich 2 (k20l)
                if (Game.Arg("-kilnrich") != "2")
                {
                    t.labPlants = new[] { "ember_cups", "fire_morel", "frond_a_feather", "puff_a_stalked", "coral_b_branching" };
                    t.scatterPlants = new[] { "trunk_night", "root_arch", "dry_grass_tuft", "tiny_mushrooms", "bracket_shelf", "fallen_leaf", "cup_fungus", "dry_mushroom", "jelly_fungus", "coral_fungus", "spore_stalk", "anemone_fungus", "lantern_pods" };
                    // (five lab kinds make each sparser by (5/3)^0.75 = 1.47, Game: its cups and morels as many as in k20l)
                    t.sparserBy[System.Array.IndexOf(t.sparserKinds, "ember_cups")] = 0.4f / 1.47f;
                    t.sparserBy[System.Array.IndexOf(t.sparserKinds, "fire_morel")] = 0.12f / 1.47f;
                    t.kindTint ??= new System.Collections.Generic.Dictionary<string, (Color to, float by)>();
                    foreach (var kt in new (string kind, Color to, float by)[]
                    {
                        ("puff_a_stalked", new Color(0.50f, 0.20f, 0.11f), 0.85f),      // (a pale spoon, silver, k20b-k20h)
                        ("coral_b_branching", new Color(0.55f, 0.17f, 0.10f), 0.85f),   // (lilac grey)
                        ("coral_fungus", new Color(0.52f, 0.19f, 0.10f), 0.8f),         // (cream, pinkish white)
                        ("spore_stalk", new Color(0.48f, 0.19f, 0.11f), 0.8f),          // (grey-pink bulbs)
                        ("frond_a_feather", new Color(0.46f, 0.20f, 0.11f), 0.75f),     // (silver fronds)
                        ("bracket_shelf", new Color(0.44f, 0.18f, 0.11f), 0.7f),
                        ("dry_mushroom", new Color(0.46f, 0.19f, 0.11f), 0.7f),
                        ("jelly_fungus", new Color(0.52f, 0.14f, 0.09f), 0.85f),        // (white fingers)
                        ("anemone_fungus", new Color(0.50f, 0.13f, 0.08f), 0.6f),       // (red stinkhorns, red already: deeper)
                    })
                        t.kindTint[kt.kind] = (kt.to, kt.by);
                    Color deepEmber = new Color(1f, 0.15f, 0.04f);   // (linear: a deep ember; a light this red still reads orange, not gold)
                    foreach (string k in new[] { "dry_mushroom", "bracket_shelf", "frond_a_feather", "coral_b_branching", "coral_fungus", "jelly_fungus", "puff_a_stalked" })
                        t.kindMark[k] = deepEmber;
                    t.bio ??= new System.Collections.Generic.Dictionary<string, Vector4>();
                    t.bio["dry_mushroom"] = new Vector4(1, 0.12f, 0.34f, 0.35f);   // (its spots, 0.8 in ParticleLook's table: gold, k20h)
                    t.bio["bracket_shelf"] = new Vector4(1, 0.08f, 0.3f, 0.35f);
                    t.bio["frond_a_feather"] = new Vector4(5, 0.03f, 0, 0.5f);      // (its tips)
                    t.kindGlow["frond_a_feather"] = 0.35f;   // (its 168 glowing gold by its way out, k20i)
                    t.kindGlow["coral_b_branching"] = 0.5f;
                    t.kindGlow["coral_fungus"] = 0.5f;
                    // (k21b: and its cup fungi, cream goblets speckled white close up, k21, as the others; its own cups' beaded
                    // rims a deeper ember, at halfway and its way out rings of gold, 0.40% and 0.15% of the views, k21)
                    t.kindTint["cup_fungus"] = (new Color(0.50f, 0.18f, 0.10f), 0.7f);
                    t.kindMark["ember_cups"] = new Color(1f, 0.2f, 0.06f);
                    // (k21d: its cups' beaded rims still rings of gold at halfway and its way out, k21b, 0.41% and 0.36%: their glow
                    // half, their pale beads a little toward its red; its bracken's tips, glowing, an orange cluster by the way at
                    // halfway, k21b: their light less)
                    t.bio["ember_cups"] = new Vector4(4, 0.02f, 0, 0.5f);
                    t.kindTint["ember_cups"] = (new Color(0.55f, 0.15f, 0.08f), 0.3f);
                    t.spots ??= new System.Collections.Generic.Dictionary<string, Vector4[]>();
                    t.spots["frond_a_feather"] = new[] { new Vector4(2, 0.78f, 0f, 0.12f) };   // (0.4 in ParticleLook's table)
                    t.bio["frond_a_feather"] = new Vector4(5, 0.03f, 0, 0.25f);
                    t.kindGlow["frond_a_feather"] = 0.2f;
                    // k21b (Tripo, 11-05, on the user's own yes in the kiln's conversation, 「如果需要tripo建模，我允许操作」): its
                    // own three (02_Concepts/Kiln_Models_v1). Heaps of charcoal and ash on the floor beside the way and fire moss,
                    // as lab plants (Game.LabPlants: first, so they find room by the way); its galleried stump beside the way
                    // at its three views (LabNest). Seven lab kinds make each sparser by (7/3)^0.75 = 1.89, against 1.47 with
                    // five: its others as many as in k21. Checks: -kilntripo 0 (k21)
                    if (Game.Arg("-kilntripo") != "0")
                    {
                        t.labPlants = new[] { "ember_cups", "fire_morel", "frond_a_feather", "puff_a_stalked", "coral_b_branching", "ash_debris", "fire_moss" };
                        float more = Mathf.Pow(7f / 5f, 0.75f);
                        var sk = new System.Collections.Generic.List<string>(t.sparserKinds);
                        var sb = new System.Collections.Generic.List<float>(t.sparserBy);
                        foreach (string k in new[] { "ember_cups", "fire_morel", "frond_a_feather", "puff_a_stalked", "coral_b_branching" })
                        {
                            int i = sk.IndexOf(k);
                            if (i < 0) { sk.Add(k); sb.Add(1f / more); }
                            else sb[i] /= more;
                        }
                        sk.Add("ash_debris"); sb.Add(0.15f);   // (0.36 in k21c: 13 heaps, none in its three views)
                        sk.Add("fire_moss"); sb.Add(0.45f);
                        t.sparserKinds = sk.ToArray();
                        t.sparserBy = sb.ToArray();
                        // (its heaps' ash a warm dark grey, not pale: the hub, no grey-white blotches; embers lit where it is red)
                        // (its model's charcoal a mid grey-brown and its ash patch pale grey, 03_Models/Plants/ash_debris_lods_preview.png:
                        // charcoal dark, its ash a warm dark grey, its pale ash evened toward it)
                        t.kindTint["ash_debris"] = (new Color(0.36f, 0.20f, 0.15f), 0.6f);
                        t.kindGain["ash_debris"] = 0.6f;
                        t.bio["ash_debris"] = Vector4.zero;
                        // (its moss toned down, its own red a little muted and darker; its capsules' tips a faint ember)
                        t.kindSat["fire_moss"] = 0.75f;
                        t.kindGain["fire_moss"] = 0.5f;   // (0.7 in k21b: a pink-white lump on the floor by its way out)
                        t.bio["fire_moss"] = new Vector4(5, 0.04f, 0, 0.5f);
                        t.kindMark["fire_moss"] = deepEmber;
                        t.kindTint["fire_moss"] = (new Color(0.50f, 0.14f, 0.09f), 0.7f);   // (its model's leafy rosettes grey, its foot pink: toward its red)
                        // (its stump: its pale galleries charred a little, no lighter than its floor's highlights, the hub; its
                        // embers lit in its cracks, as its log's)
                        t.glowParts = new System.Collections.Generic.List<GlowPart>(t.glowParts)
                        {
                            new GlowPart { plant = "gallery_stump", from = 0f, to = 1.05f, lumMin = 1.0f, amount = 0f, red = 0.8f, hot = 0.6f, burnt = 0.75f },   // (its model's split top and galleries a light orange tan, the brightest of it: charred most of the way)
                            new GlowPart { plant = "ash_debris", from = 0f, to = 1.05f, lumMin = 9f, amount = 0f, red = 0.65f, hot = 0.5f },
                        }.ToArray();
                        t.kindRigidTint ??= new System.Collections.Generic.Dictionary<string, float>();
                        t.kindRigidTint["gallery_stump"] = 0.3f;
                    }
                    // k22 (the user, 11-13, via the hub: 「环境丰富度、环境亮度、素材交互亮度、本身发光都参考蓝色版本」 and
                    // 「颜色不要混乱」; the hub's 11-13 calibration against the blue forest: lamps 48 against 232, kinds 23 against
                    // 38, its loud pixels the exit's arc, its cups' red insides and its borrowed kinds): brighter and its family
                    // wider (KilnRecipe); less loud (its gate, its cups, its borrowed kinds' colours muted and spread from wine to
                    // rust, none past 20°, where gold begins); more lights of its own (its spore stalks' heads glass lanterns
                    // with an ember inside, as the blue forest's are; more puffballs, an ember in each heart); and six more of
                    // the shared library's kinds (five croziers, the first fronds after a fire, and lantern puffballs).
                    // Checks: -kilnk22 0 (k21e)
                    if (Game.Arg("-kilnk22") != "0")
                    {
                        t.gateGain = 0.04f;   // (0.15: the exit's arc the loudest thing in its views, k21d; 0.08 in k22, still over 0.10 chroma: dimmer is calmer)
                        // (its lit cliffs' own red the rest of its loud pixels, k22: its terrain a little calmer near, more far off)
                        t.groundSatByDistance = new Vector4(0.65f, 0.45f, 5f, 15f);   // (0.8 / 0.55 in k22b-k22c)
                        t.glassKinds = new[] { "spore_stalk" };
                        var lab = new System.Collections.Generic.List<string>(t.labPlants);
                        int labBefore = lab.Count;
                        string[] curls = { "curl_a_crozier", "curl_b_double", "curl_c_hook", "curl_d_cluster", "curl_e_corkscrew", "puff_b_lantern" };
                        lab.AddRange(curls);
                        float denser = Mathf.Pow((float)lab.Count / labBefore, 0.75f);   // (each lab kind sparser by (n/3)^0.75, Game: its others as many as before)
                        var sk2 = new System.Collections.Generic.List<string>(t.sparserKinds);
                        var sb2 = new System.Collections.Generic.List<float>(t.sparserBy);
                        foreach (string k in t.labPlants)
                        {
                            int i = sk2.IndexOf(k);
                            if (i < 0) { sk2.Add(k); sb2.Add(1f / denser); }
                            else sb2[i] /= denser;
                        }
                        foreach (string k in curls) { sk2.Add(k); sb2.Add(k == "puff_b_lantern" ? 0.8f : 0.9f); }   // (1.2 and 1.5 in k22: one to six of each, curl_a_crozier none)
                        sb2[sk2.IndexOf("puff_a_stalked")] *= 0.8f;   // (its puffballs a little denser: the embers in their hearts its lamps)
                        t.labPlants = lab.ToArray();
                        t.sparserKinds = sk2.ToArray();
                        t.sparserBy = sb2.ToArray();
                        foreach (var kt in new (string kind, Color to, float by)[]
                        {
                            ("coral_b_branching", new Color(0.42f, 0.15f, 0.17f), 0.85f),   // (wine)
                            ("jelly_fungus", new Color(0.40f, 0.14f, 0.16f), 0.85f),
                            ("curl_d_cluster", new Color(0.42f, 0.16f, 0.16f), 0.8f),
                            ("puff_b_lantern", new Color(0.44f, 0.17f, 0.15f), 0.85f),
                            ("anemone_fungus", new Color(0.44f, 0.15f, 0.13f), 0.6f),       // (red-brown)
                            ("curl_b_double", new Color(0.44f, 0.18f, 0.16f), 0.8f),
                            ("puff_a_stalked", new Color(0.44f, 0.20f, 0.15f), 0.85f),
                            ("spore_stalk", new Color(0.44f, 0.22f, 0.16f), 0.8f),
                            ("curl_e_corkscrew", new Color(0.45f, 0.22f, 0.16f), 0.8f),
                            ("curl_a_crozier", new Color(0.46f, 0.24f, 0.17f), 0.8f),      // (rust)
                            ("cup_fungus", new Color(0.42f, 0.24f, 0.18f), 0.7f),
                            ("coral_fungus", new Color(0.46f, 0.25f, 0.17f), 0.8f),
                            ("curl_c_hook", new Color(0.46f, 0.27f, 0.18f), 0.8f),
                            ("bracket_shelf", new Color(0.44f, 0.27f, 0.19f), 0.7f),        // (toward umber)
                            ("frond_a_feather", new Color(0.46f, 0.28f, 0.19f), 0.75f),
                            ("dry_mushroom", new Color(0.47f, 0.29f, 0.20f), 0.7f),
                        })
                            t.kindTint[kt.kind] = (kt.to, kt.by);
                        foreach (string k in curls) t.kindMark[k] = deepEmber;
                        // (its croziers a speckled grey-brown in k22, their own light pale: more of its colour, darker, their light less)
                        foreach (string k in curls) { t.kindTint[k] = (t.kindTint[k].to, 0.92f); t.kindGain[k] = 0.8f; t.kindGlow[k] = 0.5f; }
                        t.kindGlow["spore_stalk"] = 0.3f;   // (its glass lanterns' heads a bright orange at its way in, k22)
                        // (the hub, 00:20: its loud pixels toward 2-2.5%, the gate's arc, its lit cliffs and its cups' rims first; its
                        // highlights up a little without more colour: its cups' beaded rims glow less, its puffballs' hearts a little more)
                        t.bio["ember_cups"] = new Vector4(4, 0.02f, 0, 0.35f);   // (0.5 since k21d, 1 before)
                        t.heartLampGain = 0.9f;   // (1.3 in k22b: two great white starbursts by its way out)
                        t.archColour = new Color(0.46f, 0.31f, 0.26f, 1f);   // (its threadHalo, an ember, the arch the loudest thing in its views whatever gateGain, k21d-k22b)
                        t.kindTint["puff_a_stalked"] = (new Color(0.44f, 0.24f, 0.20f), 0.85f);   // (its balls a loud red-orange close up, k22b)
                        t.kindGain["puff_a_stalked"] = 0.4f;
                        // (an antenna's touch: its touchables were its relics and its cups and morels, small or lit only in their parts
                        // (part 0.12), the touch 0.10-0.13 of its scene, flareWhite or not, k22-k22b; the blue forest's lights a
                        // big plant whole. Its big borrowed kinds touchable too: a glow part of nothing (amount and red 0) makes a
                        // kind touchable, SolidThings.GlowingPlants, and changes nothing of its look)
                        string[] touchBig = { "puff_a_stalked", "frond_a_feather", "spore_stalk", "coral_b_branching", "coral_fungus", "curl_a_crozier", "curl_b_double", "curl_c_hook", "curl_d_cluster", "curl_e_corkscrew", "puff_b_lantern" };
                        var gp = new System.Collections.Generic.List<GlowPart>(t.glowParts);
                        foreach (string k in touchBig) gp.Add(new GlowPart { plant = k, from = 0f, to = 1.05f, lumMin = 9f, amount = 0f, red = 0f });
                        t.glowParts = gp.ToArray();
                        var tp = new System.Collections.Generic.List<string>(t.touchParts);
                        tp.AddRange(touchBig);
                        t.touchParts = tp.ToArray();
                        t.kindSat["ember_cups"] = 0.75f;   // (their red insides, with the gate, most of its loud pixels, k21d)
                        t.kindSat["fire_moss"] = 0.6f;
                        // (and an antenna's touch lights it as strongly against its scene as the blue forest's: the hub's touch check,
                        // 11-13, the light a touch adds 0.12 of the kiln's scene against the blue forest's 0.19, its brightest touched
                        // points 0.76 against 0.89; -kilntouch tries another without a build)
                        t.touchGain = Game.Arg("-kilntouch") is string kTouchArg && float.TryParse(kTouchArg, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float kTouch) ? kTouch : 1.8f;
                        t.flareWhite = Game.Arg("-kilnflare") is string kFlareArg && float.TryParse(kFlareArg, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float kFlare) ? kFlare : 1.5f;   // (k22b: touchGain alone stopped at 0.13 of its scene, 1.8 and 2.4 alike)
                    }
                }
            }
            return t;
        }
        static readonly NestTheme RedBefore = RedBasic();
        static NestTheme RedBasic() => new NestTheme
        {
            id = "red", hue = 0, segmentZh = "红", segmentEn = "Red", nameZh = "古蚁圣殿", nameEn = "The Ancient Temple",
            body = new[]
            {
                new Color(0.84f, 0.48f, 0.40f), new Color(0.74f, 0.40f, 0.34f), new Color(0.62f, 0.36f, 0.31f), new Color(0.88f, 0.74f, 0.68f),
                new Color(0.54f, 0.34f, 0.31f), new Color(0.80f, 0.44f, 0.34f), new Color(0.66f, 0.56f, 0.50f), new Color(0.86f, 0.60f, 0.48f),
            },
            glow = new[]
            {
                new Color(1.00f, 0.40f, 0.26f), new Color(1.00f, 0.46f, 0.32f), new Color(1.00f, 0.32f, 0.22f), new Color(1.00f, 0.50f, 0.38f),
                new Color(0.94f, 0.58f, 0.44f), new Color(1.00f, 0.62f, 0.44f), new Color(1.00f, 0.50f, 0.30f), new Color(0.98f, 0.48f, 0.34f),
            },
            scan = new Color(0.96f, 0.86f, 0.80f),
            ground = new Color(0.76f, 0.42f, 0.36f), floor = new Color(0.78f, 0.42f, 0.35f), bank = new Color(0.74f, 0.44f, 0.38f),
            plateau = new Color(0.60f, 0.40f, 0.36f), edge = new Color(0.92f, 0.76f, 0.66f),
            fog = new Color(0.16f, 0.07f, 0.06f), skyTop = new Color(0.03f, 0.012f, 0.012f), skyHorizon = new Color(0.13f, 0.055f, 0.048f),
            motes = new Color(1.8f, 1.05f, 0.9f),
            threadCore = new Color(1.0f, 0.90f, 0.84f), threadHalo = new Color(1.0f, 0.40f, 0.28f), beacon = new Color(0.98f, 0.44f, 0.34f),
            grainGlow = new Color(0.98f, 0.36f, 0.22f), lampCore = new Color(1.0f, 0.90f, 0.80f), ring = new Color(1.0f, 0.48f, 0.34f),
            trail = new Color(0.98f, 0.52f, 0.42f),
            moon = new Color(0.96f, 0.76f, 0.70f), fill = new Color(0.30f, 0.16f, 0.14f), rim = new Color(0.09f, 0.06f, 0.05f),
            glint = new Color(0.68f, 0.52f, 0.46f), dew = new Color(0.82f, 0.64f, 0.56f), vineDark = new Color(0.22f, 0.11f, 0.09f),
            vineLeaf = new Color(0.42f, 0.34f, 0.24f),
            microLife = new[]
            {
                new Color(0.84f, 0.72f, 0.64f), new Color(0.82f, 0.78f, 0.72f), new Color(0.60f, 0.46f, 0.38f), new Color(0.62f, 0.46f, 0.52f),
                new Color(0.80f, 0.56f, 0.38f), new Color(0.52f, 0.38f, 0.34f), new Color(0.56f, 0.50f, 0.36f), new Color(0.78f, 0.46f, 0.42f),
            },
            antBody = new Color(0.06f, 0.03f, 0.025f), antTint = new Color(0.92f, 0.40f, 0.24f, 0.85f), exposureLift = 0.42f, temperature = -4,
            bloomTint = new Color(1f, 0.84f, 0.82f),
            antRim = new Color(1.0f, 0.62f, 0.50f), antPale = new Color(0.96f, 0.80f, 0.72f),
            glowDeep = new Color(0.98f, 0.30f, 0.14f),
            glassKinds = new string[0], headGlowKinds = new string[0], headGlowFrom = new float[0],
            // (2026-10-27, redesigned: the user's pick of three directions, 02_Concepts/Kiln_Redesign_v1, "C 火后古木") a
            // forest floor long after an old fire: ash, burnt earth and charcoal (its own ground set, v13). Beside the way
            // the burnt log the ancestors carved into their temple, ring by ring (objects: LabNest's "ember" plan; a
            // landmark, not the goal: no heart); round it the life that follows a fire, bonfire cups on the ash and fire
            // morels (Tripo); charred twigs with embers deep in their cracks and charcoal balls (NestThingsThemed). None of
            // the amber nest's plants (its succulents, dry grass and seeds were the kiln's before), no amber
            // (no root arches: keeping their own colours they stood as an orange sponge by the temple, k2; no pebble heaps:
            // big pale boulders, the brightest things on its floor, k5)
            scatterPlants = new string[0],
            labPlants = new[] { "ember_cups", "fire_morel" },
            glowParts = new[]
            {
                // the log lights only where it glows (buildingsGlowInParts): by how red its texture is (red), the embers
                // deep in its cracks; the pale wood of its carved galleries just a little (from 0.35, k2: its open end a
                // white disc); its charcoal not (by lightness, its silver sheen would have lit too: lumMin out of reach)
                // (amount from 0.85: k1's embers blew out to thin white lines, in the relics' pale amber glow; in its own
                // ember red since k5, 0.8: at 0.65 its embers were gone, k3 plant review)
                // (red from 0.42: its cracks are thin, and from the way, where few of its points are drawn, they were lost:
                // their red-brown edges glow a little too, k5)
                // (k7: at red 0.32 half its texture glowed, its red-brown charcoal and its tan wood too, in the relics' white:
                // milky, k6. Now its bright red cracks alone, 0.62, at hot, kept as it thins, ParticleLook.EmberOrder; its
                // carved wood, pale and warm, a soft light of its own, lumMin and amount)
                // (its carved wood's light less, 0.2: at 0.35 its rings out-shone its embers and read gold, k7; none since k11:
                // weathered silver grey, lit by its own red, its rings read a salmon pink, k10)
                // (its embers back to k8's light, 0.72: since exposure 1.0, k12, its end face's rings and embers one red)
                // (k14: its end face's rings full of embers, one red target: only its reddest cracks, dimmer, red 0.7, hot 0.6)
                // (k17: its tan wood, the end face's rings, charred a dark warm grey-brown from lumMin 1.3, its embers kept in
                // the cracks: in its own tan, folded to the world's red, a glowing copper spiral, half its face vivid, k16)
                new GlowPart { plant = "ember_log", from = 0f, to = 1.05f, lumMin = 1.3f, amount = 0f, red = 0.7f, hot = 0.6f, burnt = 0.85f },
                // and its stump temple: the embers in its long cracks, and the pale wood of its split side's galleries warm
                // from within, as the concept has them (red from 0.42, 0.36: in k3 and k4 its galleries stayed dark)
                // (its split side's less, 0.25: at 0.45 gold-orange streaks, an even orange-brown, k7; none since k11: its
                // weathered grey lit red read coral, k10)
                // (its embers' light 0.65 since k17: at 0.95 its main column's wide red patches glowed a coral pink, not its
                // cracks' deep red, k15-k16 content reviews)
                new GlowPart { plant = "char_stump_temple", from = 0f, to = 1.05f, lumMin = 2.4f, amount = 0f, red = 0.62f, hot = 0.65f, grey = 0.7f },   // (grey: its split side's pale wood weathered toward a cool silver grey; in its own tan it read gold, the amber nest's, k7-k8; not the log's, whose silver rings under its red read pink, k10-k15)
            },
            // its markings: the cups' beaded rims, the palest of their texture (as their growing ends, 5, the crumbs of their
            // ash were tips too, 1341 of them: dots all over the cups, k1 plant review); the morels' caps softly from their
            // tips down (8: at 5 and 0.06 they stayed three dark cones; at 0.12 the whole cap lit, k3). The cups' share smaller
            // than k3's 0.035, which marked the pale grains on their outsides too. The morels' stronger (at 0.9 their tips a
            // soft grey-pink, like dust, k6 plant review; at 1.3, in that grey-pink, frost over its tip and ridges, k7: 1.0, in
            // a warm near white, KilnTuned; nearer the very tips, 0.035: at 0.05 the two small caps lit whole, k7b)
            // (k8: its tips now its caps' tops, Tools/plants/growth_map.py TIPS_BY_HEIGHT: their ridges' bumps had been tips
            // too, white dots all over; brighter, 1.5, a soft light: at 1.0 a matte white top, k7 plant review)
            // (k11: a smaller light, 0.03 and 1.3: at 0.045 and 1.5 a whole white cap on each, k10 content review)
            bio = new System.Collections.Generic.Dictionary<string, Vector4> { { "ember_cups", new Vector4(4, 0.02f, 0, 1f) }, { "fire_morel", new Vector4(8, 0.03f, 0, 1.3f) } },
            // (the charcoal balls left out: three rounds, k1-k5, and still read as stone eggs and glass bubbles, k3 content
            // review: "下一轮还读不出，就拿掉"; NestThingsThemed.CharBalls kept)
            // (and small slate stones scattered singly in the ash, its cool accent, k7c: without them its family closed to 8°)
            // (the stones: 14 in k7d, hardly seen in its main views; 25 in k8, a dozen on one slope, blue confetti. k11: and cold
            // ash drifts, its cool notes spread over several small things, the user's choice to keep its family at 18°)
            // (its cold-ash drifts, AshDrift, k11-k12, left out: blue, then warm grey, they read as snow, then as pale plates,
            // never as ash, k12 content review)
            things = new[] { new Thing { kind = "CharTwigs", weight = 30 }, new Thing { kind = "AshStones", weight = 24 } },   // (k14: 18 in k13, its cool faces too few to count)
            // the burnt wood a little darker, so its embers and its carved galleries' warm light show against it (k5: the
            // temple's split side a white speckled column)
            kindGain = new System.Collections.Generic.Dictionary<string, float> { { "char_stump_temple", 0.7f }, { "ember_log", 0.65f } },   // (the log 0.85 to k12: its rings as light as its embers)
            // (its temple is the landmark where the way forks: no junction tree there; the biome's, an amber-nest clay
            // spire, stood beside the temple as an orange sponge, k3)
            ownShare = 0.3f, dampScale = 0f, objects = "ember", heart = null, noJunctionTree = true,
            noKinds = KilnNoKinds, touchParts = new[] { "ember_cups", "fire_morel" },
            vineGlow = 0.72f, rigidGain = 1f, rigidTint = 0.12f,   // (the log's charcoal kept dark grey: tinted toward body0 it turned clay)
            // (the plants' own colours kept within 16 ± 20°: a wider band let some fall to pink, which stood out as blots)
            wayThing = "CharTwigs", wayEvery = 4.5f, ownBand = new Vector2(16, 20), buildingsGlowInParts = true,
        };
    }
}
