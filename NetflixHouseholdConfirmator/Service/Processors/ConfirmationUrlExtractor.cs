using System;
using System.Net;
using System.Text.RegularExpressions;

namespace NetflixHouseholdConfirmator.Service.Processors
{
    public static partial class ConfirmationUrlExtractor
    {
        private const string ConfirmationUrlReplacement = "$1";

        [GeneratedRegex(
            ".*(https://[^ ]*UPDATE_HOUSEHOLD_REQUESTED_OTP_CTA).*",
            RegexOptions.Singleline,
            matchTimeoutMilliseconds: 1000)]
        private static partial Regex ConfirmationUrlRegex();

        public static string Extract(string htmlBody)
        {
            string normalisedBody = ConfirmationUrlRegex().Replace(
                htmlBody,
                ConfirmationUrlReplacement);

            if (string.Equals(normalisedBody, htmlBody, StringComparison.Ordinal))
            {
                return htmlBody;
            }

            return WebUtility.HtmlDecode(normalisedBody);
        }
    }
}
