import { type RouteConfig, index, layout, route } from "@react-router/dev/routes"

export default [
    layout("routes/layout.tsx", [
        index("routes/home.tsx"),
        route("utilisateur", "routes/profil.tsx"),
        route("auth/login", "routes/auth.tsx"),
        route("auth/register", "routes/register.tsx"),
        route("objet", "routes/objet.tsx"),
    ]),
] satisfies RouteConfig
