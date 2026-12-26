using VoxelSharp.API.Core;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Items;
using VoxelSharp.API.Data;

namespace RubyChestMod;

public class RubyChestModMain : IMod
{
    public void OnLoad(IModContext context)
    {
        context.Logger.Info("Ruby Chest Mod Loaded");
        
        // Register block
        BlockRegistry.Register(new BlockDefinition(Identifier.Parse("rubychestmod:ruby_chest"),
            TextureIds.Uniform(Identifier.Parse("rubychestmod:textures/ruby_chest.png")))
        {
            DataId = Identifier.Parse("rubychestmod:ruby_chest_data"),
            Container = new RubyChestContainer(),
            DropsItem = Identifier.Parse("rubychestmod:ruby_chest")
        });

        // Register data for block
        DataRegistry.Register(Identifier.Parse("rubychestmod:ruby_chest_data"), () => new RubyChestData());
        
        // Register block's item
        ItemRegistry.Register(new itemDefinition(Identifier.Parse("rubychestmod:ruby_chest"),
            Identifier.Parse("rubychestmod:textures/ruby_chest.png"))
        {
            PlacesBlock = Identifier.Parse("rubychestmod:ruby_chest")
        });
    }
}