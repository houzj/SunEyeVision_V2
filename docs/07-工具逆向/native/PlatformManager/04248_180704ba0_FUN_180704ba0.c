
undefined8 FUN_180704ba0(undefined8 param_1,longlong param_2,undefined8 *param_3)

{
  int iVar1;
  
  iVar1 = FUN_1805b2b90(param_2,param_3);
  if (iVar1 == 0) {
    return 1;
  }
  if ((*(ulonglong *)(param_2 + 0x10) <= (ulonglong)param_3[2]) &&
     (iVar1 = FUN_1806a7c00(param_3,0,*(ulonglong *)(param_2 + 0x10),param_2,0,0xffffffffffffffff),
     iVar1 == 0)) {
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    if (*(char *)((longlong)param_3 + *(longlong *)(param_2 + 0x10)) == '.') {
      return 1;
    }
  }
  return 0;
}

