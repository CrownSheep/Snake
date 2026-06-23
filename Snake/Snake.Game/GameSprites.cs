using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Snake.Graphics;
using Snake.SpriteParser;

namespace Snake;

public static class GameSprites
{
    private const string SPRITES_JSON_LOCATION = "Content/game_sprites.json";
    
    private static Dictionary<string, Texture2D> spriteSheets;
    private static Dictionary<string, Sprite> sprites;
    
    public static void Init(ContentManager content)
    {
        SpriteConfig config = SpriteLoader.LoadConfig(SPRITES_JSON_LOCATION);
        spriteSheets = SpriteFactory.LoadSheets(content, config);
        sprites = SpriteFactory.LoadSprites(config, spriteSheets);
    }

    public static Sprite Get(string name)
    {
        return sprites[name];
    }
}