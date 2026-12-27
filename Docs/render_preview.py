import bpy, math, random
from mathutils import Vector

random.seed(7)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

scene = bpy.context.scene
scene.render.engine = 'BLENDER_EEVEE_NEXT' if hasattr(scene, 'eevee') else 'BLENDER_EEVEE'
try:
    scene.render.engine = 'BLENDER_EEVEE_NEXT'
except Exception:
    scene.render.engine = 'BLENDER_EEVEE'
scene.render.resolution_x = 720
scene.render.resolution_y = 1280
scene.render.resolution_percentage = 100
scene.render.filepath = '/tmp/unity_preview_raw.png'
scene.render.image_settings.file_format = 'PNG'
world = bpy.data.worlds['World']
world.use_nodes = True
world.node_tree.nodes['Background'].inputs[0].default_value = (0.45, 0.74, 0.92, 1)
world.node_tree.nodes['Background'].inputs[1].default_value = 0.85

MATS = {}
def mat(name, rgb, rough=0.55):
    if name in MATS: return MATS[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes['Principled BSDF']
    bsdf.inputs['Base Color'].default_value = (*rgb, 1)
    bsdf.inputs['Roughness'].default_value = rough
    MATS[name] = m
    return m

YELLOW=(0.96,0.77,0.33); CREAM=(1,0.95,0.81); PINK=(1,0.62,0.62)
BLACK=(0.10,0.10,0.12); RED=(0.89,0.24,0.31); WHITE=(1,1,1)

def sphere(name, loc, scale, color, rot=(0,0,0)):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=28, ring_count=18, location=loc)
    o=bpy.context.object; o.name=name; o.scale=scale; o.rotation_euler=rot
    o.data.materials.append(mat(str(color), color))
    bpy.ops.object.shade_smooth()
    return o

def box(name, loc, scale, color, rot=(0,0,0)):
    bpy.ops.mesh.primitive_cube_add(location=loc)
    o=bpy.context.object; o.name=name; o.scale=scale; o.rotation_euler=rot
    o.data.materials.append(mat(str(color), color, 0.85))
    return o

def cyl(name, loc, radius, depth, color, rot=(0,0,0)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=20, radius=radius, depth=depth, location=loc)
    o=bpy.context.object; o.name=name; o.rotation_euler=rot
    o.data.materials.append(mat(str(color), color))
    bpy.ops.object.shade_smooth()
    return o

def cone(name, loc, r1, depth, color, rot=(0,0,0)):
    bpy.ops.mesh.primitive_cone_add(vertices=24, radius1=r1, radius2=0.02, depth=depth, location=loc)
    o=bpy.context.object; o.name=name; o.rotation_euler=rot
    o.data.materials.append(mat(str(color), color))
    bpy.ops.object.shade_smooth()
    return o

# Environment (mirrors EnvironmentBuilder.cs)
box('Grass',(0,-14,-0.06),(23,32,0.05),(0.35,0.66,0.31))
box('Track',(0,-14,0),(4.8,32,0.04),(0.66,0.28,0.22))
for i in range(6):
    box('LaneLine',((i-2.5)*1.55,-14,0.05),(0.035,32,0.01),(0.96,0.96,0.94))
for i in range(16):
    box('Dash',(0,6-i*3.2,0.055),(4.7,0.045,0.008),(0.92,0.88,0.85))

# School building
box('Building',(13,-34,3.4),(8.5,2.5,3.4),(0.91,0.84,0.72))
box('Roof',(13,-34,7.0),(8.8,2.8,0.25),(0.72,0.55,0.40))
for r in range(3):
    for c in range(7):
        box('Window',(13-6.6+c*2.2,-31.45,1.8+r*1.9),(0.65,0.04,0.55),(0.30,0.42,0.52))
box('SignBoard',(13,-31.3,0.9),(2.7,0.08,0.5),(0.20,0.32,0.26))

# Autumn trees
crown_colors=[(0.85,0.44,0.20),(0.79,0.31,0.18),(0.88,0.60,0.21),(0.45,0.62,0.30)]
rng=random.Random(42)
for side in (-1,1):
    for i in range(11):
        x=side*(7.2+rng.random()*3.2); y=4-i*4.4-rng.random()*1.6
        s=0.85+rng.random()*0.55
        cyl('Trunk',(x,y,1.1*s),0.14,2.2*s,(0.42,0.27,0.19))
        for k in range(3):
            r=(1.25 if k==1 else 0.95)*s
            sphere('Crown',(x+(k-1)*0.75*s,y,(2.6+(0.55 if k==1 else 0))*s),
                   (r,r,r),crown_colors[(i+k)%4])

