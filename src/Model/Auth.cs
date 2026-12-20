/*----------------------------------------------------------------------------
    %%File: Auth
----------------------------------------------------------------------------*/

using Catfun.Controller.FunctionAuthentication;
using Catfun.Types.Model.Auth;
using Catfun.Types.Wire;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Immutable;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Catfun.Controller;
using Catfun.Types.Wire.Catalog;
using TCore.Logging;
using TCore.SqlCore;

namespace Catfun.Model;

/*----------------------------------------------------------------------------
    %%Class: Auth
    %%Qualified: Catfun.Model.Auth
----------------------------------------------------------------------------*/
public static class Auth
{
    public static SymmetricSecurityKey? Key { get; set; }
    public static string Issuer { get; set; } = string.Empty;
    public static string Audience { get; set; } = string.Empty;


    /*----------------------------------------------------------------------------
        %%Function: MakeCatalogItemFromAuthUserEx
        %%Qualified: Catfun.Model.Auth.MakeCatalogItemFromAuthUserEx
    ----------------------------------------------------------------------------*/
    static CatalogItem? MakeCatalogItemFromAuthUserEx(AuthUserEx authUserEx)
    {
        if (authUserEx.CatalogId == null)
            return null;

        return
            new CatalogItem()
            {
                id = authUserEx.CatalogId!.ToString()!,
                name = authUserEx.CatalogName!,
                description = authUserEx.CatalogDescription!,
            };
    }


    /*----------------------------------------------------------------------------
        %%Function: BuildLoginResult
        %%Qualified: Catfun.Model.Auth.BuildLoginResult
    ----------------------------------------------------------------------------*/
    private static LoginResult BuildLoginResult(IReadOnlyCollection<Claim> claims, AuthUserEx authUser)
    {
        return new LoginResult
               {
                   email = authUser.Email,
                   displayName = authUser.DisplayName,
                   userId = authUser.UserId.ToString(),
                   showDatabaseRepair = Claims.DoesClaimContain(claims, TCoreClaimTypes.DatabaseRepair, TCoreClaimTypes.ClaimPresent),
                   allowResetPassword = Claims.DoesClaimContain(claims, TCoreClaimTypes.ResetPassword, TCoreClaimTypes.ClaimPresent),
                   catalog = MakeCatalogItemFromAuthUserEx(authUser),
                   catalogs = null
               };
    }

    /*----------------------------------------------------------------------------
        %%Function: GetAuthInfoFromUser
        %%Qualified: Catfun.Model.Auth.GetAuthInfoFromUser

        get the information for the currently authenticated user.

        if anything is stale (i.e. catalog matches changed, expired, etc, return
        null and we will return unauthorized)
    ----------------------------------------------------------------------------*/
    public static LoginResult GetAuthInfoFromUser(
        CorrelationID correlationId,
        Guid userId,
        ImmutableList<Claim> claims)
    {
        try
        {
            Guid? catalogId = Claims.GetCatalogIdFromClaims(claims);
            if (catalogId == null)
                throw new TcExcptionAuthenticationFailure(correlationId, $"Catalog ID not found in claims.");

            List<AuthUserEx> authUserAndClaims = Session.Database.GetAuthInfoFromUserAndCatalog(correlationId, userId, catalogId!);

            Tuple<AuthUserEx, List<Claim>?, List<CatalogItem>?> authAndClaimsOrCatalogs = BuildAndPrimaryAuthAndClaimsListOrCatalogList(authUserAndClaims);
            AuthUserEx primaryAuth = authAndClaimsOrCatalogs.Item1;
            List<Claim>? claimList = authAndClaimsOrCatalogs.Item2;
            List<CatalogItem>? catalogs = authAndClaimsOrCatalogs.Item3;

            if (catalogs != null)
                throw new TcExcptionAuthenticationFailure(correlationId, $"could not authenticate user with claimed catalog id");

            return BuildLoginResult(claims, primaryAuth);
        }
        catch (SqlExceptionNoResults exc)
        {
            throw new TcExcptionAuthenticationFailure(correlationId, $"no matching results for claimed user and catalog.");
        }
    }

