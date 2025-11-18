import { Card, CardContent } from "@/modules/core/components/ui/card";
import { Badge } from "@/modules/core/components/ui/badge";

export function DocumentFilters() {
  const accessTypes = ["Public", "Private", "Restricted"];
  const dateRanges = ["Last 7 days", "Last 30 days", "Last 90 days"];
  const tags = ["Finance", "Report", "Product", "Strategy", "Design", "HR"];

  return (
    <Card>
      <CardContent className="p-6">
        <div className="space-y-6">
          <div>
            <h3 className="text-sm font-semibold mb-3">Access Type</h3>
            <div className="flex flex-wrap gap-2">
              {accessTypes.map((type) => (
                <button
                  key={type}
                  className="px-3 py-1 border border-input rounded-full text-sm hover:bg-primary hover:text-primary-foreground hover:border-primary transition-colors cursor-pointer"
                >
                  {type}
                </button>
              ))}
            </div>
          </div>

          <div>
            <h3 className="text-sm font-semibold mb-3">Date Range</h3>
            <div className="flex flex-wrap gap-2">
              {dateRanges.map((range) => (
                <button
                  key={range}
                  className="px-3 py-1 border border-input rounded-full text-sm hover:bg-primary hover:text-primary-foreground hover:border-primary transition-colors cursor-pointer"
                >
                  {range}
                </button>
              ))}
            </div>
          </div>

          <div>
            <h3 className="text-sm font-semibold mb-3">Tags</h3>
            <div className="flex flex-wrap gap-2">
              {tags.map((tag) => (
                <Badge
                  key={tag}
                  variant="secondary"
                  className="cursor-pointer hover:bg-primary hover:text-primary-foreground"
                >
                  {tag}
                </Badge>
              ))}
            </div>
          </div>

          <button className="w-full px-4 py-2 border border-input rounded-lg text-sm font-medium hover:bg-muted transition-colors flex items-center justify-center gap-2">
            <svg
              className="w-4 h-4"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M6 18L18 6M6 6l12 12"
              />
            </svg>
            Clear Filters
          </button>
        </div>
      </CardContent>
    </Card>
  );
}
