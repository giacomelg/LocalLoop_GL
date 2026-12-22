import {
    Button,
    buttonVariants,
} from "../components/ui/button"
import {
    Card,
    CardAction,
    CardContent,
    CardDescription,
    CardFooter,
    CardHeader,
    CardTitle,
} from "../components/ui/card"
import { Input } from "../components/ui/input"
import { Label } from "../components/ui/label"

export default function AuthLogin() {
    return (
        <Card className="w-full max-w-sm">
            <CardHeader>
                <CardTitle>Se connecter à son compte</CardTitle>
                <CardDescription>
                    Entrer votre e-mail ci-dessous pour vous connecter à votre compte
                </CardDescription>
                <CardAction>
                    <a
                        href="/auth/register"
                        className={buttonVariants({ variant: "secondary", size: "sm" })}
                    >
                        S'inscrire
                    </a>
                </CardAction>
            </CardHeader>
            <CardContent>
                <form>
                    <div className="flex flex-col gap-6">
                        <div className="grid gap-2">
                            <Label htmlFor="email">Email</Label>
                            <Input
                                id="email"
                                type="email"
                                placeholder="m@example.com"
                                required
                            />
                        </div>
                        <div className="grid gap-2">
                            <div className="flex items-center">
                                <Label htmlFor="password">Mot de passe</Label>
                                <a
                                    href="#"
                                    className="ml-auto inline-block text-sm underline-offset-4 hover:underline"
                                >
                                    Mot de passe oublié?
                                </a>
                            </div>
                            <Input id="password" type="password" required />
                        </div>
                    </div>
                </form>
            </CardContent>
            <CardFooter className="flex-col gap-2">
                <Button type="submit" className="w-full">
                    Se connecter
                </Button>
                <Button variant="outline" className="w-full">
                    Se connecter avec Google
                </Button>
            </CardFooter>
        </Card>
    )
}