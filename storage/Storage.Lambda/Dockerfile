FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ./Storage.Lambda.csproj ./
RUN dotnet restore ./Storage.Lambda.csproj -r linux-x64

COPY . .
RUN dotnet publish ./Storage.Lambda.csproj -c release -o /app -r linux-x64 --self-contained false

FROM public.ecr.aws/lambda/dotnet:10
WORKDIR /var/task
COPY --from=build /app .

CMD ["Storage.Lambda::Storage.Lambda.Functions_CreateUploadUrl_Generated::CreateUploadUrl"]