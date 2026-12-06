
void FUN_180036800(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  void *pvVar2;
  longlong lVar3;
  undefined8 *puVar4;
  
  pvVar2 = (void *)0x0;
  if ((param_2 != 0) &&
     ((0x222222222222222 < param_2 || (pvVar2 = operator_new(param_2 * 0x78), pvVar2 == (void *)0x0)
      ))) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  FUN_18003ab30(*param_1,param_1[1],pvVar2);
  puVar1 = (undefined8 *)param_1[1];
  puVar4 = (undefined8 *)*param_1;
  lVar3 = (longlong)puVar1 - (longlong)puVar4;
  lVar3 = lVar3 + SUB168(SEXT816(-0x7777777777777777) * SEXT816(lVar3),8);
  if (puVar4 != (undefined8 *)0x0) {
    for (; puVar4 != puVar1; puVar4 = puVar4 + 0xf) {
      (**(code **)*puVar4)(puVar4,0);
    }
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)(param_2 * 0x78 + (longlong)pvVar2);
  param_1[1] = (longlong)(((lVar3 >> 6) - (lVar3 >> 0x3f)) * 0x78 + (longlong)pvVar2);
  *param_1 = (longlong)pvVar2;
  return;
}

