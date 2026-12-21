import { httpClient } from "~/shared/http/http-client";
import { resolveResult } from "~/shared/http/resolve-result";
import type { ApiResult } from "~/shared/models/api-result";
import type { CategoryAttributeAddInput } from "../models/input/category-attribute-add-input";
import type { CategoryAttributeAddOutput } from "../models/output/category-attribute-add-output";
import type { CategoryAttributeListOutput } from "../models/output/category-attribute-list-output";
import type { CategoryAttributeUpdateInput } from "../models/input/category-attribute-update-input";
import type { CategoryCreateInput } from "../models/input/category-create-input";
import type { CategoryCreateOutput } from "../models/output/category-create-output";
import type { CategoryGetOutput } from "../models/output/category-get-output";
import type { CategoryListOutput } from "../models/output/category-list-output";
import type { CategoryUpdateInput } from "../models/input/category-update-input";
import type { CategoryUpdateOutput } from "../models/output/category-update-output";

let categoriesRequest: Promise<CategoryListOutput[]> | null = null;
let categoriesCache: CategoryListOutput[] | null = null;
const categoryAttributesRequests = new Map<number, Promise<CategoryAttributeListOutput[]>>();
const categoryAttributesCache = new Map<number, CategoryAttributeListOutput[]>();

export const categoryApi = {
  clearCategoryAttributesCache(): void {
    categoryAttributesCache.clear();
  },

  async list(): Promise<CategoryListOutput[]> {
    if (categoriesCache) return categoriesCache;
    if (!categoriesRequest) {
      categoriesRequest = httpClient
        .get<ApiResult<CategoryListOutput[]>>("/Category")
        .then(({ data }) => {
          categoriesCache = resolveResult(data, "Failed to load categories");
          return categoriesCache;
        })
        .finally(() => {
          categoriesRequest = null;
        });
    }
    return categoriesRequest;
  },

  async get(id: number): Promise<CategoryGetOutput> {
    const { data } = await httpClient.get<ApiResult<CategoryGetOutput>>(`/Category/${id}`);
    return resolveResult(data, "Failed to load category");
  },

  async create(input: CategoryCreateInput): Promise<CategoryCreateOutput> {
    const { data } = await httpClient.post<ApiResult<CategoryCreateOutput>>("/Category", input);
    const category = resolveResult(data, "Failed to create category");
    categoriesCache = null;
    return category;
  },

  async update(id: number, input: CategoryUpdateInput): Promise<CategoryUpdateOutput> {
    const { data } = await httpClient.put<ApiResult<CategoryUpdateOutput>>(
      `/Category/${id}`,
      input
    );
    const category = resolveResult(data, "Failed to update category");
    categoriesCache = null;
    return category;
  },

  async remove(id: number): Promise<void> {
    const { data } = await httpClient.delete<ApiResult<boolean>>(`/Category/${id}`);
    if (!data?.isSuccess) {
      throw new Error(data?.errorMessage ?? "Failed to delete category");
    }
    categoriesCache = null;
    categoryAttributesCache.delete(id);
  },

  async listCategoryAttributes(categoryId: number, refresh = false): Promise<CategoryAttributeListOutput[]> {
    if (refresh) categoryAttributesCache.delete(categoryId);
    const cached = categoryAttributesCache.get(categoryId);
    if (cached) return cached;

    const pending = categoryAttributesRequests.get(categoryId);
    if (pending && !refresh) return pending;

    const request = httpClient
      .get<ApiResult<CategoryAttributeListOutput[]>>(`/Category/Attribute/${categoryId}`)
      .then(({ data }) => {
        const list = resolveResult(data, "Failed to load category attributes");
        if (categoryAttributesRequests.get(categoryId) === request) categoryAttributesCache.set(categoryId, list);
        return list;
      })
      .finally(() => {
        if (categoryAttributesRequests.get(categoryId) === request) categoryAttributesRequests.delete(categoryId);
      });
    categoryAttributesRequests.set(categoryId, request);
    return request;
  },

  async addCategoryAttribute(input: CategoryAttributeAddInput): Promise<CategoryAttributeAddOutput> {
    const { data } = await httpClient.post<ApiResult<CategoryAttributeAddOutput>>(
      "/Category/Attribute",
      input
    );
    const item = resolveResult(data, "Failed to add attribute to category");
    categoryAttributesCache.delete(input.categoryId);
    return item;
  },

  async updateCategoryAttribute(id: number, input: CategoryAttributeUpdateInput): Promise<CategoryAttributeListOutput> {
    const { data } = await httpClient.put<ApiResult<CategoryAttributeListOutput>>(
      `/Category/Attribute/${id}`,
      input
    );
    const item = resolveResult(data, "Failed to update attribute card settings");
    categoryAttributesCache.delete(input.categoryId);
    return item;
  },

  async removeCategoryAttribute(id: number): Promise<void> {
    const { data } = await httpClient.delete<ApiResult<boolean>>(
      `/Category/Attribute/${id}`
    );
    if (!data?.isSuccess) {
      throw new Error(data?.errorMessage ?? "Failed to remove attribute from category");
    }
    categoryAttributesCache.clear();
  },
};
