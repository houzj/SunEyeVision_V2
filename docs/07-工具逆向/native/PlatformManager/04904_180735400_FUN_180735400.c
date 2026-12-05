
undefined8 * FUN_180735400(undefined8 *param_1)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)func_0x000180745d1e(0x40);
  if (puVar1 == (undefined8 *)0x0) {
    __Xbad_alloc_std__YAXXZ();
  }
  *puVar1 = *param_1;
  if (puVar1 + 1 != (undefined8 *)0x0) {
    puVar1[1] = *param_1;
  }
  if (puVar1 + 2 != (undefined8 *)0x0) {
    puVar1[2] = *param_1;
  }
  return puVar1;
}

