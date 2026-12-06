
undefined8 * FUN_1806d5a70(longlong param_1,undefined8 *param_2)

{
  longlong *plVar1;
  int iVar2;
  undefined4 uVar3;
  undefined4 uVar4;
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
  iVar2 = iRam000000018085cdd0;
  uVar3 = uRam000000018085cdd8;
  uVar4 = uRam000000018085cddc;
  if ((alStackX_8[0] != *plVar1) && ((int *)(alStackX_8[0] + 0x20) != (int *)0x0)) {
    iVar2 = *(int *)(alStackX_8[0] + 0x20);
    uVar3 = *(undefined4 *)(alStackX_8[0] + 0x28);
    uVar4 = *(undefined4 *)(alStackX_8[0] + 0x2c);
  }
  if (iVar2 == 2) {
    uStack_10 = (undefined8 *)CONCAT44(uVar4,uVar3);
    iVar2 = 2;
  }
  else {
    uStack_10 = (undefined8 *)CONCAT44(uRam000000018085cddc,uRam000000018085cdd8);
    iVar2 = iRam000000018085cdd0;
  }
  if ((iVar2 == 0) || (*(char *)((longlong)uStack_10 + 0x44) != '\0')) {
    uStack_10 = (undefined8 *)0x0;
  }
  return uStack_10;
}

