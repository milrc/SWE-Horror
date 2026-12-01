using Godot;
using System;

public partial class KeyBox : Node3D
{
    [Export] public Godot.Collections.Array<PlaceSpot> KeySpots;
    [Export] public Door Door;
    
    private int KeyCount = 0;
    private bool Locked = true;
    private Mixer3D mixer;

    [Signal]
    public delegate void KeyPlacedEventHandler(int keycount);

    public override void _Ready()
    {
        base._Ready();
        mixer = GetNode<Mixer3D>("mixer3d");
    }

    public void CheckKeys()
    {
        mixer.Play(SoundLibrary.Effects.LIGHTS);
        if(!Locked) return;
        bool flag = true;
        KeyCount = 0;
        foreach (PlaceSpot spot in KeySpots)
        {
            if (spot.IsEmpty()) {
                flag = false;
                GD.Print(spot + "doesn't have a key.");
                break;
            }
            KeyCount++;
        }
        EmitSignal(SignalName.KeyPlaced, KeyCount);
        if(flag)Unlock();
    }

    private void Unlock()
    {
        Locked = false;
        Mixer.Instance.Play(SoundLibrary.Effects.LIGHT_HISS);
        UnlockDoor();
    }

    private void UnlockDoor()
    {
        Door.needsKey = false;
        Door?.ToggleDoor();
    }

    public bool IsLocked(){
        return Locked;
    }

    public int GetKeyCount()
    {
        return KeyCount;
    }
}
