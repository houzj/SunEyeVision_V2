
void FUN_1801521e0(undefined8 *param_1,ulonglong param_2)

{
  void *pvVar1;
  void *pvVar2;
  void *pvVar3;
  void *pvVar4;
  
  pvVar4 = (void *)0x0;
  if ((param_2 != 0) &&
     ((0xfffffffffffffff < param_2 || (pvVar4 = operator_new(param_2 << 4), pvVar4 == (void *)0x0)))
     ) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  FUN_1801521b0(*param_1,param_1[1],pvVar4);
  pvVar1 = (void *)*param_1;
  pvVar2 = (void *)param_1[1];
  pvVar3 = pvVar1;
  if (pvVar1 != (void *)0x0) {
    for (; pvVar3 != pvVar2; pvVar3 = (void *)((longlong)pvVar3 + 0x10)) {
      if (*(int *)((longlong)pvVar3 + 8) != 0) {
                    /* WARNING: Subroutine does not return */
        terminate();
      }
    }
    operator_delete(pvVar1);
  }
  *param_1 = pvVar4;
  param_1[1] = ((longlong)pvVar2 - (longlong)pvVar1 & 0xfffffffffffffff0U) + (longlong)pvVar4;
  param_1[2] = (void *)(param_2 * 0x10 + (longlong)pvVar4);
  return;
}

