
void FUN_180082040(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  void *pvVar3;
  longlong lVar4;
  undefined8 *puVar5;
  longlong lVar6;
  
  pvVar3 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x555555555555556) {
      pvVar3 = operator_new(param_2 * 0x30);
      if (pvVar3 != (void *)0x0) goto LAB_1800820a7;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1800820a7:
  FUN_180082a70(*param_1,param_1[1],pvVar3);
  lVar1 = param_1[1];
  lVar6 = *param_1;
  lVar4 = (lVar1 - lVar6) / 6 + (lVar1 - lVar6 >> 0x3f);
  if (lVar6 != 0) {
    if (lVar6 != lVar1) {
      puVar5 = (undefined8 *)(lVar6 + 0x28);
      do {
        plVar2 = (longlong *)*puVar5;
        if (plVar2 != (longlong *)0x0) {
          (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != puVar5 + -3);
          *puVar5 = 0;
        }
        lVar6 = lVar6 + 0x30;
        puVar5 = puVar5 + 6;
      } while (lVar6 != lVar1);
    }
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)(param_2 * 0x30 + (longlong)pvVar3);
  param_1[1] = (longlong)(((lVar4 >> 3) - (lVar4 >> 0x3f)) * 0x30 + (longlong)pvVar3);
  *param_1 = (longlong)pvVar3;
  return;
}

