/*----------------------------------------------------------------------------
    %%File: TCoreClaimTypes
----------------------------------------------------------------------------*/
namespace Catfun.Controller.FunctionAuthentication;

/*----------------------------------------------------------------------------
    %%Class: TCoreClaimTypes
    %%Qualified: Catfun.Controller.FunctionAuthentication.TCoreClaimTypes
----------------------------------------------------------------------------*/
public static class TCoreClaimTypes
{
    public const string UserId = "https://www.thetasoft.com/claimTypes/userId";
    public const string GroupId = "https://www.thetasoft.com/claimTypes/groupId";
    public const string DatabaseRepair = "https://www.thetasoft.com/claimTypes/databaseRepair";
    public const string ResetPassword = "https://www.thetasoft.com/claimTypes/resetPassword";
    public const string CreateTests = "https://www.thetasoft.com/claimTypes/createTests";
    public const string AssetAccess = "https://www.thetasoft.com/claimTypes/assetAccess";
    public const string UserProfile = "https://www.thetasoft.com/claimTypes/userProfile";
    public const string ClaimPresent = "true";

    public const string Access_Read = "read";
    public const string Access_Write = "write";
    public const string Access_Create = "create";
    public const string Access_Delete = "delete";

    public static HashSet<string> Access_Claims = new HashSet<string> { Access_Read, Access_Write, Access_Create };
    public static readonly Guid s_RexGroupId = Guid.Empty;
}
