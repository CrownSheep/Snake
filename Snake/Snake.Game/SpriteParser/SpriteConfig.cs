using System.Collections.Generic;

namespace Snake.SpriteParser;

public class SpriteConfig
{
    public Dictionary<string, SpriteSheetDef> SpriteSheets { get; set; }
    public Dictionary<string, SpriteDef> Sprites { get; set; }
}