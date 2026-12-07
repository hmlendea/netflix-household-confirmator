using System;

using NuciLog.Core;

using NetflixHouseholdConfirmator.Logging;
using NetflixHouseholdConfirmator.Service.Processors;

namespace NetflixHouseholdConfirmator.Service
{
    public sealed class HouseholdConfirmator(
        IEmailProcessor emailProcessor,
        INetflixProcessor netflixProcessor,
        ILogger logger)
        : IHouseholdConfirmator
    {
        public void ConfirmIncomingHouseholdUpdateRequests()
        {
            try
            {
                emailProcessor.LogIn();

                logger.Info(
                    MyOperation.ListenForConfirmationRequests,
                    OperationStatus.Started,
                    "Listening for incoming household update requests.");

                try
                {
                    while (true)
                    {
                        string? confirmationUrl = emailProcessor.GetHouseholdConfirmationUrl();

                        if (confirmationUrl is not null)
                        {
                            netflixProcessor.ConfirmHousehold(confirmationUrl);
                        }
                    }
                }
                catch (Exception exception)
                {
                    logger.Error(
                        MyOperation.ListenForConfirmationRequests,
                        OperationStatus.Failure,
                        exception);

                    throw;
                }
                finally
                {
                    LogOutFromMailbox();
                }
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.ListenForConfirmationRequests,
                    OperationStatus.Failure,
                    exception);

                throw;
            }
        }

        private void LogOutFromMailbox()
        {
            try
            {
                emailProcessor.LogOut();
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.EmailLogOut,
                    OperationStatus.Failure,
                    "Failed to disconnect from the IMAP server during cleanup.",
                    exception);
            }
        }
    }
}
