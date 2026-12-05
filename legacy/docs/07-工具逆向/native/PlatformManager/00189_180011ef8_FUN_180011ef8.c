
ulonglong FUN_180011ef8(int *param_1,undefined2 *param_2,int param_3)

{
  uint uVar1;
  ulonglong uVar2;
  undefined2 *puVar3;
  undefined2 *puVar4;
  int iVar5;
  uint auStackX_18 [4];
  int aiStack_38 [2];
  int iStack_30;
  
  if (param_3 - 2U < 0x3f) {
    if (*param_1 == 0) {
      *param_2 = 0x30;
    }
    else {
      uVar2 = FUN_18000f1b8(aiStack_38,param_1);
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      puVar4 = param_2;
      if (iStack_30 == 1) {
        iStack_30 = 0;
        puVar4 = (undefined2 *)((longlong)param_2 + 1);
        *(undefined1 *)param_2 = 0x2d;
      }
      iVar5 = 0;
      puVar3 = puVar4;
      while (aiStack_38[0] != 0) {
        uVar1 = FUN_18000e58c(aiStack_38,param_3,aiStack_38,auStackX_18);
        if (uVar1 != 0) {
          FUN_18000db54(aiStack_38);
          return (ulonglong)uVar1;
        }
        iVar5 = iVar5 + 1;
        *(undefined1 *)puVar3 = *(undefined1 *)((ulonglong)auStackX_18[0] + lRam0000000180853570);
        puVar3 = (undefined2 *)((longlong)puVar3 + 1);
      }
      func_0x00018001202c(puVar4,iVar5);
      *(undefined1 *)puVar3 = 0;
      FUN_18000db54(aiStack_38);
    }
    uVar2 = 0;
  }
  else {
    uVar2 = 0xfffffffd;
  }
  return uVar2;
}

