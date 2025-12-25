# ELDNET Project - Quick Deploy Instructions

## ?? Fastest Way to Deploy (Visual Studio)

### 1. Right-click on Project ? Publish

### 2. Choose Target
- Select **Azure**
- Click **Next**

### 3. Choose Specific Target
- Select **Azure App Service (Windows)**
- Click **Next**

### 4. Sign in & Create
- Sign in to your Azure account
- Click **Create New Azure App Service**
- Fill in:
  ```
  Name: eldnet-app
  Subscription: (Your Azure subscription)
  Resource Group: eldnet-rg (create new or use existing)
  Hosting Plan: (Create new or select existing)
  ```
- Click **Create**

### 5. Configure Database Connection
- After App Service is created, click **Edit** in publish profile
- Go to **Settings** tab
- Expand **Databases** section
- Check **Use this connection string at runtime**
- Verify connection string is correct
- Click **Save**

### 6. Publish
- Click **Publish** button
- Wait 2-3 minutes
- Your app will open automatically in browser!

### 7. Test Your App
Navigate to: `https://eldnet-app.azurewebsites.net`

Login with:
- Email: `admin@eldnet.com`
- Password: `admin123`

---

## ?? Important Azure SQL Configuration

Before testing, ensure SQL Server allows Azure connections:

1. Go to **Azure Portal**
2. Navigate to **SQL servers** ? **eldnet-sql**
3. Click **Networking** (left sidebar)
4. Under **Firewall rules**, ensure:
   - ? **Allow Azure services and resources to access this server** is **ON**
5. Click **Save**

---

## ?? Your Azure Resources

- **SQL Server**: eldnet-sql.database.windows.net
- **Database**: eldnet
- **Username**: eldnet
- **Password**: yanni@1011
- **Web App**: https://eldnet-app.azurewebsites.net (after deployment)

---

## ? If You Get Errors

### Database Connection Error
```
Check: Azure Portal ? SQL Server ? Networking ? 
Allow Azure services = ON
```

### Application Error
```
Check: App Service ? Log stream (in Azure Portal)
View detailed error messages
```

### Build Error
```
Check: Output window in Visual Studio
Fix any compilation errors before publishing
```

---

## ?? Cost Estimate (Monthly)

- App Service (Free Tier): $0
- App Service (Basic B1): ~$13
- Azure SQL Database (Basic): ~$5

**Total for Development**: ~$5-18/month depending on tier

---

## ?? Next Steps After Deployment

1. ? Test all features (Gate Pass, Locker, Reservation)
2. ? Verify admin dashboard shows data
3. ? Test form submissions
4. ? Check logs for any errors
5. ? Set up custom domain (optional)
6. ? Enable Application Insights for monitoring

---

## ?? Security Note

**IMPORTANT**: Your connection string contains a password. After deployment:

1. Go to **App Service ? Configuration**
2. Move connection string from appsettings.json to **Connection strings** section
3. Delete connection string from appsettings.json in production
4. Or use **Azure Key Vault** for sensitive data

---

## ?? Need Help?

- Azure Support: https://azure.microsoft.com/support/
- .NET Deployment Docs: https://docs.microsoft.com/aspnet/core/host-and-deploy/azure-apps/

Good luck with your deployment! ??
