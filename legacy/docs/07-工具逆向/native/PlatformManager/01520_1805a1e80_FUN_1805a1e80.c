
undefined8 FUN_1805a1e80(undefined8 param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  
  if ((*(longlong *)(param_2 + 0x18) - *(ulonglong *)(param_2 + 0x10) <
       *(ulonglong *)(param_3 + 0x10)) &&
     (*(ulonglong *)(param_2 + 0x10) <=
      *(longlong *)(param_3 + 0x18) - *(ulonglong *)(param_3 + 0x10))) {
    uVar1 = FUN_180596f80(param_3,0,param_2,0,0xffffffffffffffff);
  }
  else {
    uVar1 = FUN_180581d00(param_2,param_3,0,0xffffffffffffffff);
  }
  FUN_180581460(param_1,uVar1);
  return param_1;
}

