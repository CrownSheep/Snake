using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Snake.Graphics;
using Snake.Util.Input.Keyboard;

namespace Snake.Entities.Snake;

public class Snake : IGameEntity, ICollidable
{
    public Rectangle CollisionBox
    {
        get
        {
            SnakePart head = parts[0];

            return new Rectangle(
                (int)head.To.X - 8,
                (int)head.To.Y - 8,
                16,
                16
            );
        }
    }
    
    public Rectangle CollisionBox2
    {
        get
        {
            SnakePart head = parts[0];

            return new Rectangle(
                (int)head.At.X - 8,
                (int)head.At.Y - 8,
                16,
                16
            );
        }
    }

    public bool ShowCollisionBox { get; set; }
    public int DrawOrder { get; }
    public Vector2 Position { get; set; }

    private Sprite headSprite;
    private Sprite bodySprite;
    private Sprite tailSprite;
    private Sprite cornerSprite;

    private static readonly TimeSpan movementTime = TimeSpan.FromMilliseconds(200);

    private TimeSpan movementTimer;

    private float movementProgress;

    public Vector2 nextDirection;

    private float stride;

    private List<SnakePart> parts;

    public bool Dead { get; private set; }

    public Snake(Vector2 position)
    {
        Position = position;
        headSprite = GameSprites.Get("snake_parts:head");
        headSprite.Origin = new Vector2(headSprite.Width / 2, headSprite.Height / 2);
        bodySprite = GameSprites.Get("snake_parts:body");
        bodySprite.Origin = new Vector2(headSprite.Width / 2, headSprite.Height / 2);
        tailSprite = GameSprites.Get("snake_parts:tail");
        tailSprite.Origin = new Vector2(headSprite.Width / 2, headSprite.Height / 2);
        cornerSprite = GameSprites.Get("snake_parts:corner");
        cornerSprite.Origin = new Vector2(headSprite.Width / 2, headSprite.Height / 2);
    }


    public void Update(GameTime gameTime)
    {
        Vector2 potentialNextDirection = nextDirection;

        if (KeyboardManager.IsKeyDown(Keys.W))
        {
            potentialNextDirection = -Vector2.UnitY;
        }
        else if (KeyboardManager.IsKeyDown(Keys.S))
        {
            potentialNextDirection = Vector2.UnitY;
        }
        else if (KeyboardManager.IsKeyDown(Keys.A))
        {
            potentialNextDirection = -Vector2.UnitX;
        }
        else if (KeyboardManager.IsKeyDown(Keys.D))
        {
            potentialNextDirection = Vector2.UnitX;
        }

        float dot = Vector2.Dot(potentialNextDirection, parts[0].Direction);
        if (dot >= 0)
        {
            nextDirection = potentialNextDirection;
        }
        
        if(Dead) return;

        movementTimer += gameTime.ElapsedGameTime;

        if (movementTimer >= movementTime)
        {
            movementTimer -= movementTime;
            Move();
        }

        movementProgress = (float)(movementTimer.TotalSeconds / movementTime.TotalSeconds);

        SnakePart head = parts[0];
        Position = Vector2.Lerp(head.At, head.To, movementProgress);
        Position -= new Vector2(8);
    }

    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        for (int i = 0; i < parts.Count; i++)
        {
            SnakePart part = parts[i];
            // Calculate the visual position of the segment at the moment by
            // lerping between its "at" and "to" position by the movement
            // offset lerp amount
            Vector2 pos = Vector2.Lerp(part.At, part.To, movementProgress);
            // Vector2 pos = part.To;

            // Draw the slime sprite at the calculated visual position of this
            // segment
            if (i == 0)
            {
                headSprite.Rotation = (float)(Math.Atan2(part.Direction.Y, part.Direction.X) + Math.PI / 2);
                headSprite.Draw(spriteBatch, pos);
            }
            else if (parts.Count > 1 && i < parts.Count - 1)
            {
                bodySprite.Rotation = (float)(Math.Atan2(part.Direction.Y, part.Direction.X) + Math.PI / 2);
                bodySprite.Draw(spriteBatch, pos);
            }
            else
            {
                tailSprite.Rotation = (float)(Math.Atan2(part.Direction.Y, part.Direction.X) + Math.PI / 2);
                tailSprite.Draw(spriteBatch, pos);
            }
        }
    }

    public void Initialize(Vector2 position, float stride)
    {
        parts = new List<SnakePart>();

        this.stride = stride;

        SnakePart head = new SnakePart();
        head.At = position;
        head.To = position + new Vector2(stride, 0);
        head.Direction = Vector2.UnitX;

        parts.Add(head);

        nextDirection = head.Direction;

        movementTimer = TimeSpan.Zero;

        for (int i = 0; i < 4; i++)
        {
            Grow();
        }
    }

    private void Move()
    {
        SnakePart head = parts[0];

        head.Direction = nextDirection;

        head.At = head.To;

        head.To = head.At + head.Direction * stride;

        parts.Insert(0, head);
        parts.RemoveAt(parts.Count - 1);

        for (int i = 1; i < parts.Count; i++)
        {
            SnakePart segment = parts[i];

            if (head.At == segment.At)
            {
            }
        }
    }

    public bool ChangedDirection()
    {
        SnakePart head = parts[0];

        return head.Direction != nextDirection;
    }

    public void Grow()
    {
        SnakePart tail = parts[parts.Count - 1];

        SnakePart newTail = new SnakePart();
        newTail.At = tail.To + tail.ReverseDirection * stride;
        newTail.To = tail.At;
        newTail.Direction = Vector2.Normalize(tail.At - newTail.At);

        parts.Add(newTail);
    }

    public void Die()
    {
        Dead = true;
    }
}