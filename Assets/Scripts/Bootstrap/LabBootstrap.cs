using UnityEngine;

namespace AutoLab.Lab
{
    [DefaultExecutionOrder(-100)]
    public sealed class LabBootstrap : MonoBehaviour
    {
        private const float RoomWidth = 14f;
        private const float RoomDepth = 10f;
        private const float WallHeight = 5f;

        private Transform runtimeRoot;
        private Material floorMaterial;
        private Material wallMaterial;
        private Material frameMaterial;
        private Material equipmentMaterial;
        private Material accentMaterial;

        private void Awake()
        {
            BuildLab();
        }

        private void BuildLab()
        {
            runtimeRoot = new GameObject("LabRuntime").transform;
            runtimeRoot.SetParent(transform, false);

            floorMaterial = CreateMaterial(new Color(0.18f, 0.2f, 0.22f));
            wallMaterial = CreateMaterial(new Color(0.62f, 0.65f, 0.68f));
            frameMaterial = CreateMaterial(new Color(0.08f, 0.1f, 0.12f));
            equipmentMaterial = CreateMaterial(new Color(0.28f, 0.31f, 0.34f));
            accentMaterial = CreateMaterial(new Color(0.08f, 0.42f, 0.7f));

            BuildRoom();
            BuildRig();
            BuildComputerDesk();
            BuildEquipmentShelf();
            BuildPlayer();
            BuildLighting();
        }

        private void BuildRoom()
        {
            CreateCube("Floor", new Vector3(0f, -0.1f, 0f), new Vector3(RoomWidth, 0.2f, RoomDepth), floorMaterial);
            CreateCube("BackWall", new Vector3(0f, WallHeight * 0.5f, RoomDepth * 0.5f), new Vector3(RoomWidth, WallHeight, 0.2f), wallMaterial);
            CreateCube("FrontWall", new Vector3(0f, WallHeight * 0.5f, -RoomDepth * 0.5f), new Vector3(RoomWidth, WallHeight, 0.2f), wallMaterial);
            CreateCube("LeftWall", new Vector3(-RoomWidth * 0.5f, WallHeight * 0.5f, 0f), new Vector3(0.2f, WallHeight, RoomDepth), wallMaterial);
            CreateCube("RightWall", new Vector3(RoomWidth * 0.5f, WallHeight * 0.5f, 0f), new Vector3(0.2f, WallHeight, RoomDepth), wallMaterial);
            CreateCube("FrontWorkZone", new Vector3(0f, 0.01f, -2.8f), new Vector3(11f, 0.02f, 2.4f), CreateMaterial(new Color(0.24f, 0.28f, 0.31f)));
            CreateCube("RearServiceAisle", new Vector3(1f, 0.015f, 3.6f), new Vector3(8.5f, 0.02f, 1.7f), CreateMaterial(new Color(0.12f, 0.25f, 0.3f)));
        }

        private void BuildRig()
        {
            var rigRoot = new GameObject("MainRig").transform;
            rigRoot.SetParent(runtimeRoot, false);
            rigRoot.position = new Vector3(1f, 0f, 1.7f);

            CreateCube("RigBase", new Vector3(0f, 0.15f, 0f), new Vector3(5.8f, 0.3f, 1.5f), frameMaterial, rigRoot);
            CreateCube("RigTop", new Vector3(0f, 2.7f, 0f), new Vector3(5.8f, 0.18f, 1.5f), frameMaterial, rigRoot);

            foreach (float x in new[] { -2.7f, 2.7f })
            {
                CreateCube("RigPost", new Vector3(x, 1.4f, -0.6f), new Vector3(0.18f, 2.8f, 0.18f), frameMaterial, rigRoot);
                CreateCube("RigPost", new Vector3(x, 1.4f, 0.6f), new Vector3(0.18f, 2.8f, 0.18f), frameMaterial, rigRoot);
            }

            CreateCube("Instrument", new Vector3(-1.25f, 1.55f, -0.78f), new Vector3(1.4f, 0.75f, 0.22f), equipmentMaterial, rigRoot, true);
            CreateCube("CenterDisplay", new Vector3(0.35f, 1.5f, -0.78f), new Vector3(1.3f, 0.85f, 0.22f), accentMaterial, rigRoot, true);
            CreateCube("CDC", new Vector3(1.75f, 1.35f, -0.78f), new Vector3(1.05f, 0.55f, 0.22f), equipmentMaterial, rigRoot, true);
            CreateCube("PowerSupply", new Vector3(-1.7f, 0.82f, 0.1f), new Vector3(1.1f, 0.5f, 0.7f), equipmentMaterial, rigRoot, true);
            CreateCube("CANInterface", new Vector3(0.1f, 0.82f, 0.1f), new Vector3(0.8f, 0.35f, 0.5f), accentMaterial, rigRoot, true);
            CreateCube("CableTray", new Vector3(1.6f, 0.72f, 0.2f), new Vector3(1.8f, 0.12f, 0.55f), frameMaterial, rigRoot, true);
        }

