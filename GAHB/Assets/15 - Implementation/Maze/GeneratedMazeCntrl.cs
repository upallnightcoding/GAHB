using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GAHB
{
    public class GeneratedMazeCntrl : MonoBehaviour
    {
        [Header("Parameters")]
        [SerializeField] private GameObject mazeCellPrefab = null;
        [SerializeField] private ApprenticeAwakeningSO mazeData = null;

        private MazeGenerator mazeGenerator = null;
        private CellCntrl prevCellCntrl = null;
        private MazeCell prevMazeCell = null;

        private float size;

        private float sealevel = 0.0f;

        void Start()
        {
            size = mazeData.sizePlatform;

            mazeGenerator = new MazeGenerator(5, 5);
            MazeObject maze = mazeGenerator.GenerateMaze();
            //mazeGenerator.TraverseMaze(RenderMaze);

            prevMazeCell = null;
            //mazeGenerator.TraversePath(RenderTestPath);
            
            prevMazeCell = null;
            mazeGenerator.TraversePath(GenerateWorld);
        }

        private void GenerateWorld(MazeCell mazeCell, PathRenderType pathType)
        {
            Vector3 position = new(mazeCell.Col * size, sealevel, mazeCell.Row * size);

            if (mazeCell.IsPathStartingCell())
            {
                int directionCode = (int)mazeCell.ForwardPathDirection;
                float rotation = StartingEndingCellDir(directionCode);

                Instantiate(mazeData.platformStart, position, Quaternion.Euler(0.0f, rotation, 0.0f));
                prevMazeCell = mazeCell;
            }
            else if (mazeCell.IsPathEndingCell())
            {
                int directionCode = (int)mazeCell.BackwardPathDirection;
                float rotation = StartingEndingCellDir(directionCode); 

                Instantiate(mazeData.platformFinish, position, Quaternion.Euler(0.0f, rotation, 0.0f));
            }
            else
            {
                int prevDir = (int)mazeCell.BackwardPathDirection;
                int nextDir = (int)mazeCell.ForwardPathDirection;
                int directionCode = prevDir + nextDir;

                ApprenticeAwakeningSO.PrefabPositionRecord record;

                switch (pathType)
                {
                    case PathRenderType.PATH:
                        record = mazeData.GetPrefab(directionCode);
                        Instantiate(record.prefab, position, Quaternion.Euler(0.0f, record.yRotation, 0.0f));
                        break;
                    case PathRenderType.ARENA:
                        record = mazeData.GetArenaPrefab(directionCode);
                        Instantiate(record.prefab, position, Quaternion.Euler(0.0f, record.yRotation, 0.0f));
                        sealevel += 4.3f;
                        break;
                }

            }
        }

        private float StartingEndingCellDir(int directionCode)
        {
            float rotation = 0.0f;

            switch (directionCode)
            {
                case 8: rotation = 0.0f; break;
                case 4: rotation = 180.0f; break;
                case 2: rotation = 90.0f; break;
                case 1: rotation = 270.0f; break;
            } 
            
            return rotation;
        }

        private void RenderTestPath(MazeCell mazeCell, PathRenderType pathType)
        {
            Vector3 position = new (mazeCell.Col, 0, mazeCell.Row);

            GameObject cell = Instantiate(mazeCellPrefab, gameObject.transform);
            cell.transform.position = position;
            cell.transform.rotation = Quaternion.identity;

            CellCntrl cellCntrl = cell.GetComponent<CellCntrl>();
            cellCntrl.SetupWalls(mazeCell);

            if (prevMazeCell != null)
            {
                prevCellCntrl.SetText(prevMazeCell.ForwardPathDirection.ToString());    
            }

            prevCellCntrl = cellCntrl;
            prevMazeCell = mazeCell;
        }

        private void RenderMaze(MazeCell mazeCell)
        {
            Vector3 position = new (mazeCell.Col, 0, mazeCell.Row);

            GameObject cell = Instantiate(mazeCellPrefab, position, Quaternion.identity);
            CellCntrl cellCntrl = cell.GetComponent<CellCntrl>();
            cellCntrl.SetupWalls(mazeCell);
        }
    }
}
