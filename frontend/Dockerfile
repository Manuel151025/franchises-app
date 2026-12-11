# ---------- Build stage: compiles the React app into static files ----------
FROM node:22-alpine AS build
WORKDIR /app

# Install the exact versions from package-lock.json, in their own cached layer
COPY package.json package-lock.json ./
RUN npm ci

COPY . .

# "/" means "same domain": the browser calls /api and nginx forwards it to the API container.
ARG VITE_API_URL=/
ENV VITE_API_URL=$VITE_API_URL
RUN npm run build

# ---------- Runtime stage: nginx serves the static files and proxies the API ----------
FROM nginx:1.28-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
