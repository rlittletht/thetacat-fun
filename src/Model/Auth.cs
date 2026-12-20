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
using TCore.Logging;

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
            showDatabaseRepair = false,
            allowResetPassword = false
        };
    }

    /*----------------------------------------------------------------------------
        %%Function: GetAuthInfoFromUser
        %%Qualified: Catfun.Model.Auth.GetAuthInfoFromUser
    ----------------------------------------------------------------------------*/
    public static LoginResult GetAuthInfoFromUser(
        CorrelationID correlationId,
        Guid userId,
        ImmutableList<Claim> claims)
    {
        AuthUserEx authUser = Session.Database.GetAuthInfoFromUser(correlationId, userId);
        return BuildLoginResult(claims, authUser);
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

        AuthUserEx primaryAuth = authAndClaims[0];
        List<Claim> claimList = new List<Claim>();

        foreach (AuthUserEx authUser in authAndClaims)
        {
            if (authUser.Claim == null)
                continue;

            if (authUser.ClaimValue != null && authUser.ClaimValue.Contains(','))
            {
                string[] values = authUser.ClaimValue.Split(",", StringSplitOptions.TrimEntries);
                foreach (string value in values)
                {
                    claimList.Add(new Claim(authUser.Claim, value));
                }
            }
            else
            {
                claimList.Add(new Claim(authUser.Claim, authUser.ClaimValue ?? string.Empty));
            }
        }

        claimList.Add(new Claim(ClaimTypes.Name, primaryAuth.DisplayName));
        claimList.Add(new Claim(ClaimTypes.Email, primaryAuth.Email));
        claimList.Add(new Claim(ClaimTypes.NameIdentifier, primaryAuth.UserId.ToString()));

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

        List<AuthUserEx> authAndClaims = Session.Database.GetAuthAndClaimsForEmail(correlationId, login.Email);
        AuthUserEx primaryAuth = authAndClaims[0];

        if (!BCrypt.Net.BCrypt.Verify(login.Password, primaryAuth.Password))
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
