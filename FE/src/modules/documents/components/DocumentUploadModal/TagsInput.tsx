import { useState } from "react";
import { Input } from "@/modules/core/components/ui/input";
import { Button } from "@/modules/core/components/ui/button";
import { Badge } from "@/modules/core/components/ui/badge";
import { X } from "lucide-react";

interface TagsInputProps {
  tags: string[];
  onTagsChange: (tags: string[]) => void;
  maxTags?: number;
  disabled: boolean;
}

export function TagsInput({
  tags,
  onTagsChange,
  maxTags = 10,
  disabled,
}: TagsInputProps) {
  const [input, setInput] = useState("");

  const addTag = () => {
    const trimmed = input.trim().toLowerCase();

    if (!trimmed) return;

    if (tags.includes(trimmed)) {
      setInput("");
      return;
    }

    if (tags.length >= maxTags) {
      alert(`Maximum ${maxTags} tags allowed`);
      return;
    }

    if (!/^[a-zA-Z0-9_]+$/.test(trimmed)) {
      alert("Tags can only contain letters, numbers, and underscores");
      return;
    }

    if (trimmed.length > 15) {
      alert("Tags cannot exceed 15 characters");
      return;
    }

    onTagsChange([...tags, trimmed]);
    setInput("");
  };

  const removeTag = (tag: string) => {
    onTagsChange(tags.filter((t) => t !== tag));
  };

  return (
    <div className="space-y-2">
      <div className="flex gap-2">
        <Input
          type="text"
          placeholder="Add tags..."
          value={input}
          disabled={disabled}
          onChange={(e) => setInput(e.target.value)}
          onKeyDown={(e) => {
            if (e.key === "Enter") {
              e.preventDefault();
              addTag();
            }
          }}
          className="flex-1"
        />
        <Button
          type="button"
          onClick={addTag}
          variant="outline"
          disabled={disabled}
        >
          Add
        </Button>
      </div>

      {tags.length > 0 && (
        <div className="flex flex-wrap gap-2">
          {tags.map((tag) => (
            <Badge key={tag} variant="secondary" className="gap-1">
              {tag}
              <button
                type="button"
                onClick={() => removeTag(tag)}
                className="hover:text-foreground"
                disabled={disabled}
              >
                <X className="h-3 w-3" />
              </button>
            </Badge>
          ))}
        </div>
      )}

      <p className="text-xs text-muted-foreground">
        {tags.length}/{maxTags} tags
      </p>
    </div>
  );
}
