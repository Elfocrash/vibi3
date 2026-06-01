import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "Copy a design",
  description: "Workshop demo. A blank canvas to recreate a design with your agent."
};

export default function RootLayout({
  children
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en">
      <body className="antialiased">{children}</body>
    </html>
  );
}
