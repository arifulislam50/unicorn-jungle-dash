using UnityEngine;

namespace UnicornJungle
{
    /// <summary>
    /// The unicorn: runs right on its own. Tap = jump (tap again in the air = double jump),
    /// hold while falling = glide with the wings. Uses its own simple physics against the branches,
    /// so it behaves the same on every phone.
    /// </summary>
    public class UnicornController : MonoBehaviour
    {
        public const float Gravity = -32f;
        public const float JumpSpeed = 11.5f;
        public const float DoubleJumpSpeed = 10f;
        public const float GlideFall = -2.2f;
        public const float GlideTime = 1.4f;
        public static readonly Vector2 HitSize = new Vector2(1.0f, 1.3f);

        public World world;
        public LevelTheme theme;
        public float speed;
        public Vector2 vel;
        public bool grounded = true;
        public bool gliding;
        public bool dead;
        public float shieldTime, magnetTime, rainbowTime;

        int jumpsLeft = 2;
        float glideLeft = GlideTime;
        float slide;            // extra sliding on wet branches
        float coyote;           // small grace time after running off an edge
        float hurtFlash;
        Transform model;
        Animator anim;
        Transform[] legs = new Transform[4];
        Transform wingL, wingR, head;
        GameObject shieldBubble;
        float t;

        public void Build(GameArt art, Color bodyColor)
        {
            if (art != null && art.unicornPrefab != null)
            {
                var go = Instantiate(art.unicornPrefab, transform);
                go.transform.localPosition = Vector3.zero;
                // prefab faces +Z, the game runs toward +X
                go.transform.localRotation = Quaternion.Euler(0, 90f + art.unicornYawOffset, 0);
                go.transform.localScale *= art.unicornScale;
                model = go.transform;
                anim = go.GetComponentInChildren<Animator>();
            }
            else
            {
                var go = Shapes.Unicorn(transform, bodyColor);
                model = go.transform;
                legs[0] = model.Find("LegFL"); legs[1] = model.Find("LegFR");
                legs[2] = model.Find("LegBL"); legs[3] = model.Find("LegBR");
                wingL = model.Find("WingL"); wingR = model.Find("WingR");
                head = model.Find("Head");
            }
            // shield: a ring of glowing sparkles around the unicorn
            shieldBubble = Shapes.Group("Shield", transform, new Vector3(0, 1.1f, 0));
            for (int i = 0; i < 14; i++)
            {
                float a = i * Mathf.PI * 2f / 14f;
                Shapes.Prim(PrimitiveType.Sphere, shieldBubble.transform, new Vector3(Mathf.Cos(a) * 1.3f, Mathf.Sin(a) * 1.3f, -0.6f),
                    Vector3.one * 0.16f, new Color(0.55f, 0.9f, 1f, 1f), 0.9f, 2f, false);
            }
            shieldBubble.SetActive(false);
        }

