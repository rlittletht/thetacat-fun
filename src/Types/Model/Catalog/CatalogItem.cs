/*----------------------------------------------------------------------------
    %%File: CatalogItem
----------------------------------------------------------------------------*/
namespace Catfun.Types.Model.Catalog;

/*----------------------------------------------------------------------------
    %%Class: CatalogItem
    %%Qualified: Catfun.Types.Model.Catalog.CatalogItem
----------------------------------------------------------------------------*/
public class CatalogItem
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    /*----------------------------------------------------------------------------
        %%Function: ToWire
        %%Qualified: Catfun.Types.Model.Catalog.CatalogItem.ToWire
    ----------------------------------------------------------------------------*/
    public Catfun.Types.Wire.Catalog.CatalogItem ToWire()
    {
        return new Catfun.Types.Wire.Catalog.CatalogItem
        {
            id = Id.ToString(),
            name = Name,
            description = Description
        };
    }
}
