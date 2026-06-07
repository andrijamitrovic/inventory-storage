export interface AssetItem {
  id: string;
  name: string;
  category: string;
  description: string | null;
  isArchived: boolean;
  createdAtUtc: string;
}

export interface CreateAssetItemRequest {
  name: string;
  category: string;
  description: string | null;
}