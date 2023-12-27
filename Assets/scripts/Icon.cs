
using System;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class Icon
{

    private static List<Texture2D> _textures = new List<Texture2D>();

    private static System.Random rnd = new System.Random();


    static Icon()
    {
        //_textures.Add(Resources.Load<Texture2D>("icons/icons_03"));
        //_textures.Add(Resources.Load<Texture2D>("icons/icons_05"));
        //_textures.Add(Resources.Load<Texture2D>("icons/icons_08"));
        //_textures.Add(Resources.Load<Texture2D>("icons/icons_11"));
        //_textures.Add(Resources.Load<Texture2D>("icons/icons_14"));
        /*
        _textures.Add(Resources.Load<Texture2D>("icons/icons_21"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_23"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_29"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_31"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_39"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_56"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_57"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_58"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_60"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_43"));
        
        */
        _textures.Add(Resources.Load<Texture2D>("icons/icons_41"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_46"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_48"));
        _textures.Add(Resources.Load<Texture2D>("icons/icons_55"));

    }

    public static Texture2D randomText()
    {
        int next = rnd.Next(_textures.Count);

        return _textures[next];
    }

}