        private void BuildComputerDesk()
        {
            var deskRoot = new GameObject("ComputerDesk").transform;
            deskRoot.SetParent(runtimeRoot, false);
            deskRoot.position = new Vector3(-3.7f, 0f, -2.7f);

            CreateCube("DeskTop", new Vector3(0f, 1.05f, 0f), new Vector3(2.4f, 0.14f, 1.1f), frameMaterial, deskRoot);
            CreateCube("DeskLeg", new Vector3(-0.95f, 0.5f, -0.35f), new Vector3(0.12f, 1f, 0.12f), frameMaterial, deskRoot);
            CreateCube("DeskLeg", new Vector3(0.95f, 0.5f, -0.35f), new Vector3(0.12f, 1f, 0.12f), frameMaterial, deskRoot);
            CreateCube("DeskLeg", new Vector3(-0.95f, 0.5f, 0.35f), new Vector3(0.12f, 1f, 0.12f), frameMaterial, deskRoot);
            CreateCube("DeskLeg", new Vector3(0.95f, 0.5f, 0.35f), new Vector3(0.12f, 1f, 0.12f), frameMaterial, deskRoot);
            CreateCube("Monitor", new Vector3(0f, 1.8f, 0.16f), new Vector3(1.5f, 0.9f, 0.12f), accentMaterial, deskRoot, true);
            CreateCube("MonitorStand", new Vector3(0f, 1.42f, 0.16f), new Vector3(0.12f, 0.55f, 0.12f), frameMaterial, deskRoot);
            CreateCube("Keyboard", new Vector3(0f, 1.15f, -0.18f), new Vector3(1f, 0.04f, 0.35f), equipmentMaterial, deskRoot);
        }

        private void BuildEquipmentShelf()
        {
            var shelfRoot = new GameObject("EquipmentShelf").transform;
            shelfRoot.SetParent(runtimeRoot, false);
            shelfRoot.position = new Vector3(5f, 0f, 0.4f);

            CreateCube("ShelfTop", new Vector3(0f, 2.6f, 0f), new Vector3(1.3f, 0.15f, 0.8f), frameMaterial, shelfRoot);
            CreateCube("ShelfMiddle", new Vector3(0f, 1.45f, 0f), new Vector3(1.3f, 0.12f, 0.8f), frameMaterial, shelfRoot);
            CreateCube("ShelfBase", new Vector3(0f, 0.2f, 0f), new Vector3(1.3f, 0.18f, 0.8f), frameMaterial, shelfRoot);
            CreateCube("ShelfPost", new Vector3(-0.55f, 1.4f, -0.3f), new Vector3(0.12f, 2.8f, 0.12f), frameMaterial, shelfRoot);
            CreateCube("ShelfPost", new Vector3(0.55f, 1.4f, -0.3f), new Vector3(0.12f, 2.8f, 0.12f), frameMaterial, shelfRoot);
            CreateCube("CableBox", new Vector3(0f, 1.8f, 0f), new Vector3(0.8f, 0.45f, 0.45f), equipmentMaterial, shelfRoot, true);
        }

        private void BuildPlayer()
        {
            var player = new GameObject("Player");
            player.transform.SetParent(runtimeRoot, false);
            player.transform.position = new Vector3(-3.7f, 0.1f, -4f);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.3f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            player.AddComponent<FirstPersonController>();

            var cameraObject = new GameObject("PlayerCamera");
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<InteractionRaycaster>();
        }

        private void BuildLighting()
        {
            RenderSettings.ambientLight = new Color(0.35f, 0.38f, 0.42f);
            var lightObject = new GameObject("MainLight");
            lightObject.transform.SetParent(runtimeRoot, false);
            lightObject.transform.position = new Vector3(0f, 4.5f, -1f);
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
        }

        private GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material, Transform parent = null, bool interactable = false)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent == null ? runtimeRoot : parent, false);
            cube.transform.localPosition = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;

            if (interactable)
            {
                cube.AddComponent<InteractableTarget>();
            }

            return cube;
        }

        private static Material CreateMaterial(Color color)
        {
            var shader = Shader.Find("Standard");
            var material = new Material(shader) { color = color };
            return material;
        }
    }
}
