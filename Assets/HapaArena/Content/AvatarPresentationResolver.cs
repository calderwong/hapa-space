using UnityEngine;

namespace Hapa.Arena.Content
{
    /// <summary>Keeps a canonical Avatar playable when an expressive model is unavailable.</summary>
    public static class AvatarPresentationResolver
    {
        public static GameObject Resolve(GameObject preferred, GameObject fallback)
        {
            if (preferred != null) return preferred;
            if (fallback != null) return fallback;
            throw new MissingReferenceException("An Avatar requires either a preferred or explicit fallback presentation.");
        }
    }
}
