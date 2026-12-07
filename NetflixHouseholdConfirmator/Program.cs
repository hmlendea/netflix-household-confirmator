using System;
using System.IO;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NuciLog;
using NuciLog.Configuration;
using NuciLog.Core;

using NuciWeb.Automation;
using NuciWeb.Automation.Selenium;

using OpenQA.Selenium;

using NetflixHouseholdConfirmator.Configuration;
using NetflixHouseholdConfirmator.Service;
using NetflixHouseholdConfirmator.Service.Processors;

namespace NetflixHouseholdConfirmator
{
    public sealed class Program
    {
        private static BotSettings botSettings = null!;
        private static DebugSettings debugSettings = null!;
        private static ImapSettings imapSettings = null!;
        private static NuciLoggerSettings loggerSettings = null!;

        private static IWebDriver webDriver = null!;
        private static ILogger logger = null!;

        private static ServiceProvider serviceProvider = null!;

        private static void Main(string[] args)
        {
            LoadConfiguration();
            webDriver = WebDriverInitialiser.InitialiseAvailableWebDriver(debugSettings.IsDebugMode, botSettings.PageLoadTimeout);

            serviceProvider = CreateIOC();
            logger = serviceProvider.GetRequiredService<ILogger>();
            IHouseholdConfirmator service = serviceProvider.GetRequiredService<IHouseholdConfirmator>();

            logger.Info(Operation.StartUp, "The service has started.");

            try
            {
                service.ConfirmIncomingHouseholdUpdateRequests();
            }
            catch (AggregateException exception)
            {
                LogInnerExceptions(exception);
                SaveCrashArtifacts();
            }
            catch (Exception exception)
            {
                logger.Fatal(Operation.Unknown, OperationStatus.Failure, exception);
                SaveCrashArtifacts();
            }
            finally
            {
                webDriver.Quit();

                logger.Info(Operation.ShutDown, "The service has stopped.");

                serviceProvider.Dispose();
            }
        }

        private static void LoadConfiguration()
        {
            botSettings = new BotSettings();
            debugSettings = new DebugSettings();
            imapSettings = new ImapSettings();
            loggerSettings = new NuciLoggerSettings();

            IConfiguration configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", true, true)
                .Build();

            configuration.GetSection(BotSettings.SectionName).Bind(botSettings);
            configuration.GetSection(DebugSettings.SectionName).Bind(debugSettings);
            configuration.GetSection(ImapSettings.SectionName).Bind(imapSettings);
            configuration.GetSection(nameof(NuciLoggerSettings)).Bind(loggerSettings);

            ValidateSettings();
        }

        private static void ValidateSettings()
        {
            if (string.IsNullOrWhiteSpace(imapSettings.Server))
            {
                throw new ArgumentException(
                    $"The {ImapSettings.SectionName} setting {nameof(ImapSettings.Server)} is required.",
                    nameof(ImapSettings.Server));
            }

            if (imapSettings.Port is < 1 or > 65535)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(ImapSettings.Port),
                    imapSettings.Port,
                    $"The {ImapSettings.SectionName} setting {nameof(ImapSettings.Port)} must be between 1 and 65535.");
            }

            if (string.IsNullOrWhiteSpace(imapSettings.Username))
            {
                throw new ArgumentException(
                    $"The {ImapSettings.SectionName} setting {nameof(ImapSettings.Username)} is required.",
                    nameof(ImapSettings.Username));
            }

            if (string.IsNullOrWhiteSpace(imapSettings.Password))
            {
                throw new ArgumentException(
                    $"The {ImapSettings.SectionName} setting {nameof(ImapSettings.Password)} is required.",
                    nameof(ImapSettings.Password));
            }

            if (imapSettings.MaximumEmailAge < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(ImapSettings.MaximumEmailAge),
                    imapSettings.MaximumEmailAge,
                    $"The {ImapSettings.SectionName} setting {nameof(ImapSettings.MaximumEmailAge)} must be greater than zero.");
            }

            if (botSettings.PageLoadTimeout < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(BotSettings.PageLoadTimeout),
                    botSettings.PageLoadTimeout,
                    $"The {BotSettings.SectionName} setting {nameof(BotSettings.PageLoadTimeout)} must be greater than zero.");
            }
        }

        private static ServiceProvider CreateIOC()
        {
            return new ServiceCollection()
                .AddSingleton(botSettings)
                .AddSingleton(debugSettings)
                .AddSingleton(imapSettings)
                .AddSingleton(loggerSettings)
                .AddSingleton<IEmailProcessor, EmailProcessor>()
                .AddSingleton<ILogger, NuciLogger>()
                .AddSingleton<IWebDriver>(webDriver)
                .AddSingleton<IWebProcessor, SeleniumWebProcessor>()
                .AddSingleton<INetflixProcessor, NetflixProcessor>()
                .AddSingleton<IHouseholdConfirmator, HouseholdConfirmator>()
                .BuildServiceProvider();
        }

        private static void LogInnerExceptions(AggregateException exception)
        {
            foreach (Exception innerException in exception.InnerExceptions)
            {
                if (innerException is not AggregateException innerAggregateException)
                {
                    logger.Fatal(Operation.Unknown, OperationStatus.Failure, innerException);
                }
                else
                {
                    LogInnerExceptions(innerAggregateException);
                }
            }
        }

        private static void SaveCrashArtifacts()
        {
            SaveCrashScreenshot();
            SaveCrashPage();
        }

        private static void SaveCrashScreenshot()
        {
            if (!debugSettings.IsCrashScreenshotEnabled)
            {
                return;
            }

            string? directory = Path.GetDirectoryName(loggerSettings.LogFilePath);

            if (directory is null)
            {
                directory = string.Empty;
            }

            string filePath = Path.Combine(directory, debugSettings.CrashScreenshotFileName);

            ((ITakesScreenshot)webDriver)
                .GetScreenshot()
                .SaveAsFile(filePath);
        }

        private static void SaveCrashPage()
        {
            if (!debugSettings.IsCrashPageEnabled)
            {
                return;
            }

            string? directory = Path.GetDirectoryName(loggerSettings.LogFilePath);

            if (directory is null)
            {
                directory = string.Empty;
            }

            string filePath = Path.Combine(directory, debugSettings.CrashPageFileName);

            File.WriteAllText(filePath, webDriver.PageSource);
        }
    }
}
