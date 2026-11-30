using Godot;
using System;

public partial class DarkRoom : Node3D
{
    [Export]
    public KeyBox box;
    private Godot.Collections.Array<Node> Rooms;

    private Node3D Room;
    private int CurrRoom;
    private int MaxRooms;

    public override void _Ready()
    {
        base._Ready();

        Rooms = GetChildren();

        Room = (Node3D)Rooms[0];
        CurrRoom = 0;
        MaxRooms = Rooms.Count;
        ChangeRoom(CurrRoom);

        box.KeyPlaced += NextRoom;
    }

    private void ChangeRoom(int RoomId)
    {
        if(RoomId > MaxRooms - 1 || RoomId < 0) return;
        foreach(Node3D room in Rooms)
        {
            room.Hide();
            room.Position = new Vector3(100, 100, 100);
        }

        CurrRoom = RoomId;
        Room = (Node3D)Rooms[RoomId];
        Room.Position = new Vector3(0, 0, 0);
        Room.Show();
    }

    private void NextRoom(int keycount)
    {
        if (keycount >= 2) ChangeRoom(++CurrRoom);
    }
    
}
