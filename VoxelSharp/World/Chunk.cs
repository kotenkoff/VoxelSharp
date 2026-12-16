namespace VoxelSharp.World;

internal class Chunk(ChunkPos pos)
{
    public const int SIZE_X = 16;
    public const int SIZE_Y = 128;
    public const int SIZE_Z = 16;
    public ChunkPos Pos { get; } = pos;
    public ushort[] Blocks = new ushort[SIZE_X * SIZE_Y * SIZE_Z];
    //public bool IsDirty;
    
    public int Index(int x, int y, int z) => x + z * SIZE_X + y * SIZE_X * SIZE_Z;

    /// <summary>Возвращает Id блока по указанной позиции.</summary>
    /// <param name="x">Позиция по X.</param>
    /// <param name="y">Позиция по Y.</param>
    /// <param name="z">Позиция по Z.</param>
    /// <returns>Id блока. 0 если блок воздух или указанные координаты выходят за рамки чанка.</returns>
    public ushort Get(int x, int y, int z)
    {
        if (x < 0 || x >= SIZE_X || y < 0 || y >= SIZE_Y || z < 0 || z >= SIZE_Z)
            return 0;
        return Blocks[Index(x, y, z)];
    }

    /// <summary>Ставит блок в указанной позиции. Возвращает успех постановки.</summary>
    /// <param name="x">Позиция по X.</param>
    /// <param name="y">Позиция по Y.</param>
    /// <param name="z">Позиция по Z.</param>
    /// <param name="id">Id блока.</param>
    public void Set(int x, int y, int z, ushort id)
    {
        if (x < 0 || x >= SIZE_X || y < 0 || y >= SIZE_Y || z < 0 || z >= SIZE_Z) return;
        Blocks[Index(x, y, z)] = id;
    }
}