# Lamp posts
for i in range(4):
    for sx in (-5.6,5.6):
        cyl('Lamp',(sx,2-i*11,2.1),0.045,4.2,(0.16,0.17,0.19))
        sphere('Bulb',(sx,2-i*11,4.35),(0.17,0.17,0.17),(1,0.95,0.80))

def santa_hat(x,y,z,s=1.0):
    cyl('HatBrim',(x+0.03,y,z),0.31*s,0.14,(1,1,1),rot=(0,math.radians(10),0))
    cone('HatTop',(x+0.16,y,z+0.28*s),0.30*s,0.62*s,RED,rot=(0,math.radians(-32),0))
    sphere('HatPom',(x+0.40*s,y,z+0.12*s),(0.11*s,)*3,WHITE)

def face(x,y,z,gap=0.17):
    for sx in (-1,1):
        sphere('Eye',(x+sx*gap,y,z),(0.055,0.03,0.07),BLACK)
        sphere('EyeLight',(x+sx*gap+0.02,y+0.03,z+0.03),(0.018,)*3,WHITE)
        sphere('Cheek',(x+sx*(gap+0.15),y-0.01,z-0.13),(0.065,0.02,0.045),PINK)
    sphere('Mouth',(x,y+0.01,z-0.15),(0.065,0.02,0.035),(0.48,0.20,0.14))

def limbs(x,y,arm_c,leg_c,arm_x=0.5,leg_x=0.24,swing=0.5):
    for sx in (-1,1):
        a=swing*sx
        sphere('Arm',(x+sx*arm_x,y,0.95),(0.11,0.11,0.34),arm_c,rot=(a,0,sx*0.25))
        sphere('Leg',(x+sx*leg_x,y+math.sin(-a)*0.22,0.32),(0.13,0.13,0.32),leg_c,rot=(-a,0,0))
        sphere('Foot',(x+sx*leg_x,y+math.sin(-a)*0.42+0.08,0.07),(0.13,0.19,0.07),leg_c)

