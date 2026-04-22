# Hollow Crescent Prism — Volume Calculator

A modern ASP.NET Core (.NET 10) web application that calculates the volume of a
**hollow crescent prism** — an irregular solid formed by extruding a crescent
(lune) cross-section along a straight axis and removing a uniform wall
thickness from the inside.

The frontend renders the solid in real-time **3D** using Three.js so you can
visually confirm the shape that the math is describing.

---

## What is a hollow crescent prism?

The cross-section is a *crescent* (a.k.a. lune): the area inside one large
circle but **outside** a smaller "cutter" circle whose center is offset by a
distance *d*. Extruding this crescent along an axis produces a crescent prism;
removing a uniform wall thickness *t* from the inside produces the **hollow**
version — picture a moon-shaped channel or a curved roof tile.

Inputs:

| Symbol | Meaning |
|--------|---------|
| `R`    | Outer circle radius |
| `r`    | Cutter circle radius |
| `d`    | Distance between the two circle centers |
| `t`    | Wall thickness |
| `L`    | Length of the prism (extrusion depth) |

Volume:

```
A_outer  = π·R²  −  Lens(R, r, d)
A_inner  = π·R'² −  Lens(R', r', d)        with  R' = R − t,  r' = r + t
V        = (A_outer − A_inner) · L
```

`Lens(R, r, d)` is the standard area of intersection of two circles.

---

## Project layout

```
HollowCrescentPrism/
├── HollowCrescentPrism.csproj
├── Program.cs
├── VolumeCalculator.cs
├── Dockerfile
├── README.md
├── TERM_PAPER.md
└── wwwroot/
    └── index.html
```

---

## Run locally (requires .NET 10 SDK)

```bash
dotnet run
```

Then open <http://localhost:8080>.

## Run with Docker

```bash
docker build -t hollow-crescent .
docker run -p 8080:8080 hollow-crescent
```

## Deploy to Render

1. Push this folder to a new GitHub repo.
2. On Render, create a **Web Service** → "Build & deploy from a Git repo".
3. Choose **Docker** as the runtime — Render will pick up the `Dockerfile`
   automatically.
4. Render injects the `PORT` environment variable; the app already listens on
   it.

---

## API

`POST /api/calculate`

```json
{
  "outerRadius":     10,
  "cutterRadius":    8,
  "centerDistance":  4,
  "wallThickness":   0.5,
  "length":          20
}
```

Response:

```json
{
  "outerCrescentArea": 81.2345,
  "innerCrescentArea": 65.1122,
  "crossSectionArea":  16.1223,
  "volume":            322.4460,
  "surfaceAreaApprox": 512.0,
  "valid":             true,
  "message":           "Calculation successful."
}
```
