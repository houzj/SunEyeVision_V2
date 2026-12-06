
undefined8 FUN_18000fd90(longlong param_1,int param_2,undefined4 *param_3,int *param_4)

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
  iVar1 = *(int *)(lVar2 + 0x40);
  *param_4 = iVar1;
  if (iVar1 <= param_2) {
    uVar3 = 0xe0000014;
    if (iVar1 == 0) {
      uVar3 = 0xe0000314;
    }
    return uVar3;
  }
  *param_3 = *(undefined4 *)(*(longlong *)(lVar2 + 0x48) + 8 + (longlong)param_2 * 4);
  return 0;
}

