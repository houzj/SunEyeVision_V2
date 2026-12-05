
void FUN_1806ff240(undefined8 *param_1)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined4 auStack_48 [2];
  undefined8 uStack_40;
  undefined1 auStack_38 [16];
  
  uStack_40 = 0xfffffffffffffffe;
  uVar8 = 0;
  auStack_48[0] = 0;
  if (param_1[1] != 0) {
    do {
      lVar2 = param_1[4];
      puVar9 = *(undefined8 **)(lVar2 + uVar8 * 8);
      if (puVar9 != (undefined8 *)0x0) {
        if (puVar9 == *(undefined8 **)(lVar2 + (uVar8 ^ 1) * 8)) {
          if ((puVar9 != (undefined8 *)0x0) && (puVar9 == *(undefined8 **)(lVar2 + (uVar8 ^ 1) * 8))
             ) {
            *(undefined8 *)(lVar2 + 8 + uVar8 * 8) = 0;
            *(undefined8 *)(param_1[4] + uVar8 * 8) = 0;
            plVar7 = *(longlong **)*puVar9;
            do {
              puVar3 = (undefined8 *)plVar7[4];
              if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
                plVar5 = (longlong *)plVar7[2];
                if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
                  cVar1 = *(char *)(*plVar5 + 0x19);
                  plVar7 = plVar5;
                  plVar5 = (longlong *)*plVar5;
                  while (cVar1 == '\0') {
                    cVar1 = *(char *)(*plVar5 + 0x19);
                    plVar7 = plVar5;
                    plVar5 = (longlong *)*plVar5;
                  }
                }
                else {
                  cVar1 = *(char *)(plVar7[1] + 0x19);
                  plVar6 = (longlong *)plVar7[1];
                  plVar5 = plVar7;
                  while ((plVar7 = plVar6, cVar1 == '\0' && (plVar5 == (longlong *)plVar7[2]))) {
                    cVar1 = *(char *)(plVar7[1] + 0x19);
                    plVar6 = (longlong *)plVar7[1];
                    plVar5 = plVar7;
                  }
                }
              }
              FUN_1806ff810(puVar9,auStack_48);
              if ((*(int *)(puVar3 + 1) == 9) &&
                 (puVar4 = (undefined8 *)*puVar3, puVar4 != (undefined8 *)0x0)) {
                if (0xf < (ulonglong)puVar4[3]) {
                  func_0x000180745cac(*puVar4);
                }
                puVar4[3] = 0xf;
                puVar4[2] = 0;
                *(undefined1 *)puVar4 = 0;
                func_0x000180745cac(puVar4);
              }
              if (param_1[5] == 0) {
                free(puVar3);
              }
            } while (plVar7 != (longlong *)*puVar9);
            lVar2 = param_1[5];
            FUN_1806ff730(puVar9,auStack_38,*(undefined8 *)*puVar9,(undefined8 *)*puVar9);
            if (puVar9[2] == 0) {
              free(*puVar9);
            }
            if (lVar2 == 0) {
              free(puVar9);
            }
            uVar8 = uVar8 + 1;
          }
        }
        else {
          *(undefined8 *)(lVar2 + uVar8 * 8) = 0;
          do {
            puVar3 = (undefined8 *)puVar9[3];
            if ((*(int *)(puVar9 + 1) == 9) &&
               (puVar4 = (undefined8 *)*puVar9, puVar4 != (undefined8 *)0x0)) {
              if (0xf < (ulonglong)puVar4[3]) {
                func_0x000180745cac(*puVar4);
              }
              puVar4[3] = 0xf;
              puVar4[2] = 0;
              *(undefined1 *)puVar4 = 0;
              func_0x000180745cac(puVar4);
            }
            if (param_1[5] == 0) {
              free(puVar9);
            }
            puVar9 = puVar3;
          } while (puVar3 != (undefined8 *)0x0);
        }
      }
      uVar8 = uVar8 + 1;
    } while (uVar8 < (ulonglong)param_1[1]);
  }
  *param_1 = 0;
  param_1[3] = param_1[1];
  return;
}

