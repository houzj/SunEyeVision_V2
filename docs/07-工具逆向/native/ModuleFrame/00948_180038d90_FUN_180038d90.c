
void FUN_180038d90(undefined8 *param_1,undefined8 *param_2)

{
  longlong *plVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  undefined8 *puVar6;
  
  if (param_1 != param_2) {
    puVar6 = param_1 + 4;
    do {
      plVar4 = (longlong *)*puVar6;
      if (plVar4 != (longlong *)0x0) {
        plVar1 = (longlong *)puVar6[1];
        for (; plVar4 != plVar1; plVar4 = plVar4 + 3) {
          lVar5 = *plVar4;
          if (lVar5 != 0) {
            lVar2 = plVar4[1];
            if (lVar5 != lVar2) {
              puVar3 = (undefined8 *)(lVar5 + 0x38);
              do {
                if ((void *)puVar3[-2] != (void *)0x0) {
                  operator_delete((void *)puVar3[-2]);
                  puVar3[-2] = 0;
                  puVar3[-1] = 0;
                  *puVar3 = 0;
                }
                if ((void *)puVar3[-5] != (void *)0x0) {
                  operator_delete((void *)puVar3[-5]);
                  puVar3[-5] = 0;
                  puVar3[-4] = 0;
                  puVar3[-3] = 0;
                }
                lVar5 = lVar5 + 0x40;
                puVar3 = puVar3 + 8;
              } while (lVar5 != lVar2);
            }
            operator_delete((void *)*plVar4);
            *plVar4 = 0;
            plVar4[1] = 0;
            plVar4[2] = 0;
          }
        }
        operator_delete((void *)*puVar6);
        *puVar6 = 0;
        puVar6[1] = 0;
        puVar6[2] = 0;
      }
      puVar3 = puVar6 + 3;
      puVar6 = puVar6 + 7;
    } while (puVar3 != param_2);
  }
  return;
}

