#!/usr/bin/env python3
"""Code Rush: Bug Hunt - 코딩 대회용 미니 게임"""

import math
import random
import sys

import pygame

# ---------------------------------------------------------------------------
# Config
# ---------------------------------------------------------------------------
WIDTH, HEIGHT = 960, 640
FPS = 60
GAME_SECONDS = 60
MAX_LIVES = 3

COLORS = {
    "bg": (18, 22, 35),
    "panel": (28, 34, 54),
    "accent": (0, 212, 170),
    "accent2": (255, 107, 107),
    "gold": (255, 200, 60),
    "text": (230, 235, 245),
    "muted": (140, 150, 170),
    "bug": (255, 80, 90),
    "syntax": (255, 140, 60),
    "runtime": (180, 90, 255),
    "bonus": (60, 220, 120),
}

BUG_TYPES = [
    {"label": "BUG", "color": COLORS["bug"], "score": 10, "speed": (1.8, 3.2)},
    {"label": "Syntax!", "color": COLORS["syntax"], "score": 15, "speed": (2.0, 3.5)},
    {"label": "Null!", "color": COLORS["runtime"], "score": 20, "speed": (2.2, 3.8)},
]

BONUS_LABELS = ["Clean!", "Pass!", "Merge!", "Ship!"]


def clamp(v, lo, hi):
    return max(lo, min(hi, v))


class FloatingText:
    def __init__(self, x, y, text, color, size=22):
        self.x = x
        self.y = y
        self.text = text
        self.color = color
        self.size = size
        self.life = 45

    def update(self):
        self.y -= 1.2
        self.life -= 1

    def draw(self, surf, font):
        if self.life <= 0:
            return
        alpha = int(255 * (self.life / 45))
        t = font.render(self.text, True, self.color)
        t.set_alpha(alpha)
        surf.blit(t, (self.x, self.y))


class Entity:
    def __init__(self, x, y, radius, label, color, score, speed, bonus=False):
        self.x = x
        self.y = y
        self.radius = radius
        self.label = label
        self.color = color
        self.score = score
        self.speed = speed
        self.bonus = bonus
        self.wobble = random.uniform(0, math.tau)

    @property
    def rect(self):
        return pygame.Rect(
            int(self.x - self.radius),
            int(self.y - self.radius),
            self.radius * 2,
            self.radius * 2,
        )

    def update(self):
        self.y += self.speed
        self.wobble += 0.08

    def draw(self, surf, font, small_font):
        r = self.radius + math.sin(self.wobble) * 2
        pygame.draw.circle(surf, self.color, (int(self.x), int(self.y)), int(r))
        pygame.draw.circle(surf, (255, 255, 255), (int(self.x), int(self.y)), int(r), 2)
        f = small_font if len(self.label) > 4 else font
        t = f.render(self.label, True, (20, 20, 30))
        surf.blit(t, t.get_rect(center=(int(self.x), int(self.y))))


