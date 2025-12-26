using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using ZeroSum.Player;
using ZeroSum.Debugging;
using ZeroSum.Combat;

namespace ZeroSum.Editor
{
    /// <summary>
    /// Editor script untuk auto-setup Project Zero Sum scene.
    /// Akses via menu: Zero Sum > Setup Scene
    /// </summary>
    public class ZeroSumSetup : EditorWindow
    {
        private static string PLAYER_TAG = "Player";
        
        [MenuItem("Zero Sum/Setup Complete Scene")]
        public static void SetupCompleteScene()
        {
            if (!EditorUtility.DisplayDialog("Setup Scene",
                "This will create:\n" +
                "- Prototyping Box (Floor + Walls)\n" +
                "- Player with all components\n" +
                "- Debug Canvas\n" +
                "- Combat Style assets\n\n" +
                "Continue?", "Yes", "Cancel"))
            {
                return;
            }
            
            CreatePrototypingBox();
            CreatePlayer();
            CreateDebugCanvas();
            CreateCombatAssets();
            SetupCamera();
            
            EditorUtility.DisplayDialog("Setup Complete", 
                "Scene setup complete!\n\n" +
                "Next steps:\n" +
                "1. Assign 'InputSystem_Actions' to PlayerController\n" +
                "2. Assign 'DefaultStyle' to PlayerController\n" +
                "3. Press Play to test!", "OK");
        }
        
        [MenuItem("Zero Sum/Create Prototyping Box")]
        public static void CreatePrototypingBox()
        {
            // Parent object
            GameObject arena = new GameObject("PrototypingBox");
            
            // Floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.parent = arena.transform;
            floor.transform.localPosition = new Vector3(0, -0.5f, 0);
            floor.transform.localScale = new Vector3(20, 1, 20);
            floor.layer = LayerMask.NameToLayer("Default");
            
            // Create dark material
            Material floorMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            floorMat.color = new Color(0.15f, 0.15f, 0.15f);
            floor.GetComponent<Renderer>().material = floorMat;
            
            // Walls
            CreateWall(arena.transform, "WallFront", new Vector3(0, 2, 10), new Vector3(20, 5, 1));
            CreateWall(arena.transform, "WallBack", new Vector3(0, 2, -10), new Vector3(20, 5, 1));
            CreateWall(arena.transform, "WallLeft", new Vector3(-10, 2, 0), new Vector3(1, 5, 20));
            CreateWall(arena.transform, "WallRight", new Vector3(10, 2, 0), new Vector3(1, 5, 20));
            
            Debug.Log("[ZeroSum Setup] Prototyping Box created!");
            
            Undo.RegisterCreatedObjectUndo(arena, "Create Prototyping Box");
        }
        
        private static void CreateWall(Transform parent, string name, Vector3 position, Vector3 scale)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.parent = parent;
            wall.transform.localPosition = position;
            wall.transform.localScale = scale;
            
            Material wallMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            wallMat.color = new Color(0.2f, 0.2f, 0.25f);
            wall.GetComponent<Renderer>().material = wallMat;
        }
        
        [MenuItem("Zero Sum/Create Player")]
        public static void CreatePlayer()
        {
            // Check if player already exists
            GameObject existingPlayer = GameObject.FindGameObjectWithTag(PLAYER_TAG);
            if (existingPlayer != null)
            {
                Debug.LogWarning("[ZeroSum Setup] Player already exists!");
                Selection.activeGameObject = existingPlayer;
                return;
            }
            
            // Create player capsule
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0, 1, 0);
            player.tag = PLAYER_TAG;
            
            // Remove default collider (CharacterController will handle collision)
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            
            // Add CharacterController
            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.5f;
            cc.center = new Vector3(0, 1, 0);
            cc.slopeLimit = 45f;
            cc.stepOffset = 0.3f;
            cc.skinWidth = 0.08f;
            
            // Add PlayerController
            PlayerController playerController = player.AddComponent<PlayerController>();
            
            // Add StateGizmos
            StateGizmos gizmos = player.AddComponent<StateGizmos>();
            
            // Apply cyan material untuk visual identity
            Material playerMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            playerMat.color = new Color(0.2f, 0.8f, 0.9f); // Cyan
            player.GetComponent<Renderer>().material = playerMat;
            
            Debug.Log("[ZeroSum Setup] Player created! Assign InputActionAsset dan CombatStyle di Inspector.");
            
