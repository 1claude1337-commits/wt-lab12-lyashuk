FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# 1. Копируем файл проекта и восстанавливаем зависимости
COPY ["wt-lab12-12auth-validation-lyashuk.csproj", "./"]
RUN dotnet restore "./wt-lab12-12auth-validation-lyashuk.csproj"

# 2. Копируем все остальные файлы проекта
COPY . .

# 3. Собираем проект и публикуем его в папку /app/publish
RUN dotnet publish "./wt-lab12-12auth-validation-lyashuk.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 4. Финальный, рабочий образ
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "wt-lab12-12auth-validation-lyashuk.dll"]