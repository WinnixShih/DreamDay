interface SelectProps extends React.SelectHTMLAttributes<HTMLSelectElement> {
  label: string
  error?: string
}

export function Select({ label, error, id, children, className = '', ...props }: SelectProps) {
  const inputId = id ?? label
  return (
    <div className="flex flex-col gap-1">
      <label htmlFor={inputId} className="text-sm font-medium text-dream-glow">
        {label}
      </label>
      <select
        id={inputId}
        className={`bg-dream-surface border rounded-lg px-3 py-2 text-white focus:outline-none focus:border-dream-accent ${
          error ? 'border-red-500' : 'border-dream-border'
        } ${className}`}
        {...props}
      >
        {children}
      </select>
      {error && <span className="text-red-400 text-xs">{error}</span>}
    </div>
  )
}