        public void Tick(float dt, bool pressed, bool held, out int crystals, out int fruits, out string powerUp)
        {
            crystals = 0; fruits = 0; powerUp = null;
            t += dt;
            if (dead) { vel.y += Gravity * dt; transform.position += (Vector3)vel * dt; return; }

            // input
            if (pressed && (grounded || coyote > 0f || jumpsLeft > 0))
            {
                bool first = grounded || coyote > 0f;
                vel.y = first ? JumpSpeed : DoubleJumpSpeed;
                jumpsLeft = first ? 1 : jumpsLeft - 1;
                grounded = false;
                coyote = 0f;
                Sfx.Play(first ? Sfx.Jump : Sfx.DoubleJump);
                if (anim != null) SetTrigger("Jump");
            }
            gliding = !grounded && held && vel.y < 0f && glideLeft > 0f;

            // horizontal
            float run = speed * (rainbowTime > 0 ? 1.35f : 1f);
            if (theme.slippery > 0 && grounded) slide = Mathf.MoveTowards(slide, Mathf.Sin(t * 1.7f) * theme.slippery * 1.5f, dt * 3f);
            else slide = Mathf.MoveTowards(slide, 0, dt * 4f);
            vel.x = run + slide;

            // vertical
            if (!grounded)
            {
                if (gliding)
                {
                    vel.y = Mathf.Max(vel.y + Gravity * 0.15f * dt, GlideFall);
                    glideLeft -= dt;
                }
                else vel.y += Gravity * dt;
                coyote -= dt;
            }

            Vector3 p = transform.position;
            float prevY = p.y;
            p.x += vel.x * dt;
            p.y += vel.y * dt;

            var seg = world.SegmentAt(p.x);
            if (grounded)
            {
                if (seg == null || Mathf.Abs(seg.y - p.y) > 0.6f)
                {
                    grounded = false; coyote = 0.1f; jumpsLeft = 1;
                    if (seg != null && seg.y > p.y) { /* ran into a higher branch's end: fall */ }
                }
                else { p.y = seg.y; vel.y = 0; }
            }
            else if (seg != null && vel.y <= 0f && prevY >= seg.y - 0.25f && p.y <= seg.y)
            {
                p.y = seg.y; vel.y = 0; grounded = true; jumpsLeft = 2; glideLeft = GlideTime;
                Sfx.Play(Sfx.Land);
            }
            transform.position = p;

            // pickups (magnet pulls crystals in)
            float magnetR = magnetTime > 0 ? 5f : 0f;
            Vector2 c = new Vector2(p.x, p.y + 0.8f);
            foreach (var pk in world.pickups)
            {
                if (pk.taken) continue;
                Vector2 pp = new Vector2(pk.pos.x, pk.pos.y);
                float d = Vector2.Distance(c, pp);
                if (magnetR > 0 && pk.type == PickupType.Crystal && d < magnetR)
                {
                    pk.pos = Vector3.MoveTowards(pk.pos, new Vector3(c.x, c.y, 0), dt * 18f);
                    d = Vector2.Distance(c, new Vector2(pk.pos.x, pk.pos.y));
                }
                if (d < 0.9f)
                {
                    pk.taken = true;
                    if (pk.go != null) pk.go.SetActive(false);
                    switch (pk.type)
                    {
                        case PickupType.Crystal: crystals++; Sfx.Play(Sfx.Crystal); break;
                        case PickupType.Fruit: fruits++; Sfx.Play(Sfx.Fruit); break;
                        case PickupType.Shield: shieldTime = 8f; powerUp = "SHIELD"; Sfx.Play(Sfx.Power); break;
                        case PickupType.Magnet: magnetTime = 8f; powerUp = "MAGNET"; Sfx.Play(Sfx.Power); break;
                        case PickupType.Rainbow: rainbowTime = 5f; powerUp = "RAINBOW RUN"; Sfx.Play(Sfx.Power); break;
                    }
                }
            }

            // hazards
            Rect me = new Rect(p.x - HitSize.x * 0.5f, p.y + 0.15f, HitSize.x, HitSize.y);
            foreach (var h in world.hazards)
            {
                if (h.dead) continue;
                Rect hr = new Rect(h.center.x - h.size.x * 0.5f, h.center.y - h.size.y * 0.5f, h.size.x, h.size.y);
                if (!me.Overlaps(hr)) continue;
                h.dead = true;
                if (rainbowTime > 0f) { Knock(h); continue; }
                if (shieldTime > 0f) { shieldTime = 0f; hurtFlash = 1f; Knock(h); Sfx.Play(Sfx.Hit); continue; }
                Die();
                return;
            }

            // fell off
            if (p.y < -7f) Die();

            shieldTime -= dt; magnetTime -= dt; rainbowTime -= dt; hurtFlash -= dt;
            shieldBubble.SetActive(shieldTime > 0f || (hurtFlash > 0f && Mathf.Repeat(t * 12f, 1f) > 0.5f));
            shieldBubble.transform.localRotation = Quaternion.Euler(0, 0, t * 90f);
            Animate(dt);
        }

        void Knock(Hazard h)
        {
            if (h.go != null) h.go.SetActive(false);
        }

        void Die()
        {
            dead = true;
            vel = new Vector2(-2f, 9f);
            Sfx.Play(Sfx.Hit);
            if (anim != null) SetTrigger("Hit");
        }

        void Animate(float dt)
        {
            if (anim != null)
            {
                SetFloat("Speed", grounded ? speed : 0f);
                SetBool("Grounded", grounded);
                SetBool("Gliding", gliding);
                return;
            }
            // stand-in model: gallop, tuck legs in the air, flap when gliding
            float gallop = grounded ? Mathf.Sin(t * speed * 2.2f) : 0f;
            for (int i = 0; i < 4; i++)
            {
                if (legs[i] == null) continue;
                float target = grounded ? gallop * 45f * (i < 2 ? 1f : -1f) : (i < 2 ? 55f : -55f);
                legs[i].localRotation = Quaternion.Lerp(legs[i].localRotation, Quaternion.Euler(0, 0, target), dt * 18f);
            }
            float flap = gliding ? Mathf.Sin(t * 22f) * 35f : (grounded ? 0f : 15f);
            if (wingL != null) wingL.localRotation = Quaternion.Euler(-flap - 10f, 0, 0);
            if (wingR != null) wingR.localRotation = Quaternion.Euler(flap + 10f, 0, 0);
            if (head != null) head.localRotation = Quaternion.Euler(0, 0, grounded ? Mathf.Sin(t * speed * 2.2f) * 4f : 8f);
            float tilt = grounded ? 0f : Mathf.Clamp(vel.y * 2f, -20f, 20f);
            model.localRotation = Quaternion.Lerp(model.localRotation, Quaternion.Euler(0, 0, tilt), dt * 10f);
            model.localPosition = new Vector3(0, grounded ? Mathf.Abs(gallop) * 0.08f : 0f, 0);
        }

        // Animator helpers that ignore parameters your model doesn't have
        bool Has(string name, AnimatorControllerParameterType type)
        {
            if (anim == null || anim.runtimeAnimatorController == null) return false;
            foreach (var p in anim.parameters) if (p.name == name && p.type == type) return true;
            return false;
        }
        void SetFloat(string n, float v) { if (Has(n, AnimatorControllerParameterType.Float)) anim.SetFloat(n, v); }
        void SetBool(string n, bool v) { if (Has(n, AnimatorControllerParameterType.Bool)) anim.SetBool(n, v); }
        void SetTrigger(string n) { if (Has(n, AnimatorControllerParameterType.Trigger)) anim.SetTrigger(n); }
    }
}
