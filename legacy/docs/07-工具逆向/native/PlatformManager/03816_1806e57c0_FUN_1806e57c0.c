
void FUN_1806e57c0(void)

{
  undefined8 *puVar1;
  
  puVar1 = puRam000000018085cde8;
  if (puRam000000018085cde8 != (undefined8 *)0x0) {
    DeleteCriticalSection(*puRam000000018085cde8);
    func_0x000180745cac(*puVar1);
    func_0x000180745cac(puVar1);
  }
  puRam000000018085cde8 = (undefined8 *)0x0;
  return;
}

