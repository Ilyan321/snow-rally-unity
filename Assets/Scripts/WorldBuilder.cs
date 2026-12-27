using UnityEngine;

// Builds the snow valley in code on Play: terrain, village, pines, lake.
// Same layout as web version: 1.2 km valley, village centre, lake west, forest east.
public class WorldBuilder : MonoBehaviour
{
    public Material snowMaterial;
    public Material pineMaterial;
    public Material woodMaterial;

    void Start()
    {
        BuildTerrain();
        BuildVillage();
        BuildForest();
    }

    float Height(float x, float z)
    {
        float h = Mathf.PerlinNoise(x * 0.004f + 10f, z * 0.004f + 10f) * 14f;
        float edge = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) / 600f;
        h += Mathf.Pow(Mathf.Clamp01((edge - 0.55f) / 0.45f), 2f) * 130f; // mountain rim
        float lake = Vector2.Distance(new Vector2(x, z), new Vector2(-370, 60));
        h = Mathf.Lerp(-4f, h, Mathf.Clamp01((lake - 190f) / 90f)); // frozen lake basin
        float village = Vector2.Distance(new Vector2(x, z), Vector2.zero);
        h = Mathf.Lerp(0f, h, Mathf.Clamp01((village - 150f) / 90f)); // village plateau
        return h;
    }

    void BuildTerrain()
    {
        var data = new TerrainData { heightmapResolution = 257, size = new Vector3(1200, 160, 1200) };
        var heights = new float[257, 257];
        for (int y = 0; y < 257; y++)
            for (int x = 0; x < 257; x++)
                heights[y, x] = (Height(x / 256f * 1200f - 600f, y / 256f * 1200f - 600f) + 20f) / 160f;
        data.SetHeights(0, 0, heights);
        var terrain = Terrain.CreateTerrainGameObject(data);
        terrain.transform.position = new Vector3(-600, -20, -600);
        if (snowMaterial) terrain.GetComponent<Terrain>().materialTemplate = snowMaterial;
    }

    void BuildVillage()
    {
        var rng = new System.Random(42);
        for (int i = 0; i < 28; i++)
        {
            float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
            float radius = 45f + (float)rng.NextDouble() * 130f;
            var pos = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            var house = GameObject.CreatePrimitive(PrimitiveType.Cube);
            house.name = "Chalet";
            house.transform.position = pos + Vector3.up * 3f;
            house.transform.localScale = new Vector3(9, 6, 11);
            house.transform.rotation = Quaternion.Euler(0, (float)rng.NextDouble() * 180f, 0);
            if (woodMaterial) house.GetComponent<Renderer>().material = woodMaterial;
        }
    }

    void BuildForest()
    {
        var rng = new System.Random(7);
        for (int i = 0; i < 900; i++)
        {
            float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
            float radius = Mathf.Sqrt((float)rng.NextDouble()) * 235f;
            float x = 390f + Mathf.Cos(angle) * radius;
            float z = 170f + Mathf.Sin(angle) * radius;
            var pine = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pine.name = "Pine";
            float s = 0.85f + (float)rng.NextDouble() * 1.15f;
            pine.transform.position = new Vector3(x, Height(x, z) + 5f * s, z);
            pine.transform.localScale = new Vector3(3.4f * s, 5f * s, 3.4f * s);
            if (pineMaterial) pine.GetComponent<Renderer>().material = pineMaterial;
        }
    }
}
