namespace VoxelSharp.World;

internal class Chunk(ChunkPos pos)
{
    public const int SIZE = 16;
    public ChunkPos Pos { get; } = pos;
    public ushort[] Blocks = new ushort[SIZE * SIZE * SIZE];
    public bool IsDirty;
    
    public int Index(int x, int y, int z) => x + z * SIZE + y * SIZE * SIZE;

    /// <summary>Возвращает Id блока по указанной позиции.</summary>
    /// <param name="x">Позиция по X.</param>
    /// <param name="y">Позиция по Y.</param>
    /// <param name="z">Позиция по Z.</param>
    /// <returns>Id блока. 0 если блок воздух или указанные координаты выходят за рамки чанка.</returns>
    public ushort Get(int x, int y, int z)
    {
        if (x < 0 || x >= SIZE || y < 0 || y >= SIZE || z < 0 || z >= SIZE)
            return 0;
        return Blocks[Index(x, y, z)];
    }

    /// <summary>Ставит блок в указанной позиции. Возвращает успех постановки.</summary>
    /// <param name="x">Позиция по X.</param>
    /// <param name="y">Позиция по Y.</param>
    /// <param name="z">Позиция по Z.</param>
    /// <param name="id">Id блока.</param>
    /// <returns>True - если был блок успешно поставлен, false - если блок не был поставлен (возможно координаты слишком большие).</returns>
    public bool Set(int x, int y, int z, ushort id)
    {
        if (x < 0 || x >= SIZE || y < 0 || y >= SIZE || z < 0 || z >= SIZE) return false;
        Blocks[Index(x, y, z)] = id;
        return true;
    }
}