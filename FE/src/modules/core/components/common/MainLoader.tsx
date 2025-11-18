import React from "react";
import { LoadingSpinner } from "./LoadingSpinner";

type LoaderProps = {
  text?: string;
  fullscreen?: boolean;
};

export const MainLoader: React.FC<LoaderProps> = ({
  text = "Loading...",
  fullscreen = false,
}) => {
  const containerClasses = fullscreen
    ? "fixed inset-0 z-50 flex items-center justify-center bg-background/70 backdrop-blur-sm"
    : "flex w-full items-center justify-center py-6";

  return (
    <div className={containerClasses}>
      <div className="flex flex-col items-center gap-3">
        <LoadingSpinner size="lg" />
        {text && (
          <p className="text-sm font-medium text-muted-foreground">{text}</p>
        )}
      </div>
    </div>
  );
};
