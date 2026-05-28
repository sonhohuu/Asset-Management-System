import { useState } from "react";
import { toast } from "sonner";
import {
  Check,
  Edit,
  MoreHorizontal,
  Plus,
  Search,
  Trash2,
} from "lucide-react";

import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { ButtonGroup } from "@/components/ui/button-group";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Checkbox } from "@/components/ui/checkbox";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Separator } from "@/components/ui/separator";
import { Skeleton } from "@/components/ui/skeleton";
import { Spinner } from "@/components/ui/spinner";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Textarea } from "@/components/ui/textarea";

import { MultiSelectFilter } from "@/shared/components/MultiSelectFilter";
import { DateFilter } from "@/shared/components/DateFilter";

const stateOptions = [
  "Assigned",
  "Available",
  "Not available",
  "Waiting for recycling",
  "Recycled",
];
const categoryOptions = [
  "Bluetooth Mouse",
  "Headset",
  "Ipad",
  "Iphone",
  "Laptop",
  "Mobile",
  "Monitor",
  "Personal computer",
  "Tablet",
];

const assets = [
  {
    code: "LA100001",
    name: "Laptop HP Probook 450 G1",
    category: "Laptop",
    state: "Available",
  },
  {
    code: "MO100002",
    name: "Monitor Dell UltraSharp",
    category: "Monitor",
    state: "Assigned",
  },
  {
    code: "PH100003",
    name: "iPhone 13",
    category: "Phone",
    state: "Not available",
  },
];

