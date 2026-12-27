Copy .env.example to .env and set MSSQL_SA_PASSWORD, then:

docker compose up -d --build

docker compose down

To run the API outside Docker:

"ConnectionStrings": {
  "RestaurantDatabase": "Server=localhost,1437;Database=Restaurant;User Id=sa;Password=<MSSQL_SA_PASSWORD>;Encrypt=False;TrustServerCertificate=True"
}
