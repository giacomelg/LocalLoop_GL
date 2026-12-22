import { Button } from "~/components/ui/button";
import {
    Card,
    CardAction,
    CardContent,
    CardDescription,
    CardFooter,
    CardHeader,
    CardTitle,
} from "../components/ui/card";
import { Field, FieldGroup, FieldLabel, FieldDescription } from "../components/ui/field";
import { Input } from "../components/ui/input";
import {
    Select,
    SelectContent,
    SelectGroup,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "../components/ui/select";

export default function Utilisateur() {
    const countries = [
        { code: "be", label: "Belgique", value: "belgique" },
        { code: "lu", label: "Luxembourg", value: "luxembourg" },
        { code: "fr", label: "France", value: "france" },
    ]
    return (
        <Card>
            <CardHeader>
                <CardTitle>Information de votre profile</CardTitle>
            </CardHeader>
            <CardContent>
                <FieldGroup className="grid max-w-sm grid-cols-2">
                    <Field>
                        <FieldLabel htmlFor="firstName">Prénom</FieldLabel>
                        <Input id="firstName" required />
                    </Field>
                    <Field>
                        <FieldLabel htmlFor="lastName">Nom</FieldLabel>
                        <Input id="lastName" required />
                    </Field>
                </FieldGroup>
                <FieldGroup className="w-full max-w-sm">
                    <Field>
                        <FieldLabel htmlFor="email">Email</FieldLabel>
                        <Input id="email" type="email" required />
                        <FieldDescription>
                            Cette adresse sera utilisé pour vous contacter.
                        </FieldDescription>
                    </Field>
                </FieldGroup>
                <div className="grid grid-cols-2 gap-4">
                    <Field>
                        <FieldLabel htmlFor="address">Addresse</FieldLabel>
                        <Input id="address" type="text"  />
                    </Field>
                    <Field>
                        <FieldLabel htmlFor="number">Numéro</FieldLabel>
                        <Input id="number" type="text"  />
                    </Field>
                </div>
                <div className="grid grid-cols-2 gap-4">
                    <Field>
                        <FieldLabel htmlFor="city">Ville</FieldLabel>
                        <Input id="city" type="text"  />
                    </Field>
                    <Field>
                        <FieldLabel htmlFor="postalCode">Code postal</FieldLabel>
                        <Input id="postalCode" type="text" />
                    </Field>
                    <Field>
                        <FieldLabel htmlFor="country">Pays</FieldLabel>
                        <Select defaultValue="be">
                            <SelectTrigger>
                                <SelectValue />
                            </SelectTrigger>
                            <SelectContent>
                                <SelectGroup>
                                    {countries.map((country) => (
                                        <SelectItem key={country.value} id={country.value}>
                                            {country.label}
                                        </SelectItem>
                                    ))}
                                </SelectGroup>
                            </SelectContent>
                        </Select>
                    </Field>
                </div>
                <div className="grid grid-cols-2 gap-4">
                    <Field orientation="horizontal">
                        <Button type="button" variant="outline">
                            Annuler
                        </Button>
                        <Button type="submit">Confirmer</Button>
                    </Field>
                </div>
            </CardContent>
        </Card>
    )
}
