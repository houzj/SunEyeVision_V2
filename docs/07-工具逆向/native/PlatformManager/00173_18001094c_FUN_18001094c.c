
ulonglong FUN_18001094c(undefined8 param_1,uint *param_2,undefined8 param_3)

{
  uint uVar1;
  int iVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined1 auStack_38 [32];
  
  uVar3 = *param_2;
  uVar4 = FUN_18000f1b8(auStack_38,param_1);
  if ((int)uVar4 == 0) {
    func_0x000180010e14(auStack_38,uVar3 - 1);
    if (uVar3 < 0x8000001) {
      uVar1 = FUN_1800127b8(auStack_38,param_3,auStack_38,uVar3);
    }
    else {
      uVar1 = FUN_180010134();
    }
    uVar4 = (ulonglong)uVar1;
    if (uVar1 == 0) {
      func_0x000180010e14(auStack_38,uVar3 + 1);
      uVar1 = FUN_18000fe00(param_1,(uVar3 + 1) * 0x1c,param_1);
      uVar4 = (ulonglong)uVar1;
      if (uVar1 == 0) {
        uVar1 = FUN_180012678(auStack_38,param_2,auStack_38,uVar3 + 1);
        uVar4 = (ulonglong)uVar1;
        if (uVar1 == 0) {
          uVar1 = FUN_180010fc4(param_1,auStack_38,param_1);
          uVar4 = (ulonglong)uVar1;
          if (uVar1 == 0) {
            iVar2 = func_0x00018000dc08(param_1,0);
            if (iVar2 != -1) goto code_r0x000180010a66;
            FUN_180010e6c(auStack_38,1);
            uVar3 = FUN_18000fcd8(auStack_38,uVar3 + 1);
            uVar4 = (ulonglong)uVar3;
            if (uVar3 == 0) {
              uVar3 = FUN_18000d988(param_1,auStack_38,param_1);
              while (uVar4 = (ulonglong)uVar3, uVar3 == 0) {
code_r0x000180010a66:
                iVar2 = func_0x00018000dbdc(param_1,param_2);
                if (iVar2 == -1) break;
                uVar3 = FUN_180012a44(param_1,param_2,param_1);
              }
            }
          }
        }
      }
    }
    FUN_18000db54(auStack_38);
  }
  return uVar4;
}

