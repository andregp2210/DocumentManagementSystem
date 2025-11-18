import { Eye, Lock, Users } from "lucide-react";
import type { DocumentAccessType } from "../../types/document.types";

interface AccessTypeSelectorProps {
  value: DocumentAccessType;
  onChange: (value: DocumentAccessType) => void;
  disabled: boolean;
}

const ACCESS_TYPES = [
  {
    value: "Public" as const,
    label: "Public",
    icon: Eye,
    description: "Anyone can view",
  },
  {
    value: "Private" as const,
    label: "Private",
    icon: Lock,
    description: "Only you can access",
  },
  {
    value: "Restricted" as const,
    label: "Restricted",
    icon: Users,
    description: "Shared with specific users",
  },
];

export function AccessTypeSelector({
  value,
  onChange,
  disabled,
}: AccessTypeSelectorProps) {
  return (
    <div className="space-y-2">
      {ACCESS_TYPES.map(
        ({ value: accessValue, label, icon: Icon, description }) => (
          <label
            key={accessValue}
            className={`flex items-start p-3 border rounded-lg cursor-pointer transition-colors ${
              value === accessValue
                ? "border-primary bg-primary/5"
                : "border-input hover:bg-muted"
            }`}
          >
            <input
              type="radio"
              value={accessValue}
              checked={value === accessValue}
              onChange={(e) => onChange(e.target.value as DocumentAccessType)}
              className="mt-1 mr-3"
              disabled={disabled}
            />
            <div className="flex-1">
              <div className="flex items-center gap-2">
                <Icon className="w-4 h-4 text-muted-foreground" />
                <span className="font-medium text-sm">{label}</span>
              </div>
              <p className="text-xs text-muted-foreground mt-1">
                {description}
              </p>
            </div>
          </label>
        )
      )}
    </div>
  );
}