def runner(x,y,typ,scale=1.0,swing=0.5):
    # body center z=0.95*scale approx; build at scale by scaling offsets
    s=scale
    def S(v): return v*s
    if typ==1: # coach
        sphere('Torso',(x,y,S(0.90)),(S(0.39),S(0.29),S(0.52)),BLACK)
        sphere('Chest',(x,y+S(0.16),S(1.17)),(S(0.28),S(0.20),S(0.21)),YELLOW)
        sphere('Head',(x,y,S(1.67)),(S(0.31),S(0.29),S(0.33)),YELLOW)
        sphere('Muzzle',(x,y+S(0.26),S(1.53)),(S(0.17),S(0.13),S(0.13)),CREAM)
        face(x,y+S(0.28),S(1.75),S(0.14)); santa_hat(x,y,S(2.02),s)
        limbs(x,y,YELLOW,BLACK,S(0.48),S(0.22),swing)
    elif typ==2: # girl
        sphere('Torso',(x,y,S(0.70)),(S(0.30),S(0.25),S(0.34)),YELLOW)
        sphere('Belly',(x,y+S(0.20),S(0.62)),(S(0.19),S(0.13),S(0.23)),CREAM)
        sphere('Hair',(x,y-S(0.07),S(1.42)),(S(0.32),S(0.28),S(0.30)),BLACK)
        sphere('Head',(x,y+S(0.10),S(1.30)),(S(0.28),S(0.24),S(0.28)),YELLOW)
        face(x,y+S(0.33),S(1.32),S(0.14)); santa_hat(x,y,S(1.66),s*0.95)
        limbs(x,y,YELLOW,YELLOW,S(0.34),S(0.16),swing)
    elif typ==3: # mouse
        mc=(0.97,0.81,0.25)
        sphere('Torso',(x,y,S(0.76)),(S(0.33),S(0.28),S(0.38)),mc)
        sphere('Belly',(x,y+S(0.22),S(0.68)),(S(0.22),S(0.14),S(0.26)),CREAM)
        for sx in (-1,1):
            sphere('Ear',(x+sx*S(0.31),y,S(1.72)),(S(0.17),S(0.06),S(0.17)),mc)
            sphere('InnerEar',(x+sx*S(0.31),y+S(0.05),S(1.72)),(S(0.11),S(0.03),S(0.11)),PINK)
        sphere('Head',(x,y,S(1.45)),(S(0.31),S(0.26),S(0.28)),mc)
        face(x,y+S(0.26),S(1.49),S(0.14)); santa_hat(x,y,S(1.80),s)
        limbs(x,y,mc,mc,S(0.38),S(0.18),swing)
    elif typ==4: # egg
        ec=(0.95,0.89,0.68)
        sphere('Torso',(x,y,S(0.62)),(S(0.27),S(0.23),S(0.36)),ec)
        face(x,y+S(0.22),S(0.82),S(0.11)); santa_hat(x,y,S(1.08),s*0.8)
        limbs(x,y,ec,ec,S(0.30),S(0.15),swing)
    else: # fat dragon
        sphere('Torso',(x,y,S(0.87)),(S(0.46),S(0.39),S(0.50)),YELLOW)
        sphere('Belly',(x,y+S(0.28),S(0.75)),(S(0.30),S(0.18),S(0.36)),CREAM)
        for sx in (-1,1):
            sphere('Wing',(x+sx*S(0.52),y-S(0.30),S(1.17)),(S(0.30),S(0.05),S(0.20)),CREAM,
                   rot=(0,sx*0.4,sx*0.3))
            cone('Horn',(x+sx*S(0.26),y,S(2.12)),S(0.09),S(0.34),CREAM,rot=(0,sx*0.28,0))
        sphere('Tail',(x,y-S(0.55),S(0.42)),(S(0.14),S(0.38),S(0.14)),YELLOW,rot=(0.5,0,0))
        sphere('Head',(x,y,S(1.69)),(S(0.39),S(0.34),S(0.36)),YELLOW)
        sphere('Muzzle',(x,y+S(0.30),S(1.53)),(S(0.20),S(0.14),S(0.15)),CREAM)
        face(x,y+S(0.33),S(1.75),S(0.17)); santa_hat(x,y,S(2.10),s*1.05)
        limbs(x,y,YELLOW,YELLOW,S(0.50),S(0.24),swing)

names=['竹续还在续','离希烟','爱过她','秋月枫','透明','高希烟','Limbo','Una','小满','阿橘']
def nameplate(text,x,y,z):
    bpy.ops.object.text_add(location=(x,y,z), rotation=(math.radians(90),0,0))
    o=bpy.context.object; o.data.body=text; o.data.size=0.34
    o.data.align_x='CENTER'; o.data.align_y='CENTER'
    o.data.materials.append(mat('namewhite',WHITE))
    # dark backing via extrude shadow is skipped; white on sky/track reads ok

# Formation: 45 runners, 5 lanes
types=[]
for i in range(45):
    v=random.random()
    types.append(0 if v<0.52 else 1 if v<0.72 else 2 if v<0.84 else 3 if v<0.94 else 4)
for i in range(45):
    lane=i%5; row=i//5
    x=(lane-2)*1.55; y=-row*1.75
    runner(x,y,types[i],1.0,swing=math.sin(i*1.7)*0.55)
    if row<2:
        nameplate(names[i%len(names)],x,y,2.45)

# Featured coach front-center dancing (like reference frame)
runner(0,2.4,1,1.3,swing=0.9)
nameplate('竹续还在续',0,2.4,3.15)

# Sun
bpy.ops.object.light_add(type='SUN', location=(6,6,12))
sun=bpy.context.object; sun.data.energy=3.2
sun.rotation_euler=(math.radians(52),0,math.radians(-32))

# Camera: Wide mode from CameraDirector.cs
bpy.ops.object.camera_add(location=(5.4,10.5,4.6))
cam=bpy.context.object; scene.camera=cam
cam.data.lens=42
direction=Vector((-0.4,-7,0.9))-Vector((5.4,10.5,4.6))
cam.rotation_euler=direction.to_track_quat('-Z','Y').to_euler()

bpy.ops.render.render(write_still=True)
print('RENDER DONE')
