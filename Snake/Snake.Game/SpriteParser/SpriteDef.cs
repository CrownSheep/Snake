using System.Collections.Generic;

namespace Snake.SpriteParser;

public class SpriteDef
{
    public string SpriteSheet { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    
    public List<SubSpriteDef> Sprites { get; set; }
}