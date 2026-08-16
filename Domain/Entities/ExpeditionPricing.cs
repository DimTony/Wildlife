using Domain.Common;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class ExpeditionPricing : EntityBase
{
    public Guid ExpeditionId { get; private set; }

    public RegistrationType RegistrationType { get; private set; }

    public decimal Price { get; private set; }
}
