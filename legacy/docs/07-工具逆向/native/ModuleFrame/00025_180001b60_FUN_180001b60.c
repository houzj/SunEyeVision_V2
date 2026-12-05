
void FUN_180001b60(longlong *param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  
  if (*param_1 == 0) {
    return;
  }
  lVar6 = (longlong)(int)(((longlong *)*param_1)[1] - *(longlong *)*param_1 >> 4);
  lVar5 = lVar6 << 4;
  do {
    lVar5 = lVar5 + -0x10;
    lVar6 = lVar6 + -1;
    lVar2 = *(longlong *)*param_1;
    iVar1 = *(int *)(lVar2 + 4 + lVar5);
    if (iVar1 == 3) {
      plVar4 = *(longlong **)(lVar2 + 8 + lVar5);
      if (plVar4 != (longlong *)0x0) {
        if (0xf < (ulonglong)plVar4[3]) {
          operator_delete((void *)*plVar4);
        }
        plVar4[3] = 0xf;
        plVar4[2] = 0;
        *(undefined1 *)plVar4 = 0;
        goto LAB_1801a5191;
      }
    }
    else if ((iVar1 == 4) && (plVar4 = *(longlong **)(lVar2 + 8 + lVar5), plVar4 != (longlong *)0x0)
            ) {
      if (*plVar4 != 0) {
        FUN_1801a50f0(plVar4);
      }
LAB_1801a5191:
      operator_delete(plVar4);
    }
    if (lVar6 < 1) {
      puVar3 = (undefined8 *)*param_1;
      if (puVar3 == (undefined8 *)0x0) {
        *param_1 = 0;
      }
      else if ((void *)*puVar3 == (void *)0x0) {
        operator_delete(puVar3);
        *param_1 = 0;
      }
      else {
        operator_delete((void *)*puVar3);
        *puVar3 = 0;
        puVar3[1] = 0;
        puVar3[2] = 0;
        operator_delete(puVar3);
        *param_1 = 0;
      }
      return;
    }
  } while( true );
}

