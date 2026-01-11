using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.Account;
using Volo.Abp.Identity;
using Volo.Abp.AutoMapper;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Modularity;
using Volo.Abp.TenantManagement;
using AIFR.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.AspNetCore.Mvc;


namespace AIFR;

[DependsOn(
    typeof(AIFRDomainModule),
    typeof(AIFRApplicationContractsModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpAccountApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule)
    )]
public class AIFRApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<AIFRApplicationModule>();
        });
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(AIFRApplicationModule).Assembly);
        });


    }


    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<AbpPermissionOptions>(options =>
        {
            options.DefinitionProviders.Add<AIFRPermissionDefinitionProvider>();
        });
    }
}
