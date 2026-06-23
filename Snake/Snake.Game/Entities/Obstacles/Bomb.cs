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

    private const float FUSE = 0.42f;
    
    private const float SPAWN_FADE_TIME = 0.54f;
    private float spawnFade = SPAWN_FADE_TIME;

    private float Timer { get; set; } = FUSE;

    private Sprite warningSprite;
    private Sprite redWarningSprite;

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
        warningSprite = new Sprite(SnakeGame.warningSpriteSheet, 0, 0, 14, 12);
        redWarningSprite = new Sprite(SnakeGame.warningSpriteSheet, 14, 0, 14, 12);
        this.snake = snake;
        this.entityManager = entityManager;
        warningSoundEffect = GameSounds.GetSfx("warning");
        explosionSoundEffect = GameSounds.GetSfx("explosion_mix");
    }

    public void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        if (spawnFade > 0f)
        {
            spawnFade -= dt;
            spawnFade = Math.Max(0f, spawnFade);
            return;
        }
        
        if (!StartTimer)
        {
            if (CollisionBox.Intersects(snake.CollisionBox))
            {
                StartTimer = true;
                warningSoundEffect.Play();
            }

            return;
        }
        
        if (!exploded)
            Timer -= dt;

        Timer = Math.Max(0, Timer);

        if (!didSnakeChangeDirection && snake.ChangedDirection())
            didSnakeChangeDirection = true;

        if (!exploded && Timer <= 0)
        {
            exploded = true;

            if (!didSnakeChangeDirection)
            {
                if (snake.Length > 1)
                {
                    snake.Shrink();
                    explosionSoundEffect.Play(0.3f, 1f, 0f);
                }
                else
                {
                    snake.Die();
                }
            }
        }
    }

    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        float fadeT = 1f - (spawnFade / SPAWN_FADE_TIME);
        fadeT = MathHelper.Clamp(fadeT, 0f, 1f);

        if (!StartTimer && spawnFade > 0f)
        {
            // soft fade-in
            float alpha = fadeT;

            Color color = Color.White * alpha;

            warningSprite.Scale = 1f;
            warningSprite.TintColor = color;
            warningSprite.Draw(spriteBatch, Position);

            return;
        }

        if (!StartTimer) return;

        float t = Timer / FUSE;

        float blinkSpeed = MathHelper.Lerp(2f, 20f, t);

        bool visible = (MathF.Sin((float)gameTime.TotalGameTime.TotalSeconds * blinkSpeed) > 0);

        if (!visible)
            return;

        float scale = 1f + t * 0.3f;

        redWarningSprite.Scale = scale;
        redWarningSprite.Draw(spriteBatch, Position);
    }
}