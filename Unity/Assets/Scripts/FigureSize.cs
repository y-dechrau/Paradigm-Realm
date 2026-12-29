namespace ParadigmRealm {
// How large the figures on the map are drawn (owner order, 27 Dec 2026: units, barbarians and wild animals were too big for the map;
// "People, barbarians and ships 80%, riders and siege 85%, animals 70-85%"). Drawing only. A share of the size they had until then,
// which was a box one whole tile wide. Ships are 30% smaller again since 29 Dec 2026 (owner: "boats need to be scaled down 30%"). Everything that belongs to a figure (flag, ring, shadow, health bar) follows its size.
public static class FigureSize {
 public const float People=.80f,Raider=.80f,Ships=.56f,Riders=.85f;
 public const float AnimalSmall=.85f,AnimalLarge=.70f;
 // Riders, engines and wagons keep a little more: the people in those pictures are painted smaller than a man on foot.
 public static float Of(int type)
 {
  if(World.IsNaval(type))return Ships;
  return World.Mounted(type)||World.IsSiege(type)||type==World.TankUnit||type==World.WarWagonUnit?Riders:People;
 }
 // The larger the animal, the more it shrinks, by one even slope, so that the kinds keep their order: no wolf comes out larger than a bear.
 // was: the size of its kind against a unit's box (AnimalMotion.AnimalScale, .62 to 1.2).
 public static float Animal(float was)
 {
  float k=(was-.62f)/(1.2f-.62f);k=k<0?0:k>1?1:k;return AnimalSmall+(AnimalLarge-AnimalSmall)*k;
 }
 // Zoomed out (a tile under 64 wide) figures shrink less, up to a tenth at the furthest, so that they can still be told apart.
 public static float At(float share,float tileWidth)
 {
  float k=(64-tileWidth)/32f;k=k<0?0:k>1?1:k;float r=share+(share<=Ships?.07f:.10f)*k;/* ships stay seven tenths of a figure on foot at every distance */return r>1?1:r;
 }
}
}
