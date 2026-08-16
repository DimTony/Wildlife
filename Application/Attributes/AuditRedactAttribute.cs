using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class AuditRedactAttribute : Attribute
{
}