FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
#COPY /bin/Release/net6.0/publish/Fonts/*.ttf /usr/local/share/fonts
RUN apt-get update; apt-get install -y fontconfig fonts-liberation
RUN fc-cache -f -v
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
EXPOSE 80

FROM base AS final
WORKDIR /app
COPY /bin/Release/net6.0/publish .
ENTRYPOINT ["dotnet", "API.dll"]