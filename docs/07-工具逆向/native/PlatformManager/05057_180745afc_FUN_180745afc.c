
void FUN_180745afc(undefined8 param_1)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)func_0x000180745d1e(0x10);
  if (puVar1 != (undefined8 *)0x0) {
    puVar1[1] = param_1;
    *puVar1 = puRam0000000180878bb0;
  }
  puRam0000000180878bb0 = puVar1;
  return;
}

