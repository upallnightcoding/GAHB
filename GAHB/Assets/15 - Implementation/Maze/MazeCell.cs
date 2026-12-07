using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GAHB
{
    public class MazeCell
    {
        // References to north, south, east and west walls of a cell
        private MazeCell northWall = null;
        private MazeCell southWall = null;
        private MazeCell eastWall = null;
        private MazeCell westWall = null;

        // Cell Column and Row position
        public int Col { get; private set; }
        public int Row { get; private set; }

        public void MarkAsVisited() => status = MazeCellStatus.VISITED;

        public bool HasNotBeenVisited() => (status == MazeCellStatus.UNVISITED);

        // Predicate functions that returns true if a wall exists
        //=======================================================
        public bool HasNorthWall() => northWall == null;
        public bool HasSouthWall() => southWall == null;
        public bool HasEastWall() => eastWall == null;
        public bool HasWestWall() => westWall == null;

        // Defines this cell as the starting cell
        // ======================================
        public void MarkPathAsStarting() => path = MazeCellPath.START;
        public void MarkAsPath() => path = MazeCellPath.PATH;
        public void MarkPathAsEnding() => path = MazeCellPath.END;

        public bool IsPathStartingCell() => (path == MazeCellPath.START);
        public bool IsPathEndingCell() => (path == MazeCellPath.END);
        public bool IsPathCell() => (path == MazeCellPath.PATH);

        public MazeCellPath GetMazePath() => path;

        public MazeCellPathDir ForwardPathDirection  { get; set; } = MazeCellPathDir.NONE;
        public MazeCellPathDir BackwardPathDirection  { get; set; } = MazeCellPathDir.NONE;

        private MazeCellPath path = MazeCellPath.NONE;

        private MazeCellStatus status = MazeCellStatus.UNVISITED;

        public MazeCell(int col, int row)
        {
            this.Col = col;
            this.Row = row;
        }

        public int CalculateMazePathCode()
        {
            int code = 0;

            if (!HasNorthWall()) code += (int)MazeCellPathDir.NORTH;
            if (!HasSouthWall()) code += (int)MazeCellPathDir.SOUTH;
            if (!HasEastWall()) code += (int)MazeCellPathDir.EAST;
            if (!HasWestWall()) code += (int)MazeCellPathDir.WEST;

            return(code);
        }

        public MazeCellPathDir GetNextMazeCellDir(MazeCell neighbor)
        {
            int col = neighbor.Col - Col;
            int row = neighbor.Row - Row;

            MazeCellPathDir nextMazeCellDir = MazeCellPathDir.NONE;

            //Neighbor is either North or South
            if (col == 0)
            {
                nextMazeCellDir = (row == 1) ? MazeCellPathDir.NORTH : MazeCellPathDir.SOUTH;
            }

            // Neighbor is either East or West
            if (row == 0)
            {
                nextMazeCellDir = (col == 1) ? MazeCellPathDir.EAST : MazeCellPathDir.WEST;
            }

            return(nextMazeCellDir);
        }

        public MazeCell GetNextCell(MazeCellPathDir pathDir)
        {
            MazeCell nextMazeCell = null;

            switch(pathDir)
            {
                case MazeCellPathDir.NORTH:
                nextMazeCell = northWall;
                break;
                case MazeCellPathDir.SOUTH:
                nextMazeCell = southWall;
                break;
                case MazeCellPathDir.EAST:
                nextMazeCell = eastWall;
                break;
                case MazeCellPathDir.WEST:
                nextMazeCell = westWall;
                break;
            }

            return(nextMazeCell);
        }

        public void CollapseWall(MazeCell neighbor)
        {
            int col = neighbor.Col - Col;
            int row = neighbor.Row - Row;

            //Neighbor is either North or South
            if (col == 0)
            {
                if (row == 1)
                {
                    northWall = neighbor;
                    neighbor.southWall = this;
                }
                else
                {
                    southWall = neighbor;
                    neighbor.northWall = this;
                }
            }

            // Neighbor is either East or West
            if (row == 0)
            {
                if (col == 1)
                {
                    eastWall = neighbor;
                    neighbor.westWall = this;
                }
                else
                {
                    westWall = neighbor;
                    neighbor.eastWall = this;
                }
            }
        }
    }

    /**
     * MazeCellStatus - Lets the maze generation algorithm know the processing status
    of the cell as the logic is creating the maze path.  Note: The SPACE 
    enumeration is used to designate an area of the maze as predefined.
    */
    public enum MazeCellStatus
    {
        UNVISITED,
        VISITED,
        SPACE
    }

    /**
     * MazeCellPath -
     */
    public enum MazeCellPath
    {
        START,
        END,
        PATH,
        NONE
    }

    /**
     * MazeCellPathDir - Defines the direction of the path as it traverses
     * through the maze.
     */
    public enum MazeCellPathDir
    {
        NORTH = 8,
        SOUTH = 4,
        EAST = 2,
        WEST = 1,
        NONE = 0
    }
}

