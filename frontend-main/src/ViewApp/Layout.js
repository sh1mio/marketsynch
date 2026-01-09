import { Outlet } from "react-router-dom";
import Header from "../2Widgets/Header/Header.js";
import Footer from "../1Components/Footer/Footer.js";

export default function LoginPage() {
  return (
    <>
      <Header/>
      <Outlet />
      <Footer/>
    </>
  );
}

