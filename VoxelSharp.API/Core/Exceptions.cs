namespace VoxelSharp.API.Core;

public class IdentifierException(string message) : Exception(message);
public class BlockRegistryException(string message) : Exception(message);
public class ModServicesException(string message) : Exception(message);
public class ItemRegistryException(string message) : Exception(message);
public class DataRegistryException(string message) : Exception(message);