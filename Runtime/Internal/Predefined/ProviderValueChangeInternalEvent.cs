#nullable enable
using System.Collections.Generic;
using AffiseAttributionLib.AffiseParameters;

namespace AffiseAttributionLib.Internal.Predefined
{
    internal sealed class ProviderValueChangeInternalEvent : InternalEvent
    {
        public ProviderValueChangeInternalEvent(IReadOnlyDictionary<ProviderType, object?> providers)
        {
            foreach (var (type, value) in providers)
            {
                AddPropertyRaw(type.Provider(), value);
            }
        }

        public override InternalEventName GetName() => InternalEventName.PROVIDER_VALUE_CHANGE;
    }
}
