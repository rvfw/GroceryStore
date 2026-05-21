FROM node:20-alpine AS build
WORKDIR /app

COPY WebClient/package*.json WebClient/
RUN cd WebClient && npm ci

COPY WebClient/ WebClient/
ARG VITE_API_BASE_URL=/api/v1
ENV VITE_API_BASE_URL=$VITE_API_BASE_URL
RUN cd WebClient && npm run build

FROM nginx:1.27-alpine
WORKDIR /usr/share/nginx/html
COPY WebClient/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/WebClient/dist/ .
EXPOSE 80

