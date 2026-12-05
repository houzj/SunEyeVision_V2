
void FUN_1806d4380(void)

{
  longlong lVar1;
  
  if (puRam000000018085cda0 != (undefined8 *)0x0) {
    (**(code **)*puRam000000018085cda0)(puRam000000018085cda0,1);
  }
  lVar1 = lRam000000018085cda8;
  puRam000000018085cda0 = (undefined8 *)0x0;
  if (lRam000000018085cda8 != 0) {
    FUN_1806c7ac0(lRam000000018085cda8);
    func_0x000180745cac(lVar1);
  }
  lRam000000018085cda8 = 0;
  return;
}

