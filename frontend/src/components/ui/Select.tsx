interface SelectProps extends React.SelectHTMLAttributes<HTMLSelectElement> {
  label: string
  error?: string
}

export function Select({ label, error, id, children, className = '', ...props }: SelectProps) {
  const inputId = id ?? label
  return (
    <div className="flex flex-col gap-1.5">
      <label htmlFor={inputId} className="text-sm font-semibold text-dream-text">
        {label}
      </label>
      <select
        id={inputId}
        className={`bg-white border-2 rounded-xl px-4 py-2.5 text-dream-text
          focus:outline-none focus:ring-2 focus:ring-dream-primary focus:border-dream-accent
          transition-all duration-200
          ${error ? 'border-red-400' : 'border-dream-border hover:border-dream-accent'}
          ${className}`}
        {...props}
      >
        {children}
      </select>
      {error && <span className="text-red-500 text-xs font-medium">⚠ {error}</span>}
    </div>
  )
}
