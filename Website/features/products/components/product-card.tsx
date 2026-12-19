"use client";

import Image from "next/image";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import type { KeyboardEvent, MouseEvent } from "react";
import { BookmarkButton } from "@/features/bookmarks/components/bookmark-button";
import type { ProductSearchItem } from "../types/product";
import { getProductAttributeUnitLabel, formatProductAttributeValue, getProductImageUrl, getSalePrice, formatToman } from "../utils/product";

export function ProductCard({ product }: { product: ProductSearchItem }) {
  const router = useRouter();
  const [imageLoaded, setImageLoaded] = useState(false);
  const imageUrl = getProductImageUrl(product.image?.url);
  const salePrice = getSalePrice(product.price, product.discount);

  function handleCardClick(event: MouseEvent<HTMLElement>) {
    const target = event.target as HTMLElement;
    if (target.closest("a, button, input, select, textarea")) return;
    router.push(`/products/${product.id}`);
  }

  function handleCardKeyDown(event: KeyboardEvent<HTMLElement>) {
    if (event.target !== event.currentTarget || (event.key !== "Enter" && event.key !== " ")) return;
    event.preventDefault();
    router.push(`/products/${product.id}`);
  }

  return (
    <article onClick={handleCardClick} onKeyDown={handleCardKeyDown} tabIndex={0} className="group flex h-full w-full cursor-pointer flex-col overflow-hidden rounded-xl border border-border bg-surface text-foreground shadow-sm shadow-black/5 transition-[transform,box-shadow] hover:-translate-y-1 hover:shadow-lg hover:shadow-black/10 focus-visible:ring-2 focus-visible:ring-ring sm:rounded-2xl">
      <Link href={`/products/${product.id}`} aria-busy={Boolean(imageUrl) && !imageLoaded} className="relative block aspect-square overflow-hidden bg-muted outline-none">
        {imageUrl ? <>
          {!imageLoaded && <span className="absolute inset-0 z-10 grid place-items-center bg-muted/85 text-primary" role="status"><span className="material-symbols-rounded animate-spin text-4xl motion-reduce:animate-none" aria-hidden="true">progress_activity</span><span className="sr-only">در حال بارگذاری تصویر محصول</span></span>}
          <Image src={imageUrl} alt={product.image?.name || product.name} fill unoptimized sizes="(max-width: 639px) 80vw, (max-width: 1023px) 40vw, 22vw" onLoad={() => setImageLoaded(true)} onError={() => setImageLoaded(true)} className={`object-cover transition-[transform,opacity] duration-300 group-hover:scale-[1.03] ${imageLoaded ? "opacity-100" : "opacity-0"}`} />
        </> : <span className="grid h-full place-items-center text-muted-foreground"><span className="material-symbols-rounded text-5xl" aria-hidden="true">image_not_supported</span><span className="sr-only">تصویری موجود نیست</span></span>}
        {(product.discount > 0 || !product.isAvailable) && <div className="absolute right-2 top-2 flex flex-col items-start gap-2 sm:right-3 sm:top-3">
          {product.discount > 0 && <span className="rounded-lg bg-accent px-1.5 py-1 text-[10px] font-black text-accent-foreground sm:px-2 sm:text-xs">تخفیف {formatToman(product.discount)}</span>}
          {!product.isAvailable && <span className="rounded-lg bg-error/10 px-1.5 py-1 text-[10px] font-black text-error sm:px-2 sm:text-xs">ناموجود</span>}
        </div>}
        <BookmarkButton productId={product.id} productName={product.name} />
      </Link>
      <div className="flex flex-1 flex-col p-3 sm:p-4">
        {Boolean(product.cardAttributes?.length) && (
          <ul className="-mx-1.5 mt-3 grid grid-cols-3 gap-1 text-center" aria-label="ویژگی‌های برجسته محصول">
            {product.cardAttributes?.map((attribute) => {
              const unit = getProductAttributeUnitLabel(attribute.attributeUnit);
              const value = formatProductAttributeValue(attribute.value, attribute.attributeType);
              const label = `${attribute.attributeTitle}: ${value}${unit ? ` ${unit}` : ""}`;
              return (
                <li key={attribute.attributeId} title={label} aria-label={label} className="flex min-w-0 flex-col items-center gap-1 text-muted-foreground">
                  <span className="material-symbols-rounded text-xl text-primary" aria-hidden="true">{attribute.cardIcon}</span>
                  <span dir="auto" className="product-text block whitespace-nowrap text-[11px] font-bold leading-4 tracking-tight sm:text-xs">{value}{unit && ` ${unit}`}</span>
                </li>
              );
            })}
          </ul>
        )}
        {/* <p className="product-text hidden text-xs font-bold uppercase tracking-wider text-muted-foreground sm:block">{product.categoryTitle}</p> */}
        <Link href={`/products/${product.id}`} className="mt-1 flex min-h-10 items-center rounded-sm outline-none focus-visible:ring-2 focus-visible:ring-ring sm:min-h-12"><h3 title={product.name} className="product-text w-full min-w-0 truncate text-sm font-black hover:text-primary sm:text-base">{product.name}</h3></Link>
        <p className="product-text product-card-description mt-2 hidden min-h-[3.75rem] text-sm leading-5 text-muted-foreground sm:block">{product.shortDescription ?? ""}</p>
        <div className="mt-auto pt-3 sm:pt-4">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <div className="flex flex-col items-start gap-1">
              {product.discount > 0 && <del className="text-xs text-muted-foreground"><span className="sr-only">قیمت اصلی: </span>{formatToman(product.price)}</del>}
              <span className="text-xs font-black text-primary sm:text-base"><span className="sr-only">قیمت نهایی: </span>{formatToman(salePrice)}</span>
            </div>
            <span className="hidden items-center gap-1 text-xs font-bold text-muted-foreground sm:inline-flex"><span className="material-symbols-rounded text-base text-warning" aria-hidden="true">star</span>{product.averageRating.toFixed(1)}</span>
          </div>
        </div>
      </div>
    </article>
  );
}
