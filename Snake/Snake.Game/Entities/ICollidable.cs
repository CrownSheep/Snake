using Microsoft.Xna.Framework;

namespace Snake.Entities;

public interface ICollidable
{
    Rectangle CollisionBox { get; }
    public bool ShowCollisionBox { get; set; }
}