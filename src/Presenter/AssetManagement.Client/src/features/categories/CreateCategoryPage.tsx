import { Label } from "@/components/ui/label";
import { AppPage } from "@/shared/components/AppPage";
import { useEffect, useRef, useState } from "react";
import type { CategoryResponse, CreateCategoryRequest } from "./types/category.types";
import { useCreateCategory } from "./hooks/useCreateCategory";
import { createCategorySchema } from "./schemas/category.schemas";
import { toast } from "sonner";
import { Spinner } from "@/components/ui/spinner";
import { useCategories } from "./hooks/useCategories";


export function CreateCategoryPage() {
    const [selectedCategory, setSelectedCategory] = useState<CategoryResponse | null>(null);
    const [showDropdown, setShowDropdown] = useState(false);
    const [showCreateCategoryForm, setShowCreateCategoryForm] = useState(false);
    const [newCategory, setNewCategory] = useState<CreateCategoryRequest>({
        name: "",
        prefix: ""
    });
    const { mutate: createCategory, isPending, isSuccess } = useCreateCategory();
    const { data: result } = useCategories();
    const [errors, setErrors] = useState<
        Partial<Record<keyof CreateCategoryRequest, string>>
    >({});
    const isCreateCategoryComplete = newCategory.name.trim() !== "" && newCategory.prefix.trim() !== "";
    const isSaveDisabled = !isCreateCategoryComplete || isPending || Object.values(errors).some(Boolean);
    const dropdownRef = useRef<HTMLDivElement | null>(null);

    function validate(): boolean {
        const result = createCategorySchema.safeParse(newCategory);
        if (!result.success) {
            const next: Partial<Record<keyof CreateCategoryRequest, string>> = {};
            for (const issue of result.error.issues) {
                const field = issue.path[0] as keyof CreateCategoryRequest;
                if (!next[field]) next[field] = issue.message;
                toast.error(issue.message);
            }
            setErrors(next);
            return false;
        }
        setErrors({});
        return true;
    }
    
    useEffect(() => {
        const handleClickOutside = (event: MouseEvent) => {
            if (dropdownRef.current && !dropdownRef.current.contains(event.target as Node)) {
                setShowDropdown(false);
                setShowCreateCategoryForm(false);
            }
        };

        document.addEventListener("mousedown", handleClickOutside);
        return () => document.removeEventListener("mousedown", handleClickOutside);
    }, []);

    const handleSelectCategory = (category: CategoryResponse) => {
        setSelectedCategory(category);
        setShowDropdown(false);
        setShowCreateCategoryForm(false);
    };

    const handleAddNewCategoryClick = () => {
        setShowCreateCategoryForm(true);
        setNewCategory({ name: "", prefix: "" });
        setShowDropdown(true);
    };

    const handleSaveNewCategory = () => {
        if (!validate()) return;
        const name = newCategory.name.trim();
        const prefix = newCategory.prefix.trim().toUpperCase();

        if (!name || !prefix) {
            return;
        }

        // const category: CategoryResponse = {
        //     id: crypto.randomUUID?.() ?? `${Date.now()}`,
        //     name,
        //     prefix,
        // };
        createCategory(newCategory, {
            onSuccess: () => {
                toast.success("Create new category success!");
                setShowCreateCategoryForm(false);
                setShowDropdown(false);
                setNewCategory({ name: "", prefix: "" });
            },
            onError: (error) => {
                toast.error(error.response?.data.message);
                setNewCategory({ name: "", prefix: "" });
            }
        });
        // setCategories((prev) => [...prev, category]);
        // setSelectedCategory(category);
        
    };

    const handleCancelNewCategory = () => {
        setShowCreateCategoryForm(false);
        setNewCategory({ name: "", prefix: "" });
    };

    return (
        <AppPage title="Manage Asset">
            <div className="p-6">
                <h1 className="text-xl font-semibold text-primary">Manage Asset</h1>
            </div>

            <div className="grid grid-cols-[160px_1fr] items-start gap-4">
                <Label className="pt-2">Type</Label>
                <div className="relative" ref={dropdownRef}>
                    <button
                        type="button"
                        className="w-1/2 rounded-md border border-input bg-white px-3 py-2 text-left text-sm text-gray-900 shadow-sm transition hover:border-gray-400"
                        onClick={() => setShowDropdown((prev) => !prev)}
                    >
                        {selectedCategory ? selectedCategory.name : "Select category..."}
                    </button>

                    {showDropdown && (
                        <div className="absolute left-0 top-full z-50 mt-1 w-1/2 overflow-hidden rounded-md border border-gray-300 bg-white shadow-lg">
                            <div className="max-h-52 overflow-y-auto">
                                {result?.data.map((category) => (
                                    <button
                                        key={category.id}
                                        type="button"
                                        className={`flex w-full items-center justify-between gap-3 px-3 py-2 text-sm text-left text-gray-900 hover:bg-gray-100 ${
                                            selectedCategory?.id === category.id ? "bg-gray-100" : ""
                                        }`}
                                        onClick={() => handleSelectCategory(category)}
                                    >
                                        <span className="truncate">{category.name}</span>
                                        {selectedCategory?.id === category.id && <span className="text-blue-600">✓</span>}
                                    </button>
                                ))}
                            </div>

                            <div className="border-t border-gray-200 px-3 py-2">
                                {!showCreateCategoryForm ? (
                                    <button
                                        type="button"
                                        className="w-full rounded-md bg-transparent px-2 py-2 text-left text-sm font-medium text-primary hover:bg-gray-100"
                                        onClick={handleAddNewCategoryClick}
                                    >
                                        + Add New Category
                                    </button>
                                ) : (
                                    <div className="flex flex-wrap items-center gap-2">
                                        <input
                                            type="text"
                                            value={newCategory.name}
                                            onChange={(e) => setNewCategory((prev) => ({ ...prev, name: e.target.value }))}
                                            placeholder="Category name"
                                            className="min-w-0 flex-1 rounded-md border border-gray-300 px-2 py-2 text-sm outline-none focus:border-primary focus:ring-2 focus:ring-primary/20"
                                        />
                                        <input
                                            type="text"
                                            value={newCategory.prefix}
                                            onChange={(e) => setNewCategory((prev) => ({ ...prev, prefix: e.target.value.toUpperCase() }))}
                                            placeholder="Prefix"
                                            maxLength={2}
                                            className="w-20 rounded-md border border-gray-300 px-2 py-2 text-sm outline-none focus:border-primary focus:ring-2 focus:ring-primary/20"
                                        />
                                        <button
                                            type="button"
                                            disabled={isSaveDisabled || isSuccess}
                                            className="rounded-md bg-white px-3 py-2 text-sm font-semibold text-red-600 hover:bg-gray-200"
                                            onClick={handleSaveNewCategory}
                                        >
                                            {isPending ? <Spinner /> : <p>✓</p> }
                                        </button>
                                        <button
                                            type="button"
                                            className="rounded-md bg-white px-3 py-2 text-sm font-semibold text-gray-900 hover:bg-gray-200"
                                            onClick={handleCancelNewCategory}
                                        >
                                            ✕
                                        </button>
                                    </div>
                                )}
                            </div>
                        </div>
                    )}
                </div>
            </div>
        </AppPage>
    );
}