export function ComponentsDemoPage() {
  const [selectedStates, setSelectedStates] = useState<string[]>(stateOptions);
  const [selectedCategories, setSelectedCategories] =
    useState<string[]>(categoryOptions);
  const [assignedDate, setAssignedDate] = useState<Date | undefined>();

  return (
    <>
      <title>Components Demo</title>
      <div className="grid p-8 space-y-8">
        <div>
          <h1 className="text-2xl font-bold text-primary">Components Demo</h1>
          <p className="mt-1 text-muted-foreground">
            Shared UI examples for the team. Copy patterns from here, not from
            random chaos. Please.
          </p>
        </div>

        <Separator className="w-full" />

        <Card>
          <CardHeader>
            <CardTitle>Buttons</CardTitle>
            <CardDescription>
              Use primary for main actions, outline/ghost for secondary actions.
            </CardDescription>
          </CardHeader>
          <CardContent className="flex flex-wrap gap-3">
            <Button>Create</Button>
            <Button variant="secondary">Secondary</Button>
            <Button variant="outline">Cancel</Button>
            <Button variant="ghost">Ghost</Button>
            <Button variant="destructive">Delete</Button>
            <Button disabled>Disabled</Button>
            <Button>
              <Plus className="size-4" />
              Create new asset
            </Button>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Filters</CardTitle>
            <CardDescription>
              Use these shared filters for list pages.
            </CardDescription>
          </CardHeader>
          <CardContent className="flex flex-wrap items-center gap-4">
            <MultiSelectFilter
              label="State"
              options={stateOptions}
              selectedValues={selectedStates}
              onChange={setSelectedStates}
            />

            <MultiSelectFilter
              label="Category"
              options={categoryOptions}
              selectedValues={selectedCategories}
              onChange={setSelectedCategories}
            />

            <div className="grid grid-cols-[160px_1fr] items-start gap-4">
              <Label className="pt-2">
                Assigned Date <span className="text-destructive">*</span>
              </Label>
              <DateFilter
                placeholder="dd/MM/yyyy"
                value={assignedDate}
                onChange={(date) => setAssignedDate(date)}
                className="w-full"
              />
            </div>

            <ButtonGroup>
              <Input placeholder="Search..." />
              <Button variant="outline" aria-label="Search">
                <Search />
              </Button>
            </ButtonGroup>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Form controls</CardTitle>
            <CardDescription>
              Basic input styles for create/edit pages.
            </CardDescription>
          </CardHeader>
          <CardContent className="grid max-w-2xl gap-5">
            <div className="grid gap-2">
              <Label htmlFor="asset-name">Asset name</Label>
              <Input id="asset-name" placeholder="Laptop HP Probook 450 G1" />
            </div>

            <div className="grid gap-2">
              <Label>Category</Label>
              <Select>
                <SelectTrigger>
                  <SelectValue placeholder="Select category" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="laptop">Laptop</SelectItem>
                  <SelectItem value="monitor">Monitor</SelectItem>
                  <SelectItem value="phone">Phone</SelectItem>
                </SelectContent>
              </Select>
            </div>

            <div className="grid gap-2">
              <Label htmlFor="note">Note</Label>
              <Textarea id="note" placeholder="Enter note..." />
            </div>

            <div className="flex items-center gap-2">
              <Checkbox id="available" />
              <Label htmlFor="available">Available</Label>
            </div>

            <RadioGroup defaultValue="male" className="flex gap-6">
              <div className="flex items-center gap-2">
                <RadioGroupItem id="male" value="male" />
                <Label htmlFor="male">Male</Label>
              </div>
              <div className="flex items-center gap-2">
                <RadioGroupItem id="female" value="female" />
                <Label htmlFor="female">Female</Label>
              </div>
            </RadioGroup>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Badges</CardTitle>
          </CardHeader>
          <CardContent className="flex flex-wrap gap-3">
            <Badge>Assigned</Badge>
            <Badge variant="secondary">Available</Badge>
            <Badge variant="outline">Waiting for acceptance</Badge>
            <Badge variant="destructive">Not available</Badge>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Table</CardTitle>
            <CardDescription>Base pattern for list pages.</CardDescription>
          </CardHeader>
          <CardContent>
            <div className="rounded-md border border-border">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Asset Code</TableHead>
                    <TableHead>Asset Name</TableHead>
                    <TableHead>Category</TableHead>
                    <TableHead>State</TableHead>
                    <TableHead className="w-20 text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {assets.map((asset) => (
                    <TableRow key={asset.code}>
                      <TableCell>{asset.code}</TableCell>
                      <TableCell>{asset.name}</TableCell>
                      <TableCell>{asset.category}</TableCell>
                      <TableCell>
                        <Badge
                          variant={
                            asset.state === "Available"
                              ? "secondary"
                              : "outline"
                          }
                        >
                          {asset.state}
                        </Badge>
                      </TableCell>
                      <TableCell>
                        <div className="flex justify-end gap-2">
                          <Button variant="ghost" size="icon">
                            <Edit className="size-4" />
                          </Button>
                          <Button variant="ghost" size="icon">
                            <Trash2 className="size-4 text-destructive" />
                          </Button>
                        </div>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Dialog, Alert Dialog, Dropdown, Toast</CardTitle>
          </CardHeader>
          <CardContent className="flex flex-wrap gap-3">
            <Dialog>
              <DialogTrigger render={<Button />}>Open dialog</DialogTrigger>
              <DialogContent>
                <DialogHeader>
                  <DialogTitle>Create new asset</DialogTitle>
                  <DialogDescription>
                    Example dialog for create/edit forms.
                  </DialogDescription>
                </DialogHeader>
                <div className="grid gap-3">
                  <Label htmlFor="dialog-name">Name</Label>
                  <Input id="dialog-name" placeholder="Asset name" />
                </div>
                <DialogFooter>
                  <Button onClick={() => toast.success("Saved successfully")}>
                    Save
                  </Button>
                </DialogFooter>
              </DialogContent>
            </Dialog>

            <AlertDialog>
              <AlertDialogTrigger render={<Button variant="destructive" />}>
                Delete
              </AlertDialogTrigger>
              <AlertDialogContent>
                <AlertDialogHeader>
                  <AlertDialogTitle>Are you sure?</AlertDialogTitle>
                  <AlertDialogDescription>
                    This action cannot be undone. A classic line, because
                    software loves drama.
                  </AlertDialogDescription>
                </AlertDialogHeader>
                <AlertDialogFooter>
                  <AlertDialogCancel>Cancel</AlertDialogCancel>
                  <AlertDialogAction onClick={() => toast.error("Deleted")}>
                    Delete
                  </AlertDialogAction>
                </AlertDialogFooter>
              </AlertDialogContent>
            </AlertDialog>

            <DropdownMenu>
              <DropdownMenuTrigger render={<Button variant="outline" />}>
                Actions
                <MoreHorizontal className="size-4" />
              </DropdownMenuTrigger>
              <DropdownMenuContent>
                <DropdownMenuItem>
                  <Edit className="size-4" />
                  Edit
                </DropdownMenuItem>
                <DropdownMenuItem>
                  <Check className="size-4" />
                  Approve
                </DropdownMenuItem>
                <DropdownMenuItem variant="destructive">
                  <Trash2 className="size-4" />
                  Delete
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>

            <Button
              variant="outline"
              onClick={() => toast.success("This is a success toast")}
            >
              Show toast
            </Button>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Loading</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <Button disabled>
              <Spinner />
              Loading
            </Button>

            <div className="space-y-2">
              <Skeleton className="h-5 w-56" />
              <Skeleton className="h-5 w-80" />
              <Skeleton className="h-28 w-full" />
            </div>
          </CardContent>
        </Card>
      </div>
    </>
  );
}
