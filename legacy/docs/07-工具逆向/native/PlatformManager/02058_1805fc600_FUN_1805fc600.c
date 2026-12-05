
void FUN_1805fc600(longlong param_1,longlong *param_2,longlong param_3)

{
  char *pcVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  
  plVar5 = (longlong *)*param_2;
  if (*plVar5 != plVar5[2]) {
    *plVar5 = *plVar5 + 1;
  }
  plVar5 = (longlong *)*param_2;
  pcVar1 = (char *)*plVar5;
  if ((pcVar1 != (char *)plVar5[2]) && (*pcVar1 == 'a')) {
    if (pcVar1 != (char *)plVar5[2]) {
      *plVar5 = (longlong)(pcVar1 + 1);
    }
    plVar5 = (longlong *)*param_2;
    pcVar1 = (char *)*plVar5;
    if ((pcVar1 != (char *)plVar5[2]) && (*pcVar1 == 'l')) {
      if (pcVar1 != (char *)plVar5[2]) {
        *plVar5 = (longlong)(pcVar1 + 1);
      }
      plVar5 = (longlong *)*param_2;
      pcVar1 = (char *)*plVar5;
      if ((pcVar1 != (char *)plVar5[2]) && (*pcVar1 == 's')) {
        if (pcVar1 != (char *)plVar5[2]) {
          *plVar5 = (longlong)(pcVar1 + 1);
        }
        plVar5 = (longlong *)*param_2;
        pcVar1 = (char *)*plVar5;
        if ((pcVar1 != (char *)plVar5[2]) && (*pcVar1 == 'e')) {
          if (pcVar1 != (char *)plVar5[2]) {
            *plVar5 = (longlong)(pcVar1 + 1);
          }
          if (*(longlong *)(param_3 + 0x40) - *(longlong *)(param_3 + 0x38) < 0x10) {
            FUN_1805fdf10(param_3 + 0x20);
          }
          puVar2 = *(undefined8 **)(param_3 + 0x38);
          *(undefined8 **)(param_3 + 0x38) = puVar2 + 2;
          if (puVar2 == (undefined8 *)0x0) {
            return;
          }
          *puVar2 = 0;
          puVar2[1] = 0;
          *(undefined2 *)((longlong)puVar2 + 0xe) = 9;
          return;
        }
      }
    }
  }
  lVar3 = *plVar5;
  lVar4 = plVar5[1];
  *(undefined4 *)(param_1 + 0x30) = 3;
  *(longlong *)(param_1 + 0x38) = lVar3 - lVar4;
  return;
}

