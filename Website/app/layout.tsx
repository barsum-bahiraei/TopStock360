import type { Metadata } from "next";
import localFont from "next/font/local";
import "leaflet/dist/leaflet.css";
import "./globals.css";
import { Providers } from "./providers";

const iranSans = localFont({
  variable: "--font-iran-sans",
  display: "swap",
  src: [
    { path: "../assets/fonts/iran-sans/woff2/IRANSansWebFaNum_Light.woff2", weight: "300" },
    { path: "../assets/fonts/iran-sans/woff2/IRANSansWebFaNum.woff2", weight: "400" },
    { path: "../assets/fonts/iran-sans/woff2/IRANSansWebFaNum_Medium.woff2", weight: "500" },
    { path: "../assets/fonts/iran-sans/woff2/IRANSansWebFaNum_Bold.woff2", weight: "700" },
    { path: "../assets/fonts/iran-sans/woff2/IRANSansWebFaNum_Black.woff2", weight: "900" },
  ],
});

const materialSymbolsRounded = localFont({
  src: "../assets/fonts/material-symbols/rounded.woff2",
  variable: "--font-material-symbols-rounded",
  display: "block",
  preload: true,
  adjustFontFallback: false,
});

export const metadata: Metadata = {
  metadataBase: new URL("https://topstock360.com"),
  title: {
    default: "تاپ استوک ۳۶۰",
    template: "%s | تاپ استوک ۳۶۰",
  },
  description: "خرید لپ‌تاپ، هندزفری و لوازم دیجیتال از فروشگاه تاپ استوک ۳۶۰.",
  icons: {
    icon: "/images/top-stock-logo.png",
    apple: "/images/top-stock-logo.png",
  },
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html
      lang="fa"
      dir="rtl"
      className={`${iranSans.variable} ${materialSymbolsRounded.variable} h-full antialiased`}
    >
      <body className="flex min-h-full flex-col">
        <Providers>{children}</Providers>
      </body>
    </html>
  );
}
