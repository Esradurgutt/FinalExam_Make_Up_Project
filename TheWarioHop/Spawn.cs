using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using System;

namespace TheWarioHop;

public class Spawn
{
    public List<Enemy> Enemies { get; private set; }

    private Texture2D _enemy1Tex, _enemy2Tex, _enemy3Tex;
    private float _spawnTimer;

    private float _spawnInterval = 0.5f;
    private Random _random;

    private float _speedMultiplier = 0.6f;

    public Spawn()
    {
        Enemies = new List<Enemy>();
        _random = new Random();
    }

    public void Reset()
    {
        Enemies.Clear();
        _speedMultiplier = 0.6f;
        _spawnTimer = 0f;
        _spawnInterval = 0.5f;
    }

    public void IncreaseDifficulty()
    {
        _speedMultiplier += 0.01f;
    }

    public void LoadContent(ContentManager content)
    {
        _enemy1Tex = content.Load<Texture2D>("enemy1");
        _enemy2Tex = content.Load<Texture2D>("enemy2");
        _enemy3Tex = content.Load<Texture2D>("enemy3");
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _spawnTimer += deltaTime;

        if (_spawnTimer >= _spawnInterval)
        {
            _spawnTimer = 0f;

            _spawnInterval = Math.Max(0.8f, (float)(_random.NextDouble() * 2.5 + 1.5) / _speedMultiplier);

            int randomEnemyType = _random.Next(0, 3);
            Texture2D texture;
            int frameCount;
            float startY;
            float frameTime;
            SpriteEffects effect = SpriteEffects.None;

            if (randomEnemyType == 0)
            {
                texture = _enemy1Tex;
                frameCount = 7;
                startY = 1170f;
                frameTime = 0.2f;
                effect = SpriteEffects.FlipHorizontally;
            }
            else if (randomEnemyType == 1)
            {
                texture = _enemy2Tex;
                frameCount = 8;
                startY = 1170f;
                frameTime = 0.2f;
            }
            else
            {
                texture = _enemy3Tex;
                frameCount = 9;
                startY = 1250f;
                frameTime = 0.25f;
            }

            Enemy yeniDusman = new Enemy(texture, frameCount, new Vector2(-200, startY), 400f * _speedMultiplier, frameTime, effect);

            if (randomEnemyType == 0 || randomEnemyType == 1)
            {
                yeniDusman.Hitbox_AsagiKaydir = 10;
            }

            Enemies.Add(yeniDusman);
        }

        for (int i = Enemies.Count - 1; i >= 0; i--)
        {
            Enemies[i].Update(gameTime);
            if (Enemies[i].Position.X > 2500) Enemies.RemoveAt(i);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (Enemy enemy in Enemies) enemy.Draw(spriteBatch);
    }
}