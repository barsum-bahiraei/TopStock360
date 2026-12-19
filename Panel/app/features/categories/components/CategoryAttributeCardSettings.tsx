import { useState } from "react";
import type { CategoryAttributeListOutput } from "../models/output/category-attribute-list-output";

const iconOptions = [
  { value: "tune", label: "تنظیمات" },
  { value: "inventory_2", label: "کالا" },
  { value: "category", label: "دسته‌بندی" },
  { value: "info", label: "اطلاعات" },
  { value: "dashboard", label: "داشبورد" },
  { value: "check_circle", label: "تأیید" },
];

type Props = {
  item: CategoryAttributeListOutput;
  usedOrders: number[];
  disabled: boolean;
  onSave: (order: number | null, icon: string | null) => Promise<boolean>;
  onDelete: () => void;
};

export function CategoryAttributeCardSettings({ item, usedOrders, disabled, onSave, onDelete }: Props) {
  const [editing, setEditing] = useState(false);
  const [order, setOrder] = useState<number | null>(item.cardDisplayOrder);
  const [icon, setIcon] = useState(item.cardIcon ?? "");
  const title = item.attributeTitle ?? `ویژگی ${item.attributeId}`;

  const startEditing = () => {
    setOrder(item.cardDisplayOrder);
    setIcon(item.cardIcon ?? "");
    setEditing(true);
  };

  const save = async () => {
    if (await onSave(order, order === null ? null : icon)) setEditing(false);
  };

  return (
    <li className="rounded-xl border border-gray-200 bg-white p-3 dark:border-gray-700 dark:bg-gray-950">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div className="flex min-w-0 items-center gap-2">
          {item.cardDisplayOrder !== null && item.cardIcon && (
            <span className="material-symbols-outlined text-xl text-primary-600 dark:text-primary-400" aria-hidden="true">{item.cardIcon}</span>
          )}
          <span className="break-words text-sm font-medium text-gray-800 dark:text-gray-100">{title}</span>
          {item.cardDisplayOrder !== null && (
            <span className="shrink-0 rounded-full bg-primary-50 px-2 py-1 text-xs font-medium text-primary-700 dark:bg-primary-950/40 dark:text-primary-300">جایگاه {item.cardDisplayOrder}</span>
          )}
        </div>
        <div className="flex shrink-0 items-center gap-1">
          <button type="button" onClick={editing ? () => setEditing(false) : startEditing} disabled={disabled} className="min-h-10 rounded-lg px-2 text-xs font-semibold text-primary-700 hover:bg-primary-50 disabled:opacity-50 dark:text-primary-300 dark:hover:bg-primary-950/40">
            {editing ? "بستن" : "تنظیم کارت"}
          </button>
          <button type="button" onClick={onDelete} disabled={disabled} className="grid size-10 place-items-center rounded-lg text-gray-400 hover:bg-red-50 hover:text-red-600 disabled:opacity-50 dark:hover:bg-red-950/40" aria-label={`حذف ${title}`}>
            <span className="material-symbols-outlined text-lg" aria-hidden="true">close</span>
          </button>
        </div>
      </div>

      {editing && (
        <div className="mt-3 grid gap-3 border-t border-gray-200 pt-3 sm:grid-cols-2 dark:border-gray-700">
          <label className="grid gap-1 text-xs font-medium text-gray-600 dark:text-gray-300">
            جایگاه در کارت
            <select value={order ?? ""} onChange={(event) => { setOrder(event.target.value ? Number(event.target.value) : null); if (!event.target.value) setIcon(""); }} disabled={disabled} className="min-h-11 rounded-lg border border-gray-300 bg-white px-2 text-sm text-gray-900 outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white">
              <option value="">نمایش داده نشود</option>
              {[1, 2, 3].map((position) => <option key={position} value={position} disabled={usedOrders.includes(position) && item.cardDisplayOrder !== position}>جایگاه {position}</option>)}
            </select>
          </label>
          <label className="grid gap-1 text-xs font-medium text-gray-600 dark:text-gray-300">
            آیکن کارت
            <span className="flex items-center gap-2">
              <select value={icon} onChange={(event) => setIcon(event.target.value)} disabled={disabled || order === null} className="min-h-11 min-w-0 flex-1 rounded-lg border border-gray-300 bg-white px-2 text-sm text-gray-900 outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-500/20 disabled:opacity-50 dark:border-gray-700 dark:bg-gray-900 dark:text-white">
                <option value="">انتخاب آیکن</option>
                {iconOptions.map((option) => <option key={option.value} value={option.value}>{option.label}</option>)}
              </select>
              {order !== null && icon && <span className="material-symbols-outlined text-2xl text-primary-600 dark:text-primary-400" aria-hidden="true">{icon}</span>}
            </span>
          </label>
          <button type="button" onClick={() => void save()} disabled={disabled || (order !== null && !icon) || (order === item.cardDisplayOrder && (order === null || icon === item.cardIcon))} className="min-h-11 rounded-lg bg-primary-600 px-4 text-sm font-semibold text-white hover:bg-primary-700 disabled:opacity-50 sm:col-span-2">ذخیره تنظیمات کارت</button>
        </div>
      )}
    </li>
  );
}
