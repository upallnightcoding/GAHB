using System;
using System.Collections.Generic;
using UnityEngine;

namespace GAHB
{
    [CreateAssetMenu(fileName = "ApprenticeAwakeningSO", menuName = "Scriptable Objects/ApprenticeAwakeningSO")]
    public class ApprenticeAwakeningSO : ScriptableObject
    {
        [Header("World Prefabs ...")]
        public GameObject platformStart;
        public GameObject platformFinish;

        public float sizePlatform;

        public GameObject arenaPrefab;

        public GameObject[] thicketList;

        public GameObject[] largeThicketList;

        [Serializable]
        public struct PrefabPositionRecord
        {
           public int directionCode;
           public GameObject prefab;
           public float yRotation;
        }

        [SerializeField] private List<PrefabPositionRecord> platformPrefabList = new List<PrefabPositionRecord>();
        [SerializeField] private List<PrefabPositionRecord> arenaPrefabList = new List<PrefabPositionRecord>();

        private Dictionary<int, PrefabPositionRecord> prefabPositionDict = null;
        private Dictionary<int, PrefabPositionRecord> arenaPrefabListDict = null;

        private void OnEnable()
        {
            prefabPositionDict = CreateDictionary(platformPrefabList);
            arenaPrefabListDict = CreateDictionary(arenaPrefabList);
        }

        private Dictionary<int, PrefabPositionRecord> CreateDictionary(List<PrefabPositionRecord> prefabList)
        {
            Dictionary<int, PrefabPositionRecord>  prefabDict = new Dictionary<int, PrefabPositionRecord>();

            foreach (var record in prefabList)
            {
                prefabDict[record.directionCode] = record;
            }

            return (prefabDict);
        }

        public PrefabPositionRecord GetPrefab(int directionCode)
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

        public PrefabPositionRecord GetArenaPrefab(int directionCode)
        {
            if (arenaPrefabListDict.TryGetValue(directionCode, out PrefabPositionRecord record))
            {
                return new PrefabPositionRecord
                {
                    prefab = record.prefab,
                    yRotation = record.yRotation
                };
            }

            return new PrefabPositionRecord();
        }

        /*public PrefabPositionRecord GetArenaPrefabPosition(int directionCode)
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
        }*/
    }
}
