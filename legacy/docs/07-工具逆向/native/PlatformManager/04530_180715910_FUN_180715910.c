
undefined8 *
FUN_180715910(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = (undefined8 *)func_0x000180745d1e(0x80);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_18076d538;
    FUN_18072ea50(puVar1 + 1);
    puVar1[4] = 0;
    puVar1[0xc] = 0;
    puVar1[0xd] = 0;
    puVar1[0xe] = 0;
    FUN_1807179e0(puVar1);
  }
  if (param_2 != 0) {
    func_0x000180706240(param_2,puVar1,param_3,param_4,uVar2);
  }
  return puVar1;
}

