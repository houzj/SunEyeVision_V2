
undefined8 FUN_1800398c0(undefined8 *param_1,ulonglong param_2)

{
  code *pcVar1;
  undefined8 uVar2;
  void *pvVar3;
  
  uVar2 = 0;
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  if (param_2 != 0) {
    if (0x2ecfb9c8695362 < param_2) {
      std::_Xlength_error("vector<T> too long");
      pcVar1 = (code *)swi(3);
      uVar2 = (*pcVar1)();
      return uVar2;
    }
    pvVar3 = operator_new(param_2 * 0x578);
    if (pvVar3 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *param_1 = pvVar3;
    param_1[1] = pvVar3;
    pvVar3 = (void *)((longlong)pvVar3 + param_2 * 0x578);
    param_1[2] = pvVar3;
    uVar2 = CONCAT71((int7)((ulonglong)pvVar3 >> 8),1);
  }
  return uVar2;
}

