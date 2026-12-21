namespace AffiseAttributionLib.Internal
{
    internal enum InternalEventName
    {
        SESSION_START,
        PROVIDER_VALUE_CHANGE,
    }

    internal static class InternalEventNameExt
    {
        public static string ToEventName(this InternalEventName type)
        {
            return type switch
            {
                InternalEventName.SESSION_START => "SessionStart",
                InternalEventName.PROVIDER_VALUE_CHANGE => "ProviderValueChange",
                _ => type.ToString()
            };
        }
    }
}
