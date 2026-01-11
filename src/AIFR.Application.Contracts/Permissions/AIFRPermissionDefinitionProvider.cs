using AIFR.Localization;
using AIFR.Recipes;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace AIFR.Permissions;

public class AIFRPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(AIFRPermissions.GroupName, L("Permission:AIFR"));

        var booksPermission = group.AddPermission(AIFRPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(AIFRPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(AIFRPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(AIFRPermissions.Books.Delete, L("Permission:Books.Delete"));

        var recipes = group.AddPermission(RecipePermissions.Recipes.Default, L("Permission:Recipes"));
        recipes.AddChild(RecipePermissions.Recipes.Create, L("Permission:Recipes.Create"));
        recipes.AddChild(RecipePermissions.Recipes.Edit, L("Permission:Recipes.Edit"));
        recipes.AddChild(RecipePermissions.Recipes.Delete, L("Permission:Recipes.Delete"));

        var favs = group.AddPermission(RecipePermissions.Favorites.View, L("Permission:Favorites.View"));
        favs.AddChild(RecipePermissions.Favorites.Add, L("Permission:Favorites.Add"));
        favs.AddChild(RecipePermissions.Favorites.Remove, L("Permission:Favorites.Remove"));
    }


    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AIFRResource>(name);
    }
}
