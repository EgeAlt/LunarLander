using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Builds a new random cave every time the scene starts, in 5 steps:
//   1. FillRandom      - random noise: every cell is rock or air
//   2. Smooth (x N)    - cellular automaton: noise turns into round cave blobs
//   3. CarveTunnel     - a "worm" digs a winding tunnel from left to right,
//                        so start and goal are ALWAYS connected. Places ship and pickups.
//   4. BuildLandingSpot- a room at the end with a rock pillar, the landing pad on top
//   5. Draw            - copy the bool grid into the Tilemaps (rock gets a collider)
public class CaveGenerator : MonoBehaviour
{
    [Header("Tilemaps")]
    [SerializeField] private Tilemap rockTilemap;        // has TilemapCollider2D: the walls you hit
    [SerializeField] private Tilemap backgroundTilemap;  // no collider: the dark back wall

    [Header("Tile sprites")]
    [SerializeField] private Sprite rockSprite;        // rock fully surrounded by rock
    [SerializeField] private Sprite edgeSprite;        // rock that touches air
    [SerializeField] private Sprite topSprite;         // rock with air right above it (a floor)
    [SerializeField] private Sprite backgroundSprite;

    [Header("Objects to place")]
    [SerializeField] private Transform ship;
    [SerializeField] private Transform landingPad;
    [SerializeField] private Pickup[] pickupPrefabs;   // array of the BASE type: holds FuelCan and DrainCrystal

    [Header("Cave shape")]
    [SerializeField] private int width = 160;
    [SerializeField] private int height = 70;
    [SerializeField] private int fillPercent = 52;     // how much of the noise is rock
    [SerializeField] private int smoothPasses = 4;
    [SerializeField] private int pickupEvery = 25;     // tunnel steps between two pickups
    [SerializeField] private float crystalGap = 1.5f;  // distance from the empty middle to each of the 4 crystals
    [SerializeField] private int seed = 0;             // 0 = new cave every time, other = same cave

    private bool[,] rock;   // rock[x, y] == true means that cell is solid
    private List<Pickup> pickups = new List<Pickup>();   // every pickup in the cave, stored as the BASE type

    private void Awake()
    {
        if (seed != 0) Random.InitState(seed);

        rock = new bool[width, height];
        FillRandom();
        for (int i = 0; i < smoothPasses; i++) Smooth();
        Vector2Int end = CarveTunnel();
        Smooth();   // one more pass rounds off the tunnel walls
        BuildLandingSpot(end);
        Draw();
    }

    // POLYMORPHISM: one loop over the base type, but every pickup runs its OWN Animate():
    // FuelCan bobs (base version), DrainCrystal pulses, FullTank bobs and spins.
    private void Update()
    {
        foreach (Pickup pickup in pickups)
        {
            if (pickup != null) pickup.Animate();  // a destroyed (collected) pickup counts as null
        }
    }

    // True for every cell except the outer frame. The frame is always rock, so you can't fly out.
    private bool IsInner(int x, int y)
    {
        return x > 0 && y > 0 && x < width - 1 && y < height - 1;
    }

