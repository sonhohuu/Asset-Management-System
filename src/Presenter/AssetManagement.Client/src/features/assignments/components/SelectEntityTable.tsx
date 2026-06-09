import { RadioGroup } from "@/components/ui/radio-group";
import {
  DataTable,
  type ColumnDefinition,
  type SortState,
} from "@/shared/components/DataTable";

type SelectEntityTableProps<TData> = {
  data: TData[];
  columns: ColumnDefinition<TData>[];
  rowKey: (row: TData) => string;
  sort?: SortState;
  onSort: (sort: SortState | undefined) => void;
  selectedItemId: string | null;
  onSelectItem: (item: TData | null) => void;
  emptyMessage: string;
  className?: string;
  containerClassName?: string;
  stickyHeader?: boolean;
};

export function SelectEntityTable<TData>({
  data,
  columns,
  rowKey,
  sort,
  onSort,
  selectedItemId,
  onSelectItem,
  emptyMessage,
  className,
  containerClassName,
  stickyHeader = true,
}: Readonly<SelectEntityTableProps<TData>>) {
  return (
    <RadioGroup
      value={selectedItemId ?? ""}
      onValueChange={(value) =>
        onSelectItem(data.find((item) => rowKey(item) === value) ?? null)
      }
    >
      <DataTable
        data={data}
        columns={columns}
        rowKey={rowKey}
        sort={sort}
        onSort={onSort}
        onRowClick={onSelectItem}
        containerClassName={containerClassName}
        stickyHeader={stickyHeader}
        emptyMessage={emptyMessage}
        className={className}
      />
    </RadioGroup>
  );
}
