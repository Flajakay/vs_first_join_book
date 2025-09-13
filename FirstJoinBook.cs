using Vintagestory.API.Common;
using Vintagestory.API.Server;
using Vintagestory.API.Datastructures;
using System.Collections.Generic;
using Vintagestory.API.Config;

namespace FirstJoinBook
{
    public class FirstJoinBookModSystem : ModSystem
    {
        public static ICoreServerAPI api;
        private const string FIRST_JOIN_KEY = "firstJoinBookTest5";

        public override void StartServerSide(ICoreServerAPI api)
        {
            FirstJoinBookModSystem.api = api;

            api.Event.PlayerJoin += OnPlayerJoin;

            api.World.Logger.Debug("[FirstJoinBook] Mod loaded successfully");
        }

        private void OnPlayerJoin(IServerPlayer player)
        {
            byte[] data = player.GetModdata(FIRST_JOIN_KEY);

            if (data == null)
            {
                GiveWelcomeBook(player);
                player.SetModdata(FIRST_JOIN_KEY, new byte[] { 1 });
            }
        }

        private void GiveWelcomeBook(IServerPlayer player)
        {
            Item bookItem = api.World.GetItem(new AssetLocation("book-aged-brickred"));

            if (bookItem == null)
            {
                api.World.Logger.Error("[FirstJoinBook] Could not find book item!");
                return;
            }

            ItemStack bookStack = new ItemStack(bookItem, 1);
            TreeAttribute bookAttributes = new TreeAttribute();

            bookAttributes.SetString("title", "Информация о сервере");

            string fullBookContent = CreatePage1Content();
            bookAttributes.SetString("text", fullBookContent);

            bookAttributes.SetString("signedby", "Администрация");
            bookAttributes.SetString("signedbyuid", "server_admin_uid");

            bookStack.Attributes = bookAttributes;

            if (!player.InventoryManager.TryGiveItemstack(bookStack))
            {
                api.World.SpawnItemEntity(bookStack, player.Entity.Pos.AsBlockPos.ToVec3d().Add(0.5, 0.5, 0.5));
                player.SendMessage(GlobalConstants.GeneralChatGroup,
                    "Добро пожаловать! Ваша книга для начинающих была оставлена поблизости, поскольку ваш инвентарь переполнен.",
                    EnumChatType.Notification);
            }
            else
            {
                player.SendMessage(GlobalConstants.GeneralChatGroup,
                    "Добро пожаловать на сервер! Вы получили книгу с важной информацией.",
                    EnumChatType.Notification);
            }
        }

        private string CreatePage1Content()
        {
            return @"<font size=22><strong>Добро пожаловать на сервер AshenLegacy!</strong></font>

<font size=14>Дорогой новый игрок,

<strong>Важная информация:</strong>

• Высота мира: 384
• Дней в месяце: 30 
• Точка спавна устанавливается при помощи темпоральной шестеренки на всегда
• Сервер впервые запущен 04.04.2025 (вайп 04.09.2025)
• Автоматический перезапуск сервера в 5:00 по МСК каждый день!
• Особая генерация - реки, океаны. 
• Подземное фермерство включено


</font>

• В <a href=""https://discord.com/invite/KAcAzmJ""><font color=""#5865F2""><strong>Discord</strong></font></a> есть интеграция с чатом, а также о всех важных событиях в первую очередь оповещаем там. 
• Также в <a href=""https://t.me/ashenlegacy""><font color=""#5865F2""><strong>Telegram</strong></font></a> дублируем информацию из дискорда. 
• На сервере присутствует система городов - у каждого жителя в чате отображается тег города, к которому он принадлежит. 
• Урон по животным в приватах может наносить только тот, кто имеет доступ к региону!
• На сервере есть анти-чит, не используйте моды, которые что-то делают за вас



<a href=""https://alegacy.online""><font color=""#5865F2""><strong>Правила и сайт</strong></font></a>.

Приятной игры ;)

";
        }

        public override void Dispose()
        {
            if (api != null)
            {
                api.Event.PlayerJoin -= OnPlayerJoin;
            }
        }
    }
}