    // STEP 1
    private void FillRandom()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                rock[x, y] = !IsInner(x, y) || Random.Range(0, 100) < fillPercent;
    }

    // STEP 2: look at the 8 neighbours of every cell.
    //   more than 4 rock neighbours -> becomes rock
    //   less than 4                 -> becomes air
    //   exactly 4                   -> stays the same
    // Results go into a NEW grid, so changing one cell doesn't affect its neighbours this pass.
    private void Smooth()
    {
        bool[,] next = new bool[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int n = RockNeighbours(x, y);
                if (!IsInner(x, y)) next[x, y] = true;
                else if (n > 4) next[x, y] = true;
                else if (n < 4) next[x, y] = false;
                else next[x, y] = rock[x, y];
            }
        }
        rock = next;
    }

    // Counts rock in the 3x3 square around (x, y). Outside the map counts as rock.
    private int RockNeighbours(int x, int y)
    {
        int count = 0;
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;  // skip the cell itself
                int nx = x + dx;
                int ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= width || ny >= height || rock[nx, ny]) count++;
            }
        }
        return count;
    }

    // STEP 3: the worm. It walks one cell per step and turns a little at random,
    // but never more than 70 degrees away from "right", so it always reaches the far side.
    private Vector2Int CarveTunnel()
    {
        Vector2 position = new Vector2(8, height - 12);
        float angle = 0f;  // 0 = walking right, positive = up, negative = down

        Vector2Int start = Vector2Int.RoundToInt(position);
        CarveCircle(start, 5);
        ship.position = rockTilemap.GetCellCenterWorld(new Vector3Int(start.x, start.y, 0));

        int steps = 0;
        while (position.x < width - 12)
        {
            angle = angle * 0.95f + Random.Range(-30f, 30f);  // *0.95 slowly pulls it back to "right"
            angle = Mathf.Clamp(angle, -70f, 70f);

            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            position += direction;
            position.y = Mathf.Clamp(position.y, 10, height - 10);

            Vector2Int cell = Vector2Int.RoundToInt(position);
            CarveCircle(cell, Random.Range(3, 6));

            steps++;
            if (steps % pickupEvery == 0)
            {
                Pickup prefab = pickupPrefabs[Random.Range(0, pickupPrefabs.Length)];  // random child type
                Vector3 center = rockTilemap.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));

                if (prefab is DrainCrystal)
                {
                    // Crystals come as 4: bottom, left, right, top. The middle stays empty.
                    SpawnPickup(prefab, center + Vector3.down * crystalGap);
                    SpawnPickup(prefab, center + Vector3.left * crystalGap);
                    SpawnPickup(prefab, center + Vector3.right * crystalGap);
                    SpawnPickup(prefab, center + Vector3.up * crystalGap);
                }
                else
                {
                    SpawnPickup(prefab, center);
                }
            }
        }
        return Vector2Int.RoundToInt(position);
    }

    private void SpawnPickup(Pickup prefab, Vector3 position)
    {
        Pickup spawned = Instantiate(prefab, position, Quaternion.identity);
        pickups.Add(spawned);
    }

    // Turns every cell inside a circle into air (uses Pythagoras: dx*dx + dy*dy <= r*r).
    private void CarveCircle(Vector2Int center, int radius)
    {
        for (int x = center.x - radius; x <= center.x + radius; x++)
        {
            for (int y = center.y - radius; y <= center.y + radius; y++)
            {
                int dx = x - center.x;
                int dy = y - center.y;
                if (IsInner(x, y) && dx * dx + dy * dy <= radius * radius)
                    rock[x, y] = false;
            }
        }
    }

    // STEP 4: a room at the end, with a 7-wide rock pillar. The pad sits on top of the pillar.
    private void BuildLandingSpot(Vector2Int end)
    {
        CarveCircle(end, 7);
        for (int x = end.x - 3; x <= end.x + 3; x++)
            for (int y = 1; y <= end.y - 3; y++)
                rock[x, y] = true;

        // CellToWorld gives the bottom-left corner of a cell; +0.5 moves to the middle.
        // The pad sprite's pivot is at its bottom, so it stands exactly on the pillar.
        landingPad.position = rockTilemap.CellToWorld(new Vector3Int(end.x, end.y - 2, 0)) + new Vector3(0.5f, 0f, 0f);
    }

    // STEP 5: copy the grid into the Tilemaps. Which tile a rock cell gets depends on its neighbours.
    private void Draw()
    {
        Tile rockTile = MakeTile(rockSprite);
        Tile edgeTile = MakeTile(edgeSprite);
        Tile topTile = MakeTile(topSprite);
        Tile backgroundTile = MakeTile(backgroundSprite);

        rockTilemap.ClearAllTiles();
        backgroundTilemap.ClearAllTiles();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int cell = new Vector3Int(x, y, 0);
                if (!rock[x, y]) backgroundTilemap.SetTile(cell, backgroundTile);
                else if (y + 1 < height && !rock[x, y + 1]) rockTilemap.SetTile(cell, topTile);
                else if (RockNeighbours(x, y) < 8) rockTilemap.SetTile(cell, edgeTile);
                else rockTilemap.SetTile(cell, rockTile);
            }
        }
    }

    // A Tile is a small asset that says "draw this sprite in a cell". We make them in code from sprites.
    private Tile MakeTile(Sprite sprite)
    {
        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;
        return tile;
    }
}
