namespace BrokerPortal.Core;

public record DeclarationLine(
    string HsCode,
    string Description,
    decimal Quantity,
    string UnitOfMeasure,
    decimal ImportValue,
    string OriginCountry);
