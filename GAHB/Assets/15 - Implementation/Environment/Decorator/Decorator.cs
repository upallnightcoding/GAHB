using UnityEngine;

namespace GAHB
{
    public class Decorator
    {
        // Col, Row position of the platform
        //==================================
        private int col = 0;
        private int row = 0;

        // Default tile size
        private float tileSize = 1.0f;

        // Scaling related variables
        private float maxScale = 1.0f, minScale = 1.0f;

        // Rotation related variables
        //===========================
        private float minRotation = 0.0f, maxRotation = 0.0f;
        private float rotationValue = 0.0f;
        private int rotationStep = 1;
        private RotationType rotationType = RotationType.VALUE;

        // Allow for a position offset to be applied
        private Vector3 offset = new Vector3(0.0f, 0.0f, 0.0f);

        public System.Func<int, int, float, Vector3, Vector3> positionFunc = GetDefaultPosition;

        public Decorator()
        {

        }

        public void SetColRow(int col, int row, float tileSize)
        {
            this.col = col;
            this.row = row;
            this.tileSize = tileSize;
        }

        public void SetOffset(Vector3 offset)
        {
            this.offset = offset;
        }


        public void SetRotation(float rotationValue)
        {
            this.rotationType = RotationType.VALUE;
            this.rotationValue = rotationValue;
        }

        public void SetRotationRange(float minRotation, float maxRotation)
        {
            this.rotationType = RotationType.RANGE;
            this.minRotation = minRotation;
            this.maxRotation = maxRotation;
        }

        public void SetRoationStep(float ratationValue, int ratationStep)
        {
            this.rotationType = RotationType.STEP;
            this.rotationStep = ratationStep;
            this.rotationValue = ratationValue;
        }

        public void SetScale(float minScale, float maxScale)
        {
            this.minScale = minScale;
            this.maxScale = maxScale;
        }

        private static Vector3 GetDefaultPosition(int col, int row, float tileSize, Vector3 offset)
        {
            return (new Vector3(col * tileSize, 0.0f, row * tileSize) + offset);
        }

        public virtual Vector3 GetPosition()
        {
            return (positionFunc(col, row, tileSize, offset));
        }

        public virtual Vector3 GetScale()
        {
            float size = UnityEngine.Random.Range(minScale, maxScale);

            return (new Vector3(size, size, size));
        }

        /**
         * GetRotation() - Allows for the execution of three different types
         * of rotation. The type of rotation is determined by which of the
         * three rotation set functions were invoked.
         */
        public virtual Vector3 GetRotation()
        {
            float turn = 0.0f;

            switch (rotationType)
            {
                case RotationType.STEP:
                    turn = rotationValue * UnityEngine.Random.Range(0, rotationStep);
                    break;
                case RotationType.RANGE:
                    turn = UnityEngine.Random.Range(minRotation, maxRotation);
                    break;
                case RotationType.VALUE:
                    turn = rotationValue;
                    break;
            }

            return (new Vector3(0.0f, turn, 0.0f));
        }

        public virtual void SetGameObject(GameObject go)
        {

        }

        public virtual int GetCount()
        {
            return (1);
        }

        /**
         * GetPrefab() - Returns the prefab that is to be instantiated.
         */
        public virtual GameObject GetPrefab()
        {
            return (null);
        }
    }

    /**
     * RotationType - Determines the type of rotation that is to be executed by
     * the modifier.  
     */
    public enum RotationType
    {
        VALUE,
        RANGE,
        STEP
    }

    public class PrefabDecorator : Decorator
    {
        private GameObject prefab = null;

        public PrefabDecorator(GameObject prefab)
        {
            this.prefab = prefab;
        }

        public override GameObject GetPrefab()
        {
            return (prefab);
        }
    }

    public class MultiPrefabDecorator : Decorator
    {
        public GameObject[] prefab = null;
        public int count = 1;
        public float size = 1.0f;

        public MultiPrefabDecorator(
            GameObject[] prefab,
            int col,
            int row,
            int count,
            float size
        )
        {
            this.prefab = prefab;
            this.count = count;
            this.size = size;

            SetColRow(col, row, 6.0f);
        }

        public override Vector3 GetPosition()
        {
            float x = (size > 0.0f) ? UnityEngine.Random.Range(-size, size) : 0.0f;
            float z = (size > 0.0f) ? UnityEngine.Random.Range(-size, size) : 0.0f;

            return (base.GetPosition() + new Vector3(x, 0.0f, z));
        }

        public override int GetCount()
        {
            return (count);
        }

        public override GameObject GetPrefab()
        {
            return (prefab[UnityEngine.Random.Range(0, prefab.Length)]);
        }
    }
}
