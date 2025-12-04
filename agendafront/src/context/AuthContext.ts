import React from "react";
import type Claim from "./Claim";

interface AuthContextProps {
    claims: Claim[];
    update: (claims: Claim[]) => void;
}

const AuthContext = React.createContext<AuthContextProps>({
    claims: [],
    update: () => { },
});

export default AuthContext