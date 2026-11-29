using UnityEngine;

namespace UnicornJungle
{
    /// <summary>
    /// Everything that makes one level look and play differently.
    /// Add a new level by adding one more entry to <see cref="All"/>.
    /// </summary>
    public class LevelTheme
    {
        public string name;
        public string subtitle;
        public float length;          // meters to the finish line
        public float startSpeed;      // meters per second
        public float maxSpeed;
        public float gapMin, gapMax;  // space between branches
        public float branchMin, branchMax;
        public float obstacleChance;  // 0..1 per branch
        public float slippery;        // 0 = normal, 1 = very slippery (rain)

        public Color skyTop, skyHorizon, fog, ambient, sun;
        public float sunIntensity;
        public Vector3 sunAngles;
        public Color leaf1, leaf2, trunk, moss, ground;
        public bool rain, fireflies, waterfall;
        public int unlockReward;

        public static readonly LevelTheme[] All =
        {
            new LevelTheme
            {
                name = "Morning Jungle", subtitle = "Learn to jump and fly",
                length = 350, startSpeed = 6.5f, maxSpeed = 8.5f,
                gapMin = 1.6f, gapMax = 3.4f, branchMin = 7, branchMax = 12, obstacleChance = 0.35f,
                skyTop = Hex("3d9be9"), skyHorizon = Hex("bfe9b0"), fog = Hex("a8dca0"), ambient = Hex("9cc79a"),
                sun = Hex("fff2cf"), sunIntensity = 1.15f, sunAngles = new Vector3(42, -35, 0),
                leaf1 = Hex("2f9e48"), leaf2 = Hex("56c25a"), trunk = Hex("6b4528"), moss = Hex("4caf3a"), ground = Hex("1f5e2a"),
                unlockReward = 50,
            },
            new LevelTheme
            {
                name = "Rainy Jungle", subtitle = "Wet branches are slippery!",
                length = 450, startSpeed = 7f, maxSpeed = 9.5f,
                gapMin = 1.8f, gapMax = 3.8f, branchMin = 6, branchMax = 11, obstacleChance = 0.45f, slippery = 0.6f,
                skyTop = Hex("4d6378"), skyHorizon = Hex("8aa39a"), fog = Hex("7c968c"), ambient = Hex("7f948c"),
                sun = Hex("d8e4ff"), sunIntensity = 0.7f, sunAngles = new Vector3(55, -20, 0),
                leaf1 = Hex("1f7a44"), leaf2 = Hex("2f8f55"), trunk = Hex("4f3420"), moss = Hex("3f8f3a"), ground = Hex("173f25"),
                rain = true, unlockReward = 75,
            },
            new LevelTheme
            {
                name = "Waterfall Jungle", subtitle = "Bigger gaps, use your wings",
                length = 550, startSpeed = 7.5f, maxSpeed = 10.5f,
                gapMin = 2.4f, gapMax = 4.8f, branchMin = 5, branchMax = 10, obstacleChance = 0.5f,
                skyTop = Hex("2f8fd8"), skyHorizon = Hex("aef0e6"), fog = Hex("9fe0d8"), ambient = Hex("8fcfc4"),
                sun = Hex("fff6dc"), sunIntensity = 1.1f, sunAngles = new Vector3(48, -40, 0),
                leaf1 = Hex("23935a"), leaf2 = Hex("3cbf6e"), trunk = Hex("6b4528"), moss = Hex("45b05a"), ground = Hex("1a5a4a"),
                waterfall = true, unlockReward = 100,
            },
            new LevelTheme
            {
                name = "Sunset Jungle", subtitle = "Everything comes faster",
                length = 650, startSpeed = 8.5f, maxSpeed = 12f,
                gapMin = 2.2f, gapMax = 4.6f, branchMin = 5, branchMax = 9, obstacleChance = 0.6f,
                skyTop = Hex("5a3fa8"), skyHorizon = Hex("ff9a5a"), fog = Hex("e8906a"), ambient = Hex("b98a7a"),
                sun = Hex("ffb070"), sunIntensity = 1.0f, sunAngles = new Vector3(18, -60, 0),
                leaf1 = Hex("2f7a3a"), leaf2 = Hex("6a9a3a"), trunk = Hex("5a3a24"), moss = Hex("6a9a3a"), ground = Hex("2a3a20"),
                unlockReward = 150,
            },
            new LevelTheme
            {
                name = "Firefly Night", subtitle = "The final run. Good luck!",
                length = 800, startSpeed = 9f, maxSpeed = 13f,
                gapMin = 2.6f, gapMax = 5.2f, branchMin = 4.5f, branchMax = 8, obstacleChance = 0.7f,
                skyTop = Hex("070c33"), skyHorizon = Hex("2a2a6a"), fog = Hex("161a4a"), ambient = Hex("3a3f80"),
                sun = Hex("a8b8ff"), sunIntensity = 0.55f, sunAngles = new Vector3(50, -30, 0),
                leaf1 = Hex("15523a"), leaf2 = Hex("1f6e4a"), trunk = Hex("3a2a1e"), moss = Hex("2f6e3a"), ground = Hex("0c1f1a"),
                fireflies = true, unlockReward = 250,
            },
        };

        public static Color Hex(string hex)
        {
            Color c;
            ColorUtility.TryParseHtmlString("#" + hex, out c);
            return c;
        }
    }
}
