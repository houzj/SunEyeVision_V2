
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_1801837b0(longlong param_1,undefined8 *param_2)

{
  longlong *plVar1;
  int iVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  longlong local_res8 [4];
  longlong local_18;
  undefined8 uStack_10;
  
  plVar1 = *(longlong **)(*(longlong *)(param_1 + 0x10) + 0x98);
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  local_18 = param_1;
  uStack_10 = param_2;
  FUN_180191fd0(plVar1,local_res8,&local_18);
  iVar2 = _DAT_1802b1588;
  uVar3 = uRam00000001802b1590;
  uVar4 = uRam00000001802b1594;
  if ((local_res8[0] != *plVar1) && ((int *)(local_res8[0] + 0x20) != (int *)0x0)) {
    iVar2 = *(int *)(local_res8[0] + 0x20);
    uVar3 = *(undefined4 *)(local_res8[0] + 0x28);
    uVar4 = *(undefined4 *)(local_res8[0] + 0x2c);
  }
  if (iVar2 == 2) {
    uStack_10 = (undefined8 *)CONCAT44(uVar4,uVar3);
    iVar2 = 2;
  }
  else {
    uStack_10 = (undefined8 *)CONCAT44(uRam00000001802b1594,uRam00000001802b1590);
    iVar2 = _DAT_1802b1588;
  }
  if ((iVar2 == 0) || (*(char *)((longlong)uStack_10 + 0x44) != '\0')) {
    uStack_10 = (undefined8 *)0x0;
  }
  return uStack_10;
}

