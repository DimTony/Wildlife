using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Constants;

public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";

    public const string ExpeditionManager = "ExpeditionManager";

    public const string OperationsOfficer = "OperationsOfficer";

    public const string MedicalReviewer = "MedicalReviewer";

    public const string FinanceOfficer = "FinanceOfficer";

    public const string SupportOfficer = "SupportOfficer";

    public static readonly string[] All =
    [
        SuperAdmin,
        ExpeditionManager,
        OperationsOfficer,
        MedicalReviewer,
        FinanceOfficer,
        SupportOfficer
    ];
}
