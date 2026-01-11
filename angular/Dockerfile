FROM node:18-alpine AS build

WORKDIR /app
COPY package*.json ./

RUN npm install
COPY . .

# Production build
RUN npm run build:prod

FROM nginx:alpine

# Nginx 
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Build 
COPY --from=build /app/dist/AIFR /usr/share/nginx/html

# Healthcheck
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD wget --no-verbose --tries=1 --spider http://localhost:80/ || exit 1

EXPOSE 80
