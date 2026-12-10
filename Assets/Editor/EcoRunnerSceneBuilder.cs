using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.IO;

public static class EcoRunnerSceneBuilder
{
    [MenuItem("EcoRunner/Criar cena jogável")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        string art = "Assets/Art/Sprites/";
        Sprite hero = Load(art + "hero.png"), enemy = Load(art + "enemy.png");
        Sprite coin = Load(art + "coin.png"), ground = Load(art + "ground.png");
        Sprite bg = Load(art + "forest_background.png");
        AudioClip music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/music_loop.wav");
        AudioClip jump = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/jump.wav");
        AudioClip hurt = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/hurt.wav");
        AudioClip collect = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/collect.wav");

        var manager = new GameObject("GameManager");
        var gm = manager.AddComponent<GameManager>();
        BuildBackground(bg);

        var canvas = new GameObject("Interface", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = .5f;
        if (!Object.FindObjectOfType<EventSystem>())
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        gm.hudText = MakeText("HUD", canvas.transform,
            "ECO RUNNER", 28, TextAnchor.MiddleCenter,
            new Vector2(.5f, 1), new Vector2(0, -25), new Vector2(1180, 65),
            new Color(.08f, .16f, .2f, .82f));
        Sprite heartSprite = Load(art + "heart_pixel.png");
        var heartGO = new GameObject("Coração pixel - vidas", typeof(RectTransform), typeof(Image));
        heartGO.transform.SetParent(canvas.transform, false);
        var heartRect = heartGO.GetComponent<RectTransform>();
        heartRect.anchorMin = heartRect.anchorMax = new Vector2(.04f, .93f);
        heartRect.pivot = new Vector2(0f, .5f);
        heartRect.anchoredPosition = Vector2.zero;
        heartRect.sizeDelta = new Vector2(42, 42);
        var heartImage = heartGO.GetComponent<Image>();
        heartImage.sprite = heartSprite;
        heartImage.preserveAspect = true;
        gm.livesText = MakeText("Vidas pixel", canvas.transform, "x 3", 25,
            TextAnchor.MiddleLeft, new Vector2(.075f, .93f), new Vector2(4, 0),
            new Vector2(90, 42), Color.clear);

        gm.gameOverPanel = MakePanel(canvas.transform, "FIM DE JOGO", "Você perdeu todas as vidas!", gm.Restart);
        gm.winPanel = MakePanel(canvas.transform, "VITÓRIA!", "A floresta foi salva!", gm.Restart);
        gm.gameOverPanel.SetActive(false);
        gm.winPanel.SetActive(false);

        GameObject player = SpriteObject("Player", hero, new Vector2(1, 1.55f), new Vector2(1.35f, 1.35f), 2);
        player.tag = "Player";
        var rb = player.AddComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.gravityScale = 3.2f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var capsule = player.AddComponent<CapsuleCollider2D>();
        capsule.size = new Vector2(.58f, .82f);
        capsule.offset = new Vector2(0f, .03f);
        var pc = player.AddComponent<PlayerController2D>();
        var check = new GameObject("GroundCheck");
        check.transform.SetParent(player.transform);
        check.transform.localPosition = new Vector3(0, -.49f, 0);
        pc.groundCheck = check.transform;
        pc.groundLayer = LayerMask.GetMask("Default");
        pc.audioSource = player.AddComponent<AudioSource>();
        pc.jumpClip = null; pc.hurtClip = null;
        pc.animator = player.AddComponent<Animator>();
        pc.animator.runtimeAnimatorController = CreateAnimatorController();
        pc.projectileSprite = coin;
        Sprite weaponSprite = Load(art + "blaster_pixel.png");
        var weapon = new GameObject("Arma pixel");
        weapon.transform.SetParent(player.transform, false);
        weapon.transform.localPosition = new Vector3(.34f, .02f, 0);
        weapon.transform.localScale = new Vector3(.42f, .42f, 1);
        var weaponRenderer = weapon.AddComponent<SpriteRenderer>();
        weaponRenderer.sprite = weaponSprite;
        weaponRenderer.sortingOrder = 4;
        var musicObject = new GameObject("Trilha sonora - música de fundo");
        var musicSource = musicObject.AddComponent<AudioSource>();
        var musicPlayer = musicObject.AddComponent<BackgroundMusicPlayer>();
        musicPlayer.music = music;
        musicPlayer.volume = .32f;
        if (music == null) Debug.LogError("Trilha music_loop.wav não foi encontrada em Assets/Audio.");

        // Piso contínuo de segurança na área inicial. Os blocos visuais permanecem
        // separados, mas o personagem sempre encontra uma superfície física sólida.
        var startFloor = new GameObject("Colisor contínuo - início");
        startFloor.transform.position = new Vector2(2.5f, 0f);
        var startFloorCollider = startFloor.AddComponent<BoxCollider2D>();
        startFloorCollider.size = new Vector2(10f, 1f);
        startFloor.layer = LayerMask.NameToLayer("Default");

        // Caminho simplificado: plataformas largas e baixas para saltos acessíveis.
        Platform(ground, 0, 0, 10);
        Platform(ground, 10, 0, 9);
        Platform(ground, 19, 0, 10);
        Platform(ground, 5, 1.0f, 3);
        Platform(ground, 13, 1.0f, 3);
        Platform(ground, 21, 1.0f, 3);

        Coin(coin, 3, 1.8f); Coin(coin, 6.2f, 2.0f); Coin(coin, 9, 1.8f);
        Coin(coin, 12, 1.8f); Coin(coin, 15, 2.0f); Coin(coin, 18, 1.8f);
        Coin(coin, 21, 1.8f); Coin(coin, 24, 2.0f); Coin(coin, 27, 1.8f);

        // Escada interativa: atravesse a área e use W/S ou setas para subir/descer.
        EnsureTag("Ladder");
        var ladder = SpriteObject("Escada", Load(art + "ladder.png"), new Vector2(6, 1.25f), new Vector2(1.1f, 2.5f), 1);
        ladder.tag = "Ladder";
        var ladderTrigger = ladder.AddComponent<BoxCollider2D>();
        ladderTrigger.isTrigger = true; ladderTrigger.size = new Vector2(.7f, 1.8f);

        var foe = SpriteObject("Inimigo", enemy, new Vector2(15, 1.15f), new Vector2(1.45f, 1.45f), 2);
        foe.AddComponent<BoxCollider2D>();
        var patrol = foe.AddComponent<EnemyPatrol>();
        patrol.speed = 1.1f; patrol.distance = 1.4f;
        foe.AddComponent<EnemyHealth>();

        var exit = SpriteObject("Portal de saída", coin, new Vector2(27, 1.5f), new Vector2(1.8f, 1.8f), 2);
        var exitCollider = exit.AddComponent<CircleCollider2D>();
        exitCollider.isTrigger = true;
        exit.AddComponent<ExitDoor>();

        var kill = new GameObject("Zona de queda");
        kill.transform.position = new Vector3(13, -5, 0);
        var killCollider = kill.AddComponent<BoxCollider2D>();
        killCollider.isTrigger = true;
        killCollider.size = new Vector2(60, 1);
        kill.AddComponent<KillZone>();

        Camera cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = 6.0f;
        cam.transform.position = new Vector3(1, 4.5f, -10);
        var follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.smooth = 6;

        BuildTouchControls(canvas.transform, pc);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Fase1_Floresta.unity");
        // Duas variações de cenário para compor a progressão em três fases.
        string baseScene = File.ReadAllText("Assets/Scenes/Fase1_Floresta.unity");
        string forestGuid = AssetDatabase.AssetPathToGUID(art + "forest_background.png");
        string caveGuid = AssetDatabase.AssetPathToGUID(art + "cave_background.png");
        string volcanoGuid = AssetDatabase.AssetPathToGUID(art + "volcano_background.png");
        File.WriteAllText("Assets/Scenes/Fase2_Caverna.unity", baseScene.Replace(forestGuid, caveGuid));
        File.WriteAllText("Assets/Scenes/Fase3_Vulcao.unity", baseScene.Replace(forestGuid, volcanoGuid));
        EditorBuildSettings.scenes = new[] {
            new EditorBuildSettingsScene("Assets/Scenes/Fase1_Floresta.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Fase2_Caverna.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Fase3_Vulcao.unity", true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("EcoRunner", "Cena criada! Abra Assets/Scenes/Fase1_Floresta.unity e pressione Play. Fases 2 e 3 são variações de cenário.", "OK");
    }


    static void EnsureTag(string tagName) {
        var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0];
        var manager = new SerializedObject(asset);
        var tags = manager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tagName) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tagName;
        manager.ApplyModifiedProperties();
    }

    static AudioSource camAudioSource() {
        var cam = Camera.main;
        var source = cam.GetComponent<AudioSource>();
        return source ? source : cam.gameObject.AddComponent<AudioSource>();
    }


    static RuntimeAnimatorController CreateAnimatorController() {
        if (!AssetDatabase.IsValidFolder("Assets/Animations")) AssetDatabase.CreateFolder("Assets", "Animations");
        AnimationClip idle = MakeBobClip("Idle", 0.05f, 1.4f);
        AnimationClip run = MakeBobClip("Run", 0.13f, 8f);
        AnimationClip jump = MakeBobClip("Jump", 0.02f, 0f);
        const string controllerPath = "Assets/Animations/Player.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
            AssetDatabase.DeleteAsset(controllerPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        var sm = controller.layers[0].stateMachine;
        var idleState = sm.AddState("Idle"); idleState.motion = idle;
        var runState = sm.AddState("Run"); runState.motion = run;
        var jumpState = sm.AddState("Jump"); jumpState.motion = jump;
        sm.defaultState = idleState;
        var toRun = idleState.AddTransition(runState); toRun.hasExitTime=false; toRun.AddCondition(AnimatorConditionMode.Greater, .1f, "Speed");
        var toIdle = runState.AddTransition(idleState); toIdle.hasExitTime=false; toIdle.AddCondition(AnimatorConditionMode.Less, .1f, "Speed");
        var idleJump = idleState.AddTransition(jumpState); idleJump.hasExitTime=false; idleJump.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
        var runJump = runState.AddTransition(jumpState); runJump.hasExitTime=false; runJump.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
        var landIdle = jumpState.AddTransition(idleState); landIdle.hasExitTime=false; landIdle.AddCondition(AnimatorConditionMode.If, 0, "Grounded"); landIdle.AddCondition(AnimatorConditionMode.Less, .1f, "Speed");
        var landRun = jumpState.AddTransition(runState); landRun.hasExitTime=false; landRun.AddCondition(AnimatorConditionMode.If, 0, "Grounded"); landRun.AddCondition(AnimatorConditionMode.Greater, .1f, "Speed");
        EditorUtility.SetDirty(controller); AssetDatabase.SaveAssets();
        return controller;
    }
    static AnimationClip MakeBobClip(string name, float amplitude, float frequency) {
        // Não animar Transform raiz: o Rigidbody2D controla posição e física.
        var clip = new AnimationClip();
        clip.name = name;
        clip.frameRate = 12;
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = name != "Jump";
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        string path = "Assets/Animations/" + name + ".anim";
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(path) != null)
            AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static Sprite Load(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null && File.Exists(path))
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
                sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
        }
        if (sprite == null) Debug.LogError("Sprite não encontrado ou não importado como Sprite: " + path);
        return sprite;
    }

