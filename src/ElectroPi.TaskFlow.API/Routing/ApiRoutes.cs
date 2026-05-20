namespace ElectroPi.TaskFlow.API.Routing;

public static class ApiRoutes
{
    public const string VersionParameter = "{version:apiVersion}";

    private const string ApiRoot = $"api/v{VersionParameter}";

    public static class V1
    {
        public const string ApiVersion = "1.0";
        public const int Major = 1;
        public const int Minor = 0;

        public static class Auth
        {
            public const string Controller = $"{ApiRoot}/auth";

            public const string Register = "register";
            public const string Login = "login";
        }

        public static class Projects
        {
            public const string Controller = $"{ApiRoot}/projects";

            public const string List = "";
            public const string ById = "{id:guid}";
        }

        public static class Tasks
        {
            public const string Controller = $"{ApiRoot}/tasks";

            public const string List = "";
            public const string ByProject = "by-project/{projectId:guid}";
            public const string ByIdStatus = "{id:guid}/status";
            public const string ById = "{id:guid}";
        }
    }

    public static class RouteParams
    {
        public const string Id = "id";
        public const string ProjectId = "projectId";
        public const string Version = "version";
    }
}
