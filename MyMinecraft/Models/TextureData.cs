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

        return GetUVsWithRot(face, topLeft, type, Opposite(rotation));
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
        Faces sourceFace = MapFaceRotation(face, rotation);

        if (!blockUVs.TryGetValue(type, out var faceUVs) ||
            !faceUVs.TryGetValue(sourceFace, out topLeft))
        {
            throw new KeyNotFoundException($"UV coordinates not found for {type} - {face}");
        }

        var uvsToRotate = GetUVsNoRotation(face, topLeft);

        if (rotation != Faces.TOP)
        {
            int t = 1;

            if (face == Faces.RIGHT)
                t = 3;

            if (face == Faces.TOP)
                t = rotation switch
                {
                    Faces.FRONT => 1,
                    Faces.BACK => 3,
                    Faces.LEFT => 0,
                    Faces.RIGHT => 2,
                    _ => 1
                };
            if (face == Faces.BOTTOM)
                t = rotation switch
                {
                    Faces.FRONT => 0,
                    Faces.BACK => 2,
                    Faces.LEFT => 1,
                    Faces.RIGHT => 3,
                    _ => 1
                };

            uvsToRotate = [
                uvsToRotate[t % 4],
                uvsToRotate[(t + 1) % 4],
                uvsToRotate[(t + 2) % 4],
                uvsToRotate[(t + 3) % 4]
            ];
        }

        return uvsToRotate;
    }

    public static Faces MapFaceRotation(Faces face, Faces rotation)
    {
        // Handle rotation for the FRONT face
        if (rotation == Faces.FRONT)
        {
            if (face == Faces.FRONT)
                return Faces.TOP;
            if (face == Faces.BACK)
                return Faces.BOTTOM;
            if (face == Faces.TOP)
                return Faces.BACK;
            if (face == Faces.BOTTOM)
                return Faces.FRONT;
        }

        // Handle rotation for the BACK face (reversing FRONT logic)
        if (rotation == Faces.BACK)
        {
            if (face == Faces.TOP)
                return Faces.FRONT;
            if (face == Faces.BOTTOM)
                return Faces.BACK;
            if (face == Faces.FRONT)
                return Faces.BOTTOM;
            if (face == Faces.BACK)
                return Faces.TOP;
        }

        // Handle rotation for the LEFT face
        if (rotation == Faces.LEFT)
        {
            if (face == Faces.TOP)
                return Faces.RIGHT;
            if (face == Faces.BOTTOM)
                return Faces.LEFT;
            if (face == Faces.RIGHT)
                return Faces.BOTTOM;
            if (face == Faces.LEFT)
                return Faces.TOP;
        }

        // Handle rotation for the RIGHT face
        if (rotation == Faces.RIGHT)
        {
            if (face == Faces.TOP)
                return Faces.LEFT;
            if (face == Faces.BOTTOM)
                return Faces.RIGHT;
            if (face == Faces.LEFT)
                return Faces.BOTTOM;
            if (face == Faces.RIGHT)
                return Faces.TOP;
        }

        // If no match (or other rotations), return the face as is
        return face;
    }

    public static Faces Opposite(Faces f) => f switch
    {
        Faces.FRONT => Faces.BACK,
        Faces.BACK => Faces.FRONT,
        Faces.LEFT => Faces.RIGHT,
        Faces.RIGHT => Faces.LEFT,
        Faces.TOP => Faces.BOTTOM,
        Faces.BOTTOM => Faces.TOP,
        _ => f
    };

    private static void Swap<T>(ref T item1, ref T item2)
    {
        var tmp = item1;
        item1 = item2;
        item2 = tmp;
    }

}