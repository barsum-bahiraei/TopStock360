export interface CategoryAttributeUpdateInput {
  categoryId: number;
  cardDisplayOrder: number | null;
  cardIcon: string | null;
  detailDisplayOrder: number | null;
  updateDetailDisplayOrder: boolean;
}
