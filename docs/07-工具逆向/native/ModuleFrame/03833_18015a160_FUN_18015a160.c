
void FUN_18015a160(longlong *param_1,ulonglong param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  void *pvVar3;
  longlong *plVar4;
  longlong lVar5;
  
  pvVar3 = (void *)0x0;
  if ((param_2 != 0) &&
     ((0x1fffffffffffffff < param_2 || (pvVar3 = operator_new(param_2 * 8), pvVar3 == (void *)0x0)))
     ) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  FUN_18015a110(*param_1,param_1[1],pvVar3);
  plVar4 = (longlong *)*param_1;
  plVar1 = (longlong *)param_1[1];
  lVar5 = (longlong)plVar1 - (longlong)plVar4;
  if (plVar4 != (longlong *)0x0) {
    for (; plVar4 != plVar1; plVar4 = plVar4 + 1) {
      puVar2 = (undefined8 *)*plVar4;
      if (puVar2 != (undefined8 *)0x0) {
        (**(code **)*puVar2)(puVar2,1);
      }
    }
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)((longlong)pvVar3 + param_2 * 8);
  param_1[1] = (longlong)((longlong)pvVar3 + (lVar5 >> 3) * 8);
  *param_1 = (longlong)pvVar3;
  return;
}

