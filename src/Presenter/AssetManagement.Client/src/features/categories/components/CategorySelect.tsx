import { useEffect, useRef, useState } from "react";
import { ChevronDown } from "lucide-react";
import { toast } from "sonner";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Spinner } from "@/components/ui/spinner";
import { useCategories } from "@/features/categories/hooks/useCategories";
import { useCreateCategory } from "@/features/categories/hooks/useCreateCategory";
import { createCategorySchema } from "@/features/categories/schemas/category.schemas";
import type { CreateCategoryRequest } from "@/features/categories/types/category.types";

interface CategorySelectProps {
  value: string;
  onChange: (categoryId: string) => void;
  error?: string;
}

export function CategorySelect({
  value,
  onChange,
  error,
}: CategorySelectProps) {
  const { data: categoriesResponse } = useCategories();
  const categories = categoriesResponse?.data ?? [];
  const { mutate: createCategory, isPending, isSuccess, reset: resetMutation } = useCreateCategory();

  const [showDropdown, setShowDropdown] = useState(false);
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [newCategory, setNewCategory] = useState<CreateCategoryRequest>({
    name: "",
    prefix: "",
  });
  const [formErrors, setFormErrors] = useState<
    Partial<Record<keyof CreateCategoryRequest, string>>
  >({});
  const dropdownRef = useRef<HTMLDivElement | null>(null);

  const selectedCategory = categories.find((c) => c.id === value) ?? null;
  const isCreateComplete =
    newCategory.name.trim() !== "" && newCategory.prefix.trim() !== "";
  const isSaveDisabled =
    !isCreateComplete ||
    isPending ||
    isSuccess ||
    Object.values(formErrors).some(Boolean);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (
        dropdownRef.current &&
        !dropdownRef.current.contains(event.target as Node)
      ) {
        setShowDropdown(false);
        setShowCreateForm(false);
      }
    };
    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  function validate(): boolean {
    const result = createCategorySchema.safeParse(newCategory);
    if (!result.success) {
      const next: Partial<Record<keyof CreateCategoryRequest, string>> = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof CreateCategoryRequest;
        if (!next[field]) next[field] = issue.message;
        toast.error(issue.message);
      }
      setFormErrors(next);
      return false;
    }
    setFormErrors({});
    return true;
  }

  function handleSaveNewCategory() {
    if (!validate()) return;
    createCategory(
      {
        name: newCategory.name.trim(),
        prefix: newCategory.prefix.trim().toUpperCase(),
      },
      {
        onSuccess: (data) => {
          onChange(data.data);
          setNewCategory({ name: "", prefix: "" });
          resetMutation();
          toast.success("Create new category success!");
        },
        onError: (err) => {
          toast.error(err.response?.data.message);
          setNewCategory({ name: "", prefix: "" });
        },
      },
    );
  }

  return (
    <div className="grid gap-1">
      <div className="relative" ref={dropdownRef}>
        <button
          type="button"
          className="flex w-full items-center justify-between rounded-md border border-input bg-white px-3 py-2 text-left text-sm text-gray-900 shadow-sm transition hover:border-gray-400"
          onClick={() => setShowDropdown((prev) => !prev)}
        >
          <span>
            {selectedCategory ? selectedCategory.name : "Select category..."}
          </span>
          <ChevronDown className="h-4 w-4 text-gray-500" />
        </button>

        {showDropdown && (
          <div className="absolute left-0 top-full z-50 mt-1 w-full overflow-hidden rounded-md border border-gray-300 bg-white shadow-lg">
            <div className="max-h-52 overflow-y-auto">
              {categories.map((c) => (
                <button
                  key={c.id}
                  type="button"
                  className={`flex w-full items-center px-3 py-2 text-left text-sm text-gray-900 hover:bg-gray-100 ${
                    value === c.id ? "bg-gray-100" : ""
                  }`}
                  onClick={() => {
                    onChange(c.id);
                    setShowDropdown(false);
                    setShowCreateForm(false);
                  }}
                >
                  <span className="truncate">{c.name}</span>
                </button>
              ))}
            </div>

            <div className="border-t border-gray-200 px-3 py-2">
              {!showCreateForm ? (
                <button
                  type="button"
                  className="w-full rounded-md bg-transparent px-2 py-2 text-left text-sm italic text-primary hover:bg-gray-100"
                  onClick={() => {
                    setShowCreateForm(true);
                    setNewCategory({ name: "", prefix: "" });
                  }}
                >
                  Add new category
                </button>
              ) : (
                <div className="flex flex-wrap items-center gap-2">
                  <Input
                    value={newCategory.name}
                    onChange={(e) =>
                      setNewCategory((prev) => ({
                        ...prev,
                        name: e.target.value,
                      }))
                    }
                    placeholder="Category name"
                    className="min-w-0 flex-1"
                  />
                  <Input
                    value={newCategory.prefix}
                    onChange={(e) =>
                      setNewCategory((prev) => ({
                        ...prev,
                        prefix: e.target.value.toUpperCase(),
                      }))
                    }
                    placeholder="Prefix"
                    maxLength={2}
                    className="w-20"
                  />
                  <Button
                    type="button"
                    variant="ghost"
                    size="sm"
                    disabled={isSaveDisabled}
                    className="text-primary"
                    onClick={handleSaveNewCategory}
                  >
                    {isPending ? <Spinner /> : "✓"}
                  </Button>
                  <Button
                    type="button"
                    variant="ghost"
                    size="sm"
                    onClick={() => {
                      setShowCreateForm(false);
                      setNewCategory({ name: "", prefix: "" });
                    }}
                  >
                    ✕
                  </Button>
                </div>
              )}
            </div>
          </div>
        )}
      </div>

      {error && <p className="text-xs text-destructive">{error}</p>}
    </div>
  );
}
