namespace ShopList.Maui.Data.Configuration
{
    public static  class Constants
    {
        public const string DatabaseFilename = "ShopList.db3";
        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}
