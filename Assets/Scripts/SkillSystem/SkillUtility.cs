using UnityEngine;

public static class SkillUtility
{
    public static bool TryGetAnimator(Transform root, AnimationClip clip, out Animator result)
    {
        result = null;

        if (root == null || clip == null)
            return false;

        foreach (Animator animator in root.GetComponentsInChildren<Animator>(true))
        {
            RuntimeAnimatorController controller = animator.runtimeAnimatorController;
            if (controller == null)
                continue;

            foreach (AnimationClip controllerClip in controller.animationClips)
            {
                if (controllerClip != clip)
                    continue;

                result = animator;
                return true;
            }
        }

        return false;
    }

    public static bool PlayAnimation(Transform root, AnimationClip clip)
    {
        if (root == null || clip == null)
            return false;

        foreach (Animator animator in root.GetComponentsInChildren<Animator>(true))
        {
            RuntimeAnimatorController controller = animator.runtimeAnimatorController;
            if (controller == null)
                continue;

            foreach (AnimationClip controllerClip in controller.animationClips)
            {
                if (controllerClip != clip)
                    continue;

                animator.Play(clip.name, 0, 0f);
                return true;
            }
        }

        return false;
    }
}
