using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheWarioHop;

public class Animation
{
    public int CurrentFrame { get; private set; }
    public int FrameCount { get; private set; }
    public int FrameWidth { get; private set; }
    public int FrameHeight { get; private set; }
    public float FrameTime { get; private set; }
    
    private float _timer;

    public Animation(Texture2D texture, int frameCount, float frameTime)
    {
        FrameCount = frameCount;
        this.FrameTime = frameTime;
        
        FrameWidth = texture.Width / frameCount;
        FrameHeight = texture.Height;
        
        CurrentFrame = 0;
        _timer = 0f;
    }

    public void Update(GameTime gameTime)
    {
        _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_timer >= FrameTime)
        {
            _timer = 0f;
            CurrentFrame++;

            if (CurrentFrame >= FrameCount)
            {
                CurrentFrame = 0;
            }
        }
    }

    public Rectangle CurrentSourceRect 
    {
        get { return new Rectangle(CurrentFrame * FrameWidth, 0, FrameWidth, FrameHeight); }
    }
}