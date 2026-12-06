
undefined8 *
FUN_180715730(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = (undefined8 *)func_0x000180745d1e(0x58);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    *puVar1 = &UNK_18076d0b8;
    puVar1[1] = 0;
    FUN_180717880(puVar1);
  }
  if (param_2 != 0) {
    func_0x000180706240(param_2,puVar1,param_3,param_4,uVar2);
  }
  return puVar1;
}

