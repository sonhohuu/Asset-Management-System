import { useState } from "react";
import { Label } from "@/components/ui/label";
import { AppPage } from "@/shared/components/AppPage";
import { CategorySelect } from "./components/CategorySelect";

export function CreateCategoryPage() {
    const [categoryId, setCategoryId] = useState("");

    return (
        <AppPage title="Manage Asset">
            <div className="p-6">
                <h1 className="text-xl font-semibold text-primary">Manage Asset</h1>
            </div>

            <div className="grid grid-cols-[160px_1fr] items-start gap-4">
                <Label className="pt-2">Type</Label>
                <CategorySelect value={categoryId} onChange={setCategoryId} />
            </div>
        </AppPage>
    );
}
