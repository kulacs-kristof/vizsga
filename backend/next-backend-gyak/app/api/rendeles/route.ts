import prisma from "@/lib/prisma";
import { NextResponse } from "next/server";

export type RendelesItem = {
  id: number;
  email: string;
  koncertId: number;
  db: number;
};

export async function POST(request: Request) {
  try {
    const body: RendelesItem = await request.json();
    // Koncert a megadott id.vel létezik?
    const koncert = await prisma.koncert.findUnique({
      where: {
        id: body.koncertId,
      },
    });
    if (!koncert) {
      return NextResponse.json(
        { message: `A koncert ${body.koncertId} id-vel nem létezik!` },
        { status: 400 },
      );
    }

    // Van még elegendő jegy?
    const korabbiRendelesek = await prisma.rendeles.findMany({
      where: {
        koncertId: body.koncertId,
      },
    });
    let eladva: number = 0;
    for (const e of korabbiRendelesek) {
      eladva += e.db;
    }

    const maradekJegyek = koncert.kapacitas - eladva;

    if (maradekJegyek < body.db) {
      return NextResponse.json(
        {
          message: `Nincs ennyi jegy a koncertre, már csak  ${maradekJegyek} db jegy vásárolható!`,
        },
        { status: 401 },
      );
    }

    await prisma.rendeles.create({ data: body });
    return NextResponse.json({ message: "Köszönjük a vásárlást!" });
  } catch (error) {
    if (error instanceof Error) {
      return NextResponse.json({ message: error.message }, { status: 200 });
    }
  }
}
