
undefined8 FUN_18000fee0(longlong param_1,int param_2,undefined8 *param_3,int *param_4)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  if (param_2 < 0) {
    return 0xe0000014;
  }
  lVar2 = *(longlong *)(param_1 + 0x10);
  if (lVar2 == 0) {
    return 0xe0000314;
  }
  iVar1 = *(int *)(lVar2 + 0x78);
  *param_4 = iVar1;
  if (iVar1 <= param_2) {
    uVar3 = 0xe0000014;
    if (iVar1 == 0) {
      uVar3 = 0xe0000314;
    }
    return uVar3;
  }
  *param_3 = *(undefined8 *)(*(longlong *)(lVar2 + 0x80) + 8 + (longlong)param_2 * 8);
  return 0;
}

