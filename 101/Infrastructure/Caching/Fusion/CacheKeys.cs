namespace _101.Infrastructure.Caching.Fusion
{
    public static class CacheKeys
    {
        public static string GetById(int id) => $"fusion-key-{id}";
    }
}
