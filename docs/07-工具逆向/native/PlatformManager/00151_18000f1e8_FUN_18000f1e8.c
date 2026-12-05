
undefined4 FUN_18000f1e8(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  longlong lVar2;
  longlong *plVar3;
  int iVar4;
  longlong lStackX_8;
  longlong alStackX_10 [3];
  
  iVar4 = 0;
  if (param_1 != 0) {
    plVar3 = &lStackX_8;
    lStackX_8 = param_1;
    alStackX_10[0] = param_2;
    alStackX_10[1] = param_3;
    alStackX_10[2] = param_4;
    do {
      iVar1 = FUN_18000f16c();
      if (iVar1 != 0) {
        if (iVar4 != 0) {
          plVar3 = &lStackX_8;
          lVar2 = lStackX_8;
          do {
            FUN_18000db54(lVar2);
            plVar3 = plVar3 + 1;
            iVar4 = iVar4 + -1;
            lVar2 = *plVar3;
          } while (iVar4 != 0);
        }
        return 0xfffffffe;
      }
      plVar3 = plVar3 + 1;
      iVar4 = iVar4 + 1;
    } while (*plVar3 != 0);
  }
  return 0;
}

