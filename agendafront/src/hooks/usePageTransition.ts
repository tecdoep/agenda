import { useEffect, useState } from "react";
import { useLocation } from "react-router-dom";

export function usePageTransition() {
  const location = useLocation();
  const [isTransitioning, setIsTransitioning] = useState(false);

  useEffect(() => {
    setIsTransitioning(true);
    const timer = setTimeout(() => {
      setIsTransitioning(false);
    }, 100);

    return () => clearTimeout(timer);
  }, [location.pathname]);

  return {
    isTransitioning,
    pathname: location.pathname,
  };
}
