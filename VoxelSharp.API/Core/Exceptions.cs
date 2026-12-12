namespace VoxelSharp.API.Core;

public class ResourceLocationException(string message) : Exception(message);
public class BlockRegistryException(string message) : Exception(message);
public class ModServicesException(string message) : Exception(message);