#nullable enable
using System;

namespace AffiseAttributionLib.Internal
{
    internal interface IStoreInternalEventUseCase
    {
        void StoreInternalEvent(InternalEvent internalEvent, Action? onSaved = null);
    }
}
