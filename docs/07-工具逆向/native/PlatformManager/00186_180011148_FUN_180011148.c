
ulonglong FUN_180011148(undefined8 param_1,undefined1 *param_2)

{
  uint uVar1;
  ulonglong uVar2;
  undefined1 *puVar3;
  int iVar4;
  int aiStack_28 [4];
  undefined1 *puStack_18;
  
  uVar2 = FUN_18000f1b8(aiStack_28,param_1);
  if ((int)uVar2 == 0) {
    iVar4 = 0;
    puVar3 = param_2;
    do {
      if (aiStack_28[0] == 0) {
        func_0x00018001202c(param_2,iVar4);
        uVar2 = 0;
        break;
      }
      iVar4 = iVar4 + 1;
      *puVar3 = *puStack_18;
      puVar3 = puVar3 + 1;
      uVar1 = FUN_18000e308(aiStack_28,8,aiStack_28);
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 == 0);
    FUN_18000db54(aiStack_28);
  }
  return uVar2;
}

