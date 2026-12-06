
void FUN_180035da0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  void *pvVar2;
  longlong lVar3;
  longlong lVar4;
  
  pvVar2 = (void *)0x0;
  if ((param_2 != 0) &&
     ((0x2ecfb9c8695362 < param_2 || (pvVar2 = operator_new(param_2 * 0x578), pvVar2 == (void *)0x0)
      ))) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  FUN_18003add0(*param_1,param_1[1],pvVar2);
  lVar1 = param_1[1];
  lVar4 = *param_1;
  lVar3 = lVar1 - lVar4;
  if (lVar4 != 0) {
    for (; lVar4 != lVar1; lVar4 = lVar4 + 0x578) {
      FUN_18002c780(lVar4);
    }
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)(param_2 * 0x578 + (longlong)pvVar2);
  param_1[1] = (longlong)((lVar3 / 0x578) * 0x578 + (longlong)pvVar2);
  *param_1 = (longlong)pvVar2;
  return;
}

