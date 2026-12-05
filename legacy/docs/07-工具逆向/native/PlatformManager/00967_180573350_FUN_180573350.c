
undefined8 *
FUN_180573350(undefined8 param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined *puStack_20;
  code *pcStack_18;
  undefined1 uStack_10;
  
  if (lRam00000001808791e0 != 2) {
    puStack_20 = &UNK_180761e68;
    pcStack_18 = FUN_180571970;
    uStack_10 = 0;
    FUN_1806c0250(0x1808791e0,&puStack_20,param_3,param_4,0xfffffffffffffffe);
    func_0x0001806e5570(&puStack_20);
  }
  *param_2 = uRam00000001808791d0;
  param_2[1] = uRam0000000180879210;
  return param_2;
}

