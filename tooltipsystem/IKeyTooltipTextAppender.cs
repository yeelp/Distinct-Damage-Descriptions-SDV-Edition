using System.Collections.Generic;

using Microsoft.Xna.Framework.Input;

namespace DistinctDamageDescriptionsSDV.TooltipSystem;

internal interface IKeyTooltipTextAppender<T> : IKeyTooltip, ITooltipTextAppender<T>
{
    IText GetHeader(KeyboardState state);
    sealed IEnumerable<IText> GetText(T t, KeyboardState state)
    {
        IList<IText> lst = new List<IText>(){ GetHeader(state) };
        if(IsKeyHeldDown(state))
        {
            foreach(IText text in GetText(t))
            {
                lst.Add(text);
            }
        }
        return lst;
    }
}