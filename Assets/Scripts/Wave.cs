/***************************************************************
*file: Wave.cs
*author: Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This class stores one shockwave sent out by the King Slime when
*it lands: the wave's object, the direction it travels in, the floor
*height it runs along, how far it has gone, and its fade-out. BossAttack
*moves the waves and decides when they hit something.
*
****************************************************************/
using UnityEngine;

public class Wave
{
    private Transform waveTransform;
    private SpriteRenderer sprite;
    private float direction;
    private float groundY;
    private float travelled;
    private bool fading;
    private float fadeTimer;

    //function: Wave
    //purpose: constructor, stores the wave's object, travel direction
    //(1 = right, -1 = left) and the floor height it runs along; flips the
    //sprite (drawn facing right) for waves going left
    public Wave(Transform waveTransform, float direction, float groundY)
    {
        this.waveTransform = waveTransform;
        this.direction = direction;
        this.groundY = groundY;
        travelled = 0f;
        fading = false;
        fadeTimer = 0f;

        sprite = waveTransform.GetComponent<SpriteRenderer>();
        if (sprite != null) sprite.flipX = direction < 0f;
    }

    //function: getTransform
    //purpose: returns the wave's Transform (null if the object was destroyed)
    public Transform getTransform()
    {
        return waveTransform;
    }

    //function: getDirection
    //purpose: returns the direction the wave travels in (1 = right, -1 = left)
    public float getDirection()
    {
        return direction;
    }

    //function: getGroundY
    //purpose: returns the height of the floor the wave runs along
    public float getGroundY()
    {
        return groundY;
    }

    //function: getTravelled
    //purpose: returns how far the wave has moved so far
    public float getTravelled()
    {
        return travelled;
    }

    //function: isFading
    //purpose: returns true once the wave has stopped and is fading out
    public bool isFading()
    {
        return fading;
    }

    //function: move
    //purpose: moves the wave forward by the given distance
    public void move(float distance)
    {
        waveTransform.position += new Vector3(direction * distance, 0f, 0f);
        travelled += distance;
    }

    //function: startFade
    //purpose: stops the wave and starts fading it out
    public void startFade()
    {
        fading = true;
        fadeTimer = 0f;
    }

    //function: fade
    //purpose: fades the wave a bit more; returns true when it is fully gone
    public bool fade(float seconds, float fadeTime)
    {
        fadeTimer += seconds;
        if (sprite != null)
        {
            Color c = sprite.color;
            c.a = 1f - fadeTimer / fadeTime;
            sprite.color = c;
        }
        return fadeTimer >= fadeTime;
    }
}
