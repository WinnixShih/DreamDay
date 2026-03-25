import { TagBadge } from './TagBadge'
import { Button } from '../ui/Button'

interface TagListProps {
  tags: string[]
  onGenerate?: () => void
  isGenerating?: boolean
  onTagClick?: (tag: string) => void
  activeTag?: string
}

export function TagList({ tags, onGenerate, isGenerating, onTagClick, activeTag }: TagListProps) {
  if (tags.length === 0 && onGenerate) {
    return (
      <Button variant="secondary" onClick={onGenerate} disabled={isGenerating}>
        {isGenerating ? '產生中...' : '✨ 產生 AI 標籤'}
      </Button>
    )
  }

  return (
    <div className="flex flex-wrap gap-2">
      {tags.map((tag) => (
        <TagBadge
          key={tag}
          tag={tag}
          onClick={onTagClick ? () => onTagClick(tag) : undefined}
          active={activeTag === tag}
        />
      ))}
    </div>
  )
}
