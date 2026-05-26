import { ChevronDown } from "lucide-react";

type AppHeaderProps = {
  title: string;
  username: string;
};

export function AppHeader({ title, username }: Readonly<AppHeaderProps>) {
  return (
    <header className="flex h-17 items-center justify-between bg-primary px-9 text-primary-foreground">
      <h1 className="text-lg font-bold">{title}</h1>

      <button className="flex items-center gap-1 text-lg font-bold">
        {username}
        <ChevronDown className="size-4" />
      </button>
    </header>
  );
}
