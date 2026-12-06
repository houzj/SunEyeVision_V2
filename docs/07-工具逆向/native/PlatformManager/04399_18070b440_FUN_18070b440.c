
undefined8 *
FUN_18070b440(undefined8 param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined *puStack_20;
  code *pcStack_18;
  undefined1 uStack_10;
  
  if (lRam000000018085cf28 != 2) {
    puStack_20 = &UNK_180761e68;
    pcStack_18 = FUN_180719490;
    uStack_10 = 0;
    FUN_1806c0250(0x18085cf28,&puStack_20,param_3,param_4,0xfffffffffffffffe);
    func_0x0001806e5570(&puStack_20);
  }
  *param_2 = uRam000000018085cf58;
  param_2[1] = uRam000000018085cf60;
  return param_2;
}

