using UnityEngine;
using System.Collections.Generic;

public class Pathfinding : MonoBehaviour {
    PathfindingGrid grid;

    void Awake() {
        grid = GetComponent<PathfindingGrid>();
    }

   public List<PathNode> FindPath(Vector3 startPos, Vector3 targetPos) {
    PathNode startNode = grid.NodeFromWorldPoint(startPos);
    PathNode targetNode = grid.NodeFromWorldPoint(targetPos);

    if (startNode == null || targetNode == null) return null;

    // --- FIX: If the target is a wall, find the nearest walkable node ---
    if (!targetNode.isWalkable) {
        targetNode = FindNearestWalkableNode(targetNode);
    }
    // Same for start node (prevents getting stuck if a tower is built on top of an enemy)
    if (!startNode.isWalkable) {
        startNode = FindNearestWalkableNode(startNode);
    }

    List<PathNode> openSet = new List<PathNode>();
    HashSet<PathNode> closedSet = new HashSet<PathNode>();
    openSet.Add(startNode);

    while (openSet.Count > 0) {
        PathNode currentNode = openSet[0];
        for (int i = 1; i < openSet.Count; i++) {
            if (openSet[i].fCost < currentNode.fCost || openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost) {
                currentNode = openSet[i];
            }
        }

        openSet.Remove(currentNode);
        closedSet.Add(currentNode);

        if (currentNode == targetNode) {
            return RetracePath(startNode, targetNode);
        }

        foreach (PathNode neighbor in grid.GetNeighbors(currentNode)) {
            if (!neighbor.isWalkable || closedSet.Contains(neighbor)) continue;

            int newMovementCostToNeighbor = currentNode.gCost + GetDistance(currentNode, neighbor);
            if (newMovementCostToNeighbor < neighbor.gCost || !openSet.Contains(neighbor)) {
                neighbor.gCost = newMovementCostToNeighbor;
                neighbor.hCost = GetDistance(neighbor, targetNode);
                neighbor.parent = currentNode;
                if (!openSet.Contains(neighbor)) openSet.Add(neighbor);
            }
        }
    }
    return null;
}

// Search neighbors in circles to find the closest "Safe" ground
private PathNode FindNearestWalkableNode(PathNode centerNode) {
    List<PathNode> neighbors = grid.GetNeighbors(centerNode);
    foreach (var n in neighbors) {
        if (n.isWalkable) return n;
    }
    // If not found in immediate neighbors, search neighbors of neighbors
    foreach (var n in neighbors) {
        List<PathNode> nestedNeighbors = grid.GetNeighbors(n);
        foreach (var nn in nestedNeighbors) {
            if (nn.isWalkable) return nn;
        }
    }
    return centerNode; // Fallback
}

    List<PathNode> RetracePath(PathNode startNode, PathNode endNode) {
        List<PathNode> path = new List<PathNode>();
        PathNode currentNode = endNode;
        while (currentNode != startNode) {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();
        return path;
    }

    int GetDistance(PathNode nodeA, PathNode nodeB) {
        int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY);
        if (dstX > dstY) return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }
}