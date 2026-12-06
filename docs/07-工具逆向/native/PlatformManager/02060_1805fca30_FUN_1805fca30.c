
void FUN_1805fca30(longlong param_1,longlong *param_2,longlong param_3)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  byte bVar4;
  char cVar5;
  char *pcVar6;
  undefined8 *puVar7;
  uint uVar8;
  
  plVar1 = (longlong *)*param_2;
  if (*plVar1 != plVar1[2]) {
    *plVar1 = *plVar1 + 1;
  }
  if (*(longlong *)(param_3 + 0x40) - *(longlong *)(param_3 + 0x38) < 0x10) {
    FUN_1805fdf10(param_3 + 0x20);
  }
  puVar7 = *(undefined8 **)(param_3 + 0x38);
  *(undefined8 **)(param_3 + 0x38) = puVar7 + 2;
  if (puVar7 != (undefined8 *)0x0) {
    *puVar7 = 0;
    puVar7[1] = 0;
    *(undefined2 *)((longlong)puVar7 + 0xe) = 3;
  }
  while ((bVar4 = func_0x0001805d2dc0(param_2), bVar4 < 0x21 &&
         ((0x100002600U >> ((longlong)(char)bVar4 & 0x3fU) & 1) != 0))) {
    plVar1 = (longlong *)*param_2;
    if (*plVar1 != plVar1[2]) {
      *plVar1 = *plVar1 + 1;
    }
  }
  if (*(int *)(param_1 + 0x30) == 0) {
    puVar7 = (undefined8 *)*param_2;
    pcVar6 = (char *)*puVar7;
    if ((pcVar6 == (char *)puVar7[2]) || (*pcVar6 != '}')) {
      uVar8 = 0;
      do {
        while( true ) {
          cVar5 = func_0x0001805d2dc0(param_2);
          if (cVar5 != '\"') {
            lVar2 = *(longlong *)*param_2;
            lVar3 = ((longlong *)*param_2)[1];
            *(undefined4 *)(param_1 + 0x30) = 4;
            *(longlong *)(param_1 + 0x38) = lVar2 - lVar3;
            if (*(int *)(param_1 + 0x30) != 0) {
              return;
            }
          }
          FUN_1805fc700(param_1,param_2,param_3,1);
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          while ((bVar4 = func_0x0001805d2dc0(param_2), bVar4 < 0x21 &&
                 ((0x100002600U >> ((longlong)(char)bVar4 & 0x3fU) & 1) != 0))) {
            plVar1 = (longlong *)*param_2;
            if (*plVar1 != plVar1[2]) {
              *plVar1 = *plVar1 + 1;
            }
          }
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          puVar7 = (undefined8 *)*param_2;
          pcVar6 = (char *)*puVar7;
          if ((pcVar6 != (char *)puVar7[2]) && (*pcVar6 == ':')) goto code_r0x0001805fcbe0;
          lVar2 = puVar7[1];
          *(undefined4 *)(param_1 + 0x30) = 5;
          *(longlong *)(param_1 + 0x38) = (longlong)pcVar6 - lVar2;
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          while ((bVar4 = func_0x0001805d2dc0(param_2), bVar4 < 0x21 &&
                 ((0x100002600U >> ((longlong)(char)bVar4 & 0x3fU) & 1) != 0))) {
            puVar7 = (undefined8 *)*param_2;
            pcVar6 = (char *)*puVar7;
code_r0x0001805fcbe0:
            if (pcVar6 != (char *)puVar7[2]) {
              *puVar7 = pcVar6 + 1;
            }
          }
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          func_0x0001805fc350(param_1,param_2,param_3);
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          while ((bVar4 = func_0x0001805d2dc0(param_2), bVar4 < 0x21 &&
                 ((0x100002600U >> ((longlong)(char)bVar4 & 0x3fU) & 1) != 0))) {
            plVar1 = (longlong *)*param_2;
            if (*plVar1 != plVar1[2]) {
              *plVar1 = *plVar1 + 1;
            }
          }
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          uVar8 = uVar8 + 1;
          cVar5 = func_0x0001805d2dc0(param_2);
          if (cVar5 == ',') break;
          if (cVar5 == '}') {
            param_2 = (longlong *)*param_2;
            if (*param_2 != param_2[2]) {
              *param_2 = *param_2 + 1;
            }
            *(longlong *)(param_3 + 0x38) = *(longlong *)(param_3 + 0x38) + (ulonglong)uVar8 * -0x20
            ;
            FUN_1805fdae0(*(longlong *)(param_3 + 0x38) + -0x10,*(undefined8 *)(param_3 + 0x38),
                          uVar8,*(undefined8 *)(param_3 + 0x10));
            return;
          }
          lVar2 = *(longlong *)*param_2;
          lVar3 = ((longlong *)*param_2)[1];
          *(undefined4 *)(param_1 + 0x30) = 6;
          *(longlong *)(param_1 + 0x38) = lVar2 - lVar3;
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
        }
        plVar1 = (longlong *)*param_2;
        if (*plVar1 != plVar1[2]) {
          *plVar1 = *plVar1 + 1;
        }
        FUN_1805fc300(plVar1,param_2);
      } while (*(int *)(param_1 + 0x30) == 0);
    }
    else {
      if (pcVar6 != (char *)puVar7[2]) {
        *puVar7 = pcVar6 + 1;
      }
      lVar2 = *(longlong *)(param_3 + 0x38);
      *(undefined2 *)(lVar2 + -2) = 3;
      *(ulonglong *)(lVar2 + -8) = *(ulonglong *)(lVar2 + -8) & 0xffff000000000000;
      *(undefined8 *)(lVar2 + -0x10) = 0;
    }
  }
  return;
}

