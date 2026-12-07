using TMPro;
using UnityEngine;

namespace GAHB
{
    public class CellCntrl : MonoBehaviour
    {
        [Header("Parameters")]
        [SerializeField] private GameObject Wall_North;
        [SerializeField] private GameObject Wall_South;
        [SerializeField] private GameObject Wall_East;
        [SerializeField] private GameObject Wall_West;  

        [SerializeField] private GameObject ColorPlane;
        [SerializeField] private TMP_Text Text;

        void Start()
        {

        }

        public void SetText(string text)
        {
            Text.text = text;
        }

        public void SetupWalls(MazeCell mazeCell)
        {
            Wall_North.SetActive(mazeCell.HasNorthWall());
            Wall_South.SetActive(mazeCell.HasSouthWall());
            Wall_East.SetActive(mazeCell.HasEastWall());
            Wall_West.SetActive(mazeCell.HasWestWall());

            if (mazeCell.IsPathStartingCell())
            {
                ColorPlane.GetComponent<Renderer>().material.color = Color.green;
            }
            else if (mazeCell.IsPathEndingCell())
            {
                ColorPlane.GetComponent<Renderer>().material.color = Color.red;
            }
            else if (mazeCell.IsPathCell())
            {
                ColorPlane.GetComponent<Renderer>().material.color = Color.yellow;
            }
        }
    }
}