    /*----------------------------------------------------------------------------
        %%Function: BuildAndPrimaryAuthAndClaimsListOrCatalogList
        %%Qualified: Catfun.Model.Auth.BuildAndPrimaryAuthAndClaimsListOrCatalogList

        Given all the auth and claims, return the primary auth user and either
        the list of claims (if there is exactly one catalog matching), or the list
        of catalogs that the user needs to choose from
    ----------------------------------------------------------------------------*/
    private static Tuple<AuthUserEx, List<Claim>?, List<CatalogItem>?> BuildAndPrimaryAuthAndClaimsListOrCatalogList(List<AuthUserEx> authAndClaims)
    {
        AuthUserEx primaryAuth = authAndClaims[0];

        Dictionary<Guid, Tuple<CatalogItem, List<Claim>>> catalogsAndClaims = new();

        foreach (AuthUserEx authUser in authAndClaims)
        {
            // the primary auth has to have a real catalog, if we can
            if (primaryAuth.CatalogId == TCoreClaimTypes.s_rootCatalogId && authUser.CatalogId != TCoreClaimTypes.s_rootCatalogId)
                primaryAuth = authUser;

            if (!catalogsAndClaims.ContainsKey(authUser.CatalogId!.Value))
            {
                catalogsAndClaims.Add(
                    authUser.CatalogId.Value,
                    new Tuple<CatalogItem, List<Claim>>(
                        new CatalogItem()
                        {
                            name = authUser.CatalogName!,
                            description = authUser.CatalogDescription!,
                            id = authUser.CatalogId.Value.ToString()
                        },
                        new List<Claim>()));
            }

            if (authUser.Claim == null)
                continue;

            List<Claim> thisClaims = catalogsAndClaims[authUser.CatalogId!.Value].Item2;

            if (authUser.ClaimValue != null && authUser.ClaimValue.Contains(','))
            {
                string[] values = authUser.ClaimValue.Split(",", StringSplitOptions.TrimEntries);
                foreach (string value in values)
                {
                    thisClaims.Add(new Claim(authUser.Claim, value));
                }
            }
            else
            {
                thisClaims.Add(new Claim(authUser.Claim, authUser.ClaimValue ?? string.Empty));
            }
        }

        int countWithoutRoot = catalogsAndClaims.Count;

        if (catalogsAndClaims.ContainsKey(TCoreClaimTypes.s_rootCatalogId))
            countWithoutRoot--;

        // if we don't have exactly 1 catalog (not including the root), then we have
        // to make the user choose the catalog

        if (countWithoutRoot != 1)
        {
            // we have to return the list of catalogs so the user can choose.
            // DO NOT setup a security token! we don't know what claims to setup
            List<CatalogItem> catalogs = new();

            foreach (Tuple<CatalogItem, List<Claim>> catalogInfo in catalogsAndClaims.Values)
            {
                // don't include the root catalog id
                Guid catalogId = Guid.Parse(catalogInfo.Item1.id);
                if (catalogId != TCoreClaimTypes.s_rootCatalogId)
                    catalogs.Add(catalogInfo.Item1);
            }

            return new Tuple<AuthUserEx, List<Claim>?, List<CatalogItem>?>(primaryAuth, null, catalogs);
        }

        List<Claim> claimList;

        // if we have a catalog that's not the root catalog, then we will start with those claims
        if (primaryAuth.CatalogId != TCoreClaimTypes.s_rootCatalogId && primaryAuth.CatalogId != null)
        {
            claimList = catalogsAndClaims[primaryAuth.CatalogId!.Value].Item2;
            claimList.Add(new Claim(TCoreClaimTypes.CatalogId, primaryAuth.CatalogId!.ToString()!));
        }
        else
        {
            // otherwise, we will start with an empty claim list
            claimList = new();
        }

        claimList.Add(new Claim(ClaimTypes.Name, primaryAuth.DisplayName));
        claimList.Add(new Claim(ClaimTypes.Email, primaryAuth.Email));
        claimList.Add(new Claim(ClaimTypes.NameIdentifier, primaryAuth.UserId.ToString()));

        if (catalogsAndClaims.ContainsKey(TCoreClaimTypes.s_rootCatalogId))
        {
            // we have "root" claims -- these get promoted to just claims
            claimList.AddRange(catalogsAndClaims[TCoreClaimTypes.s_rootCatalogId].Item2);
        }

        return new Tuple<AuthUserEx, List<Claim>?, List<CatalogItem>?>(primaryAuth, claimList, null);
    }

    /*----------------------------------------------------------------------------
        %%Function: BuildLoginResultFromAuthAndClaimsList
        %%Qualified: Catfun.Model.Auth.BuildLoginResultFromAuthAndClaimsList
    ----------------------------------------------------------------------------*/
    private static LoginResult BuildLoginResultFromAuthAndClaimsList(
        List<AuthUserEx> authAndClaims,
        out string? jwt,
        out DateTime? expires)
    {
        jwt = null;
        expires = null;

        Tuple<AuthUserEx, List<Claim>?, List<CatalogItem>?> authAndClaimsOrCatalogs = BuildAndPrimaryAuthAndClaimsListOrCatalogList(authAndClaims);
        AuthUserEx primaryAuth = authAndClaimsOrCatalogs.Item1;
        List<Claim>? claimList = authAndClaimsOrCatalogs.Item2;
        List<CatalogItem>? catalogs = authAndClaimsOrCatalogs.Item3;

        if (catalogs != null)
        {
            // handle the case where the user needs to choose from multiple catalogs
            return new LoginResult()
                   {
                       email = primaryAuth.Email,
                       displayName = primaryAuth.DisplayName,
                       userId = primaryAuth.UserId.ToString(),
                       showDatabaseRepair = false,
                       allowResetPassword = false,
                       catalog = null,
                       catalogs = catalogs.ToArray()
                   };
        }

        if (claimList == null)
            throw new TcExcption("Claim list and catalogs is null");

        expires = DateTime.UtcNow.AddDays(14);

        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
                                                  {
                                                      Subject = new ClaimsIdentity(claimList),
                                                      Expires = expires,
                                                      SigningCredentials = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256Signature),
                                                      Audience = Audience,
                                                      Issuer = Issuer
                                                  };

