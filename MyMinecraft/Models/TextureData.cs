namespace MyMinecraft.Models;
public readonly struct TextureData
{
    public const float txtSize = 1.0f;
    public static Dictionary<BlockType, Dictionary<Faces, Vector2>> blockUVs = new() {
    { BlockType.DIRT, new() {
        { Faces.FRONT, new(0.0f, 3.0f) },
        { Faces.BACK, new(0.0f, 3.0f) },
        { Faces.LEFT, new(0.0f, 3.0f) },
        { Faces.RIGHT, new(0.0f, 3.0f) },
        { Faces.TOP, new(0.0f, 3.0f) },
        { Faces.BOTTOM, new(0.0f, 3.0f) }
    }},
    { BlockType.GRASS_BLOCK, new() {
        { Faces.FRONT, new(2.0f, 3.0f) },
        { Faces.BACK, new(2.0f, 3.0f) },
        { Faces.LEFT, new(2.0f, 3.0f) },
        { Faces.RIGHT, new(2.0f, 3.0f) },
        { Faces.TOP, new(3.0f, 3.0f) },
        { Faces.BOTTOM, new(0.0f, 3.0f) }
    }},
      { BlockType.STONE, new() {
        { Faces.FRONT, new(1.0f, 3.0f) },
        { Faces.BACK,  new(1.0f, 3.0f) },
        { Faces.LEFT,  new(1.0f, 3.0f) },
        { Faces.RIGHT,  new(1.0f, 3.0f) },
        { Faces.TOP,  new(1.0f, 3.0f) },
        { Faces.BOTTOM,  new(1.0f, 3.0f) }
    }},
      { BlockType.STONE_BRICKS, new() {
        { Faces.FRONT, new(0.0f, 2.0f) },
        { Faces.BACK,  new(0.0f, 2.0f) },
        { Faces.LEFT,  new(0.0f, 2.0f) },
        { Faces.RIGHT,  new(0.0f, 2.0f) },
        { Faces.TOP,  new(0.0f, 2.0f) },
        { Faces.BOTTOM,  new(0.0f, 2.0f) }
    }},
       { BlockType.BRICKS, new() {
        { Faces.FRONT, new(1.0f, 2.0f) },
        { Faces.BACK,  new(1.0f, 2.0f) },
        { Faces.LEFT,  new(1.0f, 2.0f) },
        { Faces.RIGHT,  new(1.0f, 2.0f) },
        { Faces.TOP,  new(1.0f, 2.0f) },
        { Faces.BOTTOM,  new(1.0f, 2.0f) }
    }},
       { BlockType.OAK_LOG, new() {
        { Faces.FRONT, new(2.0f, 2.0f) },
        { Faces.BACK,  new(2.0f, 2.0f) },
        { Faces.LEFT,  new(2.0f, 2.0f) },
        { Faces.RIGHT,  new(2.0f, 2.0f) },
        { Faces.TOP,  new(3.0f, 2.0f) },
        { Faces.BOTTOM,  new(3.0f, 2.0f) }
    }},
       { BlockType.OAK_LEAVES, new() {
        { Faces.FRONT, new(0.0f, 1.0f) },
        { Faces.BACK,  new(0.0f, 1.0f) },
        { Faces.LEFT,  new(0.0f, 1.0f) },
        { Faces.RIGHT,  new(0.0f, 1.0f) },
        { Faces.TOP,  new(0.0f, 1.0f) },
        { Faces.BOTTOM,  new(0.0f, 1.0f) }
    }},
       { BlockType.COBBLESTONE, new() {
        { Faces.FRONT, new(1.0f, 1.0f) },
        { Faces.BACK,  new(1.0f, 1.0f) },
        { Faces.LEFT,  new(1.0f, 1.0f) },
        { Faces.RIGHT,  new(1.0f, 1.0f) },
        { Faces.TOP,  new(1.0f, 1.0f) },
        { Faces.BOTTOM,  new(1.0f, 1.0f) }
    }},
       { BlockType.MOSSY_COBBLESTONE, new() {
        { Faces.FRONT, new(2.0f, 1.0f) },
        { Faces.BACK,  new(2.0f, 1.0f) },
        { Faces.LEFT,  new(2.0f, 1.0f) },
        { Faces.RIGHT,  new(2.0f, 1.0f) },
        { Faces.TOP,  new(2.0f, 1.0f) },
        { Faces.BOTTOM,  new(2.0f, 1.0f) }
    }}


};

    public static List<Vector2> GetUVs(BlockType type, Faces face, Faces rotation = Faces.TOP)
    {
        if (!blockUVs.TryGetValue(type, out var faceUVs) || !faceUVs.TryGetValue(face, out var topLeft))
        {
            throw new KeyNotFoundException($"UV coordinates not found for {type} - {face}");
        }


        if (rotation == Faces.TOP || rotation == Faces.BOTTOM)
            return GetUVsNoRotation(face, topLeft);

        return GetUVsWithRot(face, topLeft, type, rotation);
    }


    private static List<Vector2> GetUVsNoRotation(Faces face, Vector2 topLeft)
    {
        if (face == Faces.BACK)
        {
            return new() {
                    new Vector2(topLeft.X, topLeft.Y + 1) / 4,//tl
                    new Vector2(topLeft.X, topLeft.Y) / 4,//bl
                    new Vector2(topLeft.X + 1, topLeft.Y) / 4, //br       // Flip horizontally for BACK/LEFT
                    new Vector2(topLeft.X + 1, topLeft.Y + 1) / 4,//tr
            };
        }

        if (face == Faces.LEFT)
        {
            return new() {
                new Vector2(topLeft.X + 1, topLeft.Y + 1) / 4,//tr
                new Vector2(topLeft.X + 1, topLeft.Y) / 4, //br       // Flip horizontally for BACK/LEFT
                new Vector2(topLeft.X, topLeft.Y) / 4,//bl
                new Vector2(topLeft.X, topLeft.Y + 1) / 4,//tl
                };
        }

        return new() {
            new Vector2(topLeft.X / 4f, (topLeft.Y + 1f) / 4f),//tl
            new Vector2((topLeft.X + 1f) / 4f, (topLeft.Y + 1f) / 4f), //tr
            new Vector2((topLeft.X + 1f) / 4f, topLeft.Y / 4f),//br
            new Vector2(topLeft.X / 4f, topLeft.Y / 4f),//bl
            };
    }

    public static List<Vector2> GetUVsWithRot(Faces face, Vector2 topLeft, BlockType type, Faces rotation = Faces.TOP)
    {
        // Start with the default (no rotation) UVs
        List<Vector2> uvs = GetUVsNoRotation(face, topLeft);
        face = MapFaceRotation(face, rotation);

        if (!blockUVs.TryGetValue(type, out var faceUVs) || !faceUVs.TryGetValue(face, out topLeft))
        {
            throw new KeyNotFoundException($"UV coordinates not found for {type} - {face}");
        }

        var uvsToRotate = GetUVsNoRotation(face, topLeft);

        if (rotation != Faces.TOP)
        {
            (uvsToRotate[0], uvsToRotate[2]) = (uvsToRotate[2], uvsToRotate[0]);
            (uvsToRotate[2], uvsToRotate[3]) = (uvsToRotate[3], uvsToRotate[2]);
            (uvsToRotate[0], uvsToRotate[1]) = (uvsToRotate[1], uvsToRotate[0]);
        }

        return uvsToRotate;
    }

    public static Faces MapFaceRotation(Faces face, Faces rotation) => (rotation, face) switch {
        (Faces.FRONT, Faces.FRONT) => Faces.TOP,
        (Faces.FRONT, Faces.BACK) => Faces.BOTTOM,
        (Faces.FRONT, Faces.TOP) => Faces.BACK,
        (Faces.FRONT, Faces.BOTTOM) => Faces.FRONT,

        (Faces.BACK, Faces.BACK) => Faces.TOP,
        (Faces.BACK, Faces.FRONT) => Faces.BOTTOM,
        (Faces.BACK, Faces.TOP) => Faces.FRONT,
        (Faces.BACK, Faces.BOTTOM) => Faces.BACK,

        (Faces.LEFT, Faces.LEFT) => Faces.TOP,
        (Faces.LEFT, Faces.RIGHT) => Faces.BOTTOM,
        (Faces.LEFT, Faces.TOP) => Faces.RIGHT,
        (Faces.LEFT, Faces.BOTTOM) => Faces.LEFT,

        (Faces.RIGHT, Faces.RIGHT) => Faces.TOP,
        (Faces.RIGHT, Faces.LEFT) => Faces.BOTTOM,
        (Faces.RIGHT, Faces.TOP) => Faces.LEFT,
        (Faces.RIGHT, Faces.BOTTOM) => Faces.RIGHT,

        _ => face
    };

    public static int GetQuarterRotations(Faces face, Faces rotation)
        => (face, rotation) switch {
            (Faces.FRONT, Faces.LEFT) => 1,
            (Faces.FRONT, Faces.RIGHT) => -1,
            (Faces.BACK, Faces.LEFT) => -1,
            (Faces.BACK, Faces.RIGHT) => 1,
            (Faces.LEFT, Faces.FRONT) => 1,
            (Faces.LEFT, Faces.BACK) => -1,
            (Faces.RIGHT, Faces.FRONT) => -1,
            (Faces.RIGHT, Faces.BACK) => 1,
            _ => 0
        };

    public static List<Vector2> RotateUvs(List<Vector2> uvs, int quearterTurns) {
        int n = ((quearterTurns % 4) + 4) % 4;

        List<Vector2> result = [];

        for (int i = 0; i < 4; i++)
            result.Add(uvs[(i + n) % 4]);   // n = 1 does the same as your three swaps
        return result;
    }

    private static void Swap<T>(ref T item1, ref T item2)
    {
        var tmp = item1;
        item1 = item2;
        item2 = tmp;
    }

}