    static GameObject SpriteObject(string name, Sprite sprite, Vector2 pos, Vector2 scale, int order)
    {
        var go = new GameObject(name);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        go.transform.position = pos;
        go.transform.localScale = scale;
        return go;
    }

    static void BuildBackground(Sprite sprite)
    {
        var bg = SpriteObject("Cenário - floresta", sprite, new Vector2(13.5f, 5), new Vector2(29, 16.3f), -10);
    }

    static void Platform(Sprite sprite, float x, float y, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var block = SpriteObject("Bloco de chão", sprite, new Vector2(x + i, y), Vector2.one, 0);
            var platformCollider = block.AddComponent<BoxCollider2D>();
            platformCollider.size = new Vector2(1f, 1f);
            block.layer = LayerMask.NameToLayer("Default");
        }
    }

    static void Coin(Sprite sprite, float x, float y)
    {
        var go = SpriteObject("Moeda", sprite, new Vector2(x, y), new Vector2(.8f, .8f), 3);
        var collider = go.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = .42f;
        var collectible = go.AddComponent<Collectible>();
        collectible.collectClip = null;
    }

    static Text MakeText(string name, Transform parent, string value, int size,
        TextAnchor anchor, Vector2 anchorPoint, Vector2 position, Vector2 dimensions, Color background)
    {
        // Image e Text são ambos componentes Graphic: não podem coexistir no mesmo GameObject.
        // O objeto externo desenha o fundo; um filho separado desenha o texto.
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchorPoint;
        rect.pivot = anchorPoint;
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;

        var image = go.GetComponent<Image>();
        image.color = background;
        image.raycastTarget = background.a > 0.01f;

        var textObject = new GameObject("Texto", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(go.transform, false);
        var textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        var text = textObject.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = anchor;
        text.raycastTarget = false;
        return text;
    }

    static GameObject MakePanel(Transform parent, string title, string subtitle, UnityEngine.Events.UnityAction restart)
    {
        var panel = new GameObject(title, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.sizeDelta = new Vector2(520, 300);
        panel.GetComponent<Image>().color = new Color(.035f, .09f, .12f, .95f);
        MakeText("Título", panel.transform, title, 42, TextAnchor.MiddleCenter,
            new Vector2(.5f, .78f), Vector2.zero, new Vector2(480, 70), Color.clear);
        MakeText("Mensagem", panel.transform, subtitle, 23, TextAnchor.MiddleCenter,
            new Vector2(.5f, .53f), Vector2.zero, new Vector2(480, 55), Color.clear);

        Text label = MakeText("Reiniciar", panel.transform, "JOGAR NOVAMENTE", 23,
            TextAnchor.MiddleCenter, new Vector2(.5f, .22f), Vector2.zero,
            new Vector2(300, 62), new Color(.12f, .55f, .35f, 1));
        // O botão fica no objeto externo que contém a imagem de fundo.
        var buttonObject = label.transform.parent.gameObject;
        var buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.raycastTarget = true;
        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(restart);
        return panel;
    }

    static void BuildTouchControls(Transform parent, PlayerController2D player)
    {
        TouchButton(parent, "◀", new Vector2(.08f, .13f), new Vector2(100, 90),
            () => player.SetMove(-1), () => player.SetMove(0));
        TouchButton(parent, "▶", new Vector2(.19f, .13f), new Vector2(100, 90),
            () => player.SetMove(1), () => player.SetMove(0));
        TouchButton(parent, "PULAR", new Vector2(.82f, .13f), new Vector2(125, 82),
            () => player.Jump(), () => { });
        TouchButton(parent, "ATIRAR", new Vector2(.91f, .28f), new Vector2(105, 58),
            () => player.Shoot(), () => { });
        TouchButton(parent, "SUBIR", new Vector2(.70f, .25f), new Vector2(92, 58),
            () => player.SetClimb(1), () => player.SetClimb(0));
        TouchButton(parent, "DESCER", new Vector2(.70f, .08f), new Vector2(92, 58),
            () => player.SetClimb(-1), () => player.SetClimb(0));
        TouchButton(parent, "CORRER", new Vector2(.84f, .28f), new Vector2(108, 58),
            () => player.SetRun(true), () => player.SetRun(false));
    }

    static void TouchButton(Transform parent, string label, Vector2 anchor, Vector2 size,
        UnityEngine.Events.UnityAction down, UnityEngine.Events.UnityAction up)
    {
        var go = new GameObject("Controle " + label, typeof(RectTransform), typeof(Image), typeof(EventTrigger));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        go.GetComponent<Image>().color = new Color(.04f, .16f, .19f, .72f);
        go.GetComponent<Image>().raycastTarget = true;
        var text = MakeText("Texto", go.transform, label, 24, TextAnchor.MiddleCenter,
            new Vector2(.5f, .5f), Vector2.zero, size, Color.clear);
        var trigger = go.GetComponent<EventTrigger>();
        trigger.triggers = new List<EventTrigger.Entry>();
        var press = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        press.callback.AddListener((data) => down());
        trigger.triggers.Add(press);
        var release = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        release.callback.AddListener((data) => up());
        trigger.triggers.Add(release);
    }
}
