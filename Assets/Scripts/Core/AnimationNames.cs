// Animator parameter names and state names in one place (no hard-coded strings in the scripts).
public static class AnimationNames
{
    // Animator layer used by both characters (the default "Base Layer")
    public const int BaseLayer = 0;

    // Player Animator parameters
    public const string IsWalking = "IsWalking";
    public const string IsPunching = "IsPunching";

    // Animator state names (shared by the player and the enemy)
    public const string IdleState = "Idle";
    public const string PunchState = "Punch";
    public const string HurtState = "Hurt";
    public const string DieState = "Die";
}
