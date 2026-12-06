import { useEffect, useState, type ComponentType } from "react";

export interface ProfileLocationMapProps {
  latitude: number | null;
  longitude: number | null;
  onChange: (latitude: number, longitude: number) => void;
  readOnly?: boolean;
}

export function ProfileLocationMap(props: ProfileLocationMapProps) {
  const [Map, setMap] = useState<ComponentType<ProfileLocationMapProps> | null>(null);

  useEffect(() => {
    let active = true;

    void import("./ProfileLeafletMap").then(({ ProfileLeafletMap }) => {
      if (active) setMap(() => ProfileLeafletMap);
    });

    return () => {
      active = false;
    };
  }, []);

  if (!Map) {
    return (
      <div className="flex h-72 items-center justify-center bg-gray-50 text-sm text-gray-500 dark:bg-gray-950 dark:text-gray-400">
        Loading map...
      </div>
    );
  }

  return <Map {...props} />;
}
