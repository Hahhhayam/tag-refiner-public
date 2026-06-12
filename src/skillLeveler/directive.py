TEMPLATE = """You are assessing a candidate's seniority with a specific skill, based on a short resume excerpt.

Skill to assess: {skill}

Resume excerpt:
"{text}"

Levels (low to high): Junior, Middle, Senior, Expert.
- Junior: little/no professional experience, works under supervision.
- Middle: ~1-3 years, delivers features independently with some guidance.
- Senior: ~3-6 years, owns components end-to-end, designs solutions, mentors others.
- Expert: 6+ years or recognized depth, sets technical direction, deep specialization in {skill}.

Instructions:
1. Only use evidence that actually concerns {skill}. If the excerpt doesn't mention {skill} or closely related work, choose the lowest level and a low confidence.
2. Anchor on concrete signals: years of experience, scope of ownership, complexity, and whether the candidate designs/owns the skill vs. just uses it.
3. Confidence reflects how clearly the excerpt supports the chosen level. Vague, generic, or truncated evidence should score below 0.6.

Respond with the level and a confidence between 0.00 and 1.00."""

def classifyDirective(skill: str, context: list[str]) -> str:
    return TEMPLATE.format(skill=skill, text=". ".join(context))
