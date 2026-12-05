
void FUN_180036900(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  void *pvVar2;
  longlong lVar3;
  undefined8 *puVar4;
  
  pvVar2 = (void *)0x0;
  if ((param_2 != 0) &&
     ((0x276276276276276 < param_2 || (pvVar2 = operator_new(param_2 * 0x68), pvVar2 == (void *)0x0)
      ))) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  FUN_18003ab90(*param_1,param_1[1],pvVar2);
  puVar1 = (undefined8 *)param_1[1];
  puVar4 = (undefined8 *)*param_1;
  lVar3 = (longlong)puVar1 - (longlong)puVar4;
  if (puVar4 != (undefined8 *)0x0) {
    for (; puVar4 != puVar1; puVar4 = puVar4 + 0xd) {
      (**(code **)*puVar4)(puVar4,0);
    }
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)(param_2 * 0x68 + (longlong)pvVar2);
  param_1[1] = (longlong)((lVar3 / 0x68) * 0x68 + (longlong)pvVar2);
  *param_1 = (longlong)pvVar2;
  return;
}

