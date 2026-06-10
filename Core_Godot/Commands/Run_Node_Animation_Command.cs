namespace Core_Godot;

public record Run_Node_Animation_Command(Node_Animations_Data Data, float Delta, float Speed = 1)
    : Command;
