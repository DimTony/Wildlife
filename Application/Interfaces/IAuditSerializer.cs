using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces;
public interface IAuditSerializer
{
    string Serialize(object request);
}