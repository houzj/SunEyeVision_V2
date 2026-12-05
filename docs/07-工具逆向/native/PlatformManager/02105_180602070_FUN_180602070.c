
undefined8 FUN_180602070(longlong *param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  lVar1 = CreateEventW(0,0,0,0);
  uVar2 = 0;
  *param_1 = lVar1;
  if (lVar1 == 0) {
    uVar2 = 0xe0000002;
  }
  return uVar2;
}

