
ulonglong FUN_18001065c(undefined8 param_1,undefined8 param_2,undefined4 *param_3)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  ulonglong uVar5;
  undefined1 auStack_68 [24];
  undefined1 auStack_50 [24];
  undefined1 auStack_38 [32];
  
  *param_3 = 0;
  iVar1 = func_0x00018000dc08(param_2,1);
  if (iVar1 != 1) {
    return 0xfffffffd;
  }
  uVar5 = FUN_18000f1b8(auStack_50,param_1);
  if ((int)uVar5 != 0) {
    return uVar5;
  }
  iVar1 = 1;
  uVar2 = FUN_180011038(auStack_50,1,auStack_50);
  uVar5 = (ulonglong)uVar2;
  if (uVar2 != 0) goto code_r0x0001800107cf;
  uVar2 = FUN_18000f1b8(auStack_38,auStack_50);
  uVar5 = (ulonglong)uVar2;
  if (uVar2 != 0) goto code_r0x0001800107cf;
  iVar3 = func_0x00018000dc84(auStack_38);
  uVar2 = FUN_18000e308(auStack_38,iVar3,auStack_38,0);
  uVar5 = (ulonglong)uVar2;
  if (uVar2 == 0) {
    uVar2 = FUN_18000f16c(auStack_68);
    uVar5 = (ulonglong)uVar2;
    if (uVar2 == 0) {
      uVar2 = FUN_18000e85c(param_2,auStack_38,param_1,auStack_68);
      uVar5 = (ulonglong)uVar2;
      if (uVar2 == 0) {
        iVar4 = func_0x00018000dc08(auStack_68,1);
        if ((iVar4 != 0) && (iVar4 = func_0x00018000dbdc(auStack_68,auStack_50), iVar4 != 0)) {
          if (0 < iVar3 + -1) {
            do {
              iVar4 = func_0x00018000dbdc(auStack_68,auStack_50);
              if (iVar4 == 0) break;
              uVar2 = FUN_180010f5c(auStack_68,param_1,auStack_68);
              uVar5 = (ulonglong)uVar2;
              if ((uVar2 != 0) || (iVar4 = func_0x00018000dc08(auStack_68,1), iVar4 == 0))
              goto code_r0x0001800107bd;
              iVar1 = iVar1 + 1;
            } while (iVar1 <= iVar3 + -1);
          }
          iVar1 = func_0x00018000dbdc(auStack_68,auStack_50);
          if (iVar1 != 0) goto code_r0x0001800107bd;
        }
        *param_3 = 1;
      }
code_r0x0001800107bd:
      FUN_18000db54(auStack_68);
    }
  }
  FUN_18000db54(auStack_38);
code_r0x0001800107cf:
  FUN_18000db54(auStack_50);
  return uVar5;
}

