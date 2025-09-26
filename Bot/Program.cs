using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

using var cts = new CancellationTokenSource();
var bot = new TelegramBotClient("8329013807:AAE2XJwZ16j0Os3OYltR0B38YEM3ZCFpy5w");

Console.WriteLine(value: "Тревел-агент от дивана запущен! Enter для остановки!");

var receiverOptions = new ReceiverOptions
{
    AllowedUpdates = Array.Empty<UpdateType>()
};

bot.StartReceiving(updateHandler: HandleUpdateAsync,
                   HandlePollingErrorAsync,
                   receiverOptions: receiverOptions,
                   cancellationToken: cts.Token);

Console.ReadLine();
cts.Cancel();

async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
{
    if (update.Message is not { } message || message.Text is not { } messageText)
        return;

    var chatId = message.Chat.Id;
    var userName = message.From.FirstName;

    switch (messageText.ToLower())
    {
        case "/start":
        case "привет":
        case "здравствуй":
            // 1. Приветствие
            object value = await botClient.SendTextMessageAsync(chatId: chatId,
                text: $"Здравствуй, {userName}! Я твой Тревел-агент!",
                cancellationToken: cancellationToken);
            break;

        case "кухня":
        case "картинка":
        case "фото":
            // Кухня
            await botClient.SendPhotoAsync(
                chatId: chatId,
                photo: InputFile.FromUri("https://avatars.dzeninfra.ru/get-zen_doc/1572663/pub_634ecd8a67cb7164041e39a3_634ed437ef4d4128b1fa0edb/scale_1200"),
                caption: "Такая кухня лучше любого тропического курорта!",
                cancellationToken: cancellationToken);
            break;

        case "видео":
        case "Экскурсия по кладовке":
            // Экскурсия по кладовке
            await botClient.SendVideoAsync(
                chatId: chatId,
                video: InputFile.FromUri("https://rutube.ru/shorts/0e5f1a30217b45cf60f80cfb13036d5a/"),
                caption: "Прогуляемся с тобой по кладовке)))",
                cancellationToken: cancellationToken);
            break;

        case "стикер":
        case "смайлик":
            // Стикер
            await botClient.SendStickerAsync(
                chatId: chatId,
                sticker: InputFile.FromString("CAACAgIAAxkBAAESm8Ro1ZRXhE3Ya8iRlS2k7KzPc3PZdwACxVEAAkfyEErL8XPVSi-FnjYE"),
                cancellationToken: cancellationToken);
            break;

        case "меню":
        case "кнопки":
        case "выбор":
            // Кнопки
            var keyboard = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { "Картинка", "Видео" },
                new KeyboardButton[] { "Стикер", "Меню" }
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

            Message message1 = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: $"{userName}, выбери что тебе интересно:",
                replyMarkup: keyboard,
                cancellationToken: cancellationToken);
            break;

        default:
            object value1 = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: $"{userName}, не совсем понимаю. Попробуй: привет, обзор кухни, обзор кладовки, стикер или меню",
                cancellationToken: cancellationToken);
            break;
    }
}

Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
{
    var errorMessage = exception switch
    {
        ApiRequestException apiRequestException
            => $"Ошибка Telegram API: {apiRequestException.ErrorCode} - {apiRequestException.Message}",
        _ => exception.ToString()
    };

    Console.WriteLine(errorMessage);
    return Task.CompletedTask;
}

