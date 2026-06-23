using System;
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
    
    private float spawnTimer;
    private float spawnInterval = 0.1f;
    
    private const int TILE_SIZE = 16;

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
        int gridWidth = 50;
        int gridHeight = 30;

        Vector2 position;

        int attempts = 0;

        do
        {
            int x = random.Next(gridWidth) * TILE_SIZE;
            int y = random.Next(gridHeight) * TILE_SIZE;

            position = new Vector2(x, y);
            attempts++;
            
            if (attempts > 20)
                return;

        } while (IsOnSnake(position));

        Bomb bomb = new Bomb(snake, position, entityManager);
        entityManager.AddEntity(bomb);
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