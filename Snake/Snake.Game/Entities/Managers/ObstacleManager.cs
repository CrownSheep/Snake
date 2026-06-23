using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Snake.Entities.Obstacles;

namespace Snake.Entities.Managers;

public class ObstacleManager : IGameEntity
{
    private readonly EntityManager entityManager;
    private readonly Snake.Snake snake;

    private readonly Random random;

    private Texture2D spriteSheet;
    public bool isEnabled { get; set; }
    public int DrawOrder => 0;
    
    private float waitTimer;
    private float waitDuration = 3f;
    
    private float spawnTimer;
    private float spawnInterval = 0.1f;
    
    private const int TILE_SIZE = 16;
    
    private const int MinBombDistance = 3 * TILE_SIZE;

    public ObstacleManager(EntityManager entityManager, Snake.Snake snake)
    {
        this.entityManager = entityManager;
        this.snake = snake;
        random = new Random();
    }

    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        
    }

    public void Update(GameTime gameTime)
    {
        if (!isEnabled || snake.Dead)
            return;

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        waitTimer += dt;

        if (waitTimer < waitDuration) {
            return;
        }
        
        spawnTimer += dt;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnBomb();
        }

        ClearExplodedBombs();
    }

    private void SpawnBomb()
    {
        var bombs = entityManager.GetEntitiesOfType<Bomb>();

        int gridWidth = 17;
        int gridHeight = 10;

        for (int attempts = 0; attempts < 30; attempts++)
        {
            int x = random.Next(gridWidth) * 16;
            int y = random.Next(gridHeight) * 16;

            Vector2 pos = new Vector2(x, y);

            if (IsOnSnake(pos))
                continue;

            if (IsTooCloseToOtherBombs(pos, bombs))
                continue;

            entityManager.AddEntity(new Bomb(snake, pos, entityManager));
            return;
        }
    }
    
    private bool IsTooCloseToOtherBombs(Vector2 pos, IEnumerable<Bomb> bombs)
    {
        Rectangle newTile = new((int)pos.X, (int)pos.Y, 16, 16);

        foreach (var bomb in bombs)
        {
            Rectangle existing = bomb.CollisionBox;

            float dx = existing.X - newTile.X;
            float dy = existing.Y - newTile.Y;

            float distSq = dx * dx + dy * dy;

            if (distSq < MinBombDistance * MinBombDistance)
                return true;
        }

        return false;
    }
    
    private bool IsOnSnake(Vector2 pos)
    {
        Rectangle tile = new Rectangle((int)pos.X, (int)pos.Y, 16, 16);
        return tile.Intersects(snake.CollisionBox);
    }
    
    private void ClearExplodedBombs()
    {
        foreach (Bomb bomb in entityManager.GetEntitiesOfType<Bomb>())
        {
            if(bomb.exploded)
                entityManager.RemoveEntity(bomb);
        }
    }

    public void Reset()
    {
        foreach (Bomb bomb in entityManager.GetEntitiesOfType<Bomb>())
        {
            entityManager.RemoveEntity(bomb);
        }

    }
}