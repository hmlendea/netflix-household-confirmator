using System;
using System.Collections.Generic;
using System.Linq;

using MailKit;
using MailKit.Net.Imap;

using MimeKit;

using NuciLog.Core;

using NetflixHouseholdConfirmator.Configuration;
using NetflixHouseholdConfirmator.Logging;

namespace NetflixHouseholdConfirmator.Service.Processors
{
    public sealed class EmailProcessor(
        ImapSettings imapSettings,
        ILogger logger) : IEmailProcessor
    {
        private const string HouseholdUpdateEmailSubject
            = "How to update your Netflix Household";

        private const int MaximumRetrievalAttempts = 3;

        private readonly ImapClient imapClient = new();

        private DateTimeOffset lastConfirmationEmailDateTime = DateTimeOffset.Now;

        public void LogIn()
        {
            if (imapClient.IsConnected)
            {
                imapClient.Disconnect(true);
            }

            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.Server, imapSettings.Server),
                new(MyLogInfoKey.Port, imapSettings.Port)
            ];

            logger.Info(
                MyOperation.EmailLogIn,
                OperationStatus.Started,
                "Connecting to the IMAP server.",
                logInfos);

            try
            {
                imapClient.Connect(imapSettings.Server, imapSettings.Port, true);
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.EmailLogIn,
                    OperationStatus.Failure,
                    "Failed to connect to the IMAP server.",
                    exception,
                    logInfos);

                throw;
            }

            logInfos = logInfos.Append(new(MyLogInfoKey.Username, imapSettings.Username));

            logger.Info(
                MyOperation.EmailLogIn,
                OperationStatus.InProgress,
                "Authenticating on the IMAP server.",
                logInfos);

            try
            {
                imapClient.Authenticate(imapSettings.Username, imapSettings.Password);
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.EmailLogIn,
                    OperationStatus.Failure,
                    "Failed to authenticate on the IMAP server.",
                    exception,
                    logInfos);

                throw;
            }

            logger.Info(
                MyOperation.EmailLogIn,
                OperationStatus.Success,
                "Logged into the IMAP server.",
                logInfos);
        }

        public void LogOut()
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.Server, imapSettings.Server),
                new(MyLogInfoKey.Port, imapSettings.Port),
                new(MyLogInfoKey.Username, imapSettings.Username)
            ];

            logger.Info(
                MyOperation.EmailLogOut,
                OperationStatus.Started,
                "Disconnecting from the IMAP server.",
                logInfos);

            try
            {
                imapClient.Disconnect(true);
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.EmailLogOut,
                    OperationStatus.Failure,
                    "Failed to disconnect from the IMAP server.",
                    exception,
                    logInfos);

                throw;
            }

            imapClient.Dispose();

            logger.Info(
                MyOperation.EmailLogOut,
                OperationStatus.Success,
                "Logged out of the IMAP server.",
                logInfos);
        }

        public void Dispose()
            => imapClient.Dispose();

        public string? GetHouseholdConfirmationUrl()
        {
            List<MimeMessage> emails = RetrieveRecentEmails();

            foreach (MimeMessage email in emails)
            {
                string? subject = email.Subject;

                if (subject is null)
                {
                    continue;
                }

                bool isHouseholdUpdateEmail = subject.Contains(
                    HouseholdUpdateEmailSubject,
                    StringComparison.Ordinal);

                if (!isHouseholdUpdateEmail)
                {
                    continue;
                }

                DateTimeOffset emailDateTime = email.Date;

                if (emailDateTime <= lastConfirmationEmailDateTime)
                {
                    continue;
                }

                lastConfirmationEmailDateTime = emailDateTime;

                return ExtractConfirmationUrlFromEmail(email);
            }

            return null;
        }

        private static string? ExtractConfirmationUrlFromEmail(MimeMessage email)
        {
            string? htmlBody = email.HtmlBody;

            if (htmlBody is null)
            {
                return null;
            }

            return ConfirmationUrlExtractor.Extract(htmlBody);
        }

        private List<MimeMessage> RetrieveRecentEmails()
        {
            int attempt = 1;

            while (true)
            {
                try
                {
                    return ReadRecentEmails();
                }
                catch (Exception exception) when (
                    ImapFailurePolicy.IsRecoverable(exception) &&
                    attempt < MaximumRetrievalAttempts)
                {
                    attempt += 1;

                    logger.Error(
                        MyOperation.EmailLogIn,
                        OperationStatus.Failure,
                        "The IMAP session was lost. Reconnecting to the IMAP server.",
                        exception);

                    LogIn();
                }
            }
        }

        private List<MimeMessage> ReadRecentEmails()
        {
            IMailFolder inbox = imapClient.Inbox;
            inbox.Open(FolderAccess.ReadOnly);

            List<MimeMessage> emails = [];

            for (int emailIndex = inbox.Count - 1; emailIndex >= 0; emailIndex -= 1)
            {
                MimeMessage email = inbox.GetMessage(emailIndex);

                if ((DateTime.Now - email.Date).TotalSeconds > imapSettings.MaximumEmailAge)
                {
                    break;
                }

                emails.Add(email);
            }

            return emails;
        }
    }
}
