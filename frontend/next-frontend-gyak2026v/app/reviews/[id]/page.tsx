"use client";

import axios from "axios";
import { useParams, useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import { RateItems } from "@/app/rating/[id]/page";

export default function ReviewPage() {
  const [reviews, setReviews] = useState<RateItems[]>([]);
  const params = useParams<{ id: string }>();
  const router = useRouter();

  useEffect(() => {
    async function fetchReviews() {
      if (params.id) {
        const res = await axios.get(`http://localhost:3000/api/rate/${params.id}`);
        setReviews(res.data);
      }
    }
    fetchReviews();
  }, [params.id]);
  return (
    <div className="flex flex-col items-center gap-4">
      <h1 className="text-2xl font-bold">Kilátó értékelései</h1>
      {reviews.length === 0 && <p>A kilátó még nincs értékelve!</p>}
      <ul className="list-disc">
        {reviews.map((r) => (
          <li key={r.email}>
            {r.email} - {r.rating}pont - {r.comment}
          </li>
        ))}
      </ul>
      <input
        className="btn btn-primary"
        type="button"
        value="Vissza a főoldalra"
        onClick={() => router.push("/")}
      />
    </div>
  );
}
