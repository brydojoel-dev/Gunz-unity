// Gunz — M2. Town map, built procedurally at runtime like DuelHall.
// Big open Town, not just the hall: central stone plaza, four streets
// (N/S/E/W), a ring of buildings with varied heights and colours,
// grass ground and grass patches, perimeter walls so nobody goes out
// of the map. 120 x 120 m. Everything is Standard-shader primitives
// with colliders, so fighters stand on it and cannot leave it.
using UnityEngine;

namespace Gunz
{
    public class TownBuilder : MonoBehaviour
    {
        public float Size = 120f;
        public float WallHeight = 8f;

        // Team spawns (Clan War) and duel spawns.
        public Vector3[] TeamASpawns = new[]
        {
            new Vector3(-15f, 0f, 40f), new Vector3(-5f, 0f, 42f),
            new Vector3(5f, 0f, 42f), new Vector3(15f, 0f, 40f),
        };
        public Vector3[] TeamBSpawns = new[]
        {
            new Vector3(-15f, 0f, -40f), new Vector3(-5f, 0f, -42f),
            new Vector3(5f, 0f, -42f), new Vector3(15f, 0f, -40f),
        };
        public Vector3 PlayerSpawn = new Vector3(0f, 0f, 18f);
        public Vector3 BotSpawn = new Vector3(0f, 0f, -18f);

        private Material grassMat, plazaMat, streetMat, wallMat;
        private Material[] buildingMats;
        private Material roofMat;

        public void Build()
        {
            grassMat = MakeMat(new Color(0.25f, 0.45f, 0.20f));   // grass
            plazaMat = MakeMat(new Color(0.55f, 0.52f, 0.46f));   // stone plaza
            streetMat = MakeMat(new Color(0.35f, 0.33f, 0.30f));  // streets
            wallMat = MakeMat(new Color(0.50f, 0.46f, 0.40f));
            roofMat = MakeMat(new Color(0.45f, 0.22f, 0.16f));    // terracotta roofs
            buildingMats = new[]
            {
                MakeMat(new Color(0.75f, 0.68f, 0.55f)),
                MakeMat(new Color(0.65f, 0.60f, 0.70f)),
                MakeMat(new Color(0.80f, 0.72f, 0.60f)),
                MakeMat(new Color(0.55f, 0.50f, 0.45f)),
                MakeMat(new Color(0.70f, 0.62f, 0.50f)),
            };

            // Grass ground (whole map), then plaza + streets on top.
            AddBox("Grass", new Vector3(0f, -0.55f, 0f),
                new Vector3(Size, 1f, Size), grassMat);
            AddBox("Plaza", new Vector3(0f, -0.45f, 0f),
                new Vector3(34f, 0.9f, 34f), plazaMat);
            // Streets: N/S and E/W, 12 m wide, crossing at the plaza.
            AddBox("StreetNS", new Vector3(0f, -0.42f, 0f),
                new Vector3(12f, 0.85f, Size), streetMat);
            AddBox("StreetEW", new Vector3(0f, -0.42f, 0f),
                new Vector3(Size, 0.85f, 12f), streetMat);
            // Grass patches between buildings (slightly raised, green).
            AddBox("GrassPatch1", new Vector3(-38f, -0.40f, -38f),
                new Vector3(16f, 0.8f, 16f), grassMat);
            AddBox("GrassPatch2", new Vector3(38f, -0.40f, 38f),
                new Vector3(16f, 0.8f, 16f), grassMat);
            AddBox("GrassPatch3", new Vector3(38f, -0.40f, -38f),
                new Vector3(16f, 0.8f, 16f), grassMat);
            AddBox("GrassPatch4", new Vector3(-38f, -0.40f, 38f),
                new Vector3(16f, 0.8f, 16f), grassMat);

            // Perimeter walls — bounds, nobody leaves the Town.
            float h = Size / 2f;
            AddBox("WallNorth", new Vector3(0f, WallHeight / 2f, -h),
                new Vector3(Size + 2f, WallHeight, 1f), wallMat);
            AddBox("WallSouth", new Vector3(0f, WallHeight / 2f, h),
                new Vector3(Size + 2f, WallHeight, 1f), wallMat);
            AddBox("WallWest", new Vector3(-h, WallHeight / 2f, 0f),
                new Vector3(1f, WallHeight, Size), wallMat);
            AddBox("WallEast", new Vector3(h, WallHeight / 2f, 0f),
                new Vector3(1f, WallHeight, Size), wallMat);

            // Buildings: ring around the plaza, off the streets.
            // (x, z, width, depth, height, colour index)
            AddBuilding(-26f, -26f, 14f, 12f, 9f, 0);
            AddBuilding(26f, -26f, 14f, 12f, 12f, 1);
            AddBuilding(-26f, 26f, 14f, 12f, 7f, 2);
            AddBuilding(26f, 26f, 14f, 12f, 10f, 3);
            AddBuilding(-42f, 0f, 12f, 14f, 8f, 4);
            AddBuilding(42f, 0f, 12f, 14f, 11f, 0);
            AddBuilding(0f, -42f, 14f, 12f, 9f, 1);
            AddBuilding(0f, 42f, 14f, 12f, 8f, 2);
            AddBuilding(-42f, -42f, 12f, 12f, 6f, 3);
            AddBuilding(42f, -42f, 12f, 12f, 7f, 4);
            AddBuilding(-42f, 42f, 12f, 12f, 9f, 0);
            AddBuilding(42f, 42f, 12f, 12f, 6f, 1);
            AddBuilding(-26f, 0f, 10f, 12f, 7f, 2);
            AddBuilding(26f, 0f, 10f, 12f, 8f, 3);

            // Plaza fountain (centre landmark) + lamp posts.
            var fountain = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            fountain.name = "Fountain";
            fountain.transform.position = new Vector3(0f, 0.6f, 0f);
            fountain.transform.localScale = new Vector3(4f, 0.6f, 4f);
            fountain.GetComponent<Renderer>().material =
                MakeMat(new Color(0.55f, 0.65f, 0.75f));
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI / 2f + Mathf.PI / 4f;
                var lamp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                lamp.name = "Lamp";
                lamp.transform.position = new Vector3(Mathf.Cos(a) * 12f, 1.5f, Mathf.Sin(a) * 12f);
                lamp.transform.localScale = new Vector3(0.3f, 1.5f, 0.3f);
                lamp.GetComponent<Renderer>().material = MakeMat(new Color(0.2f, 0.2f, 0.2f));
            }
        }

        private void AddBuilding(float x, float z, float w, float d, float h, int matIdx)
        {
            var b = AddBox("Building", new Vector3(x, h / 2f, z),
                new Vector3(w, h, d), buildingMats[matIdx % buildingMats.Length]);
            // Roof: slightly wider flat slab on top.
            AddBox("Roof", new Vector3(x, h + 0.4f, z),
                new Vector3(w + 1f, 0.8f, d + 1f), roofMat);
            // Door: dark inset on the plaza-facing side.
            var door = AddBox("Door", new Vector3(x, 1.1f, z + (z >= 0 ? -d / 2f - 0.05f : d / 2f + 0.05f)),
                new Vector3(2f, 2.2f, 0.15f), MakeMat(new Color(0.15f, 0.10f, 0.08f)));
            door.transform.SetParent(b.transform, true);
        }

        private GameObject AddBox(string name, Vector3 pos, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().material = mat;
            return go;
        }

        private static Material MakeMat(Color c)
        {
            var mat = new Material(Shader.Find("Standard"));
            mat.color = c;
            return mat;
        }
    }
}
