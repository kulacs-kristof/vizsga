import prisma from "@/lib/prisma";
import { NextResponse } from "next/server";

export async function GET() {
  const res = await prisma.koncert.findMany({
    omit: {
      id: true,
      egyuttesId: true,
      varos: true
    },
    include: {
      egyuttes: {
        select: {
          nev: true,
        },
      },
    },
  });
  return NextResponse.json(res);
}
