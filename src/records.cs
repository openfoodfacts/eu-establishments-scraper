public record CountryCodeUsage(
    string Translation,
    string[] AdditionalUnlocodeCountryCodes,
    string[] RestrictedLocodes,
    string TypeId
);

public record Country(
    string Translation,
    CountryCodeUsage[] CountryCodeUsages,
    string Iso31661NumericCode,
    string[] LocationCountryCodes,
    bool Regular,
    string Code
);

public record ClassificationSectionChapter(
    string Translation,
    string Id
);

public record ClassificationSectionId(
    string Translation,
    ClassificationSectionChapter ClassificationSectionChapter,
    bool MandatoryValidFrom,
    bool MandatoryOperatorActivityIdentifier,
    bool MandatoryMainOperatorIdentifier,
    bool MandatoryValidTo,
    bool MandatoryMeansOfTransport,
    bool AbpApplicableToMemberStates,
    bool LmsApplicableToThirdCountry,
    string Code,
    string Id
);

public record EstablishmentListingId(
    ClassificationSectionId ClassificationSectionId,
    Country Country
);

public record EstablishmentListing(
    EstablishmentListingId EstablishmentListingId,
    ClassificationSectionChapter ClassificationSectionChapter,
    string[] EstablishmentListingDisclaimers,
    int NumberOfEstablishments,
    bool AbpApplicableToMemberStates,
    bool FisheryProducts,
    DateTimeOffset LastUpdate,
    bool ControlPosts,
    bool GerminalProducts,
    bool AnimalByproducts,
    ClassificationSectionId ClassificationSectionId,
    Country Country
);

public record Street(
    string Value,
    string? HighlightedValue
);

public record HierarchicalRegion(
    int Id,
    string? Code,
    string Name
);

public record TerritorialArea(
// Falls nötig, Felder ergänzen
);

public record CityReference(
    int CityId,
    string? PostalCode,
    string Name,
    Country Country,
    HierarchicalRegion[] HierarchicalRegions,
    TerritorialArea[] TerritorialAreas,
    bool Confidential
);

public record Address(
    int Id,
    Street Street,
    CityReference CityReference,
    string? CityPostalCodeExt,
    bool Confidential
);

public record OperatorActivityType(
    string Translation,
    string OfficialCode,
    bool FishingVessel,
    bool EquineEmbryo,
    string OfficialCodeAndTranslation,
    bool BovineSemen,
    string Id
);

public record Remark(
    string? Text,
    string? Type
);

public record ProductType(
    string Translation,
    string[] ClassificationSectionChapters,
    string Id,
    bool Active
);

public record TseFeedBanRegistration(
    string? Translation,
    string[]? ClassificationSectionChapters,
    string? Id,
    bool? Active
);

public record GerminalProductType(
    string? Code,
    string? Description
);

public record PastValidityPeriod(
    DateTime? ValidFrom,
    DateTime? ValidTo,
    string? Reason
);

public record ControlPost(
    string? Name,
    string? ApprovalNumber,
    Address? Address
);

public record Establishment(
    int OperatorId,
    string OperatorName,
    bool Confidential,
    string ApprovalNumber,
    Address Address,
    Remark[] Remarks,
    OperatorActivityType[] OperatorActivityTypes,
    bool Category1,
    bool Category2,
    bool Category3,
    ProductType[] ProductTypes,
//    TseFeedBanRegistration[] TseFeedBanRegistrations,
    GerminalProductType[] GerminalProductTypes,
    DateTimeOffset? PublicationDateTime,
    DateTimeOffset? ValidFrom,
    DateTimeOffset? ValidTo,
    PastValidityPeriod[] PastValidityPeriods,
    string? ImoNumber,
    string? TeamVeterinarian,
    OperatorActivityType[] AssociatedOperatorActivityTypes,
    bool ChanProcedure,
    ControlPost? ControlPost,
    DateTimeOffset LastUpdate,
    string Street,
    CityReference CityReference
);
