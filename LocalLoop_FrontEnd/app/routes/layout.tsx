import { NavLink, Outlet } from "react-router";
import {
    InputGroup,
    InputGroupAddon,
    InputGroupButton,
    InputGroupInput,
} from "~/components/ui/input-group";
import { SearchIcon } from "lucide-react";
import Logo from "../assets/Logo.png";

const linkClass = ({ isActive }: { isActive: boolean }) =>
    isActive ? "font-semibold underline" : "text-muted-foreground";

export default function Layout() {
    return (
        <div className="mx-auto max-w-2xl p-4">
            <header className="mb-8 flex gap-4">
                <NavLink to="/" className={linkClass}><a href="" className="Logo"><img className="Logo" src={Logo} alt="" /></a></NavLink>

                <InputGroup>
                    <InputGroupInput name="recherche" placeholder="Rechercher..." aria-label="Search" />
                    <InputGroupAddon>
                        
                    </InputGroupAddon>
                    <InputGroupAddon align="inline-end">
                        <InputGroupButton type="submit"><SearchIcon type="submit" className="text-muted-foreground" /></InputGroupButton>
                        
                    </InputGroupAddon>
                </InputGroup>

                <NavLink to="/auth/login" className={linkClass}>Se connecter</NavLink>
            </header>
            <Outlet />
        </div>
    );
}