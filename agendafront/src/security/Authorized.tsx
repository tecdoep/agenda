import AuthContext from "@/context/AuthContext";
import { useContext, useEffect, useState } from "react";


export default function Authorized(props:AuthorizedProps) {
    const [authorized, setAuthorized] = useState(false);
    const {claims}=useContext(AuthContext);

    useEffect(() => {
        if (props.claims) {
            for(const claim of props.claims){
                const indexClaim=claims.findIndex((c)=>c.key===claim);
                if(indexClaim > -1){
                    setAuthorized(true);
                    return;
                }
            }
            setAuthorized(false);
        }            
    }, [claims,props.claims]);
    return authorized ? props.authorized : props.unauthorized;
}

interface AuthorizedProps {
    authorized: React.ReactNode;
    unauthorized: React.ReactNode;
    claims?:string[];
}