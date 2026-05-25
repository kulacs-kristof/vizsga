"use client";

import axios from "axios";
import Image from "next/image";
import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";

export type ViewpointItems = {
  id: number;
  viewpointName: string;
  mountain: string;
  locationId: number;
  height: number;
  description: string;
  built: string;
  imageUrl: string;
};

export default function HomePage() {
  // Using Zustand global store for state management example
  const [viewpoints, setViewpoints] = useState<ViewpointItems[]>([]);
  const router = useRouter();

  useEffect(() => {
    async function getViewpoints() {
      const res = await axios.get("http://localhost:3000/api/viewpoints2");
      setViewpoints(res.data);
    }
    getViewpoints();
  }, []);

  return (
    <div className="m-5 grid grid-cols-3 gap-4">
      {viewpoints.map((e) => (
        <div className="flex flex-col items-center bg-gray-200 p-5 space-y-3" key={e.id}>
          <Image
            alt={e.viewpointName}
            className="h-50 w-40 rounded-lg"
            height={0}
            src={e.imageUrl}
            width={0}
          />
          <h3 className="mt-2 text-lg font-bold">{e.viewpointName}</h3>
          <input
            className="btn btn-primary"
            type="button"
            value="Kilátó értékelése"
            onClick={() => router.push(`rating/${e.id}`)}
          />
          <input
            className="btn btn-warning"
            type="button"
            value="Korábbi értékelések olvasása"
            onClick={() => router.push(`reviews/${e.id}`)}
          />
        </div>
      ))}
    </div>
  );
}
