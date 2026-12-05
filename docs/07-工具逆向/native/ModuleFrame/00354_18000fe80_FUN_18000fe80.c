
undefined8 FUN_18000fe80(longlong param_1,undefined8 param_2)

{
  longlong lVar1;
  
  FUN_18000fb90();
  lVar1 = *(longlong *)(param_1 + 0x10);
  if (*(int *)(lVar1 + 0x78) == *(int *)(lVar1 + 0x7c)) {
    FUN_18000efb0(lVar1 + 0x78,*(int *)(lVar1 + 0x7c) + 1);
  }
  *(undefined8 *)(*(longlong *)(lVar1 + 0x80) + 8 + (longlong)*(int *)(lVar1 + 0x78) * 8) = param_2;
  *(int *)(lVar1 + 0x78) = *(int *)(lVar1 + 0x78) + 1;
  return 0;
}

