// Unity CLI eval_file. Run in Edit Mode, then inspect and save the scene.
// Generates all 12 sculpted roadside compositions using Roadside/RoadsideWood.mat
const int seed = 51182;

var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (sc.path != "Assets/Prototypes/TdPrototype/TdPrototype.unity" || UnityEditor.EditorApplication.isPlaying)
    return "Open TdPrototype in Edit Mode";
var level = UnityEngine.GameObject.Find("Level").transform;
string dir = "Assets/Prototypes/TdPrototype/";
string folder = dir + "Roadside";
if (!UnityEditor.AssetDatabase.IsValidFolder(folder))
    UnityEditor.AssetDatabase.CreateFolder(dir.TrimEnd('/'), "Roadside");
if (!level.Find("Forest")) return "Missing Level/Forest";

// Ensure RoadsideWood.shader & RoadsideWood.mat are ready (never alters RiverArt/bank.mat)
UnityEditor.AssetDatabase.ImportAsset(folder + "/RoadsideWood.shader", UnityEditor.ImportAssetOptions.ForceSynchronousImport);
var woodShader = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Shader>(folder + "/RoadsideWood.shader");
var barkTex = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(dir + "HandmadeOak/oak-bark.png");
var detailTex = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(dir + "RiverArt/Ripples.asset");
var terrainTex = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(dir + "Generated/ground-baked.png");
if (!woodShader || UnityEditor.ShaderUtil.ShaderHasError(woodShader) || !barkTex || !detailTex || !terrainTex)
    return "Check Roadside/RoadsideWood.shader, HandmadeOak/oak-bark.png, RiverArt/Ripples.asset, Generated/ground-baked.png";

string woodMatPath = folder + "/RoadsideWood.mat";
var woodMat = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(woodMatPath);
if (!woodMat) { woodMat = new UnityEngine.Material(woodShader); UnityEditor.AssetDatabase.CreateAsset(woodMat, woodMatPath); }
else { woodMat.shader = woodShader; }
woodMat.SetTexture("_BarkMap", barkTex);
woodMat.SetTexture("_DetailMap", detailTex);
woodMat.SetTexture("_Terrain", terrainTex);
woodMat.SetFloat("_BarkContrast", 1.15f);
UnityEditor.EditorUtility.SetDirty(woodMat);
UnityEditor.AssetDatabase.SaveAssetIfDirty(woodMat);

var type = typeof(TdPrototypeBuilder);
var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
var road = (UnityEngine.Vector2[])type.GetMethod("GroundRoad", flags).Invoke(null, null);
var river = (UnityEngine.Vector2[])type.GetField("River", flags).GetValue(null);
var distance = (System.Func<UnityEngine.Vector2, UnityEngine.Vector2[], float>)type.GetMethod("DistToPolyline", flags).CreateDelegate(typeof(System.Func<UnityEngine.Vector2, UnityEngine.Vector2[], float>));
var room = (System.Func<UnityEngine.Vector2, bool>)type.GetMethod("HasRoomForCover", flags).CreateDelegate(typeof(System.Func<UnityEngine.Vector2, bool>));
var ground = (System.Func<UnityEngine.Vector2, UnityEngine.Vector3>)type.GetMethod("W", flags).CreateDelegate(typeof(System.Func<UnityEngine.Vector2, UnityEngine.Vector3>));
var up = UnityEngine.Vector3.up;

float Clear(UnityEngine.Vector2 p) {
    float closest = 9f;
    if (!room(p) || distance(p, river) < 7.04f || distance(p, road) < 3.19f) return 0f;
    foreach (UnityEngine.Transform obj in level.Find("Forest")) {
        var pos = obj.position;
        closest = UnityEngine.Mathf.Min(closest, UnityEngine.Vector2.Distance(new UnityEngine.Vector2(pos.x, pos.z), p));
    }
    foreach (UnityEngine.Transform obj in level) {
        if (obj.name.StartsWith("env-neutral-fence") || obj.name == "Tower" || obj.name == "Headquarters" || obj.name.StartsWith("env-neutral-plot") || obj.name == "res-gold-mine") {
            var pos = obj.position;
            float r = obj.name == "Tower" ? 2f : obj.name.StartsWith("env-neutral-fence") ? 0.5f : 1.7f;
            closest = UnityEngine.Mathf.Min(closest, UnityEngine.Vector2.Distance(new UnityEngine.Vector2(pos.x, pos.z), p) - r);
        }
    }
    return closest;
}

var spots = new[] {
    new UnityEngine.Vector2(29.9f, 20.1f), new UnityEngine.Vector2(22.7f, 24.9f),
    new UnityEngine.Vector2(17.7f, 17f),   new UnityEngine.Vector2(13.4f, 25.4f),
    new UnityEngine.Vector2(3.7f, 21f),    new UnityEngine.Vector2(1.3f, 15.2f),
    new UnityEngine.Vector2(7.2f, 8.1f),   new UnityEngine.Vector2(-1.6f, 7f),
    new UnityEngine.Vector2(3.8f, 2.1f),   new UnityEngine.Vector2(-11.9f, -9.2f),
    new UnityEngine.Vector2(-8.7f, -16f),  new UnityEngine.Vector2(-16.9f, -12.4f)
};
var names = new[] {
    "Quartz", "Cask", "FernStone", "Lupines", "FallenTrunk", "Cairn",
    "Cartwheel", "OldStump", "Waypost", "Toadstools", "ColdHearth", "Firewood"
};
for (int i = 0; i < spots.Length; i++) {
    if (Clear(spots[i]) < 1.28f) return "Occupied " + names[i];
    for (int j = 0; j < i; j++)
        if (UnityEngine.Vector2.Distance(spots[i], spots[j]) < 2.2f) return "Spacing " + names[i];
}

var root = level.Find("Roadside Details");
if (!root) { root = new UnityEngine.GameObject("Roadside Details").transform; root.SetParent(level, false); }

UnityEngine.Color C(int rgb) => new UnityEngine.Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f).linear;
UnityEngine.Vector3 D(float a) => new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a), 0f, UnityEngine.Mathf.Sin(a));
float Hash(float x, float y) { float h = UnityEngine.Mathf.Sin(x * 127.1f + y * 311.7f) * 43758.5453f; return h - UnityEngine.Mathf.Floor(h); }
float Noise2(float x, float y) {
    float ix = UnityEngine.Mathf.Floor(x), iy = UnityEngine.Mathf.Floor(y);
    float fx = x - ix, fy = y - iy;
    fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
    return UnityEngine.Mathf.Lerp(UnityEngine.Mathf.Lerp(Hash(ix, iy), Hash(ix + 1, iy), fx), UnityEngine.Mathf.Lerp(Hash(ix, iy + 1), Hash(ix + 1, iy + 1), fx), fy);
}
float Fbm(float x, float y) => 0.55f * Noise2(x, y) + 0.30f * Noise2(x * 2.13f + 4.1f, y * 2.13f - 1.7f) + 0.15f * Noise2(x * 4.3f - 2.2f, y * 4.3f + 3.5f);

