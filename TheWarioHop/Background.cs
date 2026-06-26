using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace TheWarioHop;

public class Background
{
    private List<ParallaxLayer> _layers;

    public Background()
    {
        _layers = new List<ParallaxLayer>();
    }

    public void LoadContent(ContentManager content, int screenHeight)
    {
        string[] layerNames = new string[]
        {
            "ParallaxLayer/Layer_0011_0", "ParallaxLayer/Layer_0010_1", "ParallaxLayer/Layer_0009_2",
            "ParallaxLayer/Layer_0008_3", "ParallaxLayer/Layer_0007_Lights", "ParallaxLayer/Layer_0006_4",
            "ParallaxLayer/Layer_0005_5", "ParallaxLayer/Layer_0004_Lights", "ParallaxLayer/Layer_0003_6",
            "ParallaxLayer/Layer_0002_7", "ParallaxLayer/Layer_0001_8", "ParallaxLayer/Layer_0000_9"
        };

        Texture2D firstLayerTex = content.Load<Texture2D>(layerNames[0]);
        float bgScale = (float)screenHeight / firstLayerTex.Height;
        float currentSpeed = 10f; 

        foreach (string name in layerNames)
        {
            Texture2D tex = content.Load<Texture2D>(name);
            _layers.Add(new ParallaxLayer(tex, currentSpeed, bgScale));
            currentSpeed += 30f; 
        }
    }

    public void Update(GameTime gameTime)
    {
        foreach (var layer in _layers)
        {
            layer.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var layer in _layers)
        {
            layer.Draw(spriteBatch);
        }
    }
}