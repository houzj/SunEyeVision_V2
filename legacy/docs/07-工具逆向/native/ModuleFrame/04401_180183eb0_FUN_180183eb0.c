
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_180183eb0(longlong param_1,undefined8 *param_2)

{
  longlong *plVar1;
  undefined8 uVar2;
  int iVar3;
  undefined4 uVar4;
  undefined4 uVar5;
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
  iVar3 = _DAT_1802b1588;
  uVar4 = uRam00000001802b1590;
  uVar5 = uRam00000001802b1594;
  if ((local_res8[0] != *plVar1) && ((int *)(local_res8[0] + 0x20) != (int *)0x0)) {
    iVar3 = *(int *)(local_res8[0] + 0x20);
    uVar4 = *(undefined4 *)(local_res8[0] + 0x28);
    uVar5 = *(undefined4 *)(local_res8[0] + 0x2c);
  }
  if (iVar3 != 5) {
    uStack_10 = (undefined8 *)CONCAT44(uRam00000001802b1594,uRam00000001802b1590);
    uVar2 = 0;
    if (_DAT_1802b1588 != 0) {
      uVar2 = uStack_10;
    }
    return uVar2;
  }
  uStack_10 = (undefined8 *)CONCAT44(uVar5,uVar4);
  return uStack_10;
}

