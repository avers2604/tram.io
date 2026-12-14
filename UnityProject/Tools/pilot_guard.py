"""Detect known experimental integration traces; not a general security scanner."""
PILOT_PATHS=(
 'TRAMIO_PILOT.json',
 'Assets/TramIO/GeometryPilot','Assets/TramIO/JobsPilot','Assets/TramIO/TypographyPilot',
 'Assets/TramIO/Runtime/TramGame.EnhancedInputPilot.cs',
 'Assets/TramIO/Runtime/TramIO.Runtime.asmdef.before-input-pilot.txt',
 'Packages/manifest.before-jobs-pilot.json','Packages/manifest.before-input-pilot.json',
 'Packages/manifest.before-profiler-pilot.json',
)
def pilot_violations(root):
 return ['Experimental pilot trace: '+name for name in PILOT_PATHS if (root/name).exists() or (root/name).is_symlink()]
