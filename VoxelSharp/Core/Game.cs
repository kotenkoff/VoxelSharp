using System.Collections.Concurrent;
using System.Globalization;
using System.Numerics;
using System.Text;
using Raylib_cs;
using Serilog;
using VoxelSharp.Graphics;
using VoxelSharp.Player;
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

    private bool _windowShouldClose = false;
    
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

        var debugTemplate = CompositeFormat.Parse("{0} FPS\nPlayer XYZ - {1:N1}\n{2}");
        
        while (!_windowShouldClose)
        {
            float deltaTime = Raylib.GetFrameTime();

            var input = FrameInput.Capture();
            
            int screenWidth = Raylib.GetScreenWidth();
            int screenHeight = Raylib.GetScreenHeight();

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

            if (input.Esc && !_player.IsMenuOpen())
                _windowShouldClose = true;
            
            
            World.UpdateChunks(_cam.Position, _chunksRadius, _rebuildRequests, _chunkMeshes);
            
            _player.Update(World, deltaTime, ref _cam, ref input, _look);
            _player.UpdateRaycast(World, _dirtyChunks, ref _cam, ref input);
            _player.UpdateHotbarInput(ref input);
            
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

                //Rlgl.SetLineWidth(1.0f);
                Raylib.DrawLine(screenWidth / 2 - 5, screenHeight / 2, screenWidth / 2 + 5, 
                    screenHeight / 2, Color.White);
                Raylib.DrawLine(screenWidth / 2, screenHeight / 2 - 5, screenWidth / 2, 
                    screenHeight / 2 + 5, Color.White);
                
                _player.DrawHotbar(screenWidth, screenHeight);
                _player.DrawCreativeMenu(screenWidth, screenHeight);

                Raylib.DrawText(
                    string.Format(CultureInfo.InvariantCulture, debugTemplate, Raylib.GetFPS(), _player.Position,
                        ChunkPos.FromWorld(_player.Position.X, _player.Position.Z)),
                    0, 0, 30, Color.Black);
            Raylib.EndDrawing();
            Rlgl.SetLineWidth(1.0f);
        }
    }
}
