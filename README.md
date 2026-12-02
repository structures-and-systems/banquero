# Banquero

Banquero is an experimental simulation container. The first prototype is a
small borrower sandbox: a population of households changes over simulated
months, while the user adjusts interest rates and economic stress.

This is a toy exploration, not a financial model or lending recommendation.
The [exploration](exploration.md) describes the prototype goal; the
[domain notes](docs/index.md) record the current concepts and open questions.

## Run locally

Requires the .NET 10 SDK and Node.js.

1. In one terminal, start the simulation API:

   ```powershell
   dotnet run --project .\Banquero\Banquero.csproj --urls http://localhost:5000
   ```

2. In another terminal, start the React client:

   ```powershell
   cd .\client
   npm install
   npm run dev
   ```

3. Open the local URL printed by Vite.

To serve the built client from the .NET app instead, run `npm run build` in
`client`, then start the .NET app and open `http://localhost:5000`.

## Prototype rules

The starting population is deterministic and contains 1,000 households in
three rough archetypes. The interest slider is treated as an annual rate;
monthly interest is calculated as annual rate divided by twelve. A household
pays that interest plus 2% of its outstanding debt each month. If savings and
income after expenses cannot cover the payment, the household defaults and
remains visible. Economic stress increases expenses and income volatility.

These are deliberately simple assumptions to make the sandbox explorable.
They are not validated financial rules.
