import type { AttributeType } from "~/features/attributes/models/enums/attribute-type";
import type { AttributeUnit } from "~/features/attributes/models/enums/attribute-unit";

export interface CategoryAttributeListOutput {
  id: number;
  attributeId: number;
  attributeTitle: string | null;
  attributeUnit: AttributeUnit;
  attributeType: AttributeType;
  options: string[];
  cardDisplayOrder: number | null;
  cardIcon: string | null;
  detailDisplayOrder: number | null;
}
