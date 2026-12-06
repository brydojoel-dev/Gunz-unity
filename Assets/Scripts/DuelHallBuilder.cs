// Gunz — fresh Unity restart, M1.
// Duel Hall, built procedurally at runtime (no Editor needed to lay it
// out — the scene file only holds the bootstrap + camera + light).
//   Floor 60 x 60 m, walls 6 m high, proper bounds — nobody goes out.
//   8 pillars like the original: 4 inner r 2.0 m, 4 outer r 2.3 m,
//   all 11 m high, with base + cap.
//   Spawn points: player south, bot north, 20 m apart, facing each other.
using UnityEngine;

namespace Gunz
{
    public class DuelHallBuilder : MonoBehaviour
    {
        public float FloorSize = 60f;
        public float WallHeight = 6f;
        public float WallThickness = 1f;

        public Vector3 PlayerSpawn = new Vector3(0f, 0f, 20f);
        public Vector3 BotSpawn = new Vector3(0f, 0f, -20f);

        // Clan War team spawns (south = team 0, north = team 1).
        public Vector3[] TeamASpawns = new[]
        {
            new Vector3(-15f, 0f, 20f), new Vector3(-5f, 0f, 22f),
            new Vector3(5f, 0f, 22f), new Vector3(15f, 0f, 20f),
        };
        public Vector3[] TeamBSpawns = new[]
        {
            new Vector3(-15f, 0f, -20f), new Vector3(-5f, 0f, -22f),
            new Vector3(5f, 0f, -22f), new Vector3(15f, 0f, -20f),
        };

        private Material floorMat;
        private Material wallMat;
        private Material pillarMat;

        public void Build()
        {
            floorMat = MakeMat(new Color(0.45f, 0.42f, 0.38f)); // stone plaza
            wallMat = MakeMat(new Color(0.55f, 0.50f, 0.44f));
            pillarMat = MakeMat(new Color(0.72f, 0.68f, 0.58f));

            // Floor (with a collider so fighters stand on it).
            AddBox("Floor", new Vector3(0f, -0.5f, 0f),
                new Vector3(FloorSize, 1f, FloorSize), floorMat);

            // Walls on all four sides — bounds, nobody leaves the map.
            float h = FloorSize / 2f;
            AddBox("WallNorth", new Vector3(0f, WallHeight / 2f, -h),
                new Vector3(FloorSize + WallThickness * 2f, WallHeight, WallThickness), wallMat);
            AddBox("WallSouth", new Vector3(0f, WallHeight / 2f, h),
                new Vector3(FloorSize + WallThickness * 2f, WallHeight, WallThickness), wallMat);
            AddBox("WallWest", new Vector3(-h, WallHeight / 2f, 0f),
                new Vector3(WallThickness, WallHeight, FloorSize), wallMat);
            AddBox("WallEast", new Vector3(h, WallHeight / 2f, 0f),
                new Vector3(WallThickness, WallHeight, FloorSize), wallMat);

            // Pillars: 4 inner (r 2.0) at +-12 m, 4 outer (r 2.3) at +-24 m.
            AddPillar(new Vector3(-12f, 0f, -12f), GameConstants.PillarRadiusInner);
            AddPillar(new Vector3(12f, 0f, -12f), GameConstants.PillarRadiusInner);
            AddPillar(new Vector3(-12f, 0f, 12f), GameConstants.PillarRadiusInner);
            AddPillar(new Vector3(12f, 0f, 12f), GameConstants.PillarRadiusInner);
            AddPillar(new Vector3(-24f, 0f, -24f), GameConstants.PillarRadiusOuter);
            AddPillar(new Vector3(24f, 0f, -24f), GameConstants.PillarRadiusOuter);
            AddPillar(new Vector3(-24f, 0f, 24f), GameConstants.PillarRadiusOuter);
            AddPillar(new Vector3(24f, 0f, 24f), GameConstants.PillarRadiusOuter);
        }

        private void AddPillar(Vector3 pos, float radius)
        {
            float h = GameConstants.PillarHeight;
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "Pillar";
            pillar.transform.SetParent(transform, false);
            pillar.transform.position = pos + Vector3.up * (h / 2f);
            pillar.transform.localScale = new Vector3(radius * 2f, h / 2f, radius * 2f);
            pillar.GetComponent<Renderer>().material = pillarMat;
            // Base + cap, like the original hall.
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseObj.name = "PillarBase";
            baseObj.transform.SetParent(transform, false);
            baseObj.transform.position = pos + Vector3.up * 0.5f;
            baseObj.transform.localScale = new Vector3(radius * 2f + 1f, 0.5f, radius * 2f + 1f);
            baseObj.GetComponent<Renderer>().material = pillarMat;
            var cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cap.name = "PillarCap";
            cap.transform.SetParent(transform, false);
            cap.transform.position = pos + Vector3.up * (h - 0.5f);
            cap.transform.localScale = new Vector3(radius * 2f + 1f, 0.5f, radius * 2f + 1f);
            cap.GetComponent<Renderer>().material = pillarMat;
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
            // Built-in Render Pipeline only. The project has NO URP
            // Render Pipeline Asset assigned (no ProjectSettings.asset /
            // GraphicsSettings at all), so the URP Lit shader does NOT
            // render under the default Built-in pipeline — that is what
            // made the Duel Hall black on the phone in Build #3. The URP
            // package was removed from Packages/manifest.json in v3 for
            // the same reason. Standard always renders here.
            var shader = Shader.Find("Standard");
            var mat = new Material(shader);
            mat.color = c;
            return mat;
        }
    }
}
