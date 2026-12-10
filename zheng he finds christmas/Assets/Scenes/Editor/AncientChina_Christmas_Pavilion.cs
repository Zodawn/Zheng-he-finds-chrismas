using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class ChineseChristmasMapGenerator : MonoBehaviour
{
    [Header("Map Dimensions")]
    [Min(12)] public int mapSize = 40;
    public float cellSize = 2f;
    public float wallHeight = 4f;

    [Header("Festive Palette")]
    public Color snowGroundColor = new Color(0.93f, 0.96f, 1.0f);
    public Color stonePathColor = new Color(0.78f, 0.20f, 0.18f); // Festive crimson stone
    public Color pagodaWoodColor = new Color(0.45f, 0.08f, 0.08f); // Traditional dark crimson
    public Color roofGoldColor = new Color(0.88f, 0.68f, 0.15f);   // Holiday gold accent
    public Color lanternGlowColor = new Color(1.0f, 0.35f, 0.10f); // Warm lantern light
    public Color treeFoliageColor = new Color(0.08f, 0.34f, 0.16f); // Pine green

    [Header("Decor & Lighting")]
    public bool addLanternLights = true;
    public int treeCount = 14;
    public int randomSeed = 2026;

    private Transform _mapRoot;
    private readonly List<Vector2Int> _pathCells = new List<Vector2Int>();

    private void Start()
    {
        if (Application.isPlaying && (_mapRoot == null || _mapRoot.childCount == 0))
        {
            GenerateMap();
        }
    }

    [ContextMenu("Generate Map")]
    public void GenerateMap()
    {
        ClearMap();

        GameObject rootObj = new GameObject("ChineseChristmasMap_Generated");
        rootObj.transform.SetParent(transform, false);
        _mapRoot = rootObj.transform;

        Random.InitState(randomSeed);
        _pathCells.Clear();

        BuildGroundAndCourtyardPaths();
        BuildPerimeterWalls();
        BuildCenterPavilion();
        BuildLanternsAlongPaths();
        BuildFestiveTrees();
    }

    [ContextMenu("Clear Map")]
    public void ClearMap()
    {
        if (_mapRoot != null)
        {
            if (Application.isPlaying) Destroy(_mapRoot.gameObject);
            else DestroyImmediate(_mapRoot.gameObject);
        }

        // Also clean up any leftover child with the same name if re-entering play mode
        Transform existing = transform.Find("ChineseChristmasMap_Generated");
        if (existing != null)
        {
            if (Application.isPlaying) Destroy(existing.gameObject);
            else DestroyImmediate(existing.gameObject);
        }
    }

    private void BuildGroundAndCourtyardPaths()
    {
        float totalWidth = mapSize * cellSize;
        GameObject ground = CreatePrimitive(PrimitiveType.Cube, "SnowGround", _mapRoot);
        ground.transform.localPosition = new Vector3(0f, -0.25f, 0f);
        ground.transform.localScale = new Vector3(totalWidth, 0.5f, totalWidth);
        ApplyColor(ground, snowGroundColor);

        int half = mapSize / 2;

        // Cross-shaped ceremonial stone pathways leading to center plaza
        for (int i = -half + 2; i <= half - 2; i++)
        {
            CreatePathTile(0, i);
            CreatePathTile(i, 0);
        }

        // Central plaza (7x7 tiles)
        for (int x = -3; x <= 3; x++)
        {
            for (int z = -3; z <= 3; z++)
            {
                CreatePathTile(x, z);
            }
        }
    }

    private void CreatePathTile(int gx, int gz)
    {
        Vector2Int key = new Vector2Int(gx, gz);
        if (_pathCells.Contains(key)) return;
        _pathCells.Add(key);

        GameObject tile = CreatePrimitive(PrimitiveType.Cube, $"Path_{gx}_{gz}", _mapRoot);
        tile.transform.localPosition = GridToWorld(gx, gz, 0.03f);
        tile.transform.localScale = new Vector3(cellSize * 0.96f, 0.06f, cellSize * 0.96f);
        ApplyColor(tile, stonePathColor);
    }

    private void BuildPerimeterWalls()
    {
        Transform wallGroup = new GameObject("CourtyardWalls").transform;
        wallGroup.SetParent(_mapRoot, false);

        int half = mapSize / 2;
        float edgeCoord = half * cellSize;
        float span = mapSize * cellSize;

        // North, South, East, West walls with entrance gaps on North & South
        CreateWallSegment("Wall_East", new Vector3(edgeCoord, wallHeight * 0.5f, 0f), new Vector3(cellSize * 0.5f, wallHeight, span), wallGroup);
        CreateWallSegment("Wall_West", new Vector3(-edgeCoord, wallHeight * 0.5f, 0f), new Vector3(cellSize * 0.5f, wallHeight, span), wallGroup);

        float sideGapSpan = (span * 0.5f) - (cellSize * 2.5f);
        float gapOffset = (sideGapSpan * 0.5f) + (cellSize * 2.5f);

        CreateWallSegment("Wall_North_L", new Vector3(-gapOffset, wallHeight * 0.5f, edgeCoord), new Vector3(sideGapSpan, wallHeight, cellSize * 0.5f), wallGroup);
        CreateWallSegment("Wall_North_R", new Vector3(gapOffset, wallHeight * 0.5f, edgeCoord), new Vector3(sideGapSpan, wallHeight, cellSize * 0.5f), wallGroup);

        CreateWallSegment("Wall_South_L", new Vector3(-gapOffset, wallHeight * 0.5f, -edgeCoord), new Vector3(sideGapSpan, wallHeight, cellSize * 0.5f), wallGroup);
        CreateWallSegment("Wall_South_R", new Vector3(gapOffset, wallHeight * 0.5f, -edgeCoord), new Vector3(sideGapSpan, wallHeight, cellSize * 0.5f), wallGroup);
    }

    private void CreateWallSegment(string name, Vector3 pos, Vector3 scale, Transform parent)
    {
        GameObject wall = CreatePrimitive(PrimitiveType.Cube, name, parent);
        wall.transform.localPosition = pos;
        wall.transform.localScale = scale;
        ApplyColor(wall, pagodaWoodColor);

        // Gold/snow cap trim along top of wall
        GameObject cap = CreatePrimitive(PrimitiveType.Cube, name + "_Cap", parent);
        cap.transform.localPosition = pos + new Vector3(0f, scale.y * 0.5f + 0.15f, 0f);
        cap.transform.localScale = new Vector3(scale.x + 0.25f, 0.3f, scale.z + 0.25f);
        ApplyColor(cap, roofGoldColor);
    }

    private void BuildCenterPavilion()
    {
        Transform pav = new GameObject("CenterPavilion").transform;
        pav.SetParent(_mapRoot, false);

        // Raised stone platform
        GameObject baseStep = CreatePrimitive(PrimitiveType.Cylinder, "PavilionBase", pav);
        baseStep.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        baseStep.transform.localScale = new Vector3(cellSize * 3.2f, 0.3f, cellSize * 3.2f);
        ApplyColor(baseStep, stonePathColor);

        // 4 corner crimson pillars
        float pillarOffset = cellSize * 1.1f;
        float pillarHeight = 3.6f;
        Vector3[] corners =
        {
            new Vector3(-pillarOffset, pillarHeight * 0.5f + 0.6f, -pillarOffset),
            new Vector3( pillarOffset, pillarHeight * 0.5f + 0.6f, -pillarOffset),
            new Vector3(-pillarOffset, pillarHeight * 0.5f + 0.6f,  pillarOffset),
            new Vector3( pillarOffset, pillarHeight * 0.5f + 0.6f,  pillarOffset)
        };

        for (int i = 0; i < corners.Length; i++)
        {
            GameObject pillar = CreatePrimitive(PrimitiveType.Cylinder, $"Pillar_{i}", pav);
            pillar.transform.localPosition = corners[i];
            pillar.transform.localScale = new Vector3(0.45f, pillarHeight * 0.5f, 0.45f);
            ApplyColor(pillar, pagodaWoodColor);
        }

        // Tiered holiday-gold & snow-capped roof cones
        GameObject lowerRoof = CreatePrimitive(PrimitiveType.Cone, "LowerRoof", pav);
        lowerRoof.transform.localPosition = new Vector3(0f, 4.5f, 0f);
        lowerRoof.transform.localScale = new Vector3(cellSize * 3.6f, 1.3f, cellSize * 3.6f);
        ApplyColor(lowerRoof, roofGoldColor);

        GameObject upperRoof = CreatePrimitive(PrimitiveType.Cone, "UpperRoof", pav);
        upperRoof.transform.localPosition = new Vector3(0f, 5.7f, 0f);
        upperRoof.transform.localScale = new Vector3(cellSize * 2.2f, 1.4f, cellSize * 2.2f);
        ApplyColor(upperRoof, snowGroundColor);

        // Festive ornament finial at peak
        GameObject finial = CreatePrimitive(PrimitiveType.Sphere, "RoofFinial", pav);
        finial.transform.localPosition = new Vector3(0f, 7.2f, 0f);
        finial.transform.localScale = Vector3.one * 0.7f;
        ApplyColor(finial, stonePathColor);
    }

    private void BuildLanternsAlongPaths()
    {
        Transform lanternGroup = new GameObject("FestiveLanterns").transform;
        lanternGroup.SetParent(_mapRoot, false);

        int half = mapSize / 2;
        for (int i = -half + 3; i <= half - 3; i += 4)
        {
            CreateLantern(new Vector3(cellSize * 1.15f, 2.2f, i * cellSize), lanternGroup);
            CreateLantern(new Vector3(-cellSize * 1.15f, 2.2f, i * cellSize), lanternGroup);
            CreateLantern(new Vector3(i * cellSize, 2.2f, cellSize * 1.15f), lanternGroup);
            CreateLantern(new Vector3(i * cellSize, 2.2f, -cellSize * 1.15f), lanternGroup);
        }
    }

    private void CreateLantern(Vector3 worldPos, Transform parent)
    {
        GameObject lantern = CreatePrimitive(PrimitiveType.Sphere, "RedLantern", parent);
        lantern.transform.localPosition = worldPos;
        lantern.transform.localScale = new Vector3(0.65f, 0.85f, 0.65f);
        ApplyColor(lantern, lanternGlowColor);

        if (addLanternLights)
        {
            Light pointLight = lantern.AddComponent<Light>();
            pointLight.type = LightType.Point;
            pointLight.color = lanternGlowColor;
            pointLight.range = cellSize * 4.5f;
            pointLight.intensity = 2.5f;
        }
    }

    private void BuildFestiveTrees()
    {
        Transform treeGroup = new GameObject("ChristmasPineTrees").transform;
        treeGroup.SetParent(_mapRoot, false);

        int half = mapSize / 2 - 2;
        int placed = 0;
        int attempts = 0;

        while (placed < treeCount && attempts < treeCount * 20)
        {
            attempts++;
            int gx = Random.Range(-half, half + 1);
            int gz = Random.Range(-half, half + 1);

            // Keep clear of main paths and center plaza
            if (Mathf.Abs(gx) <= 4 || Mathf.Abs(gz) <= 4) continue;

            Vector3 pos = GridToWorld(gx, gz, 0f);
            CreatePineTree(pos, treeGroup, placed);
            placed++;
        }
    }

    private void CreatePineTree(Vector3 basePos, Transform parent, int index)
    {
        GameObject tree = new GameObject($"FestiveTree_{index}");
        tree.transform.SetParent(parent, false);
        tree.transform.localPosition = basePos;

        float scale = Random.Range(0.85f, 1.35f);

        GameObject trunk = CreatePrimitive(PrimitiveType.Cylinder, "Trunk", tree.transform);
        trunk.transform.localPosition = new Vector3(0f, 0.7f * scale, 0f);
        trunk.transform.localScale = new Vector3(0.35f * scale, 0.7f * scale, 0.35f * scale);
        ApplyColor(trunk, pagodaWoodColor);

        for (int tier = 0; tier < 3; tier++)
        {
            GameObject foliage = CreatePrimitive(PrimitiveType.Cone, $"Foliage_{tier}", tree.transform);
            float y = (1.6f + tier * 0.9f) * scale;
            float radius = (2.1f - tier * 0.45f) * scale;
            foliage.transform.localPosition = new Vector3(0f, y, 0f);
            foliage.transform.localScale = new Vector3(radius, 1.4f * scale, radius);
            ApplyColor(foliage, treeFoliageColor);
        }

        // Gold star/ornament topper
        GameObject topper = CreatePrimitive(PrimitiveType.Sphere, "GoldTopper", tree.transform);
        topper.transform.localPosition = new Vector3(0f, 4.6f * scale, 0f);
        topper.transform.localScale = Vector3.one * (0.35f * scale);
        ApplyColor(topper, roofGoldColor);
    }

    private Vector3 GridToWorld(int gx, int gz, float y)
    {
        return new Vector3(gx * cellSize, y, gz * cellSize);
    }

    private GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        return obj;
    }

    private void ApplyColor(GameObject obj, Color color)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend == null) return;

        // Works across Built-in Standard and URP Lit shaders
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = color;
        rend.sharedMaterial = mat;
    }
}