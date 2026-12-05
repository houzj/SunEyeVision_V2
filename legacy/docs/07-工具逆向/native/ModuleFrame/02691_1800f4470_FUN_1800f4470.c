
undefined8 FUN_1800f4470(longlong *param_1,int param_2,undefined8 param_3)

{
  longlong lVar1;
  int iVar2;
  undefined8 uVar3;
  
  if (param_2 < 0) {
    uVar3 = 0xe0000014;
  }
  else {
    FUN_18000fb90();
    iVar2 = (**(code **)(*param_1 + 0x18))(param_1);
    if (param_2 < iVar2) {
      *(undefined8 *)(*(longlong *)(param_1[2] + 0x80) + 8 + (longlong)param_2 * 8) = param_3;
    }
    else {
      lVar1 = param_1[2];
      if (*(int *)(lVar1 + 0x78) == *(int *)(lVar1 + 0x7c)) {
        FUN_18000efb0(lVar1 + 0x78,*(int *)(lVar1 + 0x7c) + 1);
      }
      *(undefined8 *)(*(longlong *)(lVar1 + 0x80) + 8 + (longlong)*(int *)(lVar1 + 0x78) * 8) =
           param_3;
      *(int *)(lVar1 + 0x78) = *(int *)(lVar1 + 0x78) + 1;
    }
    uVar3 = 0;
  }
  return uVar3;
}

