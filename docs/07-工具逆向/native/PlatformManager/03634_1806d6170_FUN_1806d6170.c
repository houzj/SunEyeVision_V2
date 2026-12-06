
undefined8 FUN_1806d6170(longlong param_1,undefined8 *param_2)

{
  longlong *plVar1;
  undefined8 uVar2;
  int iVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  longlong alStackX_8 [4];
  longlong lStack_18;
  undefined8 uStack_10;
  
  plVar1 = *(longlong **)(*(longlong *)(param_1 + 0x10) + 0x98);
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  lStack_18 = param_1;
  uStack_10 = param_2;
  FUN_1806e3a00(plVar1,alStackX_8,&lStack_18);
  iVar3 = iRam000000018085cdd0;
  uVar4 = uRam000000018085cdd8;
  uVar5 = uRam000000018085cddc;
  if ((alStackX_8[0] != *plVar1) && ((int *)(alStackX_8[0] + 0x20) != (int *)0x0)) {
    iVar3 = *(int *)(alStackX_8[0] + 0x20);
    uVar4 = *(undefined4 *)(alStackX_8[0] + 0x28);
    uVar5 = *(undefined4 *)(alStackX_8[0] + 0x2c);
  }
  if (iVar3 != 5) {
    uStack_10 = (undefined8 *)CONCAT44(uRam000000018085cddc,uRam000000018085cdd8);
    uVar2 = 0;
    if (iRam000000018085cdd0 != 0) {
      uVar2 = uStack_10;
    }
    return uVar2;
  }
  uStack_10 = (undefined8 *)CONCAT44(uVar5,uVar4);
  return uStack_10;
}

