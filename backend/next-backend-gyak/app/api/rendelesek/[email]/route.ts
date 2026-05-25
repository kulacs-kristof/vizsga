import prisma from "@/lib/prisma";
import { NextRequest, NextResponse } from "next/server";

export async function GET(
  request: NextRequest,
  { params }: { params: Promise<{ email: string }> },
) {
  const { email } = await params;
  const rendelesek = await prisma.rendeles.findMany({
    where: {
      email: email,
    },
    select: {
      db: true,
      koncert: {
        select: {
          datum: true,
          egyuttes: {
            select: {
              nev: true,
              alapitva: true,
            },
          },
        },
      },
    },
  });
  return NextResponse.json(rendelesek);
}