        SecurityToken token = handler.CreateToken(tokenDescriptor);
        jwt = handler.WriteToken(token);

        return BuildLoginResult(claimList, primaryAuth);
    }

    /*----------------------------------------------------------------------------
        %%Function: Login
        %%Qualified: Catfun.Model.Auth.Login
    ----------------------------------------------------------------------------*/
    public static LoginResult Login(CorrelationID correlationId, LoginParams? login, out string? jwt, out DateTime? expires)
    {
        if (login == null)
            throw new Catfun.Controller.TcExcptionInvalidArgument();

        Guid? catalogId = null;

        if (!string.IsNullOrEmpty(login.catalogId))
        {
            catalogId = Guid.Parse(login.catalogId);
        }

        List<AuthUserEx> authAndClaims = Session.Database.GetAuthAndClaimsForEmailAndCatalog(correlationId, login.email, catalogId);
        AuthUserEx primaryAuth = authAndClaims[0];

        if (!BCrypt.Net.BCrypt.Verify(login.password, primaryAuth.Password))
            throw new Catfun.Controller.TcExcptionAuthenticationFailure();

        return BuildLoginResultFromAuthAndClaimsList(authAndClaims, out jwt, out expires);
    }

    /*----------------------------------------------------------------------------
        %%Function: IsValidEmail
        %%Qualified: Catfun.Model.Auth.IsValidEmail
    ----------------------------------------------------------------------------*/
    private static bool IsValidEmail(string email)
    {
        Regex emailRegex = new Regex(@"^[^\s\.]+@([^\s\.]+\.)+[^\s\.]+$");
        return emailRegex.IsMatch(email);
    }

    /*----------------------------------------------------------------------------
        %%Function: ValidateUserCreateParamsAndHashPassword
        %%Qualified: Catfun.Model.Auth.ValidateUserCreateParamsAndHashPassword
    ----------------------------------------------------------------------------*/
    public static void ValidateUserCreateParamsAndHashPassword(CreateAuthUserParam createParams)
    {
        if (string.IsNullOrWhiteSpace(createParams.Email))
            throw new ArgumentNullException(nameof(createParams.Email));

        if (string.IsNullOrWhiteSpace(createParams.Password))
            throw new ArgumentNullException(nameof(createParams.Password));

        createParams.Email = createParams.Email.Trim();

        if (!IsValidEmail(createParams.Email))
            throw new ArgumentException("email address invalid", nameof(createParams));

        createParams.Password = BCrypt.Net.BCrypt.HashPassword(createParams.Password);
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateAuthUser
        %%Qualified: Catfun.Model.Auth.CreateAuthUser
    ----------------------------------------------------------------------------*/
    public static CreateAuthUserResult CreateAuthUser(CorrelationID correlationId, CreateAuthUserParam createParams)
    {
        if (string.IsNullOrEmpty(createParams.Email))
            throw new Catfun.Controller.TcExcptionInvalidArgument("email address null or empty");

        ValidateUserCreateParamsAndHashPassword(createParams);
        Guid userId = Session.Database.CreateAuthUserForEmailPassword(correlationId, createParams.Email, createParams.Password);

        return new CreateAuthUserResult
               {
                   UserId = userId.ToString()
               };
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateAuthUserWithProfile
        %%Qualified: Catfun.Model.Auth.CreateAuthUserWithProfile
    ----------------------------------------------------------------------------*/
    public static CreateAuthUserResult CreateAuthUserWithProfile(CorrelationID correlationId, CreateAuthUserWithProfileParam createParams)
    {
        if (string.IsNullOrEmpty(createParams.AuthUser.Email))
            throw new Catfun.Controller.TcExcptionInvalidArgument("email address null or empty");

        ValidateUserCreateParamsAndHashPassword(createParams.AuthUser);
        Guid userId = Session.Database.CreateAuthUserForEmailPassword(correlationId, createParams.AuthUser.Email, createParams.AuthUser.Password);

        Session.Database.SetUserProfile(
            correlationId,
            userId,
            createParams.UserProfile.FirstName,
            createParams.UserProfile.LastName);

        return new CreateAuthUserResult
               {
                   UserId = userId.ToString()
               };
    }
}
