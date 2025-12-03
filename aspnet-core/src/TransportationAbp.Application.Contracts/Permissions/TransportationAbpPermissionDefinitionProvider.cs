using TransportationAbp.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TransportationAbp.Permissions;

public class TransportationAbpPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(TransportationAbpPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(TransportationAbpPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TransportationAbpResource>(name);
    }
}
