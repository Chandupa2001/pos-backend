
using System;

namespace JustPOS.Application.Validators.Common
{
    public static class ImageUrlValidator
    {
        public static string? Validate(
            string? url,
            string fieldLabel = "Image URL",
            int maxLength = 500)
        {
            if (url == null || url.Length > maxLength)
                return $"{fieldLabel} must be a string of at most {maxLength} characters";

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(uri.Host))
            {
                return $"{fieldLabel} is not valid";
            }

            return null;
        }
    }
}