            Undo.RegisterCreatedObjectUndo(player, "Create Player");
            Selection.activeGameObject = player;
        }
        
        [MenuItem("Zero Sum/Create Debug Canvas")]
        public static void CreateDebugCanvas()
        {
            // Check if already exists
            DebugUI existingDebug = Object.FindObjectOfType<DebugUI>();
            if (existingDebug != null)
            {
                Debug.LogWarning("[ZeroSum Setup] Debug Canvas already exists!");
                Selection.activeGameObject = existingDebug.gameObject;
                return;
            }
            
            // Create Canvas
            GameObject canvasObj = new GameObject("DebugCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // Create Text
            GameObject textObj = new GameObject("StateText");
            textObj.transform.SetParent(canvasObj.transform, false);
            
            RectTransform rectTransform = textObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 1);
            rectTransform.anchorMax = new Vector2(0, 1);
            rectTransform.pivot = new Vector2(0, 1);
            rectTransform.anchoredPosition = new Vector2(20, -20);
            rectTransform.sizeDelta = new Vector2(400, 200);
            
            // Try to add TextMeshPro, fallback to legacy Text
            TextMeshProUGUI tmpText = textObj.AddComponent<TextMeshProUGUI>();
            tmpText.fontSize = 24;
            tmpText.color = Color.white;
            tmpText.alignment = TextAlignmentOptions.TopLeft;
            tmpText.text = "State: Initializing...";
            
            // Add DebugUI script
            DebugUI debugUI = canvasObj.AddComponent<DebugUI>();
            
            // Try to find and assign player
            PlayerController player = Object.FindObjectOfType<PlayerController>();
            if (player != null)
            {
                // Use SerializedObject to set private serialized fields
                SerializedObject so = new SerializedObject(debugUI);
                so.FindProperty("playerController").objectReferenceValue = player;
                so.FindProperty("stateText").objectReferenceValue = tmpText;
                so.ApplyModifiedProperties();
            }
            
            Debug.Log("[ZeroSum Setup] Debug Canvas created!");
            
            Undo.RegisterCreatedObjectUndo(canvasObj, "Create Debug Canvas");
        }
        
        [MenuItem("Zero Sum/Create Combat Assets")]
        public static void CreateCombatAssets()
        {
            string assetPath = "Assets/Data/CombatStyles";
            
            // Create directory if not exists
            if (!AssetDatabase.IsValidFolder("Assets/Data"))
            {
                AssetDatabase.CreateFolder("Assets", "Data");
            }
            if (!AssetDatabase.IsValidFolder(assetPath))
            {
                AssetDatabase.CreateFolder("Assets/Data", "CombatStyles");
            }
            
            // Create Move Data assets
            MoveDataSO jab = CreateMoveData("Light1_Jab", "Jab", 10, 3, 2, 8);
            MoveDataSO cross = CreateMoveData("Light2_Cross", "Cross", 12, 4, 3, 10);
            MoveDataSO hook = CreateMoveData("Light3_Hook", "Hook", 15, 5, 4, 12);
            
            // Create Combat Style
            CombatStyleSO style = ScriptableObject.CreateInstance<CombatStyleSO>();
            style.styleName = "Street Brawler";
            style.baseSpeedModifier = 1f;
            style.baseDamageModifier = 1f;
            style.moveset = new System.Collections.Generic.List<MoveDataSO> { jab, cross, hook };
            
            AssetDatabase.CreateAsset(style, $"{assetPath}/DefaultStyle.asset");
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            Debug.Log("[ZeroSum Setup] Combat assets created at Assets/Data/CombatStyles/");
            
            // Select the style
            Selection.activeObject = style;
        }
        
        private static MoveDataSO CreateMoveData(string fileName, string moveName, int damage, 
            int startup, int active, int recovery)
        {
            string assetPath = "Assets/Data/CombatStyles";
            
            MoveDataSO move = ScriptableObject.CreateInstance<MoveDataSO>();
            move.moveName = moveName;
            move.damage = damage;
            move.hitboxSize = new Vector3(1f, 1f, 1f);
            move.hitboxOffset = new Vector3(0.7f, 0f, 0f);
            move.startupFrames = startup;
            move.activeFrames = active;
            move.recoveryFrames = recovery;
            
            AssetDatabase.CreateAsset(move, $"{assetPath}/{fileName}.asset");
            
            return move;
        }
        
        [MenuItem("Zero Sum/Setup Camera")]
        public static void SetupCamera()
        {
            // Find main camera
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
                camObj.tag = "MainCamera";
            }
            
            // Position camera for side view
            mainCam.transform.position = new Vector3(0, 5, -10);
            mainCam.transform.rotation = Quaternion.Euler(20, 0, 0);
            
            // Try to add Cinemachine Brain
            var brainType = System.Type.GetType("Cinemachine.CinemachineBrain, Cinemachine");
            if (brainType != null && mainCam.GetComponent(brainType) == null)
            {
                mainCam.gameObject.AddComponent(brainType);
            }
            
            // Try to create Virtual Camera
            CreateCinemachineVCam();
            
            Debug.Log("[ZeroSum Setup] Camera configured!");
        }
        
        private static void CreateCinemachineVCam()
        {
            // Check if Cinemachine is available
            var vcamType = System.Type.GetType("Cinemachine.CinemachineVirtualCamera, Cinemachine");
            if (vcamType == null)
            {
                Debug.LogWarning("[ZeroSum Setup] Cinemachine not found. Skipping virtual camera creation.");
                return;
            }
            
            // Check if vcam already exists
            var existingVCam = Object.FindObjectOfType(vcamType);
            if (existingVCam != null)
            {
                Debug.Log("[ZeroSum Setup] Virtual Camera already exists.");
                return;
            }
            
            // Create virtual camera
            GameObject vcamObj = new GameObject("CM vcam Player");
            var vcam = vcamObj.AddComponent(vcamType);
            
            // Set position
            vcamObj.transform.position = new Vector3(0, 5, -10);
            
            // Try to set Follow target
            PlayerController player = Object.FindObjectOfType<PlayerController>();
            if (player != null)
            {
                var followProp = vcamType.GetProperty("Follow");
                if (followProp != null)
                {
                    followProp.SetValue(vcam, player.transform);
                }
            }
            
            Undo.RegisterCreatedObjectUndo(vcamObj, "Create Virtual Camera");
            Debug.Log("[ZeroSum Setup] Cinemachine Virtual Camera created!");
        }
        
        [MenuItem("Zero Sum/Auto-Assign References")]
        public static void AutoAssignReferences()
        {
            // Find player
            PlayerController player = Object.FindObjectOfType<PlayerController>();
            if (player == null)
            {
                Debug.LogError("[ZeroSum Setup] Player not found!");
                return;
            }
            
            // Find and assign InputActionAsset
            string[] guids = AssetDatabase.FindAssets("InputSystem_Actions t:InputActionAsset");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                var inputAsset = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(path);
                
                SerializedObject so = new SerializedObject(player);
                so.FindProperty("inputActions").objectReferenceValue = inputAsset;
                so.ApplyModifiedProperties();
                
                Debug.Log("[ZeroSum Setup] InputActionAsset assigned!");
            }
            
            // Find and assign CombatStyle
            string[] styleGuids = AssetDatabase.FindAssets("DefaultStyle t:CombatStyleSO");
            if (styleGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(styleGuids[0]);
                var style = AssetDatabase.LoadAssetAtPath<CombatStyleSO>(path);
                
                SerializedObject so = new SerializedObject(player);
                so.FindProperty("combatStyle").objectReferenceValue = style;
                so.ApplyModifiedProperties();
                
                Debug.Log("[ZeroSum Setup] CombatStyle assigned!");
            }
            
            // Find and assign DebugUI references
            DebugUI debugUI = Object.FindObjectOfType<DebugUI>();
            if (debugUI != null)
            {
                SerializedObject so = new SerializedObject(debugUI);
                so.FindProperty("playerController").objectReferenceValue = player;
                
                TextMeshProUGUI tmpText = Object.FindObjectOfType<TextMeshProUGUI>();
                if (tmpText != null)
                {
                    so.FindProperty("stateText").objectReferenceValue = tmpText;
                }
                
                so.ApplyModifiedProperties();
                Debug.Log("[ZeroSum Setup] DebugUI references assigned!");
            }
            
            // Assign StateGizmos reference
            StateGizmos gizmos = player.GetComponent<StateGizmos>();
            if (gizmos != null)
            {
                SerializedObject so = new SerializedObject(gizmos);
                so.FindProperty("playerController").objectReferenceValue = player;
                so.ApplyModifiedProperties();
            }
            
            Debug.Log("[ZeroSum Setup] All references auto-assigned!");
            EditorUtility.DisplayDialog("Auto-Assign Complete", 
                "All references have been assigned!\n\nPress Play to test the game.", "OK");
        }
    }
}
