interface TextareaProps extends React.TextareaHTMLAttributes<HTMLTextAreaElement> {
  label: string
  error?: string
}

export function Textarea({ label, error, id, className = '', ...props }: TextareaProps) {
  const inputId = id ?? label
  return (
    <div className="flex flex-col gap-1">
      <label htmlFor={inputId} className="text-sm font-medium text-dream-glow">
        {label}
      </label>
      <textarea
        id={inputId}
        className={`bg-dream-surface border rounded-lg px-3 py-2 text-white placeholder-gray-500 focus:outline-none focus:border-dream-accent resize-none ${
          error ? 'border-red-500' : 'border-dream-border'
        } ${className}`}
        {...props}
      />
      {error && <span className="text-red-400 text-xs">{error}</span>}
    </div>
  )
}
