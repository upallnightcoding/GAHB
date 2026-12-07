using System;
using System.Collections.Generic;
using UnityEngine;

namespace GAHB
{
    [CreateAssetMenu(fileName = "TheAwakeningSO", menuName = "Scriptable Objects/TheAwakeningSO")]
    public class TheAwakeningSO : ScriptableObject
    {
        [Header("World Prefabs ...")]
        public GameObject prefabStart;
        public GameObject prefabEnd;

        public float sizePlatform;

        public GameObject arenaPrefab;

        [Serializable]
        public struct PrefabPositionRecord
        {
           public int directionCode;
           public GameObject prefab;
           public float yRotation;
        }

        [SerializeField] private List<PrefabPositionRecord> prefabPositions = new List<PrefabPositionRecord>();
        [SerializeField] private List<PrefabPositionRecord> prefabArenaPositions = new List<PrefabPositionRecord>();

        private Dictionary<int, PrefabPositionRecord> prefabPositionDict = null;
        private Dictionary<int, PrefabPositionRecord> prefabArenaPositionDict = null;

        private void OnEnable()
        {
            LoadPathMap();
            LoadArenaMap();
        }

        private void LoadPathMap()
        {
            prefabPositionDict = new Dictionary<int, PrefabPositionRecord>();

            foreach (var record in prefabPositions)
            {
                prefabPositionDict[record.directionCode] = record;
            }
        }

        private void LoadArenaMap()
        {
            prefabArenaPositionDict = new Dictionary<int, PrefabPositionRecord>();

            foreach (var record in prefabArenaPositions)
            {
                prefabArenaPositionDict[record.directionCode] = record;
            }
        }

        public PrefabPositionRecord GetPrefabPosition(int directionCode)
        {
            if (prefabPositionDict.TryGetValue(directionCode, out PrefabPositionRecord record))
            {
                return new PrefabPositionRecord
                {
                    prefab = record.prefab,
                    yRotation = record.yRotation
                };
            }

            return new PrefabPositionRecord();
        }

        public PrefabPositionRecord GetArenaPrefabPosition(int directionCode)
        {
            if (prefabArenaPositionDict.TryGetValue(directionCode, out PrefabPositionRecord record))
            {
                return new PrefabPositionRecord
                {
                    prefab = record.prefab,
                    yRotation = record.yRotation
                };
            }

            return new PrefabPositionRecord();
        }
    }
}
