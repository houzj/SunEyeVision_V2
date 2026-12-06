
uint FUN_180002c38(undefined8 *param_1)

{
  int iVar1;
  uint uVar2;
  
  if (param_1 == (undefined8 *)0x0) {
    uVar2 = 0xcb020001;
  }
  else {
    iVar1 = ReleaseSemaphore(*param_1,1);
    uVar2 = ~-(uint)(iVar1 != 0) & 0xcb021000;
  }
  return uVar2;
}

