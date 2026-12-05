# Rice as a farm commodity

**Recommendation.** Add **Paddy Rice** as Community Products' first rice commodity, using `CommunityProducts.CP_PaddyRice` and the **Loose cargo** type. Its meaning is harvested rice grain with the husk still on. Suggested description: “Harvested rice grain with its husk still on, ready for milling.” Use a tan or straw-colored grain pile for the icon and cargo art.

## Why paddy rice fits

- **Paddy rice** (also called **rough rice**) is the grain harvested from cultivated rice. **Brown rice** is what remains after the husk is removed, with the bran still on. Further milling removes the bran to make **white rice**. Paddy rice gives farming and processing mods a shared input. White rice is the processed product. Brown rice can become a separate shared product when a mod has a distinct use for it. [ICAR crop production guidance](https://icar-nrri.in/wp-content/uploads/2024/08/NRRI_Research-Bulletin-No-46.pdf#page=31) · [PhilMech milling guide](https://rcef.philmech.gov.ph/resources/knowledge-bank/5-milling/documents/rm05.pdf#page=12)
- **Wild rice** commonly refers to grains of the genus *Zizania*, such as northern wild rice. It could merit its own commodity if a mod uses it. [University of Minnesota wild rice research](https://wildricebreedingandgenetics.umn.edu/wild-rice-facts)
- Captain of Industry already separates a raw crop from its processed output. Farms harvest Wheat and the Food Mill makes Flour. For handling, loose grain fits the same bulk logistics model as Potato and Corn. [Vanilla farming](https://coigame.com/Wiki/1001/Farming) · [Wheat](https://wiki.coigame.com/Wheat)
- Shallow standing water during growth is a good visual reference for irrigated lowland rice. Real paddies can also be drained and reflooded as a water-saving practice. Farms, animations, water balance, and recipes belong to consuming mods. [IRRI water management guidance via FAO](https://www.fao.org/family-farming/detail/en/c/1618095)

## Product definitions

| Product | Product ID | Cargo type | Description |
| --- | --- | --- | --- |
| Paddy Rice | `CommunityProducts.CP_PaddyRice` | Loose cargo | Harvested rice grain with the husk still on, ready for milling. |
| White Rice | `CommunityProducts.CP_WhiteRice` | Unit cargo | Milled rice with the husk and bran removed, packed in sacks. |

Mechanized farms commonly send paddy in bulk to dryers or mills. Paddy can also be handled in sacks, especially in smaller-scale systems. Milled rice is commonly bagged for distribution. Community Products depicts each White Rice cargo unit as a bundle of ten sacks without assigning a real-world weight. [FAO postharvest compendium](https://www.fao.org/fileadmin/user_upload/inpho/docs/Post_Harvest_Compendium_-_RICE.pdf#page=30) · [PhilRice postharvest guidance](https://dbmp.philrice.gov.ph/FAQs/src/search.php) · [PhilMech bagging guidance](https://rcef.philmech.gov.ph/resources/knowledge-bank/5-milling/documents/rm05.pdf#page=45)
