using System.Collections.Concurrent;
using System.Globalization;
using System.Numerics;
using System.Text;
using Raylib_cs;
using Serilog;
using VoxelSharp.API.Events;
using VoxelSharp.API.Items;
using VoxelSharp.Graphics;
using VoxelSharp.Player;
using VoxelSharp.World;

namespace VoxelSharp.Core;

internal class Game
{
    private ConcurrentQueue<ChunkPos> _rebuildRequests = new();
    private ConcurrentQueue<(ChunkPos, List<Vertex> v, List<ushort> i)> _readyMeshes = new();
    private Dictionary<ChunkPos, Mesh> _chunkMeshes = new();

    public World.World World { get; private set;  } = new();
    private Player.Player _player = new()
    {
        Position = new Vector3(0.0f, 100.0f, 0.0f),
    };

    private int _chunksRadius = 7;

    private bool _windowShouldClose = false;

    private readonly CompositeFormat _debugTemplate = CompositeFormat.Parse("{0} FPS\nPlayer XYZ - {1:N1}\n{2}");
    
    private const float TICK_RATE = 1f / 20f;
    private const float MAX_ACCUMULATOR = TICK_RATE * 5; 
    private float _tickAccumulator;
    private long _tickCount;
    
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
        

        var input = new FrameInput();
        
        while (!_windowShouldClose)
        {
            float deltaTime = Raylib.GetFrameTime();
            input.Update();
            
            if (input.EscPressed && !_player.AnyUiOpen)
                _windowShouldClose = true;
            
            int screenWidth = Raylib.GetScreenWidth();
            int screenHeight = Raylib.GetScreenHeight();
            
            
            _player.Update(World, deltaTime, input);
            _player.UpdateRaycast(World, deltaTime, input);
            _player.UpdateHotbarInput(input);
            input.ConsumeMouseDelta();

            _tickAccumulator = Math.Min(_tickAccumulator + deltaTime, MAX_ACCUMULATOR);
            while (_tickAccumulator >= TICK_RATE)
            {
                WorldTick(TICK_RATE, input);
                _tickAccumulator -= TICK_RATE;
                _tickCount++;
            }
            
            input.Consume();
            
            Render(screenWidth, screenHeight);
        }
    }

    private void WorldTick(float deltaTime, FrameInput input)
    {
        World.UpdateChunks(_player.Position, _chunksRadius, _rebuildRequests, _chunkMeshes);
        World.FlushDirtyChunks(_rebuildRequests);
        
        World.TickActiveBlocks(deltaTime);
        
        ModEvents.InvokeWorldTick();
    }

    private void Render(int screenWidth, int screenHeight)
    {
        _player.UpdateCamForRender();
        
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
        
        Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.SkyBlue);
                
            Raylib.BeginBlendMode(BlendMode.Alpha);
                Raylib.BeginMode3D(_player.Camera);
                    foreach (var (pos, mesh) in _chunkMeshes)
                        Raylib.DrawMesh(mesh, TextureAtlas.Material, Matrix4x4.Identity);

                    foreach (var item in World.ItemEntities)
                    {
                        var def = ItemRegistry.GetDefinition(item.Stack.ItemId);
                        Raylib.DrawBillboardRec(_player.Camera, TextureAtlas.Texture,
                            TextureAtlas.GetPixelRectangle(def.Texture), item.Position, new Vector2(0.4f), Color.White);
                    }

                    _player.DrawSelection();
                Raylib.EndMode3D();
            Raylib.EndBlendMode();

            //Rlgl.SetLineWidth(1.0f);
            Raylib.DrawLine(screenWidth / 2 - 5, screenHeight / 2, screenWidth / 2 + 5, 
                screenHeight / 2, Color.White);
            Raylib.DrawLine(screenWidth / 2, screenHeight / 2 - 5, screenWidth / 2, 
                screenHeight / 2 + 5, Color.White);
                
            _player.DrawHotbar(screenWidth, screenHeight);
            _player.DrawUi(screenWidth, screenHeight);

            Raylib.DrawText(
                string.Format(CultureInfo.InvariantCulture, _debugTemplate, Raylib.GetFPS(), _player.Position,
                    ChunkPos.FromWorld(_player.Position.X, _player.Position.Z)),
                0, 0, 30, Color.Black);
        Raylib.EndDrawing();
        Rlgl.SetLineWidth(1.0f);
    }
}
