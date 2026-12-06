
undefined8 FUN_180010250(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  
  FUN_18000fb90();
  lVar1 = FUN_180007330(*(undefined8 *)(param_1 + 0x10));
  FUN_18000fae0(lVar1,param_2,param_3);
  *(uint *)(lVar1 + 0x10) = *(uint *)(lVar1 + 0x10) | 1;
  *(int *)(lVar1 + 0x20) = (int)param_3;
  return 0;
}

