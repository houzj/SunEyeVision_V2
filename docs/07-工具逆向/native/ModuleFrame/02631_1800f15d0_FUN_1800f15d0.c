
void FUN_1800f15d0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  void *pvVar2;
  longlong lVar3;
  longlong lVar4;
  
  pvVar2 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0xaaaaaaaaaaaaaab) {
      pvVar2 = operator_new(param_2 * 0x18);
      if (pvVar2 != (void *)0x0) goto LAB_1800f1618;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1800f1618:
  FUN_1800f3a30(*param_1,param_1[1],pvVar2);
  lVar1 = *param_1;
  lVar3 = param_1[1] - lVar1;
  lVar4 = lVar3 / 6 + (lVar3 >> 0x3f);
  if (lVar1 != 0) {
    FUN_180093590(lVar3,lVar1);
    operator_delete((void *)*param_1);
  }
  *param_1 = (longlong)pvVar2;
  param_1[2] = (longlong)((longlong)pvVar2 + param_2 * 0x18);
  param_1[1] = (longlong)((longlong)pvVar2 + ((lVar4 >> 2) - (lVar4 >> 0x3f)) * 0x18);
  return;
}

