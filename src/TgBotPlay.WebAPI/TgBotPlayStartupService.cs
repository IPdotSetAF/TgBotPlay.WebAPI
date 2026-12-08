using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace TgBotPlay.WebAPI
{
    internal class TgBotPlayStartupService(
        ITelegramBotClient _botClient,
        ILogger<TgBotPlayStartupService> _logger,
        IOptions<TgBotPlayOptions> _options
        ) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var settings = _options.Value;

            if (settings.BotCommands == null)
                return;

            try
            {
                _logger.LogInformation("Setting up Telegram bot commands...");
                await _botClient.SetMyCommands(settings.BotCommands);
                _logger.LogInformation("Bot commands set up successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bot commands set up failed.\n{ex.Message}");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
