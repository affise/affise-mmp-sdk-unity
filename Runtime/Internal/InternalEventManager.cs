#nullable enable
using System.Collections.Generic;
using AffiseAttributionLib.AffiseParameters;
using AffiseAttributionLib.Internal.Predefined;
using AffiseAttributionLib.Usecase;

namespace AffiseAttributionLib.Internal
{
    internal sealed class InternalEventManager
    {
        private readonly IStoreInternalEventUseCase _storeInternalEventUseCase;
        private readonly ISendDataToServerUseCase _sendDataToServerUseCase;

        public InternalEventManager(
            IStoreInternalEventUseCase storeInternalEventUseCase,
            ISendDataToServerUseCase sendDataToServerUseCase
        )
        {
            _storeInternalEventUseCase = storeInternalEventUseCase;
            _sendDataToServerUseCase = sendDataToServerUseCase;
        }

        public void SendValueChange(IReadOnlyDictionary<ProviderType, object?> providers)
        {
            var internalEvent = new ProviderValueChangeInternalEvent(providers);
            _storeInternalEventUseCase.StoreInternalEvent(internalEvent, () =>
                _sendDataToServerUseCase.Send(withDelay: false, sendEmpty: false));
        }
    }
}
