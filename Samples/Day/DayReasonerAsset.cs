using Extensions.Menus;
using UnityEngine;

namespace UtilityAI.Samples
{
    /** <summary>A villager's reasoner as an asset: a game closes the generic type in one line.</summary> */
    [CreateAssetMenu(menuName = ToolMenus.Create + "Utility AI/Samples/Day Reasoner")]
    public sealed class DayReasonerAsset : ReasonerAsset<DayContext, SampleAction, NoSubject> { }
}
