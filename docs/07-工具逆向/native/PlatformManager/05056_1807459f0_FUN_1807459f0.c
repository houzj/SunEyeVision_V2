
undefined8 FUN_1807459f0(longlong *param_1)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  int *piVar3;
  undefined8 uVar4;
  int iVar5;
  code *pcStack_28;
  int *piStack_20;
  undefined8 uStack_18;
  
  piVar3 = (int *)*param_1;
  FUN_1807432b0();
  if (piVar3 == (int *)0x0) {
    iVar5 = 0x16;
  }
  else {
    iVar5 = FUN_180742200(piVar3 + 2);
    if (iVar5 == 0) {
      if (*param_1 == 0) {
        FUN_1807427e0(piVar3 + 2);
        piVar3 = (int *)_errno();
        iVar5 = 0x16;
        goto code_r0x000180745a1e;
      }
      *piVar3 = *piVar3 + -1;
      iVar5 = *piVar3;
      FUN_1807427e0(piVar3 + 2);
      puVar1 = puRam0000000180878b50;
      if (-1 < iVar5) {
        return 0;
      }
      pcStack_28 = FUN_180744f00;
      piStack_20 = piVar3;
      if (puRam0000000180878b50 == (undefined4 *)0x0) {
        uVar4 = 0;
      }
      else {
        uVar2 = GetLastError();
        uVar4 = TlsGetValue(*puVar1);
        SetLastError(uVar2);
      }
      uStack_18 = uVar4;
      FUN_1807430f0(puRam0000000180878b50,&pcStack_28);
      iVar5 = FUN_180743f20(*(undefined8 *)(piVar3 + 4),0xffffffff);
      FUN_180744960(iVar5);
      if (iVar5 == 0) {
        return 0;
      }
    }
  }
  piVar3 = (int *)_errno();
code_r0x000180745a1e:
  *piVar3 = iVar5;
  return 0xffffffff;
}

