using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace NeonBreach
{
    /// <summary>Creates a self-contained demo level so no external art assets are required.</summary>
    [ExecuteAlways]
    public sealed class GameBootstrap : MonoBehaviour
    {
        private static readonly Color[] ZoneColors =
        {
            new Color(0.08f, 0.19f, 0.27f), new Color(0.17f, 0.12f, 0.28f), new Color(0.27f, 0.10f, 0.13f)
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create()
        {
            if (FindFirstObjectByType<GameBootstrap>() != null) return;
            new GameObject("--- Game Bootstrap ---").AddComponent<GameBootstrap>();
        }

        private void OnEnable()
        {
            if (!Application.isPlaying) CreateEditorPreview();
        }

        private void CreateEditorPreview()
        {
            const string previewName = "--- Scene Preview (press Play) ---";
            if (GameObject.Find(previewName) != null) return;
            GameObject root = new GameObject(previewName) { hideFlags = HideFlags.DontSave };
            CreatePreviewBlock(root.transform, "Zone 1 - Arrival", new Vector3(0f, -0.12f, 0f), new Vector3(20f, .2f, 18f), ZoneColors[0]);
            CreatePreviewBlock(root.transform, "Zone 2 - Security", new Vector3(22f, -0.12f, 0f), new Vector3(20f, .2f, 18f), ZoneColors[1]);
            CreatePreviewBlock(root.transform, "Zone 3 - Evacuation", new Vector3(44f, -0.12f, 0f), new Vector3(20f, .2f, 18f), ZoneColors[2]);
            CreatePreviewBlock(root.transform, "Gate A", new Vector3(11f, 2f, 0f), new Vector3(1f, 4f, 5.5f), new Color(.15f, .9f, .82f));
            CreatePreviewBlock(root.transform, "Gate B", new Vector3(33f, 2f, 0f), new Vector3(1f, 4f, 5.5f), new Color(.15f, .9f, .82f));
            CreatePreviewBlock(root.transform, "Evacuation Beacon", new Vector3(48f, 1f, 0f), new Vector3(3f, 2f, 3f), new Color(.2f, .95f, .7f));
        }

        private static void CreatePreviewBlock(Transform parent, string objectName, Vector3 position, Vector3 scale, Color color)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = objectName; block.transform.SetParent(parent); block.transform.localPosition = position; block.transform.localScale = scale;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
            block.GetComponent<Collider>().enabled = false; block.GetComponent<Renderer>().sharedMaterial = new Material(shader) { color = color };
        }

        private IEnumerator Start()
        {
            if (!Application.isPlaying) yield break;
            Application.targetFrameRate = 90;
            CreateLight();
            CreateLevel();
            PlayerController player = CreatePlayer();
            GameHud hud = CreateHud(player);
            GameFlow flow = gameObject.AddComponent<GameFlow>();
            flow.Initialize(player, hud);
            CreateMinimap(player.transform, hud);
            CreateGameplay(player, flow);
            yield return null;
            flow.ShowMenu();
        }

        private void CreateLight()
        {
            GameObject sun = new GameObject("Directional Light");
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
        }

        private void CreateLevel()
        {
            CreatePrimitive(PrimitiveType.Plane, "Ground", new Vector3(22f, 0f, 0f), new Vector3(8f, 1f, 2f), new Color(0.07f, 0.08f, 0.1f));
            for (int zone = 0; zone < 3; zone++)
            {
                float x = zone * 22f;
                CreatePrimitive(PrimitiveType.Cube, "Zone " + (zone + 1) + " Floor", new Vector3(x, -0.11f, 0f), new Vector3(20f, 0.2f, 18f), ZoneColors[zone]);
                CreateWall(new Vector3(x, 2f, 9f), new Vector3(20f, 4f, 0.5f));
                CreateWall(new Vector3(x, 2f, -9f), new Vector3(20f, 4f, 0.5f));
                if (zone == 0) CreateWall(new Vector3(-10f, 2f, 0f), new Vector3(0.5f, 4f, 18f));
                if (zone == 2) CreateWall(new Vector3(54f, 2f, 0f), new Vector3(0.5f, 4f, 18f));
                for (int i = 0; i < 4; i++)
                {
                    float z = -6f + i * 4f;
                    CreatePrimitive(PrimitiveType.Cube, "Cover", new Vector3(x - 5f + (i % 2) * 10f, 1f, z), new Vector3(2.5f, 2f, 1.2f), new Color(0.16f, 0.18f, 0.21f));
                }
            }
            CreateDoor(new Vector3(11f, 2f, 0f), "Door A", 1);
            CreateDoor(new Vector3(33f, 2f, 0f), "Door B", 2);
            GameObject beacon = CreatePrimitive(PrimitiveType.Cylinder, "Evacuation Beacon", new Vector3(48f, 1.5f, 0f), new Vector3(2.2f, 1.5f, 2.2f), new Color(0.2f, 0.95f, 0.7f));
            beacon.GetComponent<Collider>().isTrigger = true;
            beacon.AddComponent<ExitZone>();
        }

        private void CreateDoor(Vector3 position, string label, int requiredCards)
        {
            GameObject door = CreatePrimitive(PrimitiveType.Cube, label, position, new Vector3(1f, 4f, 5.5f), new Color(0.15f, 0.9f, 0.82f));
            door.GetComponent<Collider>().isTrigger = true;
            SlidingDoor controller = door.AddComponent<SlidingDoor>();
            controller.RequiredCards = requiredCards;
        }

        private void CreateWall(Vector3 position, Vector3 scale) => CreatePrimitive(PrimitiveType.Cube, "Wall", position, scale, new Color(0.09f, 0.11f, 0.14f));

        private GameObject CreatePrimitive(PrimitiveType type, string objectName, Vector3 position, Vector3 scale, Color color)
        {
            GameObject result = GameObject.CreatePrimitive(type);
            result.name = objectName;
            result.transform.SetPositionAndRotation(position, Quaternion.identity);
            result.transform.localScale = scale;
            Renderer renderer = result.GetComponent<Renderer>();
            renderer.material.color = color;
            return result;
        }

        private PlayerController CreatePlayer()
        {
            GameObject player = new GameObject("--- Player ---");
            player.transform.position = new Vector3(-6f, 1f, 0f);
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 1.8f; character.radius = 0.38f; character.center = new Vector3(0f, 0.9f, 0f);
            Health health = player.AddComponent<Health>();
            health.Configure(120, Faction.Player);
            PlayerController controller = player.AddComponent<PlayerController>();
            controller.SetHealth(health);
            player.AddComponent<PlayerInventory>();
            player.AddComponent<WeaponController>();
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Player Body"; body.transform.SetParent(player.transform); body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.GetComponent<Collider>().enabled = false; body.GetComponent<Renderer>().material.color = new Color(0.16f, 0.7f, 1f);
            GameObject camera = new GameObject("Third Person Camera");
            camera.tag = "MainCamera"; camera.AddComponent<Camera>(); camera.AddComponent<AudioListener>();
            camera.AddComponent<ThirdPersonCamera>().Initialize(player.transform);
            return controller;
        }

        private void CreateGameplay(PlayerController player, GameFlow flow)
        {
            SpawnEnemy(new Vector3(4f, 1f, -4f), EnemyArchetype.Shooter, player, flow);
            SpawnEnemy(new Vector3(6f, 1f, 5f), EnemyArchetype.Charger, player, flow);
            SpawnEnemy(new Vector3(25f, 1f, -5f), EnemyArchetype.Shooter, player, flow);
            SpawnEnemy(new Vector3(28f, 1f, 4f), EnemyArchetype.Charger, player, flow);
            SpawnEnemy(new Vector3(46f, 1f, -4f), EnemyArchetype.Shooter, player, flow);
            SpawnEnemy(new Vector3(49f, 1f, 4f), EnemyArchetype.Charger, player, flow);
            CreatePickup(new Vector3(-3f, 0.7f, 4f), PickupType.Medkit, 30);
            CreatePickup(new Vector3(8f, 0.7f, -6f), PickupType.Keycard, 1);
            CreatePickup(new Vector3(25f, 0.7f, 6f), PickupType.Keycard, 1);
            CreatePickup(new Vector3(42f, 0.7f, 0f), PickupType.Ammo, 25);
            CreateBarrel(new Vector3(18f, 1f, 0f)); CreateBarrel(new Vector3(40f, 1f, -2f));
            flow.SetRemainingEnemies(6);
        }

        private void SpawnEnemy(Vector3 position, EnemyArchetype type, PlayerController player, GameFlow flow)
        {
            GameObject enemy = GameObject.CreatePrimitive(type == EnemyArchetype.Shooter ? PrimitiveType.Capsule : PrimitiveType.Cube);
            enemy.name = type + " Enemy"; enemy.transform.position = position; enemy.transform.localScale = type == EnemyArchetype.Shooter ? Vector3.one : new Vector3(1.2f, 1.8f, 1.2f);
            enemy.GetComponent<Renderer>().material.color = type == EnemyArchetype.Shooter ? new Color(1f, 0.35f, 0.2f) : new Color(0.95f, 0.15f, 0.65f);
            Health health = enemy.AddComponent<Health>(); health.Configure(type == EnemyArchetype.Shooter ? 70 : 110, Faction.Enemy);
            EnemyBrain brain = enemy.AddComponent<EnemyBrain>(); brain.Initialize(type, player.transform, health, flow);
        }

        private void CreatePickup(Vector3 position, PickupType type, int amount)
        {
            GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Sphere); pickup.name = type + " Pickup"; pickup.transform.position = position; pickup.transform.localScale = Vector3.one * 0.7f;
            pickup.GetComponent<Renderer>().material.color = type == PickupType.Medkit ? Color.green : type == PickupType.Keycard ? Color.yellow : Color.cyan;
            Collider trigger = pickup.GetComponent<Collider>(); trigger.isTrigger = true;
            pickup.AddComponent<Pickup>().Configure(type, amount);
        }

        private void CreateBarrel(Vector3 position)
        {
            GameObject barrel = CreatePrimitive(PrimitiveType.Cylinder, "Explosive Barrel", position, new Vector3(0.8f, 1.1f, 0.8f), new Color(1f, 0.45f, 0.05f));
            Health health = barrel.AddComponent<Health>(); health.Configure(20, Faction.Neutral); barrel.AddComponent<ExplosiveBarrel>();
        }

        private GameHud CreateHud(PlayerController player)
        {
            if (FindFirstObjectByType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            GameObject canvasObject = new GameObject("--- UI ---", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            GameHud hud = canvasObject.AddComponent<GameHud>(); hud.Initialize(player);
            return hud;
        }

        private void CreateMinimap(Transform target, GameHud hud)
        {
            GameObject mapCameraObject = new GameObject("Minimap Camera");
            Camera mapCamera = mapCameraObject.AddComponent<Camera>(); mapCamera.orthographic = true; mapCamera.orthographicSize = 14f; mapCamera.clearFlags = CameraClearFlags.SolidColor; mapCamera.backgroundColor = new Color(0.02f, 0.05f, 0.09f);
            mapCamera.targetTexture = new RenderTexture(256, 256, 16); mapCamera.targetTexture.Create();
            mapCameraObject.AddComponent<MinimapCamera>().Initialize(target);
            hud.SetMinimap(mapCamera.targetTexture);
        }
    }
}
