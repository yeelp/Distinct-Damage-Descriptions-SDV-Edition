using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.Lib;

using Microsoft.Xna.Framework.Input;

namespace DistinctDamageDescriptionsSDV.TooltipSystem.Impl;

public abstract class AbstractKeyTooltipAppender<T, D> : IKeyTooltipTextAppender<T> where D : IDistribution
{
    private readonly string _suffix, _header;

    protected AbstractKeyTooltipAppender(string header, string suffix)
    {
        _suffix = suffix;
        _header = header + ":";
    }

    public bool IsKeyHeldDown(KeyboardState state)
    {
        return state.IsKeyDown(Keys.LeftShift);
    }

    public IText GetKeyText()
    {
        return new EndText("[SHIFT]", new(12, 19, 92));
    }

    public IText GetHeader(KeyboardState state)
    {
        if(IsKeyHeldDown(state))
        {
            return new HeaderText(_header);
        }
        return new HeaderText(_header, GetKeyText());
    }

    public IEnumerable<IText> GetText(T t)
    {
        return GetWeights(t).Map((weights) =>
        {
            IList<IText> lst = new List<IText>();
            foreach(KeyValuePair<IDDDDamageType, float> entry in weights)
            {
                lst.Add(new DamageTypeWeightText(entry.Key, entry.Value, _suffix));
            }
            return lst;
        }).OrElse(new List<IText>());
    }

    protected abstract Maybe<D> GetWeights(T t);
}