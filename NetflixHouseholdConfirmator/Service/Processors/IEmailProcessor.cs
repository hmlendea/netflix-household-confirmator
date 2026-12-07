using System;

namespace NetflixHouseholdConfirmator.Service.Processors
{
    public interface IEmailProcessor : IDisposable
    {
        void LogIn();

        void LogOut();

        string? GetHouseholdConfirmationUrl();
    }
}
