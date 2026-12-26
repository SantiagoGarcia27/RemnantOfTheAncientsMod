using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Reflection;
using System.Text;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

public class ModCardSystem : ModSystem
{
    private FieldInfo modNameField;
    private PropertyInfo modIdProperty;

    private bool hooked;

    // Configuración del efecto
    private const float Speed = 11f;
    private const float ShineWidth = 3f;
    private static readonly Color ShineColor = Color.White;

    public override void Load()
    {
        if (Main.dedServ)
            return;

        Type modItemType = typeof(ModLoader).Assembly.GetType("Terraria.ModLoader.UI.UIModItem");

        if (modItemType == null)
            return;

        modNameField = modItemType.GetField("_modName", BindingFlags.Instance | BindingFlags.NonPublic);

        modIdProperty = modItemType.GetProperty("ModName");

        if (modNameField == null || modIdProperty == null)
            return;

        On_UIText.DrawSelf += DrawShiningName;
        hooked = true;
    }

    public override void Unload()
    {
        if (hooked) On_UIText.DrawSelf -= DrawShiningName;

        modNameField = null;
        modIdProperty = null;
        hooked = false;
    }

    private void DrawShiningName(On_UIText.orig_DrawSelf orig,
    UIText self, SpriteBatch spriteBatch)
    {
        // Admitir UIModItem y sus clases derivadas.
        if (!Main.gameMenu ||
            self.Parent == null ||
            modIdProperty?.DeclaringType?.IsInstanceOfType(self.Parent) != true ||
            modNameField?.DeclaringType?.IsInstanceOfType(self.Parent) != true)
        {
            orig(self, spriteBatch);
            return;
        }

        string currentModName =
            modIdProperty.GetValue(self.Parent) as string ?? string.Empty;

        if (currentModName != Mod.Name ||
            !ReferenceEquals(modNameField.GetValue(self.Parent), self))
        {
            orig(self, spriteBatch);
            return;
        }

        string originalText = self.Text;
        string displayName = Mod.DisplayName;

        if (!originalText.StartsWith(displayName, StringComparison.Ordinal))
        {
            orig(self, spriteBatch);
            return;
        }

        // Conservar el número de versión.
        string suffix = originalText.Substring(displayName.Length);

        string animatedText = GetShiningText(displayName) + suffix;

        self.SetText(animatedText);

        try
        {
            orig(self, spriteBatch);
        }
        finally
        {
            self.SetText(originalText);
        }
    }

    private static string GetShiningText(string text)
    {
        var snippets = ChatManager.ParseMessage(text, Color.White);

        int totalLength = 0;

        foreach (var snippet in snippets)
            totalLength += snippet.Text.Length;

        float padding = ShineWidth * 3f;

        float position =
            (Main.GlobalTimeWrappedHourly * Speed)
            % (totalLength + padding * 2f) - padding;

        StringBuilder result = new StringBuilder();

        int i = 0;

        foreach (var snippet in snippets)
        {
            Color originalColor = snippet.Color;

            foreach (char letter in snippet.Text)
            {
                float distance = (i - position) / ShineWidth;

                float intensity = MathF.Exp(-distance * distance);

                Color color = Color.Lerp(originalColor, ShineColor, intensity);

                if (char.IsWhiteSpace(letter)) result.Append(letter);
                else result.Append($"[c/{color.R:X2}{color.G:X2}{color.B:X2}:{letter}]");

                i++;
            }
        }

        return result.ToString();
    }
}