using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace OWML.ModHelper.Menus.NewMenuSystem
{
	internal static class MenuUtilities
	{
		private static FontAndLanguageController _controller; // cache cache cache cache

		internal static void AddToLangController(Text textComponent)
		{
			if (_controller == null || !_controller.isActiveAndEnabled)
			{
				_controller = Resources.FindObjectsOfTypeAll<FontAndLanguageController>()
					.FirstOrDefault(x => x.isActiveAndEnabled);
			}

			if (_controller != null)
			{
				_controller.AddTextElement(textComponent, false);
			}
		}
	}
}
