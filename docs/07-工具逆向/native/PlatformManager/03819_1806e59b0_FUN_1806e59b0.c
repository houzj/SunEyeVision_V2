
void FUN_1806e59b0(void)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  puRam000000018085cdf8 = (undefined8 *)func_0x000180745d1e(0x18);
  if (puRam000000018085cdf8 != (undefined8 *)0x0) {
    *puRam000000018085cdf8 = 0;
    puRam000000018085cdf8[1] = 0;
    puRam000000018085cdf8[2] = 0;
  }
  puVar1 = (undefined8 *)func_0x000180745d1e(8);
  if (puVar1 == (undefined8 *)0x0) {
    puRam000000018085ce00 = (undefined8 *)0x0;
  }
  else {
    uVar2 = func_0x000180745d1e(0x28);
    *puVar1 = uVar2;
    InitializeCriticalSection(uVar2);
    puRam000000018085ce00 = puVar1;
  }
  return;
}

