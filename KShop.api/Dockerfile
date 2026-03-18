# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Bước 1: Copy các file dự án để Restore (Tối ưu Cache)
# Docker sẽ lưu lại layer này, nếu file .csproj không đổi, nó sẽ không tải lại NuGet
# Copy project files (repo root layout)
COPY ["KShop.api/KShop.api.csproj", "KShop.api/"]
COPY ["KShop.Infrastructure/KShop.Infrastructure.csproj", "KShop.Infrastructure/"]
COPY ["KShop.ApplicationCore/KShop.ApplicationCore.csproj", "KShop.ApplicationCore/"]

# Restore dependencies
RUN dotnet restore "KShop.api/KShop.api.csproj"

# Bước 2: Copy toàn bộ mã nguồn còn lại
COPY . .

# Build và Publish
WORKDIR "/src/KShop.api"
RUN dotnet publish "KShop.api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Copy kết quả build từ stage trước
COPY --from=build /app/publish .

# Chạy ứng dụng
ENTRYPOINT ["dotnet", "KShop.api.dll"]