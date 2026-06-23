using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Snake.Graphics;

namespace Snake.SpriteParser;

public static class SpriteFactory
{
    public static Dictionary<string, Texture2D> LoadSheets(
        ContentManager content,
        SpriteConfig config)
    {
        Dictionary<string, Texture2D> sheets = new Dictionary<string, Texture2D>();
        foreach (var (key, value) in config.SpriteSheets)
        {
            Texture2D texture = content.Load<Texture2D>($"spritesheets/{value.FileName}");
            sheets[key] = texture;
        }
        return sheets;
    }

    public static Dictionary<string, Sprite> LoadSprites(
        SpriteConfig config,
        Dictionary<string, Texture2D> sheets)
    {
        Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        foreach (var (key, def) in config.Sprites)
        {
            Texture2D texture = sheets[def.SpriteSheet];
            sprites[key] = new Sprite(texture, def.X, def.Y, def.Width, def.Height);
            
            if (def.Sprites == null) continue;
            
            foreach (var subSprite in def.Sprites)
            {
                sprites[$"{key}:{subSprite.Name}"] = new Sprite(texture, def.X + def.Width * subSprite.Index, def.Y, def.Width, def.Height);
            }

        }
        return sprites;
    }
}
