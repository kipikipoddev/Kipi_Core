namespace Core_Godot;

public static class Animation_Extensions
{
    public static async Task Await_Play(this AnimatedSprite2D sprite, string animation)
    {
        sprite.Stop();
        sprite.Play(animation);
        await sprite.ToSignal(sprite, AnimationMixer.SignalName.AnimationFinished);
    }

    public static async Task Await_Play(this AnimationPlayer player, object animation)
    {
        player.Play(animation.ToString());
        await player.ToSignal(player, AnimationMixer.SignalName.AnimationFinished);
    }
}
