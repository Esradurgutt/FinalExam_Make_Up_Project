using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheWarioHop;

public class Enemy
{
    public Texture2D Texture { get; private set; }
    public Vector2 Position { get; private set; }
    public float Speed { get; private set; }
    public SpriteEffects Effect { get; private set; }
    public bool HasPassed { get; set; } = false;

    private int _frameCount;
    private float _frameTime;
    private float _timeTimer;
    private int _currentFrame;

    public float Scale { get; private set; } = 2.5f;
    
    public int Hitbox_AsagiKaydir { get; set; } = 0; 

    public Enemy(Texture2D texture, int frameCount, Vector2 startPosition, float speed, float frameTime, SpriteEffects effect)
    {
        Texture = texture;
        _frameCount = frameCount;
        Position = startPosition;
        Speed = speed;
        _frameTime = frameTime;
        Effect = effect;
        _currentFrame = 0;
        _timeTimer = 0f;
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Position = new Vector2(Position.X + Speed * deltaTime, Position.Y); 
        
        _timeTimer += deltaTime;
        if (_timeTimer >= _frameTime)
        {
            _currentFrame++;
            if (_currentFrame >= _frameCount) _currentFrame = 0;
            _timeTimer = 0f;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        int frameWidth = Texture.Width / _frameCount;
        int frameHeight = Texture.Height;
        Rectangle sourceRect = new Rectangle(_currentFrame * frameWidth, 0, frameWidth, frameHeight);
        spriteBatch.Draw(Texture, Position, sourceRect, Color.White, 0f, Vector2.Zero, Scale, Effect, 0f);
    }

    public Rectangle Hitbox
    {
        get
        {
            int orjinalGenislik = (int)((Texture.Width / _frameCount) * Scale);
            int orjinalYukseklik = (int)(Texture.Height * Scale);

            if (_frameCount == 7) 
            {
                int sS = 65; 
                int uD = 65 + Hitbox_AsagiKaydir; 
                int aD = 20;
                return new Rectangle((int)Position.X + sS, (int)Position.Y + uD, orjinalGenislik - (sS * 2), orjinalYukseklik - (uD + aD));
            }
            else if (_frameCount == 8) 
            {
                int sS = 40; 
                int uD = 15 + Hitbox_AsagiKaydir; 
                int aD = 20;
                return new Rectangle((int)Position.X + sS, (int)Position.Y + uD, orjinalGenislik - (sS * 2), orjinalYukseklik - (uD + aD));
            }
            else 
            {
                int sS = 40; 
                int uD = 40; 
                int aD = 10;
                return new Rectangle((int)Position.X + sS, (int)Position.Y + uD, orjinalGenislik - (sS * 2), orjinalYukseklik - (uD + aD));
            }
        }
    }
}