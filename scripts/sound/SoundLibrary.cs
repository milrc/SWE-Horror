using Godot;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;

public static class SoundLibrary
{
    public static class Effects
    {
        public const string BUS = "Sound Effects";
        public static readonly Sound STEP = new([
        "res://sound/sfx/footsteps/step_0.wav",
        "res://sound/sfx/footsteps/step_1.wav",
        "res://sound/sfx/footsteps/step_2.wav",
        "res://sound/sfx/footsteps/step_3.wav",
        "res://sound/sfx/footsteps/step_4.wav"
        ]);
        public static readonly Sound UNLOCK_DOOR = new([
            "res://sound/sfx/door/door_unlock_0.wav",
            "res://sound/sfx/door/door_unlock_1.wav"
        ]);
        public static readonly Sound OPEN_DOOR = new([
            "res://sound/sfx/door/opening_door_0.wav",
            "res://sound/sfx/door/opening_door_1.wav"
        ]);
        public static readonly Sound LIGHTS = new([
            "res://sound/sfx/lights/light_flicker_0.wav",
            "res://sound/sfx/lights/light_flicker_1.wav",
            "res://sound/sfx/lights/light_flicker_2.wav",
            "res://sound/sfx/lights/light_flicker_3.wav"
        ]);
        public static readonly Sound KEY_PICKUP = new([
            "res://sound/sfx/key/key_pickup_0.wav",
            "res://sound/sfx/key/key_pickup_1.wav",
            "res://sound/sfx/key/key_pickup_2.wav",
            "res://sound/sfx/key/key_pickup_3.wav"
        ]);
        public static readonly Sound OBJECT_PICKUP = new([
            "res://sound/sfx/object/object_pickup_0.wav",
            "res://sound/sfx/object/object_pickup_1.wav",
            "res://sound/sfx/object/object_pickup_2.wav",
            "res://sound/sfx/object/object_pickup_3.wav",
            "res://sound/sfx/object/object_pickup_4.wav",
            "res://sound/sfx/object/object_pickup_5.wav"
        ]);
        public static readonly Sound OBJECT_DROP = new([
            "res://sound/sfx/object/object_drop_0.wav",
            "res://sound/sfx/object/object_drop_1.wav",
            "res://sound/sfx/object/object_drop_2.wav",
            "res://sound/sfx/object/object_drop_3.wav",
            "res://sound/sfx/object/object_drop_4.wav",
            "res://sound/sfx/object/object_drop_5.wav",
            "res://sound/sfx/object/object_drop_6.wav"
        ]);
        public static readonly Sound LIGHT_HISS = new("res://sound/sfx/lights/light_flicker_hiss_0.wav");
    }
    public static class Ambience
    {
        public const string BUS = "Ambiance";
        public static readonly Sound ROOM = new([            
            "res://sound/ambience/room_ambience_0.mp3",
            "res://sound/ambience/room_ambience_1.mp3",
            "res://sound/ambience/room_ambience_2.mp3",
        ]);
    }
    public static class Music
    {
        public const string BUS = "Music";
        public static readonly Sound TITLE = new("res://sound/music/3AM.mp3");
        public static readonly Sound RUN = new("res://sound/music/Scary Mansion.mp3");
        public static readonly Sound BEDROOM = new("res://sound/music/cave themeb4.ogg");
    }
    public readonly struct Sound
    {
        public readonly List<string> Variants;
        public Sound(string path)
        {
            Variants = [path];
        }
        public Sound(List<string> paths)
        {
            Variants = paths;
        }
        public string GetVariant()
        {
            RandomNumberGenerator rng = new();
            return Variants[rng.RandiRange(0, Variants.Count - 1)];
        }
    }
}
