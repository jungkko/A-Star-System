using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class Astar_AstarAlgorithm : MonoBehaviour
{
    public GameObject[] img_v;
    public int obstacle_count;

    private Node[,] grid;
    private Image[,] grid_img;
    private int width = 5;
    private int height = 5;

   /* private Vector2Int start_node = new Vector2Int();
    private Vector2Int end_node = new Vector2Int();*/


    void Start()
    {
        Image_In();
        CreateGrid();
    }

    public void Reset_bt()
    {
        Image_In();
        CreateGrid();
    }

    public void Start_bt()
    {
        List<Node> path = FindPath(grid[0, 0], grid[4, 4]);

        if (path != null)
        {
            Debug.Log("경로 발견!");

            foreach (Node node in path)
            {
                Debug.Log($"({node.x}, {node.y})"); 
                grid_img[node.x, node.y].color = Color.blue;
            }
        }
        else
        {
            Debug.Log("경로 없음");
        }
    }

    void CreateGrid() // 맵 생성
    {
        grid = new Node[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++) 
            {
                grid[x, y] = new Node(x, y, true);
                grid[x, y].walkable = true;
            }
        }
        //Start_an_end_random();

        grid_img[0,0].color = Color.green;
        grid_img[4,4].color = Color.yellow;

        int obj_count = 0;
        int X = 0;
        int Y = 0;
        while (obj_count < obstacle_count)
        {
            X = Random.Range(0, width);
            Y = Random.Range(0, width);

            if (X == 0 && Y == 0)
                continue;
            if (X == 4 && Y == 4)
                continue;

            if (grid[X, Y].walkable == true)
            {
                Debug.Log("장애물 : "+$"({X}, {Y})");
                grid[X,Y].walkable = false;
                grid_img[X, Y].color = Color.red;
                obj_count++;
            }
        }  
    }

    List<Node> FindPath(Node startNode, Node targetNode)
    {
        List<Node> openList = new List<Node>(); 
        HashSet<Node> closedList = new HashSet<Node>();

        openList.Add(startNode); 

        while (openList.Count > 0) 
        {
            Node currentNode = openList[0];

            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].FCost < currentNode.FCost ||
                    (openList[i].FCost == currentNode.FCost &&
                     openList[i].hCost < currentNode.hCost))
                {
                    currentNode = openList[i];
                }
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);

            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }

            foreach (Node neighbour in GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedList.Contains(neighbour))
                    continue;

                int newCost = currentNode.gCost + 1;

                if (newCost < neighbour.gCost ||
                    !openList.Contains(neighbour))
                {
                    neighbour.gCost = newCost;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = currentNode;

                    if (!openList.Contains(neighbour))
                    {
                        openList.Add(neighbour);
                    }
                }
            }
        }

        return null;
    }

    List<Node> RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();

        Node currentNode = endNode;

        while (currentNode != startNode) 
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Add(startNode);

        path.Reverse();

        return path;
    }

    List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        int[,] dirs =
        {
            { 0, 1 },
            { 0,-1 },
            { 1, 0 },
            {-1, 0 }
        };

        for (int i = 0; i < 4; i++)
        {
            int nx = node.x + dirs[i, 0]; 
            int ny = node.y + dirs[i, 1];

            if (nx >= 0 &&
                nx < width &&
                ny >= 0 &&
                ny < height)// 
            {
                neighbours.Add(grid[nx, ny]);
            }
        }

        return neighbours;
    }

    int GetDistance(Node a, Node b)
    {
        return Mathf.Abs(a.x - b.x)
             + Mathf.Abs(a.y - b.y); 
    }        

    void Image_In()
    {
        grid_img = new Image[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid_img[x,y] = img_v[x].gameObject.transform.GetChild(y).GetComponent<Image>();
                grid_img[x, y].color = Color.white;
            }
        }
    }
    /*void Start_an_end_random()
    {
        for (int i = 0; i < 2; i++)
        {
            if (i == 0)
                start_node[0] = Random.Range(0, width);
            else
                end_node[0] = Random.Range(0, width);

            switch (start_node[0])
            {
                case 0: {
                        if (i == 0)
                            start_node[1] = Random.Range(0, width);
                        else
                            end_node[1] = Random.Range(0, width);
                    } break;
                case 4:
                    {
                        if (i == 0)
                            start_node[1] = Random.Range(0, width);
                        else
                            end_node[1] = Random.Range(0, width);
                    }
                    break;
                default:
                    {
                        if (i == 0)
                            start_node[1] = Random.Range(0, 2) == 0 ? 0 : 4;
                        else
                            end_node[1] = Random.Range(0, 2) == 0 ? 0 : 4;
                    }
                    break;
            }

            if (start_node[0] == end_node[0] && start_node[1] == end_node[1])
                continue;
        }
    }*/
}

public class Node
{
    public int x;
    public int y;

    public bool walkable;

    public int gCost;
    public int hCost;

    public int FCost => gCost + hCost;

    public Node parent;

    public Node(int x, int y, bool walkable)
    {
        this.x = x;
        this.y = y;
        this.walkable = walkable;
    }
}