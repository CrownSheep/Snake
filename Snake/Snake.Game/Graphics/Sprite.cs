using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpriteBatch = Microsoft.Xna.Framework.Graphics.SpriteBatch;

namespace Snake.Graphics;

public class Sprite(Texture2D texture, int x, int y, int width, int height)
{
    public Texture2D texture { get; set; } = texture;
    public int X { get; set; } = x;
    public int Y { get; set; } = y;
    public int Width { get; set; } = width;
    public int Height { get; set; } = height;
    public Color TintColor { get; set; } = Color.White;
    public float Scale { get; set; } = 1f;
    public float Rotation { get; set; } = 0f;
    
    public Vector2 Origin { get; set; } = Vector2.Zero;
    
    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        spriteBatch.Draw(texture, position, new Rectangle(X, Y, Width, Height), TintColor, Rotation, Origin, Scale, SpriteEffects.None, 0f);
    }
}