namespace Core_Godot;

public record Start_Animation_Command(Animation_Data Animation, float Speed = 1) : Command;