int total = 0;
for (int item = 0; item < spots.Length; item++) {
    var v = new System.Collections.Generic.List<UnityEngine.Vector3>();
    var n = new System.Collections.Generic.List<UnityEngine.Vector3>();
    var uv = new System.Collections.Generic.List<UnityEngine.Vector2>();
    var uv2 = new System.Collections.Generic.List<UnityEngine.Vector2>();
    var colors = new System.Collections.Generic.List<UnityEngine.Color>();
    var t = new System.Collections.Generic.List<int>();

    int AddV(UnityEngine.Vector3 p, UnityEngine.Vector3 normal, UnityEngine.Vector2 uvc, float matId, float ao, UnityEngine.Color col) {
        int idx = v.Count; v.Add(p); n.Add(normal); uv.Add(uvc); uv2.Add(new UnityEngine.Vector2(matId, ao)); colors.Add(col); return idx;
    }
    void Tri(int a, int b, int c) { t.Add(a); t.Add(b); t.Add(c); }
    void AddQuad(int a, int b, int c, int d) { Tri(a, b, c); Tri(a, c, d); }
    void SmoothNormals(int vStart, int tStart) {
        for (int i = vStart; i < v.Count; i++) n[i] = UnityEngine.Vector3.zero;
        for (int i = tStart; i < t.Count; i += 3) {
            int a = t[i], b = t[i + 1], c = t[i + 2];
            var fn = UnityEngine.Vector3.Cross(v[b] - v[a], v[c] - v[a]);
            if (a >= vStart) n[a] += fn; if (b >= vStart) n[b] += fn; if (c >= vStart) n[c] += fn;
        }
        for (int i = vStart; i < v.Count; i++) { var nn = n[i]; n[i] = nn.sqrMagnitude > 1e-8f ? nn.normalized : up; }
    }
    void WeldSeams(int vStart, int rings, int segs) {
        int stride = segs + 1;
        for (int r = 0; r < rings; r++) {
            int a = vStart + r * stride, b = a + segs;
            var avg = (n[a] + n[b]).normalized; n[a] = avg; n[b] = avg;
        }
    }

    // Organic sculpted rock (smooth/faceted sphere deformation, natural moss blending, no moss balls!)
    void AddRock(UnityEngine.Vector3 center, UnityEngine.Vector3 scale, float sd, UnityEngine.Color baseCol, bool mossy, float flatBottom = 0.35f, float matId = 4f, int stacks = 7, int slices = 12) {
        int v0 = v.Count, t0 = t.Count;
        var mossCol = C(0x6c8e2c);
        for (int j = 0; j <= stacks; j++) {
            float vf = (float)j / stacks, phi = vf * UnityEngine.Mathf.PI, sp = UnityEngine.Mathf.Sin(phi), cp = UnityEngine.Mathf.Cos(phi);
            for (int i = 0; i <= slices; i++) {
                float uf = (float)i / slices, th = uf * 6.283185f;
                var sdir = new UnityEngine.Vector3(sp * UnityEngine.Mathf.Cos(th), cp, sp * UnityEngine.Mathf.Sin(th));
                float n1 = Fbm(sdir.x * 2.1f + sd, sdir.z * 2.1f + sdir.y * 1.9f + sd * 0.7f);
                float disp = 0.78f + 0.42f * n1;
                var p = new UnityEngine.Vector3(sdir.x * scale.x * disp, sdir.y * scale.y * disp, sdir.z * scale.z * disp);
                if (p.y < -scale.y * flatBottom) p.y = -scale.y * flatBottom + (p.y + scale.y * flatBottom) * 0.25f;
                float ao = UnityEngine.Mathf.Clamp01(0.54f + 0.46f * (sdir.y * 0.5f + 0.5f));
                var c = baseCol * (0.82f + 0.32f * n1);
                if (mossy && sdir.y > 0.22f) {
                    float m = UnityEngine.Mathf.Clamp01((sdir.y - 0.22f) * 2.0f) * UnityEngine.Mathf.Clamp01((n1 - 0.32f) * 2.7f);
                    c = UnityEngine.Color.Lerp(c, mossCol * (0.85f + 0.32f * n1), m);
                }
                AddV(center + p, sdir, new UnityEngine.Vector2(uf, vf), matId, ao, c);
            }
        }
        int stride = slices + 1;
        for (int j = 0; j < stacks; j++)
            for (int i = 0; i < slices; i++) { int a = v0 + j * stride + i, b = a + stride; AddQuad(a, a + 1, b + 1, b); }
        SmoothNormals(v0, t0); WeldSeams(v0, stacks + 1, slices);
        // Keep top/bottom sphere pole normals smooth so large boulders never show apex pinching
        for (int i = 0; i <= slices; i++) {
            n[v0 + i] = up;
            n[v0 + stacks * stride + i] = -up;
        }
    }

    // Graceful arched fern frond
    void AddFernFrond(UnityEngine.Vector3 rt, UnityEngine.Vector3 dirXZ, float len, float archH, float maxW, UnityEngine.Color baseCol, UnityEngine.Color tipCol) {
        var d = new UnityEngine.Vector3(dirXZ.x, 0f, dirXZ.z).normalized;
        var side = UnityEngine.Vector3.Cross(up, d).normalized;
        int segs = 5, v0 = v.Count, t0 = t.Count;
        for (int s = 0; s <= segs; s++) {
            float tf = (float)s / segs;
            float y = archH * (UnityEngine.Mathf.Sin(tf * UnityEngine.Mathf.PI * 0.85f) + 0.15f * tf);
            float w = s == segs ? 0.003f : maxW * UnityEngine.Mathf.Sin(UnityEngine.Mathf.Pow(tf, 0.65f) * UnityEngine.Mathf.PI);
            var center = rt + d * (len * tf) + up * y;
            var cMid = UnityEngine.Color.Lerp(baseCol, tipCol, tf);
            float ao = UnityEngine.Mathf.Lerp(0.55f, 1f, tf);
            AddV(center - side * w - up * (w * 0.16f), up - side * 0.35f, new UnityEngine.Vector2(0f, tf), 4f, ao, cMid * 0.82f);
            AddV(center + up * (w * 0.12f), up, new UnityEngine.Vector2(0.5f, tf), 4f, ao, cMid * 1.12f);
            AddV(center + side * w - up * (w * 0.16f), up + side * 0.35f, new UnityEngine.Vector2(1f, tf), 4f, ao, cMid * 0.82f);
        }
        for (int s = 0; s < segs; s++) { int r0 = v0 + s * 3, r1 = r0 + 3; AddQuad(r0, r1, r1 + 1, r0 + 1); AddQuad(r0 + 1, r1 + 1, r1 + 2, r0 + 2); }
        SmoothNormals(v0, t0);
    }
    void AddFernCluster(UnityEngine.Vector3 pos, float scale, float sd, int count = 9) {
        var darkLeaf = C(0x2e5e2e); var brightLeaf = C(0x6c9c38);
        for (int i = 0; i < count; i++) {
            float ang = sd + i * (6.283185f / count) + (Hash(sd, i) - 0.5f) * 0.35f;
            float l = (0.36f + 0.24f * Hash(i, sd + 3f)) * scale;
            float h = (0.18f + 0.18f * Hash(sd + 7f, i)) * scale;
            float w = (0.068f + 0.025f * Hash(i, sd + 11f)) * scale;
            AddFernFrond(pos + D(ang) * (0.03f * scale), D(ang), l, h, w,
                UnityEngine.Color.Lerp(darkLeaf, C(0x3f702c), Hash(i, sd + 19f)),
                UnityEngine.Color.Lerp(brightLeaf, C(0x88b442), Hash(sd + 23f, i)));
        }
    }

    // Smooth organic mushroom with curved stem, smooth dome cap (zero apex pinch), gills & spots
    void AddMushroom(UnityEngine.Vector3 basePos, float height, float capR, UnityEngine.Vector3 leanXZ, UnityEngine.Color capCol, bool spots, float sd, float domeRound = 0.51f) {
        var stemCol = C(0xead2a8); var gillCol = C(0xd6b078);
        int sRings = 6, sSegs = 10, v0 = v.Count, t0 = t.Count;
        var lean = new UnityEngine.Vector3(leanXZ.x, 0f, leanXZ.z);
        UnityEngine.Vector3 StemPt(float tf) => basePos + up * (height * tf) + lean * (tf * tf * height * 0.55f);
        for (int r = 0; r <= sRings; r++) {
            float tf = (float)r / sRings; var c = StemPt(tf);
            var tan = (StemPt(UnityEngine.Mathf.Min(1f, tf + 0.05f)) - StemPt(UnityEngine.Mathf.Max(0f, tf - 0.05f))).normalized;
            var rx = UnityEngine.Vector3.Cross(tan, UnityEngine.Vector3.right).normalized;
            if (rx.sqrMagnitude < 0.01f) rx = UnityEngine.Vector3.forward;
            var rz = UnityEngine.Vector3.Cross(tan, rx).normalized;
            float rad = capR * UnityEngine.Mathf.Lerp(0.32f, 0.18f, UnityEngine.Mathf.Sin(tf * UnityEngine.Mathf.PI * 0.8f));
            if (tf < 0.2f) rad *= 1.15f - tf * 0.75f;
            float ao = UnityEngine.Mathf.Lerp(0.52f, 0.92f, tf) * (tf > 0.85f ? 0.7f : 1f);
            for (int i = 0; i <= sSegs; i++) {
                float uf = (float)i / sSegs, a = uf * 6.283185f;
                var rd = rx * UnityEngine.Mathf.Cos(a) + rz * UnityEngine.Mathf.Sin(a);
                AddV(c + rd * rad, rd, new UnityEngine.Vector2(uf, tf), 4f, ao, stemCol * (0.9f + 0.15f * tf));
            }
        }
        for (int r = 0; r < sRings; r++) for (int i = 0; i < sSegs; i++) { int a = v0 + r * (sSegs + 1) + i, b = a + (sSegs + 1); AddQuad(a, b, b + 1, a + 1); }
        SmoothNormals(v0, t0); WeldSeams(v0, sRings + 1, sSegs);

        var capCenter = StemPt(0.95f); var capUp = (StemPt(1f) - StemPt(0.75f)).normalized;
        var cx = UnityEngine.Vector3.Cross(capUp, UnityEngine.Vector3.right).normalized;
        var cz = UnityEngine.Vector3.Cross(capUp, cx).normalized;
        int cSegs = 16;
        float[] pr = { 0.16f, 0.65f, 0.96f, 1.00f, 0.88f, 0.62f, 0.28f, 0.005f };
        float hs = domeRound / 0.51f;
        float[] ph = { -0.05f, -0.06f, -0.02f, 0.06f * hs, 0.22f * hs, 0.38f * hs, 0.48f * hs, 0.51f * hs };
        int cv0 = v.Count, ct0 = t.Count;
        for (int r = 0; r < pr.Length; r++) {
            bool gill = r <= 1;
            for (int i = 0; i <= cSegs; i++) {
                float uf = (float)i / cSegs, a = uf * 6.283185f;
                float wob = 1f + 0.06f * UnityEngine.Mathf.Sin(a * 3f + sd) + 0.03f * UnityEngine.Mathf.Cos(a * 5f - sd);
                var rd = cx * UnityEngine.Mathf.Cos(a) + cz * UnityEngine.Mathf.Sin(a);
                var p = capCenter + rd * (capR * pr[r] * wob) + capUp * (capR * ph[r] * (gill ? 1f : wob));
                var col = gill ? gillCol * 0.82f : UnityEngine.Color.Lerp(capCol * 0.85f, capCol * 1.18f, (float)r / (pr.Length - 1));
                float ao = gill ? 0.55f : UnityEngine.Mathf.Lerp(0.82f, 1f, (float)r / (pr.Length - 1));
                AddV(p, capUp, new UnityEngine.Vector2(uf, (float)r / (pr.Length - 1)), 4f, ao, col);
            }
        }
        for (int r = 0; r < pr.Length - 1; r++) for (int i = 0; i < cSegs; i++) { int a = cv0 + r * (cSegs + 1) + i, b = a + (cSegs + 1); AddQuad(a, a + 1, b + 1, b); }
        SmoothNormals(cv0, ct0); WeldSeams(cv0, pr.Length, cSegs);
        int apexStart = cv0 + (pr.Length - 1) * (cSegs + 1);
        for (int i = 0; i <= cSegs; i++) n[apexStart + i] = capUp;

        if (spots) {
            var spotCol = C(0xf8ecc6);
            for (int k = 0; k < 7; k++) {
                float a = sd + k * 2.39996f, rf = 0.24f + 0.56f * UnityEngine.Mathf.Sqrt((k + 0.5f) / 7f);
                float hf = domeRound * (1f - rf * rf * 0.78f);
                var rd = cx * UnityEngine.Mathf.Cos(a) + cz * UnityEngine.Mathf.Sin(a);
                float sr = capR * (0.075f + 0.035f * Hash(k, sd));
                AddRock(capCenter + rd * (capR * rf) + capUp * (capR * hf), new UnityEngine.Vector3(sr, sr * 0.45f, sr), sd + k * 5.3f, spotCol, false, 0.5f, 4f, 4, 7);
            }
        }
    }

    // Shelf / bracket fungus on bark
    void AddShelfFungus(UnityEngine.Vector3 pos, UnityEngine.Vector3 outDir, float radius, float sd) {
        var d = new UnityEngine.Vector3(outDir.x, 0f, outDir.z).normalized; var side = UnityEngine.Vector3.Cross(up, d).normalized;
        int segs = 10, v0 = v.Count, t0 = t.Count;
        var topIn = C(0x8e4b22); var topOut = C(0xe6c88c); var underCol = C(0xc8ae82);
        int cTop = AddV(pos - d * 0.03f + up * (radius * 0.16f), up, new UnityEngine.Vector2(0.5f, 0.5f), 4f, 0.78f, topIn);
        int cBot = AddV(pos - d * 0.03f - up * (radius * 0.08f), -up, new UnityEngine.Vector2(0.5f, 0.5f), 4f, 0.52f, underCol);
        int[] midR = new int[segs + 1]; int[] edgeR = new int[segs + 1];
        for (int i = 0; i <= segs; i++) {
            float tf = (float)i / segs, ang = (tf - 0.5f) * UnityEngine.Mathf.PI * 1.15f;
            var fdir = d * UnityEngine.Mathf.Cos(ang) + side * UnityEngine.Mathf.Sin(ang);
            float wob = 0.85f + 0.25f * UnityEngine.Mathf.Sin(tf * 9.5f + sd), r = radius * wob * (0.65f + 0.35f * UnityEngine.Mathf.Cos(ang)), wy = 0.015f * UnityEngine.Mathf.Sin(tf * 12f + sd);
            midR[i] = AddV(pos + fdir * (r * 0.58f) + up * (radius * 0.12f + wy), up, new UnityEngine.Vector2(tf, 0.5f), 4f, 0.90f, UnityEngine.Color.Lerp(topIn, topOut, 0.45f));
            edgeR[i] = AddV(pos + fdir * r + up * wy, fdir, new UnityEngine.Vector2(tf, 1f), 4f, 0.96f, topOut);
        }
        for (int i = 0; i < segs; i++) { Tri(cTop, midR[i + 1], midR[i]); AddQuad(midR[i], midR[i + 1], edgeR[i + 1], edgeR[i]); Tri(cBot, edgeR[i], edgeR[i + 1]); }
        SmoothNormals(v0, t0);
    }

    // Curved tapered bark branch / log / charred wood with optional cut rings on ends
    void AddBarkBranch(UnityEngine.Vector3[] pts, float[] radii, int segs, float uvScaleV, UnityEngine.Color tint, bool closeEnd, bool raggedTip, float sd, bool closeStart = false, float matId = 0f, bool charTip = false) {
        int v0 = v.Count, t0 = t.Count; float accLen = 0f; var prevSide = UnityEngine.Vector3.zero;
        for (int k = 0; k < pts.Length; k++) {
            if (k > 0) accLen += UnityEngine.Vector3.Distance(pts[k], pts[k - 1]);
            float tNorm = (float)k / (pts.Length - 1);
            var tan = k == 0 ? (pts[1] - pts[0]).normalized : k == pts.Length - 1 ? (pts[k] - pts[k - 1]).normalized : (pts[k + 1] - pts[k - 1]).normalized;
            UnityEngine.Vector3 sx;
            if (k == 0) { var refV = UnityEngine.Mathf.Abs(tan.y) > 0.9f ? UnityEngine.Vector3.right : up; sx = UnityEngine.Vector3.Cross(tan, refV).normalized; }
            else { sx = (prevSide - tan * UnityEngine.Vector3.Dot(prevSide, tan)).normalized; if (sx.sqrMagnitude < 0.01f) sx = UnityEngine.Vector3.Cross(tan, up).normalized; }
            prevSide = sx; var sy = UnityEngine.Vector3.Cross(tan, sx).normalized;
            for (int i = 0; i <= segs; i++) {
                float uf = (float)i / segs, a = uf * 6.283185f;
                float ridge = 1f + 0.07f * UnityEngine.Mathf.Sin(a * 5f + sd + accLen * 2.5f) + 0.04f * UnityEngine.Mathf.Cos(a * 9f - sd);
                var rd = sx * UnityEngine.Mathf.Cos(a) + sy * UnityEngine.Mathf.Sin(a);
                float endPush = (raggedTip && k == pts.Length - 1) ? (0.04f + 0.08f * Hash(i, sd + 5f)) : 0f;
                var p = pts[k] + rd * (radii[k] * ridge) + tan * endPush;
                float ao = UnityEngine.Mathf.Clamp01(0.55f + 0.45f * UnityEngine.Mathf.Clamp01((p.y + 0.05f) * 2.5f));
                var c = tint * (0.88f + 0.22f * ridge);
                if (charTip) c = UnityEngine.Color.Lerp(c, C(0x201918), UnityEngine.Mathf.SmoothStep(0.35f, 0.92f, tNorm));
                AddV(p, rd, new UnityEngine.Vector2(uf * 2f, accLen * uvScaleV), matId, ao, c);
            }
        }
        int stride = segs + 1;
        for (int k = 0; k < pts.Length - 1; k++) for (int i = 0; i < segs; i++) { int a = v0 + k * stride + i, b = a + stride; AddQuad(a, b, b + 1, a + 1); }
        SmoothNormals(v0, t0); WeldSeams(v0, pts.Length, segs);
        if (closeEnd) {
            var endPt = pts[pts.Length - 1]; var endTan = (pts[pts.Length - 1] - pts[pts.Length - 2]).normalized;
            int cv0 = v.Count; var woodEnd = charTip ? C(0x241c1b) : C(0xdab682);
            int cIdx = AddV(endPt + endTan * (raggedTip ? 0.02f : 0.005f), endTan, UnityEngine.Vector2.zero, charTip ? 4f : 1f, 0.85f, woodEnd);
            int lastRing = v0 + (pts.Length - 1) * stride;
            for (int i = 0; i <= segs; i++) { float a = ((float)i / segs) * 6.283185f; AddV(v[lastRing + i], endTan, new UnityEngine.Vector2(UnityEngine.Mathf.Cos(a), UnityEngine.Mathf.Sin(a)), charTip ? 4f : 1f, 0.9f, woodEnd); }
            for (int i = 0; i < segs; i++) Tri(cIdx, cv0 + 1 + i, cv0 + 2 + i);
        }
        if (closeStart) {
            var stPt = pts[0]; var stTan = -(pts[1] - pts[0]).normalized;
            int cv0 = v.Count; var woodEnd = C(0xdab682);
            int cIdx = AddV(stPt + stTan * 0.005f, stTan, UnityEngine.Vector2.zero, 1f, 0.85f, woodEnd);
            for (int i = 0; i <= segs; i++) { float a = ((float)i / segs) * 6.283185f; AddV(v[v0 + i], stTan, new UnityEngine.Vector2(UnityEngine.Mathf.Cos(a), UnityEngine.Mathf.Sin(a)), 1f, 0.9f, woodEnd); }
            for (int i = 0; i < segs; i++) Tri(cIdx, cv0 + 2 + i, cv0 + 1 + i);
        }
    }

    // Faceted glowing crystal prism with crisp flat normals (matId = 5)
    void AddCrystal(UnityEngine.Vector3 basePos, UnityEngine.Vector3 axisDir, float len, float rad, float tipLen, UnityEngine.Color colBase, UnityEngine.Color colTip, float phase) {
        var ax = axisDir.normalized;
        var rx = UnityEngine.Vector3.Cross(ax, UnityEngine.Mathf.Abs(ax.y) > 0.92f ? UnityEngine.Vector3.right : up).normalized;
        var ry = UnityEngine.Vector3.Cross(ax, rx).normalized;
        int sides = 6;
        var bPts = new UnityEngine.Vector3[sides];
        var mPts = new UnityEngine.Vector3[sides];
        float rMid = rad * 0.84f;
        for (int i = 0; i < sides; i++) {
            float a = phase + i * 6.283185f / sides;
            float asym = 0.88f + 0.24f * Hash(i, phase * 10f);
            var rd = rx * UnityEngine.Mathf.Cos(a) + ry * UnityEngine.Mathf.Sin(a);
            bPts[i] = basePos + rd * (rad * asym);
            mPts[i] = basePos + ax * len + rd * (rMid * asym);
        }
        var tipPt = basePos + ax * (len + tipLen) + rx * (rad * 0.08f * UnityEngine.Mathf.Sin(phase));
        for (int i = 0; i < sides; i++) {
            int j = (i + 1) % sides;
            // Side facet (flat normal)
            var fn = UnityEngine.Vector3.Cross(bPts[j] - bPts[i], mPts[i] - bPts[i]).normalized;
            var colM = UnityEngine.Color.Lerp(colBase, colTip, 0.72f);
            int i0 = AddV(bPts[i], fn, new UnityEngine.Vector2(0, 0), 5f, 0.78f, colBase);
            int i1 = AddV(bPts[j], fn, new UnityEngine.Vector2(1, 0), 5f, 0.78f, colBase);
            int i2 = AddV(mPts[j], fn, new UnityEngine.Vector2(1, 1), 5f, 0.96f, colM);
            int i3 = AddV(mPts[i], fn, new UnityEngine.Vector2(0, 1), 5f, 0.96f, colM);
            AddQuad(i0, i1, i2, i3);
            // Tip facet (flat normal)
            var tfn = UnityEngine.Vector3.Cross(mPts[j] - mPts[i], tipPt - mPts[i]).normalized;
            int t0 = AddV(mPts[i], tfn, new UnityEngine.Vector2(0, 0), 5f, 0.96f, colM);
            int t1 = AddV(mPts[j], tfn, new UnityEngine.Vector2(1, 0), 5f, 0.96f, colM);
            int t2 = AddV(tipPt, tfn, new UnityEngine.Vector2(0.5f, 1), 5f, 1.0f, colTip);
            Tri(t0, t1, t2);
        }
    }

    // Beveled wooden arrow signboard plank (flat thin board with pointed tip & wood grain along length)
    void AddArrowBoard(UnityEngine.Vector3 pivot, UnityEngine.Vector3 dirLen, UnityEngine.Vector3 dirThick, float backL, float fwdL, float pointL, float halfH, float halfT, UnityEngine.Color woodCol, float matId = 2f) {
        var dl = dirLen.normalized;
        var dt = dirThick.normalized;
        var du = UnityEngine.Vector3.Cross(dt, dl).normalized;
        if (du.y < 0f) du = -du;
        // 5-point arrow outline in (dl, du) plane
        var pts2 = new[] {
            new UnityEngine.Vector2(-backL, -halfH),
            new UnityEngine.Vector2(fwdL, -halfH * 1.04f),
            new UnityEngine.Vector2(fwdL + pointL, 0f),
            new UnityEngine.Vector2(fwdL, halfH * 1.04f),
            new UnityEngine.Vector2(-backL, halfH)
        };
        int cnt = pts2.Length;
        // Front & back faces (slightly inset for bevel), plus bevel ring
        UnityEngine.Vector3 To3(UnityEngine.Vector2 q, float zOff) => pivot + dl * q.x + du * q.y + dt * zOff;
        // Front face (+dt)
        int fc = AddV(To3(new UnityEngine.Vector2(0.1f, 0f), halfT), dt, new UnityEngine.Vector2(0.5f, 0.5f), matId, 0.96f, woodCol);
        int[] fRing = new int[cnt];
        int[] bRing = new int[cnt];
        for (int i = 0; i < cnt; i++) {
            float uCoord = (pts2[i].y + halfH) / (2f * halfH);
            float vCoord = (pts2[i].x + backL) / (backL + fwdL + pointL) * 1.4f;
            fRing[i] = AddV(To3(pts2[i], halfT), dt, new UnityEngine.Vector2(uCoord, vCoord), matId, 0.94f, woodCol * (i == 2 ? 1.06f : 0.98f));
            bRing[i] = AddV(To3(pts2[i], -halfT), -dt, new UnityEngine.Vector2(uCoord, vCoord), matId, 0.84f, woodCol * 0.90f);
        }
        int bc = AddV(To3(new UnityEngine.Vector2(0.1f, 0f), -halfT), -dt, new UnityEngine.Vector2(0.5f, 0.5f), matId, 0.82f, woodCol * 0.90f);
        for (int i = 0; i < cnt; i++) {
            int j = (i + 1) % cnt;
            Tri(fc, fRing[i], fRing[j]);
            Tri(bc, bRing[j], bRing[i]);
            // Edge rim quad with crisp outward normal
            var p0 = To3(pts2[i], halfT); var p1 = To3(pts2[j], halfT);
            var p2 = To3(pts2[j], -halfT); var p3 = To3(pts2[i], -halfT);
            var en = UnityEngine.Vector3.Cross(p1 - p0, p3 - p0).normalized;
            int e0 = AddV(p0, en, new UnityEngine.Vector2(0f, 0f), matId, 0.85f, woodCol * 0.80f);
            int e1 = AddV(p1, en, new UnityEngine.Vector2(0f, 1f), matId, 0.85f, woodCol * 0.80f);
            int e2 = AddV(p2, en, new UnityEngine.Vector2(0.3f, 1f), matId, 0.80f, woodCol * 0.76f);
            int e3 = AddV(p3, en, new UnityEngine.Vector2(0.3f, 0f), matId, 0.80f, woodCol * 0.76f);
            AddQuad(e0, e1, e2, e3);
        }
    }

    // Simple box bar (for iron straps, carved symbols, staves)
    void AddBox(UnityEngine.Vector3 center, UnityEngine.Vector3 axX, UnityEngine.Vector3 axY, UnityEngine.Vector3 axZ, float hx, float hy, float hz, UnityEngine.Color col, float matId) {
        var x = axX.normalized * hx; var y = axY.normalized * hy; var z = axZ.normalized * hz;
        UnityEngine.Vector3[] fNorm = { x.normalized, -x.normalized, y.normalized, -y.normalized, z.normalized, -z.normalized };
        UnityEngine.Vector3[,] fc = {
            { center+x-y-z, center+x-y+z, center+x+y+z, center+x+y-z },
            { center-x-y+z, center-x-y-z, center-x+y-z, center-x+y+z },
            { center-x+y-z, center+x+y-z, center+x+y+z, center-x+y+z },
            { center-x-y+z, center+x-y+z, center+x-y-z, center-x-y-z },
            { center-x-y+z, center-x+y+z, center+x+y+z, center+x-y+z },
            { center+x-y-z, center+x+y-z, center-x+y-z, center-x-y-z }
        };
        for (int f = 0; f < 6; f++) {
            var fn = fNorm[f];
            int i0 = AddV(fc[f, 0], fn, new UnityEngine.Vector2(0, 0), matId, 0.90f, col);
            int i1 = AddV(fc[f, 1], fn, new UnityEngine.Vector2(1, 0), matId, 0.90f, col);
            int i2 = AddV(fc[f, 2], fn, new UnityEngine.Vector2(1, 1), matId, 0.92f, col);
            int i3 = AddV(fc[f, 3], fn, new UnityEngine.Vector2(0, 1), matId, 0.92f, col);
            AddQuad(i0, i1, i2, i3);
        }
    }

    var o = UnityEngine.Vector3.zero;
    var fwd = D(item == 11 ? 1.38f : 0.81f);
    var right = D(item == 11 ? -0.19f : -0.76f);

    if (item == 0) {
        // 0. QUARTZ (Faceted glowing crystal cluster erupting from dark mineral ore boulder)
        var oreCol = C(0x525260);
        AddRock(o + up * 0.14f, new UnityEngine.Vector3(0.56f, 0.34f, 0.50f), 1.4f, oreCol, false, 0.42f, 4f, 8, 14);
        AddRock(right * 0.34f - fwd * 0.24f + up * 0.07f, new UnityEngine.Vector3(0.24f, 0.15f, 0.22f), 4.7f, oreCol * 1.12f, true, 0.4f);
        AddRock(-right * 0.42f + fwd * 0.16f + up * 0.06f, new UnityEngine.Vector3(0.20f, 0.13f, 0.18f), 9.1f, oreCol * 0.95f, false, 0.4f);

        var cDeep = C(0x286f86); var cBright = C(0x9be9ea); var cMint = C(0x6dd5c9);
        // Main tall central crystal + 8 surrounding angled spires of varied sizes
        AddCrystal(up * 0.18f, new UnityEngine.Vector3(0.06f, 1f, -0.04f), 0.56f, 0.155f, 0.24f, cDeep, cBright, 0.2f);
        AddCrystal(right * 0.14f + fwd * 0.10f + up * 0.16f, new UnityEngine.Vector3(0.32f, 0.92f, 0.24f), 0.44f, 0.125f, 0.20f, cDeep, cMint, 1.1f);
        AddCrystal(-right * 0.16f + fwd * 0.08f + up * 0.16f, new UnityEngine.Vector3(-0.36f, 0.88f, 0.18f), 0.40f, 0.12f, 0.18f, cDeep, cBright, 2.3f);
        AddCrystal(-fwd * 0.18f + right * 0.05f + up * 0.15f, new UnityEngine.Vector3(0.14f, 0.84f, -0.46f), 0.36f, 0.115f, 0.17f, cDeep, cBright, 3.4f);
        AddCrystal(fwd * 0.20f - right * 0.06f + up * 0.15f, new UnityEngine.Vector3(-0.18f, 0.82f, 0.48f), 0.32f, 0.105f, 0.16f, cDeep, cMint, 4.5f);
        AddCrystal(-right * 0.24f - fwd * 0.14f + up * 0.12f, new UnityEngine.Vector3(-0.55f, 0.72f, -0.35f), 0.26f, 0.088f, 0.13f, cDeep, cBright, 5.2f);
        AddCrystal(right * 0.26f - fwd * 0.10f + up * 0.12f, new UnityEngine.Vector3(0.58f, 0.68f, -0.28f), 0.24f, 0.082f, 0.12f, cDeep, cMint, 0.8f);
        AddCrystal(-fwd * 0.26f - right * 0.14f + up * 0.08f, new UnityEngine.Vector3(-0.28f, 0.65f, -0.62f), 0.18f, 0.065f, 0.10f, cDeep, cBright, 1.9f);
        AddCrystal(right * 0.18f + fwd * 0.22f + up * 0.08f, new UnityEngine.Vector3(0.42f, 0.62f, 0.56f), 0.16f, 0.06f, 0.09f, cDeep, cMint, 2.8f);
        AddFernCluster(-fwd * 0.44f - right * 0.22f, 0.70f, 3.2f, 7);
    } else if (item == 1) {
        // 1. CASK (Staved Oak Barrel w/ recessed planked lid, bung plug, 3 riveted forged iron hoops)
        var staveBase = C(0x9a5b32); var lidWood = C(0xc28a52); var ironCol = C(0x4a525c); var ironDark = C(0x2d333b);
        int bSegs = 28, bRings = 10;
        float BarrelR(float hNorm) => 0.335f + 0.078f * UnityEngine.Mathf.Sin(hNorm * UnityEngine.Mathf.PI);
        float H = 0.90f;

        // Outer barrel staves with subtle 12-stave seams & recessed inner lip
        int bv0 = v.Count, bt0 = t.Count;
        for (int r = 0; r <= bRings; r++) {
            float hn = (float)r / bRings;
            float y = UnityEngine.Mathf.Lerp(-0.02f, H, hn);
            float baseR = BarrelR(hn);
            for (int i = 0; i <= bSegs; i++) {
                float uf = (float)i / bSegs, a = uf * 6.283185f;
                // 14 staves around barrel: slight seam indentation & per-stave tint variation
                float stavePhase = uf * 14f;
                int staveId = (int)UnityEngine.Mathf.Floor(stavePhase) % 14;
                float seam = UnityEngine.Mathf.Abs(UnityEngine.Mathf.Sin(stavePhase * UnityEngine.Mathf.PI));
                float rMod = baseR - 0.004f * (1f - UnityEngine.Mathf.Clamp01(seam * 4f));
                float shadeS = (0.86f + 0.26f * Hash(staveId, 17f)) * UnityEngine.Mathf.Lerp(0.68f, 1.0f, UnityEngine.Mathf.Clamp01(seam * 5f));
                var rd = D(a);
                float ao = UnityEngine.Mathf.Clamp01(0.55f + 0.45f * UnityEngine.Mathf.Clamp01(hn * 2.5f));
                AddV(rd * rMod + up * y, rd, new UnityEngine.Vector2(uf * 3.5f, hn * 1.4f), 2f, ao, staveBase * shadeS);
            }
        }
        int bStride = bSegs + 1;
        for (int r = 0; r < bRings; r++) for (int i = 0; i < bSegs; i++) { int a = bv0 + r * bStride + i, b = a + bStride; AddQuad(a, a + 1, b + 1, b); }
        SmoothNormals(bv0, bt0); WeldSeams(bv0, bRings + 1, bSegs);

        // Top chime rim & recessed inner lip down to lid at y = H - 0.055
        float topR = BarrelR(1f), inR = topR - 0.032f, lidY = H - 0.052f;
        int rimV0 = v.Count, rimT0 = t.Count;
        float[] rr = { topR, inR, inR };
        float[] ry = { H, H, lidY };
        for (int r = 0; r < 3; r++) {
            for (int i = 0; i <= bSegs; i++) {
                float uf = (float)i / bSegs, a = uf * 6.283185f;
                AddV(D(a) * rr[r] + up * ry[r], r == 2 ? -D(a) : up, new UnityEngine.Vector2(uf * 3f, r * 0.25f), 2f, r == 2 ? 0.62f : 0.90f, staveBase * (r == 2 ? 0.72f : 0.92f));
            }
        }
        for (int r = 0; r < 2; r++) for (int i = 0; i < bSegs; i++) { int a = rimV0 + r * bStride + i, b = a + bStride; AddQuad(a, a + 1, b + 1, b); }
        SmoothNormals(rimV0, rimT0); WeldSeams(rimV0, 3, bSegs);

        // Recessed planked barrel lid (4 beveled planks + round wooden bung plug)
        int lidV0 = v.Count;
        int lidCenter = AddV(up * lidY, up, new UnityEngine.Vector2(0.5f, 0.5f), 2f, 0.85f, lidWood);
        for (int i = 0; i <= bSegs; i++) {
            float uf = (float)i / bSegs, a = uf * 6.283185f;
            var p = D(a) * (inR + 0.004f) + up * lidY;
            AddV(p, up, new UnityEngine.Vector2(0.5f + 0.5f * UnityEngine.Mathf.Cos(a), 0.5f + 0.5f * UnityEngine.Mathf.Sin(a)), 2f, 0.72f, lidWood * 0.92f);
        }
        for (int i = 0; i < bSegs; i++) Tri(lidCenter, lidV0 + 2 + i, lidV0 + 1 + i);
        // 3 dark recessed plank seam grooves + raised beveled board strips
        for (int pl = -1; pl <= 1; pl++) {
            float offset = pl * 0.145f;
            float chord = UnityEngine.Mathf.Sqrt(UnityEngine.Mathf.Max(0.01f, inR * inR - offset * offset)) - 0.01f;
            AddBox(up * (lidY + 0.004f) + right * offset, right, up, fwd, 0.006f, 0.005f, chord, C(0x3a2418), 2f);
        }
        // Wooden bung plug on lid
        AddRock(up * (lidY + 0.012f) + right * 0.07f + fwd * 0.09f, new UnityEngine.Vector3(0.036f, 0.018f, 0.036f), 5.5f, C(0x7c4824), false, 0.4f, 2f, 5, 10);

        // 3 Forged iron barrel hoops with beveled edges + rivets
        foreach (float hy in new[] { 0.13f, 0.68f, 0.845f }) {
            float hNorm = hy / H;
            float hr = BarrelR(hNorm) + 0.004f;
            float hh = 0.030f;
            int hv0 = v.Count, ht0 = t.Count;
            float[] prH = { hr - 0.004f, hr + 0.009f, hr + 0.009f, hr - 0.004f };
            float[] pyH = { hy - hh, hy - hh * 0.85f, hy + hh * 0.85f, hy + hh };
            for (int r = 0; r < 4; r++) {
                for (int i = 0; i <= bSegs; i++) {
                    float uf = (float)i / bSegs, a = uf * 6.283185f;
                    AddV(D(a) * prH[r] + up * pyH[r], D(a), new UnityEngine.Vector2(uf * 4f, r * 0.3f), 3f, 0.90f, ironCol);
                }
            }
            for (int r = 0; r < 3; r++) for (int i = 0; i < bSegs; i++) { int a = hv0 + r * bStride + i, b = a + bStride; AddQuad(a, a + 1, b + 1, b); }
            SmoothNormals(hv0, ht0); WeldSeams(hv0, 4, bSegs);
            for (int rv = 0; rv < 6; rv++) {
                float ra = rv * (6.283185f / 6f) + hy * 2f;
                AddRock(D(ra) * (hr + 0.010f) + up * hy, new UnityEngine.Vector3(0.012f, 0.012f, 0.012f), 20f + rv, ironDark, false, 0.5f, 3f, 4, 6);
            }
        }
        // Natural stones & fern around barrel base
        AddRock(-right * 0.44f - fwd * 0.18f + up * 0.07f, new UnityEngine.Vector3(0.16f, 0.11f, 0.14f), 11.2f, C(0x847e74), true);
        AddRock(right * 0.42f - fwd * 0.16f + up * 0.05f, new UnityEngine.Vector3(0.13f, 0.09f, 0.12f), 19.7f, C(0x8e867a), false);
        AddFernCluster(-fwd * 0.42f + right * 0.12f, 0.78f, 4.1f, 8);
    } else if (item == 2) {
        // 2. FERNSTONE (Layered mossy woodland boulder cluster w/ lush arched ferns & tiny mushrooms)
        var stCol = C(0x827d75);
        AddRock(o + up * 0.26f, new UnityEngine.Vector3(0.62f, 0.46f, 0.54f), 2.3f, stCol, true, 0.42f, 4f, 9, 16);
        AddRock(right * 0.40f - fwd * 0.18f + up * 0.14f, new UnityEngine.Vector3(0.32f, 0.24f, 0.28f), 6.8f, stCol * 0.92f, true, 0.4f, 4f, 7, 12);
        AddRock(-right * 0.44f + fwd * 0.16f + up * 0.10f, new UnityEngine.Vector3(0.26f, 0.18f, 0.24f), 13.5f, stCol * 1.06f, false, 0.4f, 4f, 7, 12);
        AddRock(-fwd * 0.44f - right * 0.12f + up * 0.06f, new UnityEngine.Vector3(0.16f, 0.11f, 0.14f), 21.1f, stCol * 0.96f, true);
        AddFernCluster(-fwd * 0.48f + right * 0.10f, 1.15f, 1.1f, 11);
        AddFernCluster(right * 0.54f + fwd * 0.18f, 0.90f, 3.7f, 9);
        AddFernCluster(-right * 0.48f - fwd * 0.18f, 0.75f, 6.2f, 8);
        AddMushroom(-fwd * 0.36f + right * 0.34f, 0.16f, 0.075f, right * 0.3f, C(0xe29236), false, 8.4f);
        AddMushroom(-fwd * 0.44f + right * 0.26f, 0.11f, 0.052f, -fwd * 0.3f, C(0xd97d2a), false, 9.7f);
    } else if (item == 3) {
        // 3. LUPINES (Lush cluster of graceful tapered flower spikes w/ spiraled florets & basal leaves)
        var stemCol = C(0x4b7c2b);
        var palA = C(0x7c5cd6); var palB = C(0xb46fd4); var palTip = C(0xf0c6ff);
        int spikes = 10;
        for (int s = 0; s < spikes; s++) {
            float ang = s * 2.39996f + 0.4f;
            float dist = (s == 0) ? 0.04f : (0.12f + 0.14f * UnityEngine.Mathf.Sqrt(s));
            var baseP = D(ang) * dist;
            float h = 0.56f + 0.30f * Hash(s, 31f);
            var lean = D(ang + 0.2f) * (0.08f + 0.08f * Hash(31f, s));
            // Graceful curved stem
            var sPts = new[] { baseP - up * 0.03f, baseP + lean * 0.35f + up * (h * 0.42f), baseP + lean * 0.80f + up * (h * 0.80f), baseP + lean + up * h };
            AddBarkBranch(sPts, new[] { 0.018f, 0.015f, 0.011f, 0.005f }, 6, 1f, stemCol, false, false, 70f + s, false, 4f);

            // Spiraled ring of delicate floret buds along upper 55% of spike
            var baseFlCol = (s % 3 == 0) ? palB : palA;
            int buds = 18;
            for (int b = 0; b < buds; b++) {
                float bf = (float)b / (buds - 1); // 0 = bottom of flower spike, 1 = tip
                float ht = UnityEngine.Mathf.Lerp(0.42f, 0.99f, bf);
                var sp = baseP + lean * (ht * ht) + up * (h * ht);
                float ba = b * 2.39996f + s * 1.7f;
                float radOut = UnityEngine.Mathf.Lerp(0.052f, 0.008f, bf);
                float budSz = UnityEngine.Mathf.Lerp(0.034f, 0.013f, bf);
                var bc = UnityEngine.Color.Lerp(baseFlCol * 0.85f, palTip, bf * 0.72f);
                AddRock(sp + D(ba) * radOut, new UnityEngine.Vector3(budSz, budSz * 0.82f, budSz * 1.25f), s * 11f + b, bc, false, 0.5f, 4f, 3, 6);
            }
        }
        AddFernCluster(o, 0.95f, 1.4f, 12);
        AddRock(-fwd * 0.42f - right * 0.24f + up * 0.05f, new UnityEngine.Vector3(0.14f, 0.09f, 0.12f), 4.2f, C(0x888176), true);
        AddRock(right * 0.44f + fwd * 0.16f + up * 0.05f, new UnityEngine.Vector3(0.12f, 0.08f, 0.11f), 9.8f, C(0x7c7870), false);
    } else if (item == 4) {
        // 4. FALLEN TRUNK (Curved fallen tree w/ uprooted roots, splintered break, branches, moss blanket & shelf fungi)
        var barkTint = C(0xb08764); var woodBroken = C(0xcfb084); var heartDark = C(0x563c28);
        var mossBright = C(0x76a230); var mossDark = C(0x416820);
        UnityEngine.Vector3 Spine(float tf) {
            float s = UnityEngine.Mathf.Lerp(-1.12f, 0.88f, tf);
            float bend = 0.15f * UnityEngine.Mathf.Sin(tf * UnityEngine.Mathf.PI * 1.15f - 0.2f);
            float sag = 0.28f - 0.06f * tf + 0.03f * UnityEngine.Mathf.Sin(tf * UnityEngine.Mathf.PI);
            return right * s + fwd * bend + up * sag;
        }
        UnityEngine.Vector3 SpineTan(float tf) => (Spine(UnityEngine.Mathf.Min(1f, tf + 0.02f)) - Spine(UnityEngine.Mathf.Max(0f, tf - 0.02f))).normalized;
        float TrunkRad(float tf, float a) {
            float baseR = UnityEngine.Mathf.Lerp(0.30f, 0.195f, tf);
            float butt = UnityEngine.Mathf.Pow(UnityEngine.Mathf.Clamp01(1f - tf * 3.8f), 2f);
            float flare = butt * (0.11f * (0.5f + 0.5f * UnityEngine.Mathf.Sin(a * 5f + 0.8f)));
            float ridge = 0.015f * UnityEngine.Mathf.Sin(a * 11f + tf * 4f) + 0.009f * UnityEngine.Mathf.Cos(a * 19f - tf * 6f);
            float knot = 0.035f * UnityEngine.Mathf.Exp(-((tf - 0.58f) * (tf - 0.58f)) / 0.008f) * UnityEngine.Mathf.Exp(-((a - 1.1f) * (a - 1.1f)) / 0.35f);
            return baseR + flare + ridge + knot;
        }
        int lenSegs = 26, radSegs = 28, v0 = v.Count, t0 = t.Count;
        for (int k = 0; k <= lenSegs; k++) {
            float tf = (float)k / lenSegs; var c = Spine(tf); var tan = SpineTan(tf);
            var sx = UnityEngine.Vector3.Cross(tan, up).normalized; var sy = UnityEngine.Vector3.Cross(sx, tan).normalized;
            for (int i = 0; i <= radSegs; i++) {
                float uf = (float)i / radSegs, a = uf * 6.283185f;
                var rd = sx * UnityEngine.Mathf.Cos(a) + sy * UnityEngine.Mathf.Sin(a);
                float endPush = k == lenSegs ? (0.05f + 0.18f * UnityEngine.Mathf.Pow(Fbm(UnityEngine.Mathf.Cos(a) * 2.4f + 5f, UnityEngine.Mathf.Sin(a) * 2.4f + 2f), 1.4f)) : k == 0 ? (-0.06f * Fbm(UnityEngine.Mathf.Cos(a) * 2.1f, UnityEngine.Mathf.Sin(a) * 2.1f)) : 0f;
                var p = c + rd * TrunkRad(tf, a) + tan * endPush;
                if (p.y < -0.02f) p.y = -0.02f + (p.y + 0.02f) * 0.25f;
                float peel = Fbm(tf * 4.2f + 1.3f, uf * 5f - 0.5f);
                float weathered = UnityEngine.Mathf.Clamp01((peel - 0.58f) * 3f) * UnityEngine.Mathf.Clamp01(rd.y * 1.4f);
                var col = UnityEngine.Color.Lerp(barkTint * (0.88f + 0.22f * Fbm(tf * 5f, uf * 7f)), woodBroken * 0.85f, weathered * 0.45f);
                float ao = UnityEngine.Mathf.Clamp01(0.46f + 0.54f * UnityEngine.Mathf.Clamp01((p.y + 0.04f) * 2.4f));
                AddV(p, rd, new UnityEngine.Vector2(uf * 2.6f, tf * 2.6f), 0f, ao, col);
            }
        }
        int stride = radSegs + 1;
        for (int k = 0; k < lenSegs; k++) for (int i = 0; i < radSegs; i++) { int ia = v0 + k * stride + i, ib = ia + stride; AddQuad(ia, ia + 1, ib + 1, ib); }
        SmoothNormals(v0, t0); WeldSeams(v0, lenSegs + 1, radSegs);

        int ev0 = v.Count, et0 = t.Count; var cEnd = Spine(1f); var tanEnd = SpineTan(1f); int lastRing = v0 + lenSegs * stride;
        int midIdx = AddV(cEnd - tanEnd * 0.04f, tanEnd, UnityEngine.Vector2.zero, 2f, 0.52f, heartDark);
        int[] inR = new int[radSegs + 1]; int[] outR = new int[radSegs + 1];
        for (int i = 0; i <= radSegs; i++) {
            var pOut = v[lastRing + i]; float uf = (float)i / radSegs;
            inR[i] = AddV(UnityEngine.Vector3.Lerp(cEnd + tanEnd * (0.04f + 0.08f * Hash(i, 73f)), pOut, 0.55f), tanEnd, new UnityEngine.Vector2(uf * 2f, 0.5f), 2f, 0.78f, woodBroken * 0.85f);
            outR[i] = AddV(pOut, tanEnd, new UnityEngine.Vector2(uf * 2f, 1f), 2f, 0.92f, woodBroken);
        }
        for (int i = 0; i < radSegs; i++) { Tri(midIdx, inR[i + 1], inR[i]); AddQuad(inR[i], inR[i + 1], outR[i + 1], outR[i]); }
        SmoothNormals(ev0, et0);

        int bv0 = v.Count, bt0 = t.Count; var cStart = Spine(0f); var tanS = -SpineTan(0f);
        int deepIdx = AddV(cStart - tanS * 0.16f, tanS, UnityEngine.Vector2.zero, 2f, 0.35f, heartDark * 0.6f);
        int[] rimR = new int[radSegs + 1];
        for (int i = 0; i <= radSegs; i++) rimR[i] = AddV(v[v0 + i], tanS, new UnityEngine.Vector2((float)i / radSegs, 1f), 2f, 0.72f, heartDark * 1.3f);
        for (int i = 0; i < radSegs; i++) Tri(deepIdx, rimR[i], rimR[i + 1]);
        SmoothNormals(bv0, bt0);

        var c0 = Spine(0.12f); var t0Dir = -SpineTan(0.05f);
        var rootDefs = new[] {
            new[] { c0 + up * 0.04f, c0 + t0Dir * 0.28f + fwd * 0.14f + up * 0.20f, c0 + t0Dir * 0.56f + fwd * 0.30f + up * 0.34f, c0 + t0Dir * 0.72f + fwd * 0.35f + up * 0.28f },
            new[] { c0 - up * 0.02f, c0 + t0Dir * 0.32f - fwd * 0.18f + up * 0.04f, c0 + t0Dir * 0.62f - fwd * 0.36f - up * 0.07f },
            new[] { c0 + up * 0.09f, c0 + t0Dir * 0.26f - fwd * 0.10f + up * 0.26f, c0 + t0Dir * 0.50f - fwd * 0.22f + up * 0.40f },
            new[] { c0 - up * 0.04f, c0 + t0Dir * 0.34f + fwd * 0.14f - up * 0.06f, c0 + t0Dir * 0.60f + fwd * 0.24f - up * 0.10f }
        };
        float[][] rootRads = { new[] { 0.15f, 0.095f, 0.055f, 0.020f }, new[] { 0.16f, 0.098f, 0.034f }, new[] { 0.13f, 0.075f, 0.026f }, new[] { 0.14f, 0.080f, 0.030f } };
        for (int r = 0; r < rootDefs.Length; r++) AddBarkBranch(rootDefs[r], rootRads[r], 9, 2.2f, barkTint * 0.92f, true, true, 50f + r * 7f);

        var b1S = Spine(0.62f) + up * 0.08f;
        AddBarkBranch(new[] { b1S, b1S + right * 0.24f + up * 0.26f - fwd * 0.16f, b1S + right * 0.48f + up * 0.42f - fwd * 0.34f, b1S + right * 0.62f + up * 0.48f - fwd * 0.40f }, new[] { 0.105f, 0.072f, 0.046f, 0.022f }, 10, 2f, barkTint, true, true, 81f);
        var b1F = b1S + right * 0.24f + up * 0.26f - fwd * 0.16f;
        AddBarkBranch(new[] { b1F, b1F + right * 0.12f + up * 0.24f + fwd * 0.10f, b1F + right * 0.18f + up * 0.36f + fwd * 0.18f }, new[] { 0.052f, 0.034f, 0.015f }, 8, 2.4f, barkTint, true, true, 85f);
        var b2S = Spine(0.84f) + fwd * 0.06f;
        AddBarkBranch(new[] { b2S, b2S + right * 0.26f + fwd * 0.22f + up * 0.16f, b2S + right * 0.46f + fwd * 0.38f + up * 0.22f }, new[] { 0.085f, 0.055f, 0.024f }, 9, 2.2f, barkTint, true, true, 92f);
        var b3S = Spine(0.32f) - fwd * 0.10f + up * 0.10f;
        AddBarkBranch(new[] { b3S, b3S + right * 0.14f - fwd * 0.22f + up * 0.16f }, new[] { 0.075f, 0.042f }, 8, 2.4f, barkTint, true, true, 99f);

        int mv0 = v.Count, mt0 = t.Count, mL = 22, mW = 10;
        for (int k = 0; k <= mL; k++) {
            float uf = (float)k / mL, tf = UnityEngine.Mathf.Lerp(0.10f, 0.86f, uf), lf = UnityEngine.Mathf.Sin(uf * UnityEngine.Mathf.PI);
            var c = Spine(tf); var tan = SpineTan(tf); var sx = UnityEngine.Vector3.Cross(tan, up).normalized; var sy = UnityEngine.Vector3.Cross(sx, tan).normalized;
            for (int j = 0; j <= mW; j++) {
                float vf = (float)j / mW, wf = UnityEngine.Mathf.Sin(vf * UnityEngine.Mathf.PI), ns = Fbm(uf * 6f + 2.1f, vf * 3.5f + 0.8f);
                float span = (0.72f + 0.45f * ns) * UnityEngine.Mathf.Pow(lf, 0.45f), a = 1.65f + (vf - 0.5f) * 2f * span;
                float embed = (k == 0 || k == mL || j == 0 || j == mW) ? -0.014f : 0.026f * lf * wf * (0.55f + 0.9f * ns);
                var rd = sx * UnityEngine.Mathf.Cos(a) + sy * UnityEngine.Mathf.Sin(a);
                AddV(c + rd * (TrunkRad(tf, a) + embed), rd, new UnityEngine.Vector2(uf * 2f, vf), 4f, 0.82f + 0.16f * wf, UnityEngine.Color.Lerp(mossDark, mossBright, UnityEngine.Mathf.Clamp01(0.25f + 0.75f * ns)));
            }
        }
        for (int k = 0; k < mL; k++) for (int j = 0; j < mW; j++) { int ia = mv0 + k * (mW + 1) + j, ib = ia + (mW + 1); AddQuad(ia, ia + 1, ib + 1, ib); }
        SmoothNormals(mv0, mt0);

        AddShelfFungus(Spine(0.45f) - fwd * 0.24f + up * 0.04f, -fwd, 0.14f, 1.2f);
        AddShelfFungus(Spine(0.51f) - fwd * 0.23f - up * 0.02f, -fwd, 0.105f, 3.8f);
        AddShelfFungus(Spine(0.40f) - fwd * 0.25f - up * 0.04f, -fwd, 0.09f, 6.1f);
        AddShelfFungus(Spine(0.72f) + fwd * 0.20f + up * 0.02f, fwd, 0.10f, 8.9f);
        AddMushroom(Spine(0.24f) - fwd * 0.42f - up * 0.24f, 0.24f, 0.12f, -fwd * 0.3f, C(0xdf7b28), true, 2.2f);
        AddMushroom(Spine(0.29f) - fwd * 0.48f - up * 0.24f, 0.16f, 0.085f, right * 0.35f - fwd * 0.2f, C(0xeb9b38), false, 4.9f);
        AddMushroom(Spine(0.18f) - fwd * 0.38f - up * 0.24f, 0.13f, 0.068f, -right * 0.3f, C(0xd46a24), false, 7.1f);
        AddFernCluster(Spine(0.15f) + fwd * 0.46f - up * 0.25f, 1.05f, 0.9f);
        AddFernCluster(Spine(0.75f) - fwd * 0.42f - up * 0.22f, 0.88f, 4.3f);
        AddRock(Spine(0.86f) - fwd * 0.34f - up * 0.18f, new UnityEngine.Vector3(0.20f, 0.13f, 0.17f), 19.2f, C(0x7c7970), true);
        AddRock(Spine(0.08f) - fwd * 0.44f - up * 0.19f, new UnityEngine.Vector3(0.16f, 0.11f, 0.14f), 27.5f, C(0x888176), false);
    } else if (item == 5) {
        // 5. CAIRN (Balanced trail cairn of 6 organic weathered flat river/sandstone rocks)
        float y = 0.09f;
        float[] rx = { 0.48f, 0.37f, 0.29f, 0.22f, 0.16f, 0.11f };
        float[] ry = { 0.15f, 0.13f, 0.11f, 0.095f, 0.08f, 0.068f };
        float[] rz = { 0.43f, 0.34f, 0.26f, 0.20f, 0.14f, 0.10f };
        for (int j = 0; j < rx.Length; j++) {
            var off = D(j * 2.5f + 0.6f) * (j == 0 ? 0f : 0.045f);
            var col = UnityEngine.Color.Lerp(C(0x7b756e), C(0xcfb88d), (float)j / (rx.Length - 1));
            AddRock(up * y + off, new UnityEngine.Vector3(rx[j], ry[j], rz[j]), 15f + j * 4.3f, col, j <= 1, 0.55f, 4f, 7, 13);
            y += ry[j] * 1.28f;
        }
        // Small resting stones & fern at cairn foot
        AddRock(right * 0.48f - fwd * 0.18f + up * 0.06f, new UnityEngine.Vector3(0.16f, 0.10f, 0.14f), 41f, C(0x857f74), true);
        AddRock(-right * 0.44f - fwd * 0.26f + up * 0.05f, new UnityEngine.Vector3(0.13f, 0.08f, 0.12f), 53f, C(0x988e7c), false);
        AddFernCluster(-fwd * 0.46f + right * 0.18f, 0.72f, 2.8f, 8);
    } else if (item == 6) {
        // 6. CARTWHEEL (Seamless beveled rim, forged iron tire & rivets, turned hub w/ axle bore, 8 spokes)
        var wheelUp = (up * 0.87f + fwd * 0.49f).normalized; var wheelRight = right;
        var wheelAxis = UnityEngine.Vector3.Cross(wheelRight, wheelUp).normalized;
        var hub = up * 0.46f;
        var rimWood = C(0x9d643a); var spokeWood = C(0xbd844f); var hubWood = C(0x824f2d); var ironCol = C(0x525a64); var ironDark = C(0x343a42);
        void AddRevolved(float[] pR, float[] pZ, int segs, float matId, UnityEngine.Color col, float uvU, float uvV, float wobAmp, bool joints) {
            int pLen = pR.Length, v0 = v.Count, t0 = t.Count;
            for (int p = 0; p < pLen; p++) {
                float vc = (float)p / (pLen - 1);
                for (int i = 0; i <= segs; i++) {
                    float uf = (float)i / segs, a = uf * 6.283185f;
                    float wob = 1f + wobAmp * (UnityEngine.Mathf.Sin(a * 3f + 0.4f) * 0.6f + UnityEngine.Mathf.Cos(a * 7f - 1.1f) * 0.4f);
                    var rd = wheelRight * UnityEngine.Mathf.Cos(a) + wheelUp * UnityEngine.Mathf.Sin(a);
                    var pos = hub + rd * (pR[p] * wob) + wheelAxis * pZ[p];
                    float js = joints ? UnityEngine.Mathf.Lerp(0.68f, 1f, UnityEngine.Mathf.Clamp01(UnityEngine.Mathf.Abs(UnityEngine.Mathf.Sin(a * 3f)) * 14f)) : 1f;
                    float ao = UnityEngine.Mathf.Clamp01(0.55f + 0.45f * UnityEngine.Mathf.Clamp01((pos.y + 0.05f) * 2.5f));
                    AddV(pos, rd, new UnityEngine.Vector2(vc * uvV, uf * uvU), matId, ao, col * js);
                }
            }
            int stride = segs + 1;
            for (int p = 0; p < pLen - 1; p++) for (int i = 0; i < segs; i++) { int a = v0 + p * stride + i, b = a + stride; AddQuad(a, a + 1, b + 1, b); }
            SmoothNormals(v0, t0); WeldSeams(v0, pLen, segs);
        }
        float rIn = 0.475f, rOut = 0.568f, hw = 0.040f, bv = 0.011f;
        AddRevolved(new[] { rIn, rIn + bv, rOut - bv, rOut, rOut, rOut - bv, rIn + bv, rIn, rIn }, new[] { -hw + bv, -hw, -hw, -hw + bv, hw - bv, hw, hw, hw - bv, -hw + bv }, 36, 2f, rimWood, 6f, 1f, 0.012f, true);
        float tIn = rOut - 0.002f, tOut = rOut + 0.016f, thw = hw - 0.006f;
        AddRevolved(new[] { tIn, tOut - 0.004f, tOut, tOut, tOut - 0.004f, tIn, tIn }, new[] { -thw, -thw, -thw + 0.005f, thw - 0.005f, thw, thw, -thw }, 36, 3f, ironCol, 8f, 0.5f, 0.010f, false);
        for (int k = 0; k < 12; k++) {
            float a = k * (6.283185f / 12f) + 0.14f; var rd = wheelRight * UnityEngine.Mathf.Cos(a) + wheelUp * UnityEngine.Mathf.Sin(a);
            AddRock(hub + rd * (tOut + 0.003f), new UnityEngine.Vector3(0.014f, 0.014f, 0.014f), 40f + k, ironDark, false, 0.5f, 3f, 4, 6);
            if (k % 2 == 0) {
                float aj = k * (6.283185f / 12f); var rdJ = wheelRight * UnityEngine.Mathf.Cos(aj) + wheelUp * UnityEngine.Mathf.Sin(aj); var tgJ = -wheelRight * UnityEngine.Mathf.Sin(aj) + wheelUp * UnityEngine.Mathf.Cos(aj);
                float pW = 0.026f, pR0 = rIn + 0.012f, pR1 = rOut + 0.003f;
                foreach (float ss in new[] { -1f, 1f }) {
                    float zs = ss * (hw + 0.006f);
                    int i0 = AddV(hub + rdJ * pR0 - tgJ * pW + wheelAxis * zs, wheelAxis * ss, new UnityEngine.Vector2(0, 0), 3f, 0.9f, ironCol);
                    int i1 = AddV(hub + rdJ * pR0 + tgJ * pW + wheelAxis * zs, wheelAxis * ss, new UnityEngine.Vector2(1, 0), 3f, 0.9f, ironCol);
                    int i2 = AddV(hub + rdJ * pR1 + tgJ * pW + wheelAxis * zs, wheelAxis * ss, new UnityEngine.Vector2(1, 1), 3f, 0.9f, ironCol);
                    int i3 = AddV(hub + rdJ * pR1 - tgJ * pW + wheelAxis * zs, wheelAxis * ss, new UnityEngine.Vector2(0, 1), 3f, 0.9f, ironCol);
                    if (ss > 0) AddQuad(i0, i1, i2, i3); else AddQuad(i0, i3, i2, i1);
                }
            }
        }
        AddRevolved(new[] { 0.042f, 0.042f, 0.088f, 0.112f, 0.132f, 0.136f, 0.132f, 0.112f, 0.088f, 0.042f, 0.042f }, new[] { -0.10f, -0.135f, -0.135f, -0.110f, -0.055f, 0f, 0.055f, 0.110f, 0.135f, 0.135f, 0.10f }, 24, 2f, hubWood, 3f, 1.5f, 0.008f, false);
        AddRevolved(new[] { 0.040f, 0.040f, 0.056f, 0.056f }, new[] { -0.132f, 0.132f, 0.137f, 0.122f }, 20, 3f, ironDark, 2f, 1f, 0f, false);
        AddRevolved(new[] { 0.056f, 0.056f, 0.040f }, new[] { -0.122f, -0.137f, -0.132f }, 20, 3f, ironDark, 2f, 1f, 0f, false);
        foreach (float zc in new[] { -0.098f, 0.098f }) AddRevolved(new[] { 0.105f, 0.122f, 0.122f, 0.105f }, new[] { zc - 0.018f, zc - 0.015f, zc + 0.015f, zc + 0.018f }, 24, 3f, ironCol, 3f, 0.4f, 0f, false);
        for (int s = 0; s < 8; s++) {
            float a = s * (6.283185f / 8f); var spDir = wheelRight * UnityEngine.Mathf.Cos(a) + wheelUp * UnityEngine.Mathf.Sin(a); var spSide = -wheelRight * UnityEngine.Mathf.Sin(a) + wheelUp * UnityEngine.Mathf.Cos(a);
            float[] tPos = { 0.105f, 0.165f, 0.24f, 0.34f, 0.43f, 0.495f }; float[] rRad = { 0.036f, 0.027f, 0.023f, 0.026f, 0.024f, 0.030f };
            int sv0 = v.Count, st0 = t.Count, sSegs = 10; var spCol = spokeWood * (0.92f + 0.16f * Hash(s, 91f));
            for (int k = 0; k < tPos.Length; k++) {
                float frac = (float)k / (tPos.Length - 1); var center = hub + spDir * tPos[k] + wheelAxis * UnityEngine.Mathf.Lerp(0.012f, -0.005f, frac);
                float rx = rRad[k] * 1.12f, rz = rRad[k] * 0.88f, ao = UnityEngine.Mathf.Max(0.65f, UnityEngine.Mathf.Lerp(0.68f, 0.96f, UnityEngine.Mathf.Sin(frac * UnityEngine.Mathf.PI)));
                for (int i = 0; i <= sSegs; i++) {
                    float uf = (float)i / sSegs, ang = uf * 6.283185f;
                    var nL = (spSide * UnityEngine.Mathf.Cos(ang) + wheelAxis * UnityEngine.Mathf.Sin(ang)).normalized;
                    AddV(center + spSide * (rx * UnityEngine.Mathf.Cos(ang)) + wheelAxis * (rz * UnityEngine.Mathf.Sin(ang)), nL, new UnityEngine.Vector2(uf, frac * 1.6f), 2f, ao, spCol);
                }
            }
            for (int k = 0; k < tPos.Length - 1; k++) for (int i = 0; i < sSegs; i++) { int ia = sv0 + k * (sSegs + 1) + i, ib = ia + (sSegs + 1); AddQuad(ia, ib, ib + 1, ia + 1); }
            SmoothNormals(sv0, st0); WeldSeams(sv0, tPos.Length, sSegs);
        }
        AddRock(fwd * 0.34f + up * 0.16f, new UnityEngine.Vector3(0.32f, 0.26f, 0.28f), 14.2f, C(0x7c7972), true);
        AddRock(-right * 0.48f - fwd * 0.16f + up * 0.06f, new UnityEngine.Vector3(0.14f, 0.09f, 0.12f), 22.8f, C(0x8a8376), false);
        AddRock(right * 0.44f - fwd * 0.12f + up * 0.05f, new UnityEngine.Vector3(0.12f, 0.08f, 0.11f), 31.1f, C(0x7b786f), true);
        AddFernCluster(right * 0.34f + fwd * 0.18f, 0.85f, 2.7f); AddFernCluster(-right * 0.38f + fwd * 0.10f, 0.62f, 6.4f);
    } else if (item == 7) {
        // 7. OLD STUMP (Sculpted oak stump w/ root buttresses, growth rings, moss carpet, shelf fungi & mushrooms)
        var barkTint = C(0xb48a68); var cutTint = C(0xe2be88); var mossBright = C(0x78a432); var mossDark = C(0x426a22);
        float[] rootAng = { 0.15f, 1.18f, 2.25f, 3.30f, 4.35f, 5.38f };
        float[] rootStr = { 0.28f, 0.22f, 0.31f, 0.24f, 0.29f, 0.20f };
        float[] rootWid = { 0.34f, 0.42f, 0.32f, 0.38f, 0.35f, 0.40f };
        float StumpTopY(float a) {
            float da = UnityEngine.Mathf.DeltaAngle(a * 57.2958f, 280f) * 0.0174533f;
            return 0.56f + 0.065f * UnityEngine.Mathf.Cos(a - 0.8f) + 0.015f * UnityEngine.Mathf.Sin(a * 4f + 0.5f) + 0.008f * UnityEngine.Mathf.Cos(a * 7f) - 0.055f * UnityEngine.Mathf.Exp(-(da * da) / 0.10f);
        }
        float StumpRad(float a, float tf, out float ridge) {
            float waist = 0.36f - 0.04f * UnityEngine.Mathf.Sin(tf * UnityEngine.Mathf.PI * 0.9f), flareT = UnityEngine.Mathf.Pow(1f - tf, 2.15f), rSum = 0f;
            for (int k = 0; k < rootAng.Length; k++) {
                float da = UnityEngine.Mathf.DeltaAngle(a * 57.2958f, rootAng[k] * 57.2958f) * 0.0174533f + (1f - tf) * 0.14f * (k % 2 == 0 ? 1f : -1f);
                rSum += rootStr[k] * UnityEngine.Mathf.Exp(-(da * da) / (rootWid[k] * rootWid[k]));
            }
            ridge = rSum;
            return waist + flareT * rSum - 0.025f * flareT * (1f - UnityEngine.Mathf.Clamp01(rSum * 3.5f)) + 0.014f * UnityEngine.Mathf.Sin(a * 17f + tf * 2.2f) + 0.009f * UnityEngine.Mathf.Cos(a * 29f - tf * 3.5f);
        }
        int segs = 40, rings = 14, v0 = v.Count, t0 = t.Count, stride = segs + 1;
        for (int r = 0; r <= rings; r++) {
            float tf = (float)r / rings;
            for (int i = 0; i <= segs; i++) {
                float uf = (float)i / segs, a = uf * 6.283185f, topY = StumpTopY(a), y = UnityEngine.Mathf.Lerp(-0.09f, topY, tf), ridge;
                float rad = StumpRad(a, tf, out ridge) - (r == rings ? 0.012f : 0f);
                var rdir = D(a); var p = rdir * rad + up * y + new UnityEngine.Vector3(0.03f * tf, 0f, -0.025f * tf);
                float ao = UnityEngine.Mathf.Lerp(0.62f, 1f, UnityEngine.Mathf.Clamp01(ridge * 3.2f + tf * 0.85f)) * UnityEngine.Mathf.Clamp01(0.50f + 0.50f * UnityEngine.Mathf.Clamp01(tf * 2.8f));
                AddV(p, rdir, new UnityEngine.Vector2(uf * 3.2f, tf * 1.15f), 0f, ao, barkTint * UnityEngine.Mathf.Lerp(0.84f, 1.08f, UnityEngine.Mathf.Clamp01(ridge * 2.5f + 0.3f)));
            }
        }
        for (int r = 0; r < rings; r++) for (int i = 0; i < segs; i++) { int a = v0 + r * stride + i, b = a + stride; AddQuad(a, a + 1, b + 1, b); }
        SmoothNormals(v0, t0); WeldSeams(v0, rings + 1, segs);

        int topV0 = v.Count, topT0 = t.Count, topRings = 5;
        for (int r = 0; r <= topRings; r++) {
            float rf = (float)r / topRings;
            for (int i = 0; i <= segs; i++) {
                float uf = (float)i / segs, a = uf * 6.283185f, topY = StumpTopY(a), ridge, outerRad = StumpRad(a, 1f, out ridge) - 0.012f;
                float cutRad = r == topRings ? outerRad : (outerRad - 0.022f) * rf;
                float dish = -0.018f * (1f - rf * rf) + 0.008f * (Fbm(UnityEngine.Mathf.Cos(a) * rf * 2.5f + 2f, UnityEngine.Mathf.Sin(a) * rf * 2.5f + 1f) - 0.5f);
                float y = r == topRings ? topY : (topY - 0.010f + dish);
                var p = D(a) * cutRad + up * y + new UnityEngine.Vector3(0.03f, 0f, -0.025f);
                AddV(p, up, r == topRings ? new UnityEngine.Vector2(uf * 3.2f, 1.18f) : new UnityEngine.Vector2(UnityEngine.Mathf.Cos(a) * rf, UnityEngine.Mathf.Sin(a) * rf), r == topRings ? 0f : 1f, UnityEngine.Mathf.Lerp(0.82f, 0.98f, rf), r == topRings ? barkTint * 0.92f : cutTint);
            }
        }
        for (int r = 0; r < topRings; r++) for (int i = 0; i < segs; i++) { int a = topV0 + r * stride + i, b = a + stride; AddQuad(a, b, b + 1, a + 1); }
        SmoothNormals(topV0, topT0); WeldSeams(topV0, topRings + 1, segs);

        for (int k = 0; k < rootAng.Length; k++) {
            if (k == 5) continue;
            float a = rootAng[k] + (k % 2 == 0 ? 0.08f : -0.08f), reach = 0.54f + 0.22f * Hash(k, 17f);
            var d0 = D(a); var d1 = D(a + (k % 2 == 0 ? 0.28f : -0.24f)); var d2 = D(a + (k % 2 == 0 ? 0.45f : -0.36f));
            AddBarkBranch(new[] { d0 * 0.24f + up * 0.24f, d0 * (reach * 0.56f) + up * 0.14f, d1 * (reach * 0.86f) + up * 0.045f, d2 * (reach * 1.12f) - up * 0.06f }, new[] { 0.115f, 0.088f, 0.056f, 0.022f }, 10, 1.8f, barkTint * 0.95f, false, false, 11f + k * 3.7f);
        }
        int mv0 = v.Count, mt0 = t.Count, mA = 20, mP = 8;
        for (int r = 0; r <= mP; r++) {
            float vf = (float)r / mP;
            for (int i = 0; i <= mA; i++) {
                float uf = (float)i / mA, a = UnityEngine.Mathf.Lerp(0.65f, 3.15f, uf), ef = UnityEngine.Mathf.Sin(uf * UnityEngine.Mathf.PI), ns = Fbm(uf * 4.5f + 1.2f, vf * 3.2f + 0.7f);
                float topY = StumpTopY(a), ridge, rimRad = StumpRad(a, 1f, out ridge), thick = 0.022f * UnityEngine.Mathf.Pow(ef, 0.55f) * UnityEngine.Mathf.Sin(vf * UnityEngine.Mathf.PI) * (0.7f + 0.6f * ns);
                var lean = new UnityEngine.Vector3(0.03f, 0f, -0.025f);
                UnityEngine.Vector3 p;
                if (vf < 0.38f) { float f = vf / 0.38f; p = D(a) * (rimRad * UnityEngine.Mathf.Lerp(0.62f + 0.28f * (1f - ef) + 0.14f * (ns - 0.5f), 1f, f)) + up * (topY - 0.008f + thick) + lean; }
                else { float f = (vf - 0.38f) / 0.62f, th = UnityEngine.Mathf.Clamp01(1f - f * (0.28f + 0.24f * ef * ns) / UnityEngine.Mathf.Max(0.2f, topY)); p = D(a) * (StumpRad(a, th, out ridge) + thick * 0.9f - (r == mP ? 0.015f : 0f)) + up * UnityEngine.Mathf.Lerp(-0.09f, topY, th) + lean * th; }
                AddV(p, up, new UnityEngine.Vector2(uf, vf), 4f, UnityEngine.Mathf.Lerp(0.95f, 0.68f, vf), UnityEngine.Color.Lerp(mossDark, mossBright, UnityEngine.Mathf.Clamp01(0.25f + 0.75f * ns - vf * 0.35f)));
            }
        }
        for (int r = 0; r < mP; r++) for (int i = 0; i < mA; i++) { int a = mv0 + r * (mA + 1) + i, b = a + (mA + 1); AddQuad(a, b, b + 1, a + 1); }
        SmoothNormals(mv0, mt0);

        AddShelfFungus(D(4.7f) * 0.36f + up * 0.34f, D(4.7f), 0.13f, 2.1f);
        AddShelfFungus(D(4.95f) * 0.37f + up * 0.27f, D(4.95f), 0.095f, 5.4f);
        AddShelfFungus(D(4.42f) * 0.38f + up * 0.22f, D(4.42f), 0.08f, 8.2f);
        AddMushroom(-fwd * 0.50f - right * 0.06f, 0.34f, 0.18f, -fwd * 0.25f - right * 0.15f, C(0xd43822), true, 1.3f);
        AddMushroom(-fwd * 0.48f + right * 0.19f, 0.24f, 0.13f, right * 0.35f - fwd * 0.1f, C(0xe25624), true, 4.7f);
        AddMushroom(-fwd * 0.38f + right * 0.31f, 0.15f, 0.08f, right * 0.45f, C(0xeb7a2d), true, 7.9f);
        AddMushroom(fwd * 0.44f - right * 0.28f, 0.14f, 0.075f, fwd * 0.3f, C(0xd99b43), false, 9.2f);
        AddRock(-fwd * 0.66f - right * 0.36f + up * 0.08f, new UnityEngine.Vector3(0.19f, 0.13f, 0.16f), 3.1f, C(0x888378), true);
        AddRock(right * 0.58f - fwd * 0.18f + up * 0.06f, new UnityEngine.Vector3(0.15f, 0.10f, 0.13f), 8.4f, C(0x928b7f), false);
        AddFernCluster(fwd * 0.24f - right * 0.48f, 0.95f, 1.8f); AddFernCluster(-fwd * 0.48f - right * 0.28f, 0.48f, 5.1f);
    } else if (item == 8) {
        // 8. WAYPOST (Medieval wooden signpost w/ gnarled post, iron cap, 2 beveled arrow boards, iron brackets & rivets)
        var postWood = C(0x8d5a38); var boardA = C(0xc49258); var boardB = C(0xa66d3d); var ironCol = C(0x4b535e); var ironDark = C(0x2d323a);
        var xDir = D(1.08f); var zDir = D(2.65f);
        // Slightly leaning weathered timber post
        var postPts = new[] { -up * 0.06f, up * 0.48f + xDir * 0.02f, up * 1.02f + xDir * 0.06f, up * 1.54f + xDir * 0.10f };
        AddBarkBranch(postPts, new[] { 0.115f, 0.098f, 0.090f, 0.084f }, 12, 1.5f, postWood, false, false, 33f, false, 2f);
        // Forged iron weather cap + collar ring atop post (no flat sawmill cut!)
        var capBase = postPts[3];
        AddRock(capBase + up * 0.025f, new UnityEngine.Vector3(0.105f, 0.055f, 0.105f), 71f, ironCol, false, 0.5f, 3f, 5, 10);
        AddRock(capBase + up * 0.075f, new UnityEngine.Vector3(0.036f, 0.036f, 0.036f), 72f, ironDark, false, 0.5f, 3f, 4, 8);

        // Road-facing front. Local reading direction is camera-right for a person standing on the path.
        var nearest=spots[item]; float best=float.MaxValue;
        for(int j=1;j<road.Length;j++){
            var segment=road[j]-road[j-1];
            var test=road[j-1]+segment*UnityEngine.Mathf.Clamp01(UnityEngine.Vector2.Dot(spots[item]-road[j-1],segment)/segment.sqrMagnitude);
            if((test-spots[item]).sqrMagnitude<best){best=(test-spots[item]).sqrMagnitude;nearest=test;}
        }
        var toward=nearest-spots[item];
        var front=new UnityEngine.Vector3(toward.x,0,toward.y).normalized;
        var read=UnityEngine.Vector3.Cross(up,-front).normalized;
        var bridgeAxis=level.Find("env-neutral-bridge").position-ground(spots[item]);
        float bridgeSign=UnityEngine.Mathf.Sign(UnityEngine.Vector3.Dot(read,bridgeAxis));
        // Hand-painted capitals. Coordinates are on a 4 x 6 design grid.
        var alphabet=new System.Collections.Generic.Dictionary<char,string>{
            {'Ш',"0600/0020/2620/2040/4046"}, {'А',"0026/2640/1232"},
            {'Х',"0640/0046"}, {'Т',"0646/2620"}, {'М',"0006/0623/2346/4640"},
            {'О',"0110/1030/3041/4145/4536/3616/1605/0501"},
            {'С',"4536/3616/1605/0501/0110/1030/3041"}
        };
        for(int k=0;k<2;k++){
            string label=k==0?"ШАХТА":"МОСТ";
            float sign=k==0?-bridgeSign:bridgeSign;
            var axis=(read+up*(k==0?.045f:-.062f)).normalized;
            var vert=(up-read*UnityEngine.Vector3.Dot(axis,up)).normalized;
            var center=up*(k==0?1.267f:.826f)+xDir*.06f+front*.12f;
            var plank=k==0?C(0x995027):C(0x754127);
            AddArrowBoard(center,axis*sign,front,.63f,.54f,.255f,.179f,.044f,plank,2f);
            for(int side=-1;side<=1;side+=2){
                var bolt=center+axis*sign*(side<0?-.547f:.50f)+front*.047f;
                AddRock(bolt,new UnityEngine.Vector3(.033f,.033f,.033f),83f+side,ironCol,false,.5f,3f,4,8);
            }
            var strap=center-front*.051f;
            foreach(float lateral in new[]{-.32f,.32f}){
                var plate=strap+axis*lateral;
                AddBox(plate,axis,vert,front,.028f,.175f,.008f,ironCol,3f);
                foreach(float dy in new[]{-.117f,.117f})
                    AddRock(plate+vert*dy-front*.012f,new UnityEngine.Vector3(.019f,.019f,.019f),dy+17, C(0xc0975a),false,.5f,3f,3,6);
            }
            foreach(float dy in new[]{-.154f,.154f}){
                AddBox(center+vert*dy+front*.045f,axis,vert,front,.51f,.004f,.001f,C(0xe0af66),4f);
            }
            float step=k==0?.183f:.209f;
            for(int l=0;l<label.Length;l++){
                var origin=center+axis*((l-(label.Length-1)*.5f)*step-sign*.024f)+front*.046f;
                UnityEngine.Vector3 Letter(int x,int y)=>origin+axis*((x-2)*.029f)+vert*((y-3)*.033f);
                foreach(var line in alphabet[label[l]].Split('/')){
                    var a=Letter(line[0]-48,line[1]-48);var b=Letter(line[2]-48,line[3]-48);
                    var u=(b-a).normalized;var w=UnityEngine.Vector3.Cross(front,u).normalized*.0145f;
                    var ink=C(0xffe4a1);
                    int ia=AddV(a-u*.009f-w,front,UnityEngine.Vector2.zero,4f,1f,ink);
                    AddV(a-u*.009f+w,front,UnityEngine.Vector2.zero,4f,1f,ink);
                    AddV(b+u*.009f+w,front,UnityEngine.Vector2.zero,4f,1f,ink);
                    AddV(b+u*.009f-w,front,UnityEngine.Vector2.zero,4f,1f,ink);
                    AddQuad(ia,ia+1,ia+2,ia+3);
                }
            }
            // A pale painted chevron on the arrowhead.
            foreach(float h in new[]{-.072f,.072f}){
                var d=axis*sign*.09f+vert*h;
                AddBox(center+axis*sign*.594f-vert*h*.5f+front*.046f,d.normalized,UnityEngine.Vector3.Cross(front,d).normalized,front,.066f,.015f,.002f,C(0xffdb8b),4f);
            }
        }

// Stabilizing mossy stones & fern tucked around post base
        AddRock(xDir * 0.22f + zDir * 0.10f + up * 0.07f, new UnityEngine.Vector3(0.18f, 0.12f, 0.16f), 4.4f, C(0x837e75), true);
        AddRock(-xDir * 0.18f - zDir * 0.14f + up * 0.06f, new UnityEngine.Vector3(0.15f, 0.10f, 0.14f), 8.9f, C(0x8e8679), false);
        AddRock(zDir * 0.22f - xDir * 0.06f + up * 0.05f, new UnityEngine.Vector3(0.13f, 0.08f, 0.11f), 14.3f, C(0x7c786e), true);
        AddFernCluster(-zDir * 0.28f + xDir * 0.14f, 0.85f, 5.2f, 9);
    } else if (item == 9) {
        // 9. TOADSTOOLS (Lush fairytale family of 8 smooth fly agarics & chanterelles around mossy snag)
        // Small mossy piece of buried deadwood at center
        AddBarkBranch(new[] { -right * 0.28f + up * 0.05f, up * 0.09f + fwd * 0.06f, right * 0.30f + up * 0.03f }, new[] { 0.09f, 0.08f, 0.05f }, 9, 2f, C(0x9a7555), true, true, 61f);
        AddMushroom(o + fwd * 0.04f, 0.44f, 0.22f, -fwd * 0.12f + right * 0.08f, C(0xcf3020), true, 1.1f, 0.46f);
        AddMushroom(-right * 0.24f + fwd * 0.12f, 0.34f, 0.17f, -right * 0.28f + fwd * 0.12f, C(0xe46224), true, 2.7f, 0.54f);
        AddMushroom(right * 0.22f - fwd * 0.14f, 0.30f, 0.15f, right * 0.32f - fwd * 0.15f, C(0xd93b24), true, 4.3f, 0.48f);
        AddMushroom(-fwd * 0.28f - right * 0.14f, 0.22f, 0.115f, -fwd * 0.35f - right * 0.18f, C(0xd43522), true, 5.9f, 0.60f);
        AddMushroom(right * 0.34f + fwd * 0.08f, 0.19f, 0.095f, right * 0.40f + fwd * 0.10f, C(0xee822b), true, 7.5f, 0.58f);
        AddMushroom(-right * 0.34f - fwd * 0.06f, 0.15f, 0.072f, -right * 0.42f, C(0xe86e26), true, 9.1f, 0.68f);
        AddMushroom(fwd * 0.28f + right * 0.06f, 0.16f, 0.078f, fwd * 0.35f, C(0xc83220), true, 10.6f, 0.64f);
        AddMushroom(-fwd * 0.22f + right * 0.06f, 0.11f, 0.052f, -fwd * 0.25f, C(0xf09432), false, 12.2f, 0.72f);
        AddRock(-right * 0.44f + fwd * 0.18f + up * 0.06f, new UnityEngine.Vector3(0.15f, 0.10f, 0.13f), 17f, C(0x847e75), true);
        AddFernCluster(fwd * 0.24f - right * 0.20f, 0.85f, 3.3f, 9);
    } else if (item == 10) {
        // 10. COLD HEARTH (Asymmetric woodland stone ring, ash/charcoal mound, 5 naturally charred logs)
        // Ash & charcoal bed mound inside ring
        AddRock(o + up * 0.02f, new UnityEngine.Vector3(0.46f, 0.11f, 0.46f), 8.2f, C(0x524c48), false, 0.25f, 4f, 6, 14);
        AddRock(o + up * 0.05f + right * 0.06f, new UnityEngine.Vector3(0.24f, 0.08f, 0.22f), 19.4f, C(0x282322), false, 0.3f, 4f, 5, 10);
        // 10 varied organic fireplace stones (slightly soot-darkened, varied heights & sizes)
        for (int j = 0; j < 10; j++) {
            float a = j * (6.283185f / 10f) + (Hash(j, 44f) - 0.5f) * 0.14f;
            float dist = 0.50f + 0.06f * Hash(44f, j);
            float sx = 0.14f + 0.07f * Hash(j, 77f);
            float sy = 0.11f + 0.07f * Hash(77f, j);
            float sz = 0.13f + 0.06f * Hash(j + 3f, 77f);
            var stCol = UnityEngine.Color.Lerp(C(0x5c5652), C(0x888178), Hash(j, 91f));
            AddRock(D(a) * dist + up * (sy * 0.45f), new UnityEngine.Vector3(sx, sy, sz), 30f + j * 5.1f, stCol, j % 3 == 0, 0.45f);
        }
        // 5 asymmetric half-burned logs resting into the ash pit (warm bark outside, charred black tips inside)
        float[] logAng = { 0.25f, 1.55f, 2.85f, 4.10f, 5.20f };
        for (int k = 0; k < logAng.Length; k++) {
            var d = D(logAng[k]);
            float len = 0.34f + 0.12f * Hash(k, 63f);
            float r0 = 0.062f + 0.022f * Hash(63f, k);
            var pOut = d * len + up * (0.06f + 0.03f * (k % 2));
            var pIn = -d * 0.05f + up * (0.12f + 0.045f * (k % 3)) + D(logAng[k] + 1.5f) * (0.04f * (k % 2 == 0 ? 1f : -1f));
            AddBarkBranch(new[] { pOut, UnityEngine.Vector3.Lerp(pOut, pIn, 0.5f) + up * 0.02f, pIn }, new[] { r0, r0 * 0.88f, r0 * 0.55f }, 8, 2f, C(0x9a6d4b), true, true, 120f + k * 9f, true, 0f, true);
        }
        // Scatter a few small charcoal lumps + fern outside ring
        for (int c = 0; c < 6; c++) {
            float ca = c * 1.1f + 0.4f;
            AddRock(D(ca) * (0.16f + 0.14f * Hash(c, 12f)) + up * 0.07f, new UnityEngine.Vector3(0.055f, 0.035f, 0.045f), 80f + c, C(0x221d1c), false, 0.4f, 4f, 4, 6);
        }
        AddFernCluster(-fwd * 0.72f - right * 0.24f, 0.82f, 2.1f, 8);
    } else {
        // 11. FIREWOOD (Stacked varied firewood logs w/ oak bark, true growth rings, side stakes & loose log)
        var barkTint = C(0xa67c58);
        var stakeTint = C(0x885c3a);
        // 9 logs stacked in natural 4-3-2 pyramid with varied radii, lengths, slight skew
        int[] rowCnt = { 4, 3, 2 };
        int logIdx = 0;
        for (int row = 0; row < rowCnt.Length; row++) {
            int cnt = rowCnt[row];
            for (int k = 0; k < cnt; k++) {
                float xOff = (k - (cnt - 1) * 0.5f) * 0.245f + (Hash(logIdx, 19f) - 0.5f) * 0.025f;
                float yPos = 0.115f + row * 0.195f + (Hash(19f, logIdx) - 0.5f) * 0.012f;
                float rad = 0.112f + 0.024f * Hash(logIdx, 37f);
                float lenF = 0.48f + 0.14f * Hash(37f, logIdx);
                float lenB = 0.46f + 0.12f * Hash(logIdx, 53f);
                var yaw = (Hash(53f, logIdx) - 0.5f) * 0.08f;
                var lDir = (fwd + right * yaw).normalized;
                var center = right * xOff + up * yPos;
                var tint = barkTint * (0.86f + 0.26f * Hash(logIdx, 71f));
                AddBarkBranch(new[] { center - lDir * lenB, center + up * 0.008f, center + lDir * lenF }, new[] { rad, rad * 0.98f, rad * 0.95f }, 12, 1.8f, tint, true, false, 150f + logIdx * 5f, true, 0f);
                logIdx++;
            }
        }
        // Loose log rolled off to the side
        var looseDir = (fwd + right * 0.36f).normalized;
        var looseC = right * 0.64f - fwd * 0.10f + up * 0.095f;
        AddBarkBranch(new[] { looseC - looseDir * 0.42f, looseC + looseDir * 0.44f }, new[] { 0.098f, 0.092f }, 10, 1.8f, barkTint * 1.05f, true, false, 201f, true, 0f);

        // Pair of driven wooden retaining stakes holding each side of the stack
        foreach (float sideSign in new[] { -1f, 1f }) {
            var sp = right * (sideSign * 0.53f) + fwd * 0.04f;
            AddBarkBranch(new[] { sp - up * 0.04f, sp + right * (sideSign * 0.03f) + up * 0.34f, sp + right * (sideSign * 0.06f) + up * 0.62f }, new[] { 0.048f, 0.044f, 0.038f }, 8, 1.5f, stakeTint, true, false, 210f + sideSign, false, 2f);
        }
        AddRock(-right * 0.66f - fwd * 0.24f + up * 0.06f, new UnityEngine.Vector3(0.16f, 0.11f, 0.14f), 33.4f, C(0x847e74), true);
        AddFernCluster(-fwd * 0.58f - right * 0.24f, 0.78f, 4.9f, 8);
    }

    string path = folder + "/" + names[item] + ".asset";
    var mesh = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(path);
    if (!mesh) { mesh = new UnityEngine.Mesh(); UnityEditor.AssetDatabase.CreateAsset(mesh, path); }
    mesh.Clear();
    mesh.SetVertices(v);
    mesh.SetNormals(n);
    mesh.SetUVs(0, uv);
    mesh.SetUVs(1, uv2);
    mesh.SetColors(colors);
    mesh.SetTriangles(t, 0);
    mesh.RecalculateBounds();
    UnityEditor.EditorUtility.SetDirty(mesh);
    UnityEditor.AssetDatabase.SaveAssetIfDirty(mesh);

    var child = root.Find(names[item]);
    if (!child) {
        child = new UnityEngine.GameObject(names[item], typeof(UnityEngine.MeshFilter), typeof(UnityEngine.MeshRenderer)).transform;
        child.SetParent(root, false);
    }
    child.position = ground(spots[item]);
    child.GetComponent<UnityEngine.MeshFilter>().sharedMesh = mesh;
    child.GetComponent<UnityEngine.MeshRenderer>().sharedMaterial = woodMat;
    UnityEditor.EditorUtility.SetDirty(child.gameObject);
    total += t.Count / 3;
}

UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
return new { root.childCount, total };

