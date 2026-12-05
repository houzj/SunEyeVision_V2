
ulonglong FUN_180744250(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  int *piVar1;
  undefined4 *puVar2;
  int iVar3;
  undefined4 uVar4;
  ulonglong uVar5;
  uint *puVar6;
  undefined8 uVar7;
  uint auStackX_8 [2];
  undefined8 uStack_48;
  int *piStack_40;
  uint *puStack_38;
  code *pcStack_30;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  uVar7 = 0;
  auStackX_8[0] = 0;
  if ((param_1 == (longlong *)0x0) || (*param_1 == 0)) {
    return 0x16;
  }
  if (*param_1 == -1) {
    uVar5 = FUN_180744120();
    auStackX_8[0] = (uint)uVar5;
    if ((uVar5 & 0xffffffef) != 0) {
      return uVar5;
    }
  }
  piVar1 = (int *)*param_1;
  iVar3 = FUN_1807459f0(piVar1 + 6);
  if (iVar3 == 0) {
    *piVar1 = *piVar1 + 1;
    iVar3 = FUN_180745730(piVar1 + 6);
    puVar2 = puRam0000000180878b50;
    if (iVar3 == 0) {
      puStack_38 = auStackX_8;
      pcStack_30 = FUN_1807444f0;
      puStack_28 = &uStack_48;
      uStack_48 = param_2;
      piStack_40 = piVar1;
      if (puRam0000000180878b50 != (undefined4 *)0x0) {
        uVar4 = GetLastError();
        uVar7 = TlsGetValue(*puVar2);
        SetLastError(uVar4);
      }
      uStack_20 = uVar7;
      FUN_1807430f0(puRam0000000180878b50,&pcStack_30);
      auStackX_8[0] = FUN_1807427e0(param_2);
      if ((auStackX_8[0] == 0) && (iVar3 = FUN_1807458b0(piVar1 + 4,param_3), iVar3 != 0)) {
        puVar6 = (uint *)_errno();
        auStackX_8[0] = *puVar6;
      }
      FUN_180744960(1);
      goto code_r0x0001807442c7;
    }
  }
  puVar6 = (uint *)_errno();
  auStackX_8[0] = *puVar6;
code_r0x0001807442c7:
  return (ulonglong)auStackX_8[0];
}