class Game:
    STATE_TITLE = 0
    STATE_PLAY = 1
    STATE_OVER = 2

    def __init__(self):
        pygame.init()
        pygame.display.set_caption("Code Rush: Bug Hunt")
        self.screen = pygame.display.set_mode((WIDTH, HEIGHT))
        self.clock = pygame.time.Clock()
        self.font_lg = pygame.font.SysFont("malgungothic,consolas,arial", 52, bold=True)
        self.font_md = pygame.font.SysFont("malgungothic,consolas,arial", 28, bold=True)
        self.font_sm = pygame.font.SysFont("malgungothic,consolas,arial", 20)
        self.font_xs = pygame.font.SysFont("consolas,arial", 16, bold=True)
        self.reset_all()
        self.state = self.STATE_TITLE

    def reset_all(self):
        self.score = 0
        self.lives = MAX_LIVES
        self.combo = 0
        self.time_left = GAME_SECONDS * FPS
        self.spawn_timer = 0
        self.entities = []
        self.floats = []
        self.high_score = getattr(self, "high_score", 0)
        self.shake = 0

    def start_game(self):
        self.reset_all()
        self.state = self.STATE_PLAY

    def spawn_entity(self):
        x = random.randint(60, WIDTH - 60)
        if random.random() < 0.12:
            label = random.choice(BONUS_LABELS)
            ent = Entity(
                x, -40, 34, label, COLORS["bonus"], 50,
                random.uniform(2.5, 3.5), bonus=True,
            )
        else:
            kind = random.choice(BUG_TYPES)
            ent = Entity(
                x, -40, random.randint(28, 38), kind["label"], kind["color"],
                kind["score"], random.uniform(*kind["speed"]),
            )
        self.entities.append(ent)

    def hit_test(self, pos):
        for ent in reversed(self.entities):
            if ent.rect.collidepoint(pos):
                return ent
        return None

    def squash(self, ent):
        self.entities.remove(ent)
        self.combo += 1
        bonus = min(self.combo // 5, 5) * 2
        gained = ent.score + bonus
        self.score += gained
        color = COLORS["gold"] if ent.bonus else COLORS["accent"]
        self.floats.append(FloatingText(ent.x - 20, ent.y - 10, f"+{gained}", color))
        if self.combo > 1 and self.combo % 5 == 0:
            self.floats.append(
                FloatingText(ent.x - 30, ent.y - 35, f"COMBO x{self.combo}!", COLORS["gold"], 24)
            )

    def miss_bottom(self, ent):
        self.entities.remove(ent)
        if ent.bonus:
            return
        self.lives -= 1
        self.combo = 0
        self.shake = 12
        self.floats.append(FloatingText(ent.x - 30, HEIGHT - 80, "-1 LIFE", COLORS["accent2"], 24))
        if self.lives <= 0:
            self.end_game()

    def end_game(self):
        self.high_score = max(self.high_score, self.score)
        self.state = self.STATE_OVER

    def update_play(self):
        self.time_left -= 1
        if self.time_left <= 0:
            self.end_game()
            return

        self.spawn_timer -= 1
        spawn_rate = max(18, 42 - self.score // 120)
        if self.spawn_timer <= 0:
            self.spawn_entity()
            self.spawn_timer = spawn_rate

        for ent in list(self.entities):
            ent.update()
            if ent.y - ent.radius > HEIGHT:
                self.miss_bottom(ent)

        for ft in list(self.floats):
            ft.update()
            if ft.life <= 0:
                self.floats.remove(ft)

        if self.shake > 0:
            self.shake -= 1

    def draw_bg(self):
        self.screen.fill(COLORS["bg"])
        for y in range(0, HEIGHT, 40):
            pygame.draw.line(self.screen, (26, 32, 50), (0, y), (WIDTH, y), 1)
        # code rain decoration
        for i in range(12):
            x = 80 * i + 20
            ch = random.choice(["{", "}", ";", "/", "0", "1", "if", "for"])
            t = self.font_xs.render(ch, True, (35, 42, 62))
            self.screen.blit(t, (x, (pygame.time.get_ticks() // 30 + i * 37) % HEIGHT))

    def draw_hud(self):
        panel = pygame.Rect(16, 16, WIDTH - 32, 56)
        pygame.draw.rect(self.screen, COLORS["panel"], panel, border_radius=10)
        pygame.draw.rect(self.screen, COLORS["accent"], panel, 2, border_radius=10)

        secs = self.time_left // FPS
        texts = [
            (f"SCORE {self.score}", 36, COLORS["text"]),
            (f"TIME {secs:02d}s", WIDTH // 2 - 60, COLORS["accent"]),
            (f"LIVES {'♥' * self.lives}", WIDTH - 220, COLORS["accent2"]),
        ]
        for text, x, color in texts:
            t = self.font_md.render(text, True, color)
            self.screen.blit(t, (x, 28))

        if self.combo >= 2:
            c = self.font_sm.render(f"COMBO x{self.combo}", True, COLORS["gold"])
            self.screen.blit(c, (WIDTH // 2 - 55, 78))

    def draw_title(self):
        self.draw_bg()
        title = self.font_lg.render("CODE RUSH", True, COLORS["accent"])
        sub = self.font_md.render("Bug Hunt  |  코딩 대회 미니 게임", True, COLORS["text"])
        hint = self.font_sm.render("떨어지는 버그를 클릭해서 제거하세요!", True, COLORS["muted"])
        start = self.font_md.render("[ SPACE / CLICK ] START", True, COLORS["gold"])
        hs = self.font_sm.render(f"BEST SCORE: {self.high_score}", True, COLORS["accent2"])

        cx = WIDTH // 2
        self.screen.blit(title, title.get_rect(center=(cx, 180)))
        self.screen.blit(sub, sub.get_rect(center=(cx, 250)))
        self.screen.blit(hint, hint.get_rect(center=(cx, 320)))
        self.screen.blit(start, start.get_rect(center=(cx, 420)))
        self.screen.blit(hs, hs.get_rect(center=(cx, 480)))

        rules = [
            "BUG / Syntax / Null → 클릭 +점수",
            "Clean / Pass / Merge → 보너스 +50",
            "바닥까지 떨어지면 목숨 -1  |  60초 제한",
        ]
        for i, line in enumerate(rules):
            t = self.font_sm.render(line, True, COLORS["muted"])
            self.screen.blit(t, t.get_rect(center=(cx, 530 + i * 28)))

    def draw_play(self):
        offset_x = random.randint(-4, 4) if self.shake else 0
        offset_y = random.randint(-4, 4) if self.shake else 0
        surf = self.screen
        self.draw_bg()
        for ent in self.entities:
            ent.draw(surf, self.font_xs, self.font_sm)
        for ft in self.floats:
            ft.draw(surf, self.font_md)
        self.draw_hud()
        tip = self.font_sm.render("마우스 클릭으로 버그 제거!", True, COLORS["muted"])
        surf.blit(tip, tip.get_rect(center=(WIDTH // 2, HEIGHT - 24)))

    def draw_over(self):
        self.draw_bg()
        over = self.font_lg.render("TIME UP!", True, COLORS["accent2"])
        score = self.font_md.render(f"SCORE: {self.score}", True, COLORS["text"])
        best = self.font_md.render(f"BEST: {self.high_score}", True, COLORS["gold"])
        again = self.font_md.render("[ R ] RESTART   [ ESC ] TITLE", True, COLORS["accent"])

        cx = WIDTH // 2
        self.screen.blit(over, over.get_rect(center=(cx, 220)))
        self.screen.blit(score, score.get_rect(center=(cx, 300)))
        self.screen.blit(best, best.get_rect(center=(cx, 350)))
        self.screen.blit(again, again.get_rect(center=(cx, 430)))

        rank = "LEGEND" if self.score >= 500 else "PRO" if self.score >= 300 else "JUNIOR" if self.score >= 150 else "ROOKIE"
        rank_t = self.font_lg.render(rank, True, COLORS["accent"])
        self.screen.blit(rank_t, rank_t.get_rect(center=(cx, 500)))

    def handle_click(self, pos):
        if self.state == self.STATE_TITLE:
            self.start_game()
            return
        if self.state != self.STATE_PLAY:
            return
        ent = self.hit_test(pos)
        if ent:
            self.squash(ent)

    def run(self):
        while True:
            for event in pygame.event.get():
                if event.type == pygame.QUIT:
                    pygame.quit()
                    sys.exit(0)
                if event.type == pygame.KEYDOWN:
                    if event.key == pygame.K_ESCAPE:
                        if self.state == self.STATE_PLAY:
                            self.state = self.STATE_TITLE
                        else:
                            pygame.quit()
                            sys.exit(0)
                    if event.key in (pygame.K_SPACE, pygame.K_RETURN):
                        if self.state == self.STATE_TITLE:
                            self.start_game()
                    if event.key == pygame.K_r and self.state == self.STATE_OVER:
                        self.start_game()
                if event.type == pygame.MOUSEBUTTONDOWN and event.button == 1:
                    self.handle_click(event.pos)

            if self.state == self.STATE_PLAY:
                self.update_play()
                self.draw_play()
            elif self.state == self.STATE_TITLE:
                self.draw_title()
            else:
                self.draw_over()

            pygame.display.flip()
            self.clock.tick(FPS)


if __name__ == "__main__":
    Game().run()
