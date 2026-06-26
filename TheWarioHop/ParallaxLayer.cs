using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheWarioHop;

public class ParallaxLayer
{
    private readonly Texture2D _texture;
    private readonly float _speed;
    private readonly float _scale;
    private float _positionX;

    public ParallaxLayer(Texture2D texture, float speed, float scale = 1f)
    {
        _texture = texture;
        _speed = speed;
        _scale = scale;
        _positionX = 0;
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _positionX += _speed * deltaTime;

        float scaledWidth = _texture.Width * _scale;
        if (_positionX >= scaledWidth)
        {
            _positionX -= scaledWidth;
        }
    }

    public void Draw(SpriteBatch spriteBatch, float yPosition = 0)
    {
        float scaledWidth = _texture.Width * _scale;

        for (int i = -1; i < 4; i++) 
        {
            spriteBatch.Draw(
                _texture, 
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