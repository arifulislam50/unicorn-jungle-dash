using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UnicornJungle
{
    /// <summary>
    /// Starts the game automatically in any scene (no setup needed: just press Play).
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (GameManager.Instance != null) return;
            var go = new GameObject("Unicorn Jungle Dash");
            go.AddComponent<GameManager>();
        }
    }

    public enum GameState { Title, Levels, Shop, Playing, Paused, GameOver, Complete }

    /// <summary>
    /// The whole game: camera, lighting per level, game loop, scoring and all screens.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        public static readonly string[] SkinNames = { "Snow", "Bubblegum", "Lavender", "Midnight" };
        public static readonly int[] SkinPrices = { 0, 200, 400, 800 };
        public static readonly Color[] SkinColors =
        {
            LevelTheme.Hex("fff7fb"), LevelTheme.Hex("ffc2e3"), LevelTheme.Hex("cbb6ff"), LevelTheme.Hex("2c2448"),
        };

        GameState state;
        GameArt art;
        Camera cam;
        Light sun;
        World world;
        UnicornController uni;
        LevelTheme theme;
        int level;

        // run stats
        float distance, startX, deadTimer, time, powerMsgTime;
        int runCrystals, runFruits, score;

        // UI
        Canvas canvas;
        RectTransform title, levels, shop, hud, pause, over, complete;
        Text hudScore, hudCrystals, hudLevel, hudPower, hudHint, titleCrystals;
        Image hudBar;
        Text overScore, overInfo, completeInfo, completeTitle;
        Button soundButton, nextButton;
        readonly List<Button> levelButtons = new List<Button>();
        readonly List<Button> skinButtons = new List<Button>();
        Text shopCrystals;
        const float BarWidth = 640f;

        void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.AutoRotation;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;

            art = Resources.Load<GameArt>("GameArt");
            Sfx.Init(gameObject);
            UIKit.Init();
            SetupCamera();
            BuildUI();
            ShowTitle();
        }

        // ---------------- camera, light, sky ----------------

        void SetupCamera()
        {
            cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            cam.fieldOfView = 48f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 200f;
            cam.transform.rotation = Quaternion.Euler(6f, 0, 0);

            var lightGo = new GameObject("Sun");
            lightGo.transform.SetParent(transform, false);
            sun = lightGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.6f;
        }

        void ApplyTheme(LevelTheme th)
        {
            sun.color = th.sun;
            sun.intensity = th.sunIntensity;
            sun.transform.rotation = Quaternion.Euler(th.sunAngles);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(th.skyTop, th.ambient, 0.5f);
            RenderSettings.ambientEquatorColor = th.ambient;
            RenderSettings.ambientGroundColor = th.ground;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = th.fog;
            RenderSettings.fogStartDistance = 22f;
            RenderSettings.fogEndDistance = 75f;

            // Sky: your own skybox from GameArt, else the procedural sky created by the editor setup, else a flat color.
            Material sky = art != null && art.skybox != null ? art.skybox : null;
            if (sky == null)
            {
                var proc = Resources.Load<Material>("JungleSky");
                if (proc != null)
                {
                    sky = new Material(proc);
                    if (sky.HasProperty("_SkyTint")) sky.SetColor("_SkyTint", th.skyTop);
                    if (sky.HasProperty("_GroundColor")) sky.SetColor("_GroundColor", th.ground);
                    if (sky.HasProperty("_Exposure")) sky.SetFloat("_Exposure", Mathf.Clamp(th.sunIntensity * th.sunIntensity * 1.1f, 0.15f, 1.4f));
                    if (sky.HasProperty("_AtmosphereThickness")) sky.SetFloat("_AtmosphereThickness", th.sunAngles.x < 25f ? 2.2f : 1.0f);
                }
            }
            if (sky != null)
            {
                RenderSettings.skybox = sky;
                RenderSettings.sun = sun;
                cam.clearFlags = CameraClearFlags.Skybox;
            }
            else
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = th.skyHorizon;
            }
        }

        // ---------------- run lifecycle ----------------

        void BuildLevel(int lv, bool playable)
        {
            ClearLevel();
            level = Mathf.Clamp(lv, 0, LevelTheme.All.Length - 1);
            theme = LevelTheme.All[level];
            ApplyTheme(theme);
            world = new World(transform, theme, art, 1000 + level * 77 + (playable ? Random.Range(0, 9999) : 0));

            var u = new GameObject("Player");
            u.transform.SetParent(transform, false);
            uni = u.AddComponent<UnicornController>();
            uni.world = world;
            uni.theme = theme;
            uni.Build(art, SkinColors[Mathf.Clamp(SaveData.SelectedSkin, 0, SkinColors.Length - 1)]);
            uni.transform.position = new Vector3(0, 0, 0);
            uni.speed = playable ? theme.startSpeed : 0f;
            startX = 0f;
            world.Generate(0f);
            world.StartWeather(cam.transform);
            PlaceCamera(true);
        }

        void ClearLevel()
        {
            if (world != null) world.Destroy();
            world = null;
            if (uni != null) Destroy(uni.gameObject);
            uni = null;
        }

        public void StartLevel(int lv)
        {
            BuildLevel(lv, true);
            distance = 0; runCrystals = 0; runFruits = 0; score = 0; deadTimer = 0; time = 0; powerMsgTime = 0;
            hudLevel.text = "Level " + (level + 1) + " · " + theme.name;
            hudHint.text = "TAP to jump · TAP again to double jump · HOLD to fly";
            hudHint.gameObject.SetActive(true);
            Show(hud);
            state = GameState.Playing;
        }

        void PlaceCamera(bool snap)
        {
            if (uni == null) return;
            Vector3 p = uni.transform.position;
            float y = Mathf.Clamp(p.y + 2.2f, 0.8f, 5.5f);
            Vector3 target = new Vector3(p.x + 4.5f, y, -13.5f);
            cam.transform.position = snap ? target : new Vector3(target.x, Mathf.Lerp(cam.transform.position.y, target.y, Time.deltaTime * 3f), target.z);
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            time += dt;
            if (world != null)
            {
                world.Generate(cam.transform.position.x);
                world.Animate(dt, time, cam.transform.position, uni != null ? uni.transform.position.x : 0f);
            }

            if (InputHelper.BackPressed()) OnBack();

            if (state != GameState.Playing || uni == null) return;

            float progress = Mathf.Clamp01(uni.transform.position.x / theme.length);
            uni.speed = Mathf.Lerp(theme.startSpeed, theme.maxSpeed, progress);
            int c, f;
            string power;
            uni.Tick(dt, InputHelper.PressedInGame, InputHelper.Held, out c, out f, out power);
            runCrystals += c;
            runFruits += f;
            if (power != null) { hudPower.text = power + "!"; powerMsgTime = 2f; }
            powerMsgTime -= dt;
            hudPower.gameObject.SetActive(powerMsgTime > 0f);
            if (time > 4f) hudHint.gameObject.SetActive(false);

            distance = Mathf.Max(distance, uni.transform.position.x - startX);
            score = (int)distance + runCrystals * 10 + runFruits * 50;
            hudScore.text = score.ToString("N0");
            hudCrystals.text = runCrystals.ToString();
            UIKit.SetBar(hudBar, progress, BarWidth);

            if (!uni.dead) PlaceCamera(false);

            if (uni.dead)
            {
                deadTimer += dt;
                if (deadTimer > 1.2f) EndRun(false);
            }
            else if (uni.transform.position.x >= theme.length)
            {
                EndRun(true);
            }
        }

        void EndRun(bool won)
        {
            SaveData.Crystals += runCrystals + runFruits * 5;
            SaveData.SetBest(level, score);
            if (won)
            {
                int reward = theme.unlockReward;
                SaveData.Crystals += reward;
                if (level + 1 > SaveData.UnlockedLevel && level + 1 < LevelTheme.All.Length) SaveData.UnlockedLevel = level + 1;
                bool last = level == LevelTheme.All.Length - 1;
                completeTitle.text = last ? "You beat the jungle!" : "Level Complete!";
                completeInfo.text = "Score " + score.ToString("N0") + "\n+" + (runCrystals + runFruits * 5 + reward) + " crystals";
                nextButton.gameObject.SetActive(!last);
                Sfx.Play(Sfx.Win);
                uni.speed = 0f;
                Show(complete);
                state = GameState.Complete;
            }
            else
            {
                overScore.text = score.ToString("N0");
                overInfo.text = "Best " + SaveData.Best(level).ToString("N0") + "   ·   +" + (runCrystals + runFruits * 5) + " crystals";
                Show(over);
                state = GameState.GameOver;
            }
        }

        void OnBack()
        {
            switch (state)
            {
                case GameState.Playing: Pause(); break;
                case GameState.Paused: Resume(); break;
                case GameState.Levels:
                case GameState.Shop: ShowTitle(); break;
                case GameState.GameOver:
                case GameState.Complete: ShowLevels(); break;
            }
        }

        void Pause()
        {
            if (state != GameState.Playing) return;
            state = GameState.Paused;
            Time.timeScale = 0f;
            pause.gameObject.SetActive(true);
        }

        void Resume()
        {
            Time.timeScale = 1f;
            pause.gameObject.SetActive(false);
            state = GameState.Playing;
        }

        // ---------------- screens ----------------

        void Show(RectTransform screen)
        {
            Time.timeScale = 1f;
            foreach (var s in new[] { title, levels, shop, hud, pause, over, complete })
                s.gameObject.SetActive(s == screen);
        }

        void ShowTitle()
        {
            if (state == GameState.Playing || state == GameState.Paused || uni == null || state == GameState.GameOver || state == GameState.Complete)
                BuildLevel(SaveData.UnlockedLevel, false);
            titleCrystals.text = SaveData.Crystals.ToString("N0");
            UIKit.SetButtonText(soundButton, SaveData.Sound ? "Sound: ON" : "Sound: OFF");
            Show(title);
            state = GameState.Title;
        }

        void ShowLevels()
        {
            if (uni == null || state == GameState.GameOver || state == GameState.Complete) BuildLevel(SaveData.UnlockedLevel, false);
            for (int i = 0; i < levelButtons.Count; i++)
            {
                bool open = i <= SaveData.UnlockedLevel;
                var th = LevelTheme.All[i];
                levelButtons[i].interactable = open;
                UIKit.SetButtonText(levelButtons[i], (i + 1) + "\n" + th.name + "\n" + (open ? "Best " + SaveData.Best(i).ToString("N0") : "Locked"));
            }
            Show(levels);
            state = GameState.Levels;
        }

        void ShowShop()
        {
            RefreshShop();
            Show(shop);
            state = GameState.Shop;
        }

        void RefreshShop()
        {
            shopCrystals.text = SaveData.Crystals.ToString("N0");
            for (int i = 0; i < skinButtons.Count; i++)
            {
                string status = SaveData.SelectedSkin == i ? "Selected" : SaveData.OwnsSkin(i) ? "Tap to use" : SkinPrices[i] + " crystals";
                UIKit.SetButtonText(skinButtons[i], SkinNames[i] + "\n" + status);
            }
        }

        void OnSkin(int i)
        {
            if (!SaveData.OwnsSkin(i))
            {
                if (SaveData.Crystals < SkinPrices[i]) return;
                SaveData.Crystals -= SkinPrices[i];
                SaveData.BuySkin(i);
                Sfx.Play(Sfx.Power);
            }
            SaveData.SelectedSkin = i;
            RefreshShop();
            BuildLevel(level, false);
        }

        void BuildUI()
        {
            canvas = UIKit.MakeCanvas(transform);
            var root = canvas.transform;
            Vector2 C = new Vector2(0.5f, 0.5f), TL = new Vector2(0, 1), TR = new Vector2(1, 1), T = new Vector2(0.5f, 1), B = new Vector2(0.5f, 0);

            // ----- title -----
            title = UIKit.Full("Title", root);
            UIKit.Label(title, "Unicorn", 150, Color.white, T, new Vector2(0, -170), new Vector2(1400, 180));
            UIKit.Label(title, "JUNGLE DASH", 120, UIKit.Gold, T, new Vector2(0, -320), new Vector2(1400, 160));
            UIKit.Button(title, "PLAY", UIKit.Pink, C, new Vector2(0, -40), new Vector2(520, 150), ShowLevels, 72);
            UIKit.Button(title, "Unicorns", UIKit.Purple, C, new Vector2(-280, -230), new Vector2(420, 110), ShowShop);
            soundButton = UIKit.Button(title, "Sound: ON", UIKit.Blue, C, new Vector2(280, -230), new Vector2(420, 110), () =>
            {
                SaveData.Sound = !SaveData.Sound;
                UIKit.SetButtonText(soundButton, SaveData.Sound ? "Sound: ON" : "Sound: OFF");
            });
            UIKit.Panel(title, TR, new Vector2(-190, -70), new Vector2(300, 90), UIKit.Dark);
            UIKit.Gem(title, TR, new Vector2(-300, -70), 38);
            titleCrystals = UIKit.Label(title, "0", 52, UIKit.Cyan, TR, new Vector2(-170, -70), new Vector2(200, 80), TextAnchor.MiddleLeft, false);

            // ----- level select -----
            levels = UIKit.Full("Levels", root);
            UIKit.Fill(levels, new Color(0, 0, 0, 0.35f));
            UIKit.Label(levels, "Choose a level", 90, Color.white, T, new Vector2(0, -120), new Vector2(1200, 120));
            Color[] lc = { UIKit.Green, LevelTheme.Hex("4f86a8"), LevelTheme.Hex("1fb5a8"), UIKit.Orange, UIKit.Purple };
            for (int i = 0; i < LevelTheme.All.Length; i++)
            {
                int idx = i;
                var b = UIKit.Button(levels, "", lc[i % lc.Length], C, new Vector2(-680 + i * 340, 20), new Vector2(310, 380), () => StartLevel(idx), 40);
                levelButtons.Add(b);
            }
            UIKit.Button(levels, "Back", UIKit.Dark, B, new Vector2(0, 120), new Vector2(360, 110), ShowTitle);

            // ----- shop -----
            shop = UIKit.Full("Shop", root);
            UIKit.Fill(shop, new Color(0, 0, 0, 0.35f));
            UIKit.Label(shop, "Choose your unicorn", 90, Color.white, T, new Vector2(0, -120), new Vector2(1400, 120));
            UIKit.Panel(shop, TR, new Vector2(-190, -70), new Vector2(300, 90), UIKit.Dark);
            UIKit.Gem(shop, TR, new Vector2(-300, -70), 38);
            shopCrystals = UIKit.Label(shop, "0", 52, UIKit.Cyan, TR, new Vector2(-170, -70), new Vector2(200, 80), TextAnchor.MiddleLeft, false);
            for (int i = 0; i < SkinNames.Length; i++)
            {
                int idx = i;
                var col = SkinColors[i] * 0.85f;
                col.a = 1f;
                var b = UIKit.Button(shop, "", i == 3 ? SkinColors[i] : col, C, new Vector2(-540 + i * 360, -220), new Vector2(320, 200), () => OnSkin(idx), 40);
                var lbl = b.GetComponentInChildren<Text>();
                if (i != 3) lbl.color = UIKit.Ink;
                var o = lbl.GetComponent<Outline>();
                if (o != null && i != 3) o.enabled = false;
                skinButtons.Add(b);
            }
            UIKit.Button(shop, "Back", UIKit.Dark, B, new Vector2(0, 100), new Vector2(360, 110), ShowTitle);

            // ----- HUD -----
            hud = UIKit.Full("HUD", root);
            UIKit.Panel(hud, TL, new Vector2(230, -70), new Vector2(380, 100), UIKit.Dark);
            hudScore = UIKit.Label(hud, "0", 64, Color.white, TL, new Vector2(230, -70), new Vector2(360, 100), TextAnchor.MiddleCenter, false);
            UIKit.Panel(hud, TR, new Vector2(-340, -70), new Vector2(280, 100), UIKit.Dark);
            UIKit.Gem(hud, TR, new Vector2(-430, -70), 40);
            hudCrystals = UIKit.Label(hud, "0", 60, UIKit.Cyan, TR, new Vector2(-310, -70), new Vector2(180, 100), TextAnchor.MiddleLeft, false);
            UIKit.Button(hud, "II", new Color(1, 1, 1, 0.9f), TR, new Vector2(-110, -70), new Vector2(100, 100), Pause, 50)
                .GetComponentInChildren<Text>().color = UIKit.Ink;
            hudBar = UIKit.Bar(hud, T, new Vector2(0, -55), new Vector2(BarWidth, 34), new Color(1, 1, 1, 0.55f), UIKit.Orange);
            hudLevel = UIKit.Label(hud, "", 38, Color.white, T, new Vector2(0, -110), new Vector2(1000, 60));
            hudPower = UIKit.Label(hud, "", 90, UIKit.Gold, C, new Vector2(0, 230), new Vector2(1400, 140));
            hudHint = UIKit.Label(hud, "", 46, Color.white, B, new Vector2(0, 90), new Vector2(1600, 80));

            // ----- pause (overlay on top of HUD) -----
            pause = UIKit.Full("Pause", root);
            UIKit.Fill(pause, new Color(0, 0, 0, 0.55f));
            UIKit.Label(pause, "Paused", 110, Color.white, C, new Vector2(0, 260), new Vector2(1000, 150));
            UIKit.Button(pause, "Resume", UIKit.Green, C, new Vector2(0, 80), new Vector2(480, 130), Resume, 60);
            UIKit.Button(pause, "Restart", UIKit.Orange, C, new Vector2(0, -80), new Vector2(480, 120), () => StartLevel(level));
            UIKit.Button(pause, "Home", UIKit.Purple, C, new Vector2(0, -230), new Vector2(480, 120), ShowTitle);

            // ----- game over -----
            over = UIKit.Full("GameOver", root);
            UIKit.Fill(over, new Color(0.1f, 0f, 0.15f, 0.5f));
            UIKit.Label(over, "Oops!", 140, Color.white, C, new Vector2(0, 300), new Vector2(1000, 170));
            overScore = UIKit.Label(over, "0", 120, UIKit.Gold, C, new Vector2(0, 150), new Vector2(1000, 150));
            overInfo = UIKit.Label(over, "", 46, Color.white, C, new Vector2(0, 50), new Vector2(1400, 70));
            UIKit.Button(over, "Try again", UIKit.Pink, C, new Vector2(-260, -140), new Vector2(460, 140), () => StartLevel(level), 60);
            UIKit.Button(over, "Levels", UIKit.Purple, C, new Vector2(260, -140), new Vector2(460, 140), ShowLevels, 60);

            // ----- level complete -----
            complete = UIKit.Full("Complete", root);
            UIKit.Fill(complete, new Color(0f, 0.1f, 0.05f, 0.45f));
            completeTitle = UIKit.Label(complete, "Level Complete!", 120, UIKit.Gold, C, new Vector2(0, 280), new Vector2(1600, 160));
            completeInfo = UIKit.Label(complete, "", 56, Color.white, C, new Vector2(0, 110), new Vector2(1400, 160));
            nextButton = UIKit.Button(complete, "Next level", UIKit.Green, C, new Vector2(-260, -130), new Vector2(460, 140), () => StartLevel(level + 1), 58);
            UIKit.Button(complete, "Levels", UIKit.Purple, C, new Vector2(260, -130), new Vector2(460, 140), ShowLevels, 58);
        }
    }
}
