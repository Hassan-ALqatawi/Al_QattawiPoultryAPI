# مرحلة البناء
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# نسخ ملفات الحل والمشاريع
COPY *.sln .
COPY Al_QattawiPoultryAPI/*.csproj ./Al_QattawiPoultryAPI/
COPY Shared/*.csproj ./Shared/

# استعادة الحزم
RUN dotnet restore

# نسخ باقي الملفات
COPY Al_QattawiPoultryAPI/. ./Al_QattawiPoultryAPI/
COPY Shared/. ./Shared/

# بناء المشروع بنمط Release
RUN dotnet publish Al_QattawiPoultryAPI/Al_QattawiPoultryAPI.csproj -c Release -o /app/publish

# مرحلة التشغيل
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# نسخ الملفات المنشورة
COPY --from=build /app/publish .

# فتح المنفذ الذي سيستمع عليه Render
EXPOSE 5000

# بدء التطبيق
ENTRYPOINT ["dotnet", "Al_QattawiPoultryAPI.dll"]
