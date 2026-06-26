using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TheWarioHop;

public class UIManager
{
    private readonly SpriteFont _gameFont;
    private readonly Texture2D _pixel;
    private readonly Texture2D _moneyTexture;

    public Rectangle PlayButton { get; private set; }
    public Rectangle ExitButton { get; private set; }

    public UIManager(SpriteFont font, Texture2D pixel, Texture2D moneyTex)
    {
        _gameFont = font;
        _pixel = pixel;
        _moneyTexture = moneyTex;

        PlayButton = new Rectangle(1000, 600, 400, 100);
        ExitButton = new Rectangle(1000, 750, 400, 100);
    }

    public void DrawMainMenu(SpriteBatch spriteBatch, int screenWidth)
    {
        MouseState mouse = Mouse.GetState();
        string title = "THE WARIO HOP";
        Vector2 titleSize = _gameFont.MeasureString(title) * 2f; 
        Vector2 titlePos = new Vector2((screenWidth - titleSize.X) / 2, 300);
        
        spriteBatch.DrawString(_gameFont, title, titlePos, Color.Yellow, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);

        DrawButton(spriteBatch, PlayButton, "PLAY", mouse);
        DrawButton(spriteBatch, ExitButton, "EXIT", mouse);
    }

    public void DrawHUD(SpriteBatch spriteBatch, int coins, int score, int topScore)
    {
        DrawBar(spriteBatch, new Rectangle(40, 40, 250, 80), coins.ToString(), Color.Yellow, new Vector2(130, 15));
        if (_moneyTexture != null) spriteBatch.Draw(_moneyTexture, new Rectangle(60, 50, 60, 60), Color.White);

        DrawBar(spriteBatch, new Rectangle(1050, 40, 300, 80), score.ToString(), Color.White, new Vector2(130, 15));

        DrawBar(spriteBatch, new Rectangle(1950, 40, 400, 80), "TOP: " + topScore, Color.Lime, new Vector2(25, 18), 0.85f);
    }

    public void DrawGameOver(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
    {
        spriteBatch.Draw(_pixel, new Rectangle(0, 0, screenWidth, screenHeight), Color.Red * 0.4f);
        
        string gameOverText = "GAME OVER";
        Vector2 textSize = _gameFont.MeasureString(gameOverText);
        Vector2 textPosition = new Vector2((screenWidth - textSize.X) / 2, (screenHeight - textSize.Y) / 2);

        int kalinlik = 6;
        spriteBatch.DrawString(_gameFont, gameOverText, new Vector2(textPosition.X - kalinlik, textPosition.Y), Color.Black);
        spriteBatch.DrawString(_gameFont, gameOverText, new Vector2(textPosition.X + kalinlik, textPosition.Y), Color.Black);
        spriteBatch.DrawString(_gameFont, gameOverText, new Vector2(textPosition.X, textPosition.Y - kalinlik), Color.Black);
        spriteBatch.DrawString(_gameFont, gameOverText, new Vector2(textPosition.X, textPosition.Y + kalinlik), Color.Black);
        spriteBatch.DrawString(_gameFont, gameOverText, textPosition, Color.White);

        string restartText = "Press 'R' to restart";
        Vector2 restartSize = _gameFont.MeasureString(restartText) * 0.7f; 
        Vector2 restartPos = new Vector2((screenWidth - restartSize.X) / 2, textPosition.Y + textSize.Y + 50);
        
        spriteBatch.DrawString(_gameFont, restartText, new Vector2(restartPos.X + 3, restartPos.Y + 3), Color.Black, 0f, Vector2.Zero, 0.7f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(_gameFont, restartText, restartPos, Color.White, 0f, Vector2.Zero, 0.7f, SpriteEffects.None, 0f);
    }

    private void DrawBar(SpriteBatch spriteBatch, Rectangle rect, string text, Color textColor, Vector2 textOffset, float scale = 1f)
    {
        spriteBatch.Draw(_pixel, rect, Color.LightGreen);
        spriteBatch.Draw(_pixel, new Rectangle(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 8), new Color(25, 30, 40));
        spriteBatch.DrawString(_gameFont, text, new Vector2(rect.X + textOffset.X, rect.Y + textOffset.Y), textColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }

    private void DrawButton(SpriteBatch spriteBatch, Rectangle rect, string text, MouseState mouse)
    {
        bool isHovered = rect.Contains(mouse.Position); 
        Color borderColor = isHovered ? Color.Lime : Color.LightGreen; 
        Color textColor = isHovered ? Color.Lime : Color.White;

        spriteBatch.Draw(_pixel, rect, borderColor);
        spriteBatch.Draw(_pixel, new Rectangle(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 8), new Color(25, 30, 40));
        
        Vector2 textSize = _gameFont.MeasureString(text);
        Vector2 textPos = new Vector2(rect.X + (rect.Width - textSize.X) / 2, rect.Y + (rect.Height - textSize.Y) / 2);
        spriteBatch.DrawString(_gameFont, text, textPos, textColor);
    }
}