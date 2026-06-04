import { Label } from "@/components/ui/label";

type AppLabelProps = React.ComponentProps<typeof Label> & {
  isRequired?: boolean;
};

export function AppLabel({
  children,
  isRequired = false,
  ...props
}: AppLabelProps) {
  return (
    <Label {...props}>
      <span>{children}</span>
      {isRequired && (
        <span aria-hidden="true" className="text-destructive">
          *
        </span>
      )}
    </Label>
  );
}
