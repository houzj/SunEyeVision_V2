
void FUN_1800e86f0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  void *pvVar3;
  
  pvVar3 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x400000000000000) {
      pvVar3 = operator_new(param_2 << 6);
      if (pvVar3 != (void *)0x0) goto LAB_1800e8737;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1800e8737:
  FUN_1800e87a0(*param_1,param_1[1],pvVar3);
  lVar1 = *param_1;
  lVar2 = param_1[1];
  if (lVar1 != 0) {
    FUN_1800c6000();
    operator_delete((void *)*param_1);
  }
  *param_1 = (longlong)pvVar3;
  param_1[1] = (lVar2 - lVar1 & 0xffffffffffffffc0U) + (longlong)pvVar3;
  param_1[2] = (longlong)(param_2 * 0x40 + (longlong)pvVar3);
  return;
}

