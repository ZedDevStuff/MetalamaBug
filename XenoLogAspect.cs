using Metalama.Framework.Aspects;
using System;
using System.Collections.Generic;
using System.Text;
using XenoAtom.Logging;

namespace MetalamaBug;

internal class XenoLogAspect : OverrideMethodAspect
{
    public override dynamic? OverrideMethod()
    {
        Program.Logger.Info("Entering method: " + meta.Target.Method.Name);
        return meta.Proceed();
    }
}
