using UnityEngine;

// Helper functions shared by several scripts (the function we wrote in class).
public class UtilityFunctions : MonoBehaviour
{
    // Returns true when the given animation finished playing,
    // or when the animator is not playing that animation at all.
    public static bool IsAnimationFinished(Animator animator, string animationName)
    {
        if (animator == null) return true;

        // get current state (layer 0)
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(animationName))
        {
            // normalizedTime >= 1 means the animation reached its end
            return stateInfo.normalizedTime >= 1.0f;
        }

        return true;
    }
}
