import "./globals.css";
import AuthProvider from "@/components/AuthProvider";

export const metadata = {
  title: "Keycloak mTLS App",
  description: "Next.js + Keycloak + .NET 8 mTLS",
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en">
      <body className="bg-white min-h-screen text-slate-900">
        <AuthProvider>{children}</AuthProvider>
      </body>
    </html>
  );
}
