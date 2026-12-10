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
            Vector3 position = new(mazeCell.Col * size, 0.0f, mazeCell.Row * size);

            if (prevMazeCell == null)
            {
                Instantiate(mazeData.platformStart, position, Quaternion.identity);
                prevMazeCell = mazeCell;
            }
            else
            {
                if (mazeCell.IsPathEndingCell())
                {
                    Instantiate(mazeData.platformFinish, position, Quaternion.identity);
                }
                else
                {
                    ApprenticeAwakeningSO.PrefabPositionRecord record;
                    int prevDir = (int)mazeCell.BackwardPathDirection;
                    int nextDir = (int)mazeCell.ForwardPathDirection;
                    int directionCode = prevDir + nextDir;

                    Debug.Log($"Direction Code: {directionCode}");

                    switch (pathType)
                    {
                        case PathRenderType.PATH:
                        case PathRenderType.ARENA:
                            record = mazeData.GetPrefab(directionCode);
                            Instantiate(record.prefab, position, Quaternion.Euler(0.0f, record.yRotation, 0.0f));
                            break;
                        //case PathRenderType.ARENA:
                          //  record = mazeData.GetArenaPrefabPosition(directionCode);
                            //Instantiate(record.prefab, position, Quaternion.Euler(0.0f, record.yRotation, 0.0f));
                            //break;
                    }

                }
            }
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
