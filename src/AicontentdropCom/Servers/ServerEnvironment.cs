namespace AicontentdropCom.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// Production
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
