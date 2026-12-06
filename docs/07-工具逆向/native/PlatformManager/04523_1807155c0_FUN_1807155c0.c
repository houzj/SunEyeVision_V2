
undefined8 *
FUN_1807155c0(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = (undefined8 *)func_0x000180745d1e(0x50);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_18076d838;
    FUN_18072ea50(puVar1 + 1);
    puVar1[4] = 0;
    puVar1[6] = 0;
    puVar1[7] = 0;
    puVar1[8] = 0;
    puVar1[5] = 0;
    *(undefined2 *)(puVar1 + 9) = 0;
  }
  if (param_2 != 0) {
    func_0x000180706240(param_2,puVar1,param_3,param_4,uVar2);
  }
  return puVar1;
}

