/*----------------------------------------------------------------------------
    %%File: UserProfile
----------------------------------------------------------------------------*/
using Catfun.Controller;

namespace Catfun.Types.Model.UserProfile;

/*----------------------------------------------------------------------------
    %%Class: UserProfile
    %%Qualified: Catfun.Types.Model.UserProfile.UserProfile
----------------------------------------------------------------------------*/
public class UserProfile
{
    public Guid Id { get; set; } = Guid.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    /*----------------------------------------------------------------------------
        %%Function: CreateFromWire
        %%Qualified: Catfun.Types.Model.UserProfile.UserProfile.CreateFromWire
    ----------------------------------------------------------------------------*/
    public static UserProfile CreateFromWire(Catfun.Types.Wire.UserProfile.UserProfile wire)
    {
        if (!Guid.TryParse(wire.id, out Guid parsedId))
        {
            throw new TcExcptionInvalidArgument("Unable to parse user profile id as a guid.");
        }

        return new UserProfile
        {
            Id = parsedId,
            FirstName = wire.firstName,
            LastName = wire.lastName
        };
    }

    /*----------------------------------------------------------------------------
        %%Function: ToWire
        %%Qualified: Catfun.Types.Model.UserProfile.UserProfile.ToWire
    ----------------------------------------------------------------------------*/
    public Catfun.Types.Wire.UserProfile.UserProfile ToWire()
    {
        return new Catfun.Types.Wire.UserProfile.UserProfile
        {
            id = Id.ToString(),
            firstName = FirstName,
            lastName = LastName
        };
    }
}
