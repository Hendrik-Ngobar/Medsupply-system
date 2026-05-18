# Medsupply-system Cloud Deployment

## Render + Neon

Use Render for the public web app and Neon for PostgreSQL.

1. Create a free Neon PostgreSQL project.
2. Copy the Neon connection string and convert it to Npgsql format:

   ```text
   Host=<host>;Database=<database>;Username=<user>;Password=<password>;SSL Mode=Require;Trust Server Certificate=true
   ```

3. Push this repository to GitHub.
4. In Render, create a Blueprint or Web Service from the GitHub repository.
5. Use Docker runtime. The repository root contains `Dockerfile` and `render.yaml`.
6. Set this Render environment variable as a secret:

   ```text
   ConnectionStrings__DefaultConnection=<your Neon Npgsql connection string>
   ```

7. Confirm these environment variables:

   ```text
   ASPNETCORE_ENVIRONMENT=Production
   ```

8. Deploy and open the generated `*.onrender.com` URL.
9. Login with:

   ```text
   admin / medsupply
   ```

The app initializer creates the schema, admin user, menus, roles, and permissions on first startup.

## Free Hosting Notes

- Render Free web services can sleep after idle time, so the first request after idle can be slower.
- Uploaded user photos are stored on the container filesystem for this demo. They can be lost after redeploy/restart on free hosting.
- Main application data is stored in PostgreSQL and should remain persistent in Neon.
