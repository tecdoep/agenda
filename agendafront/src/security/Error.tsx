import { Button } from "@/components/ui/button";
import { Link } from "react-router-dom";
import errorimage from "../assets/404.svg";

const Error = () => (
  <>
    <div className="h-screen flex items-center justify-center bg-white dark:bg-darkgray">
      <div className="text-center max-w-lg mx-auto">
        <img src={errorimage} alt="error" className="mb-4" />
        <h1 className="text-dark dark:text-white text-4xl mb-6">
          Opps !!! Algo salió mal
        </h1>
        <h6 className="text-xl text-dark dark:text-white">
          La Página que buscas no existe o no tienes permisos para poder verla.
        </h6>
        <Button asChild>
          <Link to="/auth">Volver al Inicio</Link>
        </Button>
      </div>
    </div>
  </>
);

export default Error;
