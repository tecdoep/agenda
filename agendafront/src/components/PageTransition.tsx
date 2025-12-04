import { usePageTransition } from "@/hooks/usePageTransition";

interface PageTransitionProps {
  children: React.ReactNode;
}

export function PageTransition({ children }: PageTransitionProps) {
  const { isTransitioning } = usePageTransition();

  return (
    <div
      className={`w-full h-full transition-all duration-300 ease-out ${
        isTransitioning
          ? "opacity-0 transform translate-y-2 scale-[0.98]"
          : "opacity-100 transform translate-y-0 scale-100"
      }`}
    >
      <div className="animate-in fade-in-0 slide-in-from-bottom-3 duration-400 fill-mode-both">
        {children}
      </div>
    </div>
  );
}
