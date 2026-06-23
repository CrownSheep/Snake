using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Snake.Entities.Managers;
using Snake.Graphics;
using Snake.Util;

namespace Snake.Entities.Obstacles;

public class Bomb : IGameEntity, ICollidable
{
    public Rectangle CollisionBox => new(
        (int)Math.Round(Position.X),
        (int)Math.Round(Position.Y),
        16,
        16
    );

    public bool ShowCollisionBox { get; set; }

    public int DrawOrder { get; }

    public Vector2 Position { get; set; }

    private float Timer { get; set; } = 0.3f;

    private Sprite warningSprite;

    private SoundEffect warningSoundEffect;
    private SoundEffect explosionSoundEffect;

    private Snake.Snake snake;

    private bool StartTimer { get; set; }

    private EntityManager entityManager;

    public bool exploded;

    private bool didSnakeChangeDirection;

    public Bomb(Snake.Snake snake, Vector2 position, EntityManager entityManager)
    {
        Position = position;
        warningSprite = GameSprites.Get("warning");
        this.snake = snake;
        this.entityManager = entityManager;
        warningSoundEffect = GameSounds.GetSfx("warning");
        explosionSoundEffect = GameSounds.GetSfx("explosion_mix");

        warningSoundEffect.Play();
    }

    public void Update(GameTime gameTime)
    {
        if (!StartTimer)
        {
            if (CollisionBox.Intersects(snake.CollisionBox))
            {
                StartTimer = true;
            }

            return;
        }

        Timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

        if(!didSnakeChangeDirection && snake.ChangedDirection())
            didSnakeChangeDirection = true;
        
        if (!exploded && Timer <= 0)
        {
            explosionSoundEffect.Play(0.3f, 1f, 0f);
            
            exploded = true;
            
            if (!didSnakeChangeDirection)
                snake.Die();
        }
    }

    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        if (!StartTimer) return;

        if (Timer is < 0.18f or > 0.2f)
            warningSprite.Draw(spriteBatch, Position);
    }
}