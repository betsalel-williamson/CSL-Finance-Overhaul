using ColossalFramework.UI; // UIInput, UISlider
using UnityEngine; // Input, MonoBehaviour

namespace FinanceOverhaul
{
    /// <summary>
    /// On one of the Local IPOs sliders: while it is selected, a mouse press anywhere off it lets
    /// it go (<see cref="IpoOptions.LetGoUnlessOn"/>). It runs only while the Options page shows.
    /// </summary>
    internal sealed class SliderLetGo : MonoBehaviour
    {
        private UISlider slider;

        private void Awake()
        {
            slider = GetComponent<UISlider>();
        }

        private void Update()
        {
            if (slider == null || !slider.hasFocus)
            {
                return;
            }

            if (
                Input.GetMouseButtonDown(0)
                || Input.GetMouseButtonDown(1)
                || Input.GetMouseButtonDown(2)
            )
            {
                IpoOptions.LetGoUnlessOn(UIInput.hoveredComponent);
            }
        }
    }
}
