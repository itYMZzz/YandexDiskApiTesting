namespace Framework.Constants
{
    public class YandexApiConstants
    {
        public const string FileTypeParam = "file";
        public const string FromParam = "from";
        public const string PathParam = "path";
        public const string OverwriteParam = "overwrite";
        public const string HrefLinkParam = "href";
        public const string PermanentlyParam = "permanently";
    }

    public class YandexApiEndpoints
    {
        public const string ResourcesUploadEndpoint = "resources/upload";
        public const string MoveFileEndpoint = "resources/move";
        public const string ResourcesEndpoint = "resources";
        public const string TrashResourcesEndpoint = "trash/resources";
        public const string RestoreTrashFileEndpoint = "trash/resources/restore";
        public const string DonwloadEndpoint = "resources/download";
    }

    public class YandexApiHeadersConstants
    {
        public const string AuthHeader = "Authorization";
    }
}
