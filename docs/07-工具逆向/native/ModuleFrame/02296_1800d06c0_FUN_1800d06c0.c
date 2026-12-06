
void FUN_1800d06c0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  void *pvVar2;
  longlong lVar3;
  longlong lVar4;
  
  pvVar2 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x555555555555556) {
      pvVar2 = operator_new(param_2 * 0x30);
      if (pvVar2 != (void *)0x0) goto LAB_1800d0708;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1800d0708:
  FUN_1800d3030(*param_1,param_1[1],pvVar2);
  lVar1 = *param_1;
  lVar3 = param_1[1] - lVar1;
  lVar4 = lVar3 / 6 + (lVar3 >> 0x3f);
  if (lVar1 != 0) {
    FUN_1800d0630(lVar3,lVar1);
    operator_delete((void *)*param_1);
  }
  *param_1 = (longlong)pvVar2;
  param_1[2] = (longlong)(param_2 * 0x30 + (longlong)pvVar2);
  param_1[1] = (longlong)(((lVar4 >> 3) - (lVar4 >> 0x3f)) * 0x30 + (longlong)pvVar2);
  return;
}

