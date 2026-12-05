
undefined8
FUN_180012f40(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 *puVar2;
  int iVar3;
  undefined8 **ppuVar4;
  undefined8 *puStackX_8;
  undefined8 *apuStackX_10 [3];
  
  iVar3 = 0;
  if (param_1 != (undefined8 *)0x0) {
    ppuVar4 = &puStackX_8;
    puStackX_8 = param_1;
    apuStackX_10[0] = (undefined8 *)param_2;
    apuStackX_10[1] = (undefined8 *)param_3;
    apuStackX_10[2] = (undefined8 *)param_4;
    do {
      iVar1 = FUN_180012b5c();
      if (iVar1 != 0) {
        if (iVar3 != 0) {
          ppuVar4 = &puStackX_8;
          puVar2 = puStackX_8;
          do {
            FUN_180012bb0(*puVar2);
            ppuVar4 = ppuVar4 + 1;
            iVar3 = iVar3 + -1;
            puVar2 = *ppuVar4;
          } while (iVar3 != 0);
        }
        return 0xd;
      }
      ppuVar4 = ppuVar4 + 1;
      iVar3 = iVar3 + 1;
    } while (*ppuVar4 != (undefined8 *)0x0);
  }
  return 0;
}

