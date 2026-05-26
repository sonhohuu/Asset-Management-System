type AppHeaderProps = {
  title: string;
  username: string;
};

export function AppHeader({}: Readonly<AppHeaderProps>) {
  return (
    <header className="flex h-17 items-center justify-between bg-primary px-9 text-primary-foreground"></header>
  );
}
