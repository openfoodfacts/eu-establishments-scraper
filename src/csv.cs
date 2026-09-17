#:package Csv

sealed record CsvRecord(string CountryCode, string ClassificationSectionCode, string ApprovalNumber, string Name, string Street, string PostalCode, string City);
