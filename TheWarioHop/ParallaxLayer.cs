using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheWarioHop;

public class ParallaxLayer
{
    public Texture2D Texture;
    public float Speed;
    
    private float _positionX;
    private float _scale;

    public ParallaxLayer(Texture2D texture, float speed, float scale = 1f)
    {
        Texture = texture;
        Speed = speed;
        _scale = scale;
        
        _positionX = 0;
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _positionX += Speed * deltaTime;

        float scaledWidth = Texture.Width * _scale;

        if (_positionX >= scaledWidth)
        {
            _positionX -= scaledWidth;
        }
    }

    public void Draw(SpriteBatch spriteBatch, float yPosition = 0)
    {
        float scaledWidth = Texture.Width * _scale;

        for (int i = -1; i < 4; i++) 
        {
            spriteBatch.Draw(
                Texture, 
                new Vector2(_positionX + (i * scaledWidth), yPosition), 
                null, 
                Color.White, 
                0f, 
                Vector2.Zero, 
                _scale, 
                SpriteEffects.None, 
                0f
            );
        }
    }
}