
void FUN_180038f10(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong lVar3;
  
  for (; param_1 != param_2; param_1 = param_1 + 3) {
    lVar3 = *param_1;
    if (lVar3 != 0) {
      lVar1 = param_1[1];
      if (lVar3 != lVar1) {
        puVar2 = (undefined8 *)(lVar3 + 0x38);
        do {
          if ((void *)puVar2[-2] != (void *)0x0) {
            operator_delete((void *)puVar2[-2]);
            puVar2[-2] = 0;
            puVar2[-1] = 0;
            *puVar2 = 0;
          }
          if ((void *)puVar2[-5] != (void *)0x0) {
            operator_delete((void *)puVar2[-5]);
            puVar2[-5] = 0;
            puVar2[-4] = 0;
            puVar2[-3] = 0;
          }
          lVar3 = lVar3 + 0x40;
          puVar2 = puVar2 + 8;
        } while (lVar3 != lVar1);
      }
      operator_delete((void *)*param_1);
      *param_1 = 0;
      param_1[1] = 0;
      param_1[2] = 0;
    }
  }
  return;
}

