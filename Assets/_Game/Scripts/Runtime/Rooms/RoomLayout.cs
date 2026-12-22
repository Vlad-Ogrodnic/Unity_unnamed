using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Rooms
{
    public enum RoomTile
    {
        Floor,
        Obstacle,
        Destructible,
        Chaser,
        Shooter,
        Charger,
        Warden,
        Tower,
        ItemPedestal,
        ForgeStation,
        Potion,
        Bomb,
        Coins,
        Turret,
        Spinner,
        Bat,
        Wisp,
        Slime,
        Bomber,
        Rider,
        Forgemaster
    }

    /// <summary>
    /// A room described as text. First line: <c>size: WxH</c> in cells (e.g. <c>size: 2x1</c>),
    /// optionally <c>floors: 2+</c>, <c>floors: 1-2</c> or <c>floors: 3</c> (which floors of a run it may appear on),
    /// then one line per row of interior tiles, north row first. Lines starting with <c>//</c> are comments.
    /// Legend: <c>.</c> floor, <c>#</c> obstacle, <c>X</c> destructible obstacle,
    /// <c>C</c> Chaser, <c>S</c> Shooter, <c>R</c> Charger, <c>G</c> Turret, <c>Y</c> Spinner,
    /// <c>F</c> Bat, <c>V</c> Wisp (both fly), <c>M</c> Slime, <c>E</c> Bomber, <c>W</c> Warden (boss), <c>T</c> Tower (boss), <c>H</c> Rider (boss), <c>K</c> Forgemaster (boss),
    /// <c>I</c> item pedestal (choice room), <c>U</c> upgrade stand (Forge),
    /// <c>p</c> potion, <c>b</c> bomb, <c>o</c> coins (pickups lying there from the start). See Data/RoomLayouts/README.md.
    /// </summary>
    public sealed class RoomLayout
    {
        private const string FloorsPrefix = "floors:";

        private readonly RoomTile[,] _tiles; // [x, z], z = 0 is the south row

        public string Name { get; }
        public Vector2Int Cells { get; }

        /// <summary>First floor of a run (1-based) it may appear on.</summary>
        public int FirstFloor { get; }

        /// <summary>Last floor it may appear on; 0 = no limit.</summary>
        public int LastFloor { get; }

        public Vector2Int Size => RoomGrid.InteriorSize(Cells);

        private RoomLayout(string name, Vector2Int cells, Vector2Int floors, RoomTile[,] tiles)
        {
            Name = name;
            Cells = cells;
            FirstFloor = floors.x;
            LastFloor = floors.y;
            _tiles = tiles;
        }

        /// <summary>Tile at interior column <paramref name="x"/> and row <paramref name="z"/> (0 = south).</summary>
        public RoomTile this[int x, int z] => _tiles[x, z];

        public bool InBounds(int x, int z) => x >= 0 && z >= 0 && x < Size.x && z < Size.y;

        public static RoomLayout Parse(string name, string text)
        {
            var rows = new List<string>();
            Vector2Int? cells = null;
            var floors = new Vector2Int(1, 0);
            foreach (string raw in text.Split('\n'))
            {
                string line = raw.TrimEnd('\r', ' ', '\t');
                if (line.Length == 0 || line.StartsWith("//", StringComparison.Ordinal))
                    continue;

                if (cells == null)
                {
                    cells = ParseSize(name, line);
                    continue;
                }
                if (rows.Count == 0 && line.StartsWith(FloorsPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    floors = ParseFloors(name, line);
                    continue;
                }
                rows.Add(line);
            }

            if (cells == null)
                throw new FormatException($"{name}: missing 'size: WxH' line.");

            Vector2Int size = RoomGrid.InteriorSize(cells.Value);
            if (rows.Count != size.y)
                throw new FormatException($"{name}: expected {size.y} rows for size {cells.Value.x}x{cells.Value.y}, found {rows.Count}.");

            var tiles = new RoomTile[size.x, size.y];
            for (int r = 0; r < rows.Count; r++)
            {
                string row = rows[r];
                if (row.Length != size.x)
                    throw new FormatException($"{name}: row {r + 1} has {row.Length} tiles, expected {size.x}.");

                int z = size.y - 1 - r;
                for (int x = 0; x < size.x; x++)
                    tiles[x, z] = ParseTile(name, row[x], r + 1, x + 1);
            }

            return new RoomLayout(name, cells.Value, floors, tiles);
        }

        private static Vector2Int ParseSize(string name, string line)
        {
            const string prefix = "size:";
            if (!line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new FormatException($"{name}: first line must be 'size: WxH', got '{line}'.");

            string[] parts = line.Substring(prefix.Length).Trim().Split('x', 'X');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int w) || !int.TryParse(parts[1], out int h)
                || w < 1 || h < 1 || w > 2 || h > 2)
                throw new FormatException($"{name}: size must be 1x1, 2x1, 1x2 or 2x2, got '{line}'.");

            return new Vector2Int(w, h);
        }

        /// <summary>"2+" → (2, 0), "1-2" → (1, 2), "3" → (3, 3).</summary>
        private static Vector2Int ParseFloors(string name, string line)
        {
            string text = line.Substring(FloorsPrefix.Length).Trim();
            bool open = text.EndsWith("+", StringComparison.Ordinal);
            string[] parts = text.TrimEnd('+').Split('-');
            int last = 0;
            bool valid = int.TryParse(parts[0], out int first) && first >= 1 && parts.Length <= (open ? 1 : 2);
            if (valid && !open)
                valid = int.TryParse(parts[parts.Length - 1], out last) && last >= first;
            if (!valid)
                throw new FormatException($"{name}: floors must look like '2+', '1-2' or '3', got '{line}'.");
            return new Vector2Int(first, last);
        }

        private static RoomTile ParseTile(string name, char c, int row, int column)
        {
            switch (c)
            {
                case '.': return RoomTile.Floor;
                case '#': return RoomTile.Obstacle;
                case 'X': return RoomTile.Destructible;
                case 'C': return RoomTile.Chaser;
                case 'S': return RoomTile.Shooter;
                case 'R': return RoomTile.Charger;
                case 'G': return RoomTile.Turret;
                case 'Y': return RoomTile.Spinner;
                case 'F': return RoomTile.Bat;
                case 'V': return RoomTile.Wisp;
                case 'M': return RoomTile.Slime;
                case 'E': return RoomTile.Bomber;
                case 'W': return RoomTile.Warden;
                case 'T': return RoomTile.Tower;
                case 'H': return RoomTile.Rider;
                case 'K': return RoomTile.Forgemaster;
                case 'I': return RoomTile.ItemPedestal;
                case 'U': return RoomTile.ForgeStation;
                case 'p': return RoomTile.Potion;
                case 'b': return RoomTile.Bomb;
                case 'o': return RoomTile.Coins;
                default:
                    throw new FormatException($"{name}: unknown tile '{c}' at row {row}, column {column}.");
            }
        }
    }
}
