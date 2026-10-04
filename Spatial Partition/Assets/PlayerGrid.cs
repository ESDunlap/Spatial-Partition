using UnityEngine;

public class PlayerGrid
{
    int cellSize;
    public Player player;
    public int playerCellX;
    public int playerCellY;
    public int playerCellZ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerGrid(int mapWidth, int cellSize, Player currentPlayer)
    {
        this.cellSize = cellSize;
        int numberOfCells = mapWidth / cellSize;
    }

    public void Add(Player player)
    {

        playerCellX = (int)(player.transform.position.x / cellSize);
        playerCellY = (int)(player.transform.position.y / cellSize);
        playerCellZ = (int)(player.transform.position.z / cellSize);
    }

    public void Move(Player player, Vector3 oldPos)
    {

        //See which cell it is in now
        int cellX = (int)(player.transform.position.x / cellSize);
        int cellY = (int)(player.transform.position.y / cellSize);
        int cellZ = (int)(player.transform.position.z / cellSize);

        //Add it back to the grid at its new cell
        Add(player);
    }
}
