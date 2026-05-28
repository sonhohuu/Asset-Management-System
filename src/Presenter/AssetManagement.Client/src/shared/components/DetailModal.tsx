import React from "react";

export type DetailField<T> = {
  label: string;
  key: keyof T;
  render?: (value: T[keyof T], data: T) => React.ReactNode;
};

type DetailModalProps<T> = {
  title: string;
  open: boolean;
  data: T | null;
  fields: DetailField<T>[];
  onClose: () => void;
};

function DetailModal<T>({ title, open, data, fields, onClose }: DetailModalProps<T>) {
  if (!open || !data) return null;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/20">
      <div className="w-[520px] overflow-hidden rounded-2xl border-[2px] border-black bg-[#f8f8f8] shadow-xl">
        <div className="flex items-center justify-between border-b-[2px] border-black bg-[#ececec] px-14 py-5">
          <h2 className="text-[20px] font-bold text-[#cf2338]">{title}</h2>

          <button
            type="button"
            onClick={onClose}
            className="text-[28px] font-bold leading-none text-[#ff1744]">
            ⊠
          </button>
        </div>

        <div className="px-14 py-7">
          <div className="grid grid-cols-[140px_1fr] gap-y-4 text-[18px] text-gray-600">
            {fields.map((field) => (
              <React.Fragment key={String(field.key)}>
                <span>{field.label}</span>

                <span>
                  {field.render
                    ? field.render(data[field.key], data)
                    : String(data[field.key] ?? "")}
                </span>
              </React.Fragment>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}

export { DetailModal };
