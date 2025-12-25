# Azure Deployment Guide for ELDNET Project

## Prerequisites
- ? Azure SQL Database configured (eldnet-sql.database.windows.net)
- ? Database tables created using Database_Setup.sql
- ? Visual Studio 2022 with Azure development workload
- ? Azure subscription

---

## Option 1: Deploy Using Visual Studio (Easiest)

### Step 1: Prepare for Deployment

1. Right-click on `MyMvcApp` project ? **Publish**
2. Choose **Azure** ? Click **Next**
3. Select **Azure App Service (Windows)** or **(Linux)** ? Click **Next**
4. Sign in with your Azure account

### Step 2: Create or Select App Service

**To Create New:**
- Click **Create New**
- Fill in details:
  - **Name**: eldnet-app (or your choice)
  - **Subscription**: Select your subscription
  - **Resource Group**: Create new or select existing
  - **Hosting Plan**: Create new or select existing
- Click **Create**

**To Use Existing:**
- Select your existing App Service
- Click **Finish**

### Step 3: Configure Connection String

After publishing profile is created:
1. In the Publish window, click **Edit**
2. Go to **Settings** ? **Databases**
3. Check "Use this connection string at runtime"
4. The connection string from appsettings.json will be used
5. Click **Save**

### Step 4: Publish

1. Click **Publish** button
2. Wait for build and deployment
3. Your app will open in browser automatically

---

## Option 2: Deploy Using Azure CLI

### Prerequisites
```bash
# Install Azure CLI
# Download from: https://aka.ms/installazurecli
```

### Commands

```bash
# Login to Azure
az login

# Create Resource Group (if not exists)
az group create --name eldnet-rg --location eastus

# Create App Service Plan
az appservice plan create --name eldnet-plan --resource-group eldnet-rg --sku B1 --is-linux

# Create Web App
az webapp create --name eldnet-app --resource-group eldnet-rg --plan eldnet-plan --runtime "DOTNET|8.0"

# Configure connection string
az webapp config connection-string set --name eldnet-app --resource-group eldnet-rg --connection-string-type SQLAzure --settings DefaultConnection="Server=tcp:eldnet-sql.database.windows.net,1433;Initial Catalog=eldnet;Persist Security Info=False;User ID=eldnet;Password=yanni@1011;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

# Build and publish from project directory
cd "C:\Users\moses\source\repos\New folder"
dotnet publish -c Release -o ./publish

# Deploy using zip
cd publish
az webapp deployment source config-zip --name eldnet-app --resource-group eldnet-rg --src ./publish.zip
```

---

## Option 3: Deploy Using GitHub Actions (CI/CD)

Since your repository is already connected to GitHub: https://github.com/Hawwyyy/ELDNET-PROJECT

### Step 1: Get Publish Profile

1. Go to Azure Portal ? Your App Service
2. Click **Download publish profile**
3. Save the file

### Step 2: Add Secret to GitHub

1. Go to GitHub repository ? Settings ? Secrets and variables ? Actions
2. Click **New repository secret**
3. Name: `AZURE_WEBAPP_PUBLISH_PROFILE`
4. Value: Paste content of publish profile
5. Click **Add secret**

### Step 3: Create GitHub Actions Workflow

Create file: `.github/workflows/azure-deploy.yml`

### Step 4: Push Changes

```bash
git add .
git commit -m "Add Azure deployment workflow"
git push origin main
```

The app will automatically deploy on every push to main branch!

---

## Post-Deployment Configuration

### 1. Configure Application Settings in Azure Portal

1. Go to Azure Portal ? Your App Service ? Configuration
2. Add Application Settings:
   - `ASPNETCORE_ENVIRONMENT` = `Production`
   - Any other settings from appsettings.json

### 2. Enable Application Insights (Optional but Recommended)

1. Go to App Service ? Application Insights
2. Click **Turn on Application Insights**
3. Select or create new resource
4. Click **Apply**

### 3. Configure Custom Domain (Optional)

1. Go to App Service ? Custom domains
2. Add your custom domain
3. Configure DNS records

### 4. Enable HTTPS/SSL

1. Go to App Service ? TLS/SSL settings
2. Enable **HTTPS Only**
3. If using custom domain, add SSL certificate

---

## Verify Deployment

1. Open your app URL: `https://eldnet-app.azurewebsites.net`
2. Test login with admin credentials:
   - Email: admin@eldnet.com
   - Password: admin123
3. Check all features:
   - Gate Pass applications
   - Locker applications
   - Reservation applications
   - Admin dashboard

---

## Troubleshooting

### View Logs

**Azure Portal:**
1. App Service ? Log stream
2. App Service ? Diagnose and solve problems

**Using Azure CLI:**
```bash
az webapp log tail --name eldnet-app --resource-group eldnet-rg
```

### Common Issues

1. **Connection String Error**
   - Verify connection string in Configuration ? Connection strings
   - Make sure SQL Server firewall allows Azure services

2. **Application Not Starting**
   - Check Application Insights or Log Stream
   - Verify .NET 8 runtime is selected

3. **Database Connection Issues**
   - Go to SQL Server ? Firewalls and virtual networks
   - Add "Allow Azure services and resources to access this server"

---

## Estimated Costs

- **App Service (B1 Basic)**: ~$13/month
- **Azure SQL (Basic)**: ~$5/month
- **Total**: ~$18/month (development/testing)

For production, consider Standard tier or higher.

---

## Security Recommendations

1. **Never commit passwords to Git**
   - Store connection strings in Azure Configuration
   - Use Azure Key Vault for production

2. **Enable Authentication**
   - Configure Azure AD authentication
   - Add authentication to sensitive endpoints

3. **Update Password Handling**
   - Currently passwords are stored in plain text
   - Implement password hashing (BCrypt, PBKDF2)

4. **SQL Injection Prevention**
   - Good news: Entity Framework Core already protects against this
   - Continue using parameterized queries

---

## Next Steps After Deployment

1. ? Test all functionality
2. ? Set up monitoring and alerts
3. ? Configure backup policies
4. ? Set up staging environment
5. ? Implement authentication improvements
6. ? Add SSL certificate for custom domain

---

## Support Resources

- Azure Documentation: https://docs.microsoft.com/azure/app-service/
- ASP.NET Core Deployment: https://docs.microsoft.com/aspnet/core/host-and-deploy/azure-apps/
- GitHub Actions for Azure: https://docs.microsoft.com/azure/app-service/deploy-github-actions
