
void FUN_1800f16a0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  void *pvVar3;
  
  pvVar3 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x1000000000000000) {
      pvVar3 = operator_new(param_2 << 4);
      if (pvVar3 != (void *)0x0) goto LAB_1800f16e7;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1800f16e7:
  FUN_1800f3b10(*param_1,param_1[1],pvVar3);
  lVar1 = *param_1;
  lVar2 = param_1[1];
  if (lVar1 != 0) {
    FUN_180093600();
    operator_delete((void *)*param_1);
  }
  *param_1 = (longlong)pvVar3;
  param_1[1] = (lVar2 - lVar1 & 0xfffffffffffffff0U) + (longlong)pvVar3;
  param_1[2] = (longlong)(param_2 * 0x10 + (longlong)pvVar3);
  return;
}

