using UnityEngine;

namespace UnicornJungle
{
    /// <summary>
    /// Slots for your own (realistic) models.
    /// Every slot is optional: if it is empty, the game builds a simple shape in code instead.
    ///
    /// How to use: select Assets/Resources/GameArt in the Project window, then drag a prefab
    /// from the Asset Store (or your own model) into the matching slot in the Inspector.
    /// </summary>
    [CreateAssetMenu(fileName = "GameArt", menuName = "Unicorn Jungle/Game Art")]
    public class GameArt : ScriptableObject
    {
        [Header("Hero")]
        [Tooltip("A horse or unicorn model facing +Z. Optional Animator parameters used by the game: " +
                 "float 'Speed', bool 'Grounded', bool 'Gliding', trigger 'Jump', trigger 'Hit'.")]
        public GameObject unicornPrefab;
        [Tooltip("Scale applied to the unicorn prefab.")]
        public float unicornScale = 1f;
        [Tooltip("Extra rotation if your model does not face +Z (degrees around Y).")]
        public float unicornYawOffset = 0f;

        [Header("Path")]
        [Tooltip("A straight branch or log, 1 unit long along X, top surface at Y = 0. It is stretched to fit.")]
        public GameObject branchPrefab;

        [Header("Background")]
        public GameObject[] treePrefabs;
        public GameObject[] bushPrefabs;

        [Header("Obstacles")]
        public GameObject snakePrefab;
        public GameObject thornPrefab;
        public GameObject beehivePrefab;
        public GameObject coconutPrefab;

        [Header("Pickups")]
        public GameObject crystalPrefab;
        public GameObject fruitPrefab;

        [Header("Sky")]
        [Tooltip("Optional skybox material (for example an HDRI). Leave empty to use the level's sky color.")]
        public Material skybox;
    }
}
