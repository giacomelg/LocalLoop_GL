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
    InputGroup,
    InputGroupAddon,
    InputGroupButton,
    InputGroupInput,
    InputGroupText,
    InputGroupTextarea,
} from "../components/ui/input-group"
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
                <CardTitle>Information de votre objet </CardTitle>
            </CardHeader>
            < CardContent >
                <FieldGroup className="grid max-w-sm grid-cols-2" >
                    <Field>
                        <FieldLabel htmlFor="name" > Nom </FieldLabel>
                        < Input id="name" required />
                    </Field>
                    < Field >
                        <FieldLabel htmlFor="price" > Prix </FieldLabel>
                        < Input id="price"  />
                    </Field>
                </FieldGroup>
                <FieldGroup className="grid max-w-sm grid-cols-2" >
                    <Field>
                        <FieldLabel htmlFor="size" > Dimension </FieldLabel>
                        < Input id="size" required />
                    </Field>
                    < Field >
                        <FieldLabel htmlFor="weight" > Poids </FieldLabel>
                        < Input id="weight" />
                    </Field>
                </FieldGroup>
                <Field>
                    <FieldLabel htmlFor="description">Déscription</FieldLabel>
                    <InputGroup>
                        <InputGroupTextarea
                            id="description"
                        />
                    </InputGroup>
                </Field>
                < div className="grid max-w-sm grid-cols-2" >
                    <Field orientation="horizontal" >
                        <Button type="button" variant="outline" >
                            Annuler
                        </Button>
                        < Button type="submit" > Confirmer </Button>
                    </Field>
                </div>
            </CardContent>
        </Card>
    )
}