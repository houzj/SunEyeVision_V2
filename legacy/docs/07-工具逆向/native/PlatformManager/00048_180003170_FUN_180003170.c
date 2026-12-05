
undefined8 FUN_180003170(undefined8 *param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined4 auStackX_8 [2];
  
  auStackX_8[0] = 0;
  if (param_1 == (undefined8 *)0x0) {
    uVar3 = 1;
  }
  else {
    iVar1 = func_0x000180746994(0,auStackX_8);
    if (iVar1 == 0x6f) {
      lVar2 = func_0x0001807466ac(1,auStackX_8[0]);
      iVar1 = func_0x000180746994(lVar2,auStackX_8);
      if (iVar1 == 0) {
        uVar3 = func_0x0001807466ac(1,0xa0);
        *param_1 = uVar3;
        iVar1 = FUN_1800030b0(uVar3,lVar2);
      }
      if (lVar2 != 0) {
        func_0x00018074608e(lVar2);
      }
      uVar3 = func_0x000180003018(iVar1);
    }
    else {
      uVar3 = 6;
    }
  }
  return uVar3;
}

