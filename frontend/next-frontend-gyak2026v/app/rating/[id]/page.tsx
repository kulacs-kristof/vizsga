"use client";

import axios, { isAxiosError } from "axios";
import { useParams, useRouter } from "next/navigation";
import { useState } from "react";
import toast from "react-hot-toast";

export type RateItems = {
  viewpointId: number;
  rating: number;
  email: string;
  comment: string;
};

export default function RatingPage() {
  const params = useParams<{ id: string }>();
  const [rating, setRating] = useState<RateItems>({
    viewpointId: Number(params.id),
    rating: 1,
    email: "nits@jedlik.eu",
    comment: "",
  });
  const router = useRouter();

  async function sendRating() {
    try {
      await axios.post("http://localhost:3000/api/rate", rating);
      toast.success("Köszönjük az értékelsést!");
      setTimeout(() => {
        router.push("/");
      }, 5000);
    } catch (error) {
      if (isAxiosError(error)) {
        toast.error(`Hiba: ${error.response?.data.message || error.message || "Axios hiba!"}`);
      } else {
        toast.error((error as Error).message || "Ismeretlen hiba!");
      }
    }
  }

  return (
    <div className="flex min-h-screen items-center justify-center">
      <div className="flex flex-col space-y-4 rounded-2xl bg-white p-10 shadow-2xl">
        <h1 className="text-3xl font-bold">Kilátók értékelése</h1>
        <div>
          <label htmlFor="email">Az Ön e-mail címe:</label>
          <input
            className="input input-primary"
            id="email"
            type="email"
            value={rating.email}
            onChange={(e) => setRating({ ...rating, email: e.target.value })}
          />
        </div>
        <div>
          <label htmlFor="rate">Értékelés: {rating.rating} pont</label>
          <input
            className="range range-primary"
            id="rate"
            max="10"
            min="1"
            type="range"
            value={rating.rating}
            onChange={(e) => setRating({ ...rating, rating: Number(e.target.value) })}
          />
        </div>
        <div>
          <label htmlFor="comment">Megjegyzés:</label>
          <textarea
            className="textarea textarea-primary"
            id="comment"
            name="comment"
            rows={3}
            value={rating.comment}
            onChange={(e) => setRating({ ...rating, comment: e.target.value })}
          />
        </div>

        <div className="mx-auto flex gap-2">
          <button className="btn btn-primary" onClick={() => sendRating()}>
            Küldés
          </button>
          <button className="btn btn-secondary" onClick={() => router.push("/")}>Mégse</button>
        </div>
      </div>
    </div>
  );
}
