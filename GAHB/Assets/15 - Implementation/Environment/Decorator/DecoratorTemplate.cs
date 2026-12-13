using System;
using UnityEngine;

namespace GAHB
{
    public class DecoratorTemplate
    {
        private GameObject parent = null;

        private float sealevel = 0.0f;

        private float tileSize = 5.0f;

        public DecoratorTemplate(GameObject parent)
        {
            this.parent = parent;
        }

        public DecoratorTemplate SetTileSize(float tileSize)
        {
            this.tileSize = tileSize;

            return (this);
        }

        public DecoratorTemplate CreateBoard(Decorator decorator, int startCol, int startRow, int width, int height)
        {
            for (int row = startRow; row > (startRow - height); row--)
            {
                for (int col = startCol; col < (startCol + width); col++)
                {
                    decorator.SetColRow(col, row, tileSize);

                    CreateObject(decorator);
                }
            }

            return (this);
        }

        public DecoratorTemplate CreateColObject(Decorator decorator, int count, int startCol, int row)
        {
            for (int i = 0; i < count; i++)
            {
                decorator.SetColRow(startCol + i, row, tileSize);

                CreateObject(decorator);
            }

            return (this);
        }

        public DecoratorTemplate CreateRowObject(Decorator decorator, int count, int col, int startRow)
        {
            for (int i = 0; i < count; i++)
            {
                decorator.SetColRow(col, startRow - i, tileSize);

                CreateObject(decorator);
            }

            return (this);
        }

        public DecoratorTemplate CreateObjectPos(Decorator decorator, int col, int row)
        {
            decorator.SetColRow(col, row, tileSize);

            CreateObject(decorator);

            return (this);
        }

        public DecoratorTemplate CreateObject(Decorator decorator)
        {
            for (int i = 0; i < decorator.GetCount(); i++)
            {
                GameObject prefab = decorator.GetPrefab();

                if (prefab != null)
                {
                    GameObject go = UnityEngine.Object.Instantiate(prefab, parent.transform);
                    decorator.SetGameObject(go);

                    go.transform.localPosition = decorator.GetPosition();
                    go.transform.localRotation = Quaternion.Euler(decorator.GetRotation());
                    go.transform.localScale = decorator.GetScale();
                }
            }

            return (this);
        }

        public DecoratorTemplate SetRotation(Decorator decorator, float rotation)
        {
            decorator.SetRotation(rotation);

            return (this);
        }

        public DecoratorTemplate SetPosition(Decorator decorator, int col, int row)
        {
            decorator.SetColRow(col, row, tileSize);

            return (this);
        }
    }

   
}