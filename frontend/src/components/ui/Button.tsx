import { Spinner } from './Spinner'

type Variant = 'primary' | 'secondary' | 'danger'

interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: Variant
  isLoading?: boolean
}

const variantClasses: Record<Variant, string> = {
  primary:
    'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text font-semibold ' +
    'hover:shadow-lg hover:shadow-dream-primary/40 hover:scale-105 active:scale-95',
  secondary:
    'bg-white border-2 border-dream-border text-dream-glow font-medium ' +
    'hover:bg-dream-primary/20 hover:border-dream-accent hover:scale-105 active:scale-95',
  danger:
    'bg-red-500 text-white font-semibold ' +
    'hover:bg-red-600 hover:shadow-lg hover:shadow-red-500/30 hover:scale-105 active:scale-95',
}

export function Button({
  variant = 'primary',
  isLoading = false,
  disabled,
  children,
  className = '',
  ...props
}: ButtonProps) {
  return (
    <button
      disabled={disabled || isLoading}
      className={`inline-flex items-center gap-2 px-5 py-2.5 rounded-xl font-medium transition-all duration-200 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:scale-100 ${variantClasses[variant]} ${className}`}
      {...props}
    >
      {isLoading && <Spinner />}
      {children}
    </button>
  )
}
