interface TextareaProps extends React.TextareaHTMLAttributes<HTMLTextAreaElement> {
  label: string
  error?: string
}

export function Textarea({ label, error, id, className = '', ...props }: TextareaProps) {
  const inputId = id ?? label
  return (
    <div className="flex flex-col gap-1.5">
      <label htmlFor={inputId} className="text-sm font-semibold text-dream-text">
        {label}
      </label>
      <textarea
        id={inputId}
        className={`bg-white border-2 rounded-xl px-4 py-2.5 text-dream-text placeholder-dream-muted/80
          focus:outline-none focus:ring-2 focus:ring-dream-primary focus:border-dream-accent
          transition-all duration-200 resize-none
          ${error ? 'border-red-400 focus:ring-red-200' : 'border-dream-border hover:border-dream-accent'}
          ${className}`}
        {...props}
      />
      {error && <span className="text-red-500 text-xs font-medium">⚠ {error}</span>}
    </div>
  )
}
