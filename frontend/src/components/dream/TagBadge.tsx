interface TagBadgeProps {
  tag: string
  onClick?: () => void
  active?: boolean
}

export function TagBadge({ tag, onClick, active = false }: TagBadgeProps) {
  const base = 'inline-block px-3 py-1 rounded-full text-sm transition-colors'
  const style = active
    ? 'bg-accent text-white'
    : 'bg-purple-950 text-purple-300 hover:bg-purple-900'

  return (
    <span
      className={`${base} ${style} ${onClick ? 'cursor-pointer' : ''}`}
      onClick={onClick}
    >
      #{tag}
    </span>
  )
}
