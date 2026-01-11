namespace AIFR.Recipes
{
    public static class RecipePermissions
    {
        public const string GroupName = "AIFR";

        public static class Recipes
        {
            public const string Default = GroupName + ".Recipes";
            public const string Create = Default + ".Create";
            public const string Edit = Default + ".Edit";
            public const string Delete = Default + ".Delete";
        }

        public static class Favorites
        {
            public const string View = GroupName + ".Favorites.View";
            public const string Add = GroupName + ".Favorites.Add";
            public const string Remove = GroupName + ".Favorites.Remove";
        }
    }
}
