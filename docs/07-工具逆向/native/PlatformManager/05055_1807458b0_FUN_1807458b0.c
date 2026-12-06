
undefined8 FUN_1807458b0(longlong *param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 *puVar4;
  undefined8 uVar5;
  int *piVar6;
  int aiStackX_8 [2];
  int *piStack_48;
  int *piStack_40;
  code *pcStack_38;
  int **ppiStack_30;
  undefined8 uStack_28;
  
  piVar6 = (int *)*param_1;
  uVar5 = 0;
  aiStackX_8[0] = 0;
  FUN_1807432b0();
  if (param_2 == 0) {
    uVar2 = 0xffffffff;
  }
  else {
    uVar2 = FUN_180744c30(param_2);
  }
  aiStackX_8[0] = FUN_180742200(piVar6 + 2);
  if (aiStackX_8[0] == 0) {
    if (*param_1 == 0) {
      FUN_1807427e0(piVar6 + 2);
      puVar4 = (undefined4 *)_errno();
      *puVar4 = 0x16;
      return 0xffffffff;
    }
    *piVar6 = *piVar6 + -1;
    iVar1 = *piVar6;
    FUN_1807427e0(piVar6 + 2);
    puVar4 = puRam0000000180878b50;
    if (iVar1 < 0) {
      piStack_40 = aiStackX_8;
      pcStack_38 = FUN_180744ea0;
      ppiStack_30 = &piStack_48;
      piStack_48 = piVar6;
      if (puRam0000000180878b50 != (undefined4 *)0x0) {
        uVar3 = GetLastError();
        uVar5 = TlsGetValue(*puVar4);
        SetLastError(uVar3);
      }
      uStack_28 = uVar5;
      FUN_1807430f0(puRam0000000180878b50,&pcStack_38);
      aiStackX_8[0] = FUN_180743f20(*(undefined8 *)(piVar6 + 4),uVar2);
      FUN_180744960(aiStackX_8[0]);
    }
    if (aiStackX_8[0] == 0) {
      return 0;
    }
  }
  piVar6 = (int *)_errno();
  *piVar6 = aiStackX_8[0];
  return 0xffffffff;
}

