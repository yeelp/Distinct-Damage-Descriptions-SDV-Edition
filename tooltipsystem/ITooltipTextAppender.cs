using System.Collections.Generic;

namespace DistinctDamageDescriptionsSDV.TooltipSystem;

internal interface ITooltipTextAppender<T>
{
    IEnumerable<IText> GetText(T t);
}