
void FUN_18006ee20(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  void *pvVar2;
  longlong lVar3;
  ulonglong *puVar4;
  longlong lVar5;
  
  pvVar2 = (void *)0x0;
  if ((param_2 != 0) &&
     ((0x666666666666666 < param_2 || (pvVar2 = operator_new(param_2 * 0x28), pvVar2 == (void *)0x0)
      ))) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  FUN_180075380(*param_1,param_1[1],pvVar2);
  lVar5 = *param_1;
  lVar1 = param_1[1];
  lVar3 = lVar1 - lVar5;
  if (lVar5 != 0) {
    if (lVar5 != lVar1) {
      puVar4 = (ulonglong *)(lVar5 + 0x20);
      do {
        if (0xf < *puVar4) {
          operator_delete((void *)puVar4[-3]);
        }
        *puVar4 = 0xf;
        puVar4[-1] = 0;
        lVar5 = lVar5 + 0x28;
        *(undefined1 *)(puVar4 + -3) = 0;
        puVar4 = puVar4 + 5;
      } while (lVar5 != lVar1);
    }
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)((longlong)pvVar2 + param_2 * 0x28);
  *param_1 = (longlong)pvVar2;
  param_1[1] = (longlong)((longlong)pvVar2 + (lVar3 / 0x28) * 0x28);
  return;
}

