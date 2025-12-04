import { Outlet } from "react-router-dom"
import Authorized from "./Authorized"
import Error from "./Error"

export default function ProtectedRoutes(props:ProtectedRoutesProps) {
    return (
        <Authorized 
        claims={props.claims} 
        authorized={<Outlet />} 
        unauthorized={<Error />} />
    )
}

interface ProtectedRoutesProps {
    claims:string[]
}