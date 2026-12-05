
void FUN_1805fccf0(longlong param_1,longlong *param_2,longlong param_3)

{
  longlong *plVar1;
  longlong lVar2;
  byte bVar3;
  char *pcVar4;
  undefined8 *puVar5;
  uint uVar6;
  
  plVar1 = (longlong *)*param_2;
  if (*plVar1 != plVar1[2]) {
    *plVar1 = *plVar1 + 1;
  }
  if (*(longlong *)(param_3 + 0x40) - *(longlong *)(param_3 + 0x38) < 0x10) {
    FUN_1805fdf10(param_3 + 0x20);
  }
  puVar5 = *(undefined8 **)(param_3 + 0x38);
  *(undefined8 **)(param_3 + 0x38) = puVar5 + 2;
  if (puVar5 != (undefined8 *)0x0) {
    *puVar5 = 0;
    puVar5[1] = 0;
    *(undefined2 *)((longlong)puVar5 + 0xe) = 4;
  }
  while ((bVar3 = func_0x0001805d2dc0(param_2), bVar3 < 0x21 &&
         ((0x100002600U >> ((longlong)(char)bVar3 & 0x3fU) & 1) != 0))) {
    plVar1 = (longlong *)*param_2;
    if (*plVar1 != plVar1[2]) {
      *plVar1 = *plVar1 + 1;
    }
  }
  if (*(int *)(param_1 + 0x30) == 0) {
    puVar5 = (undefined8 *)*param_2;
    pcVar4 = (char *)*puVar5;
    if ((pcVar4 == (char *)puVar5[2]) || (*pcVar4 != ']')) {
      uVar6 = 0;
      func_0x0001805fc350(param_1,param_2,param_3);
      if (*(int *)(param_1 + 0x30) == 0) {
        do {
          uVar6 = uVar6 + 1;
          while ((bVar3 = func_0x0001805d2dc0(param_2), bVar3 < 0x21 &&
                 ((0x100002600U >> ((longlong)(char)bVar3 & 0x3fU) & 1) != 0))) {
            plVar1 = (longlong *)*param_2;
            if (*plVar1 != plVar1[2]) {
              *plVar1 = *plVar1 + 1;
            }
          }
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          puVar5 = (undefined8 *)*param_2;
          pcVar4 = (char *)*puVar5;
          if (pcVar4 == (char *)puVar5[2]) {
code_r0x0001805fce6e:
            lVar2 = puVar5[1];
            *(undefined4 *)(param_1 + 0x30) = 7;
            *(longlong *)(param_1 + 0x38) = (longlong)pcVar4 - lVar2;
          }
          else {
            if (*pcVar4 != ',') {
              if ((pcVar4 != (char *)puVar5[2]) && (*pcVar4 == ']')) {
                if (pcVar4 != (char *)puVar5[2]) {
                  *puVar5 = pcVar4 + 1;
                }
                *(longlong *)(param_3 + 0x38) =
                     *(longlong *)(param_3 + 0x38) + (ulonglong)uVar6 * -0x10;
                FUN_1805fda50(*(longlong *)(param_3 + 0x38) + -0x10,*(undefined8 *)(param_3 + 0x38),
                              uVar6,*(undefined8 *)(param_3 + 0x10));
                return;
              }
              goto code_r0x0001805fce6e;
            }
            while( true ) {
              if (pcVar4 != (char *)puVar5[2]) {
                *puVar5 = pcVar4 + 1;
              }
              bVar3 = func_0x0001805d2dc0(param_2);
              if ((0x20 < bVar3) || ((0x100002600U >> ((longlong)(char)bVar3 & 0x3fU) & 1) == 0))
              break;
              puVar5 = (undefined8 *)*param_2;
              pcVar4 = (char *)*puVar5;
            }
          }
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          func_0x0001805fc350(param_1,param_2,param_3);
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
        } while( true );
      }
    }
    else {
      if (pcVar4 != (char *)puVar5[2]) {
        *puVar5 = pcVar4 + 1;
      }
      lVar2 = *(longlong *)(param_3 + 0x38);
      *(undefined2 *)(lVar2 + -2) = 4;
      *(ulonglong *)(lVar2 + -8) = *(ulonglong *)(lVar2 + -8) & 0xffff000000000000;
      *(undefined8 *)(lVar2 + -0x10) = 0;
    }
  }
  return;
}

