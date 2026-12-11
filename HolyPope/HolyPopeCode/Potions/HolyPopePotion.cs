using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using HolyPope.HolyPopeCode.Character;
using HolyPope.HolyPopeCode.Extensions;

namespace HolyPope.HolyPopeCode.Potions;

[Pool(typeof(HolyPopePotionPool))]
public abstract class HolyPopePotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}