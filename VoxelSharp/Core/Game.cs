using System.Collections.Concurrent;
using System.Numerics;
using Raylib_cs;
using Serilog;
using VoxelSharp.Graphics;
using VoxelSharp.World;

namespace VoxelSharp.Core;

internal class Game
{
    private ConcurrentQueue<ChunkPos> _rebuildRequests = new();
    private ConcurrentQueue<(ChunkPos, List<Vertex> v, List<ushort> i)> _readyMeshes = new();
    private Dictionary<ChunkPos, Mesh> _chunkMeshes = new();
    private ConcurrentDictionary<ChunkPos, byte> _dirtyChunks = new();

    public World.World World { get; private set;  } = new();
    private Player.Player _player = new()
    {
        Position = new Vector3(0.0f, 100.0f, 0.0f),
    };

    private int _chunksRadius = 7;
    private bool _look = true;

    private Camera3D _cam = new()
    {
        Position = new Vector3(30.0f, 25.0f, 30.0f),
        Target = new Vector3(30.0f, 25.0f, 29.0f),
        FovY = 90.0f,
        Up = Vector3.UnitY,
        Projection = CameraProjection.Perspective
    };
    
    public void Run()
    {
        Task.Run(() =>
        {
            while (true)
            {
                if (_rebuildRequests.TryDequeue(out var pos))
                {
                    if (!World.Chunks.ContainsKey(pos)) continue;
                    try
                    {
                        var (v, i) = ChunkMesher.BuildMesh(World, pos);
                        _readyMeshes.Enqueue((pos, v, i));
                    }
                    catch (Exception e)
                    {
                        Log.Error(e, "[WORKER] {Position}: Ошибка во время работы", pos);
                    }
                }
                else Thread.Sleep(1);
            }
        });

        
        float logTimer = 0f;

        while (!Raylib.WindowShouldClose())
        {
            float deltaTime = Raylib.GetFrameTime();
            
            int screenXCenter = Raylib.GetScreenWidth() / 2;
            int screenYCenter = Raylib.GetScreenHeight() / 2;

            while (_readyMeshes.TryDequeue(out var r))
            {
                if (!World.Chunks.ContainsKey(r.Item1)) continue;
                
                if (_chunkMeshes.TryGetValue(r.Item1, out var old))
                {
                    Raylib.UnloadMesh(old);
                    _chunkMeshes.Remove(r.Item1);
                }
                
                if (r.v.Count == 0) continue;
                
                _chunkMeshes[r.Item1] = MeshUploader.Upload(r.v, r.i);
            }

            if (Raylib.IsKeyPressed(KeyboardKey.Tab))
            {
                _look = !_look;
                if (_look) Raylib.DisableCursor();
                else Raylib.EnableCursor();
            }
            
            
            World.UpdateChunks(_cam.Position, _chunksRadius, _rebuildRequests, _chunkMeshes);
            
            _player.Update(World, deltaTime, ref _cam, _look);
            _player.UpdateRaycast(World, _dirtyChunks, ref _cam);


            foreach (var pos in _dirtyChunks.Keys)
                if (_dirtyChunks.TryRemove(pos, out _))
                    _rebuildRequests.Enqueue(pos);
            
            logTimer += deltaTime;
            if (logTimer > 1f)
            {
                logTimer = 0f;
                /*Log.Information("[TICK] Pos={P} Vel={V} Grounded={G} Cam={C} Target={T}",
                    _player.Position, _player.Velocity, _player.IsGrounded, _cam.Position, _cam.Target);*/
            }
            
            Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.SkyBlue);
                
                Raylib.BeginBlendMode(BlendMode.Alpha);
                    Raylib.BeginMode3D(_cam);
                    foreach (var (pos, mesh) in _chunkMeshes)
                        Raylib.DrawMesh(mesh, TextureAtlas.Material, Matrix4x4.Identity);

                    _player.DrawSelection();
                    Raylib.EndMode3D();
                Raylib.EndBlendMode();

                Raylib.DrawLine(screenXCenter - 10, screenYCenter, screenXCenter + 10, screenYCenter, Color.White);
                Raylib.DrawLine(screenXCenter, screenYCenter - 10, screenXCenter, screenYCenter + 10, Color.White);

                Raylib.DrawText($"{Raylib.GetFPS()} FPS", 0, 0, 30, Color.Black);
            Raylib.EndDrawing();
        }
    }
}
