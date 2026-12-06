
undefined8 *
FUN_180575f40(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x30);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_1807c5ed0;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    FUN_180575ed0(puVar1);
  }
  if (param_2 != 0) {
    func_0x0001805783e0(param_2,puVar1,param_3,param_4,uVar2);
  }
  return puVar